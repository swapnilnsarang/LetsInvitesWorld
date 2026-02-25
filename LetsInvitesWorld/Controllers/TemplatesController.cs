using LetsInvitesWorld.Data;
using LetsInvitesWorld.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LetsInvitesWorld.Controllers
{
    [Authorize]
    public class TemplatesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UrlEncryptor _urlEncryptor;
        private readonly UserManager<ApplicationUser> _userManager;

        public TemplatesController(ApplicationDbContext context, UrlEncryptor urlEncryptor, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _urlEncryptor = urlEncryptor;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var templates = await _context.Templates.Where(t => t.Status == true).ToListAsync();
            return View(templates);
        }
        public async Task<IActionResult> LoadTemplates(int page = 1, string category = "All")
        {
            int pageSize = 6;

            var query = _context.InviteTemplates.AsQueryable();

            if (category != "All")
                query = query.Where(x => x.Category == category);

            var templates = await query
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (!templates.Any())
                return Content(""); // return empty

            return PartialView("_TemplateCards", templates);
        }

        [HttpGet]
        public async Task<IActionResult> GetTemplateById(Guid id)
        {
            var template = await _context.Templates
                .Include(t => t.Template_Fields)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (template == null)
                return NotFound();

            var encryptedId = _urlEncryptor.Encrypt(id.ToString());

            return RedirectToAction("Design", "Templates", new { id = encryptedId });

            //return Redirect(
            //    Url.Action("Design", "Templates", new { id = template.Id }) + "#settings"
            //);
        }


        public IActionResult PersonalizeInvition()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTemplateVM model)
        {
            //if (!ModelState.IsValid)
            //    return BadRequest();

            var template = new Template
            {
                Name = model.Name,
                Type = model.Type,
                BasePrice = model.BasePrice,
                Status = model.Status,
                CreatedAt = DateTime.UtcNow
            };


            var InviteTemplate = new InviteTemplate
            {
                Id = template.Id,
                Title = model.Name,
                Category = model.Type
            };

            // Save Media
            if (model.MediaFile != null)
            {
                InviteTemplate.MediaUrl = await SaveFile(model.MediaFile);
                InviteTemplate.MediaType = model.MediaFile.ContentType.Contains("video")
                    ? "Video"
                    : "Image";
            }

            _context.Templates.Add(template);
            await _context.SaveChangesAsync();

            _context.InviteTemplates.Add(InviteTemplate);
            await _context.SaveChangesAsync();


            // Save Dynamic Fields
            if (model.Fields != null)
            {
                foreach (var field in model.Fields)
                {
                    _context.Templates_Fields.Add(new Template_Field
                    {
                        TemplateId = template.Id,
                        FieldName = field.FieldName,
                        DisplayLabel = field.DisplayLabel,
                        FieldType = field.FieldType,
                        IsRequired = field.IsRequired,
                        IsMultiple = field.IsMultiple
                    });
                }

                await _context.SaveChangesAsync();
            }

            // 🔥 REDIRECT TO DESIGN PAGE
            return RedirectToAction("Design", new { id = template.Id });
            //return Ok();
        }

        public async Task<IActionResult> Design(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid template ID");

            string decryptedId;
            try
            {
                decryptedId = _urlEncryptor.Decrypt(id); // decrypt the string
            }
            catch
            {
                return BadRequest("Invalid or expired template ID");
            }

            if (!Guid.TryParse(decryptedId, out var templateId))
                return BadRequest("Invalid template ID format");

            var template = await _context.Templates
                .Include(t => t.InviteTemplate)
                .Include(t => t.Template_Fields.Where(f => f.IsDeleted == false))
                .FirstOrDefaultAsync(t => t.Id == templateId);

            if (template == null)
                return NotFound();

            // 🔥 THIS IS WHERE YOU ADD THE MAPPING
            var vm = new TemplateDesignViewModel
            {
                Id = template.Id,
                Name = template.Name,
                BasePrice = template.BasePrice,

                Title = template.InviteTemplate?.Title,
                MediaUrl = template.InviteTemplate?.MediaUrl,
                MediaType = template.InviteTemplate?.MediaType,
                Category = template.InviteTemplate?.Category,

                Fields = template.Template_Fields
            };

            return View(vm);
        }



        [HttpPost]
        public async Task<IActionResult> UpdateFieldPosition(Guid id, decimal posX, decimal posY, decimal width, decimal height)
        {
            var field = await _context.Templates_Fields.FindAsync(id);

            if (field == null)
                return NotFound();

            field.PosX = posX;
            field.PosY = posY;
            field.Width = width;
            field.Height = height;

            await _context.SaveChangesAsync();

            return Ok();
        }



        [HttpPost]
        public async Task<IActionResult> AddField(Guid templateId)
        {
            if (templateId == Guid.Empty)
                return BadRequest("TemplateId is empty");

            var templateExists = await _context.Templates
                .AnyAsync(x => x.Id == templateId);

            if (!templateExists)
                return BadRequest("Template not found");

            var newField = new Template_Field
            {
                Id = Guid.NewGuid(),
                TemplateId = templateId,
                FieldType = "text",
                FieldName = "NewField",
                DisplayLabel = "New Field",
                SortOrder = 0,
                PosX = 50,
                PosY = 50,
                Width = 150,
                Height = 40,
                FontSize = 16,
                FontColor = "#000000",
                IsDeleted = false
            };

            _context.Templates_Fields.Add(newField);
            await _context.SaveChangesAsync();

            return Json(new
            {
                id = newField.Id,
                fieldType = newField.FieldType,
                displayLabel = newField.DisplayLabel,
                posX = newField.PosX,
                posY = newField.PosY,
                width = newField.Width,
                height = newField.Height
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFieldLabel(Guid id, string label)
        {
            if (id == Guid.Empty)
                return BadRequest();

            var field = await _context.Templates_Fields.FindAsync(id);

            if (field == null)
                return NotFound();

            field.DisplayLabel = label;

            await _context.SaveChangesAsync();

            return Ok();
        }


        [HttpPost]
        public async Task<IActionResult> DeleteField(Guid id)
        {
            var field = await _context.Templates_Fields.FindAsync(id);

            if (field == null)
                return NotFound();

            field.IsDeleted = true;

            await _context.SaveChangesAsync();

            return Ok();
        }


        [HttpPost]
        public async Task<IActionResult> UpdateFieldStyle(Guid id, string fontColor, int? fontSize)
        {
            var field = await _context.Templates_Fields.FindAsync(id);
            if (field == null) return NotFound();

            if (!string.IsNullOrEmpty(fontColor))
                field.FontColor = fontColor;

            if (fontSize.HasValue)
                field.FontSize = fontSize;

            await _context.SaveChangesAsync();
            return Ok();
        }



        public IActionResult GoToDesign(Guid id)
        {
            return RedirectToAction("Design", new { id = id });
        }

        public IActionResult Update()
        {
            return View();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTemplate(int id, Template model)
        {
            var template = await _context.Templates.FindAsync(id);

            if (template == null)
                return NotFound();

            template.Name = model.Name;
            template.Type = model.Type;
            template.BasePrice = model.BasePrice;
            template.Status = model.Status;

            await _context.SaveChangesAsync();
            return Ok(template);
        }


        public IActionResult Delete()
        {
            return View();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var template = await _context.Templates.FindAsync(id);

            if (template == null)
                return NotFound();

            _context.Templates.Remove(template);
            await _context.SaveChangesAsync();

            return Ok();
        }

        private async Task<string> SaveFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/uploads/" + uniqueFileName;
        }

    }
}
