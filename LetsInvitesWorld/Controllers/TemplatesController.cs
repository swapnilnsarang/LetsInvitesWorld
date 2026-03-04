using LetsInvitesWorld.Data;
using LetsInvitesWorld.Helpers;
using LetsInvitesWorld.Models;
using LetsInvitesWorld.Services;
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
        private readonly IWebHostEnvironment _env;
        private readonly IEmailService _emailService;
        private readonly IViewRenderService _viewRenderService;
        //private readonly IPdfService _pdfService;

        public TemplatesController(ApplicationDbContext context,
            UrlEncryptor urlEncryptor,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env,
            IEmailService emailService,
            IViewRenderService viewRenderService
            //IPdfService pdfService
            )
        {
            _context = context;
            _urlEncryptor = urlEncryptor;
            _userManager = userManager;
            _env = env;
            _emailService = emailService;
            _viewRenderService = viewRenderService;
            //_pdfService = pdfService;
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


        [HttpGet]
        public async Task<IActionResult> GetTemplateByIdPersonalize(Guid id)
        {
            var template = await _context.Templates
                .Include(t => t.Template_Fields)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (template == null)
                return NotFound();

            var encryptedId = _urlEncryptor.Encrypt(id.ToString());

            return RedirectToAction("PersonalizeInvition", "Templates", new { id = encryptedId });

            //return Redirect(
            //    Url.Action("Design", "Templates", new { id = template.Id }) + "#settings"
            //);
        }


        public async Task<IActionResult> PersonalizeInvition(string id)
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

                Fields = template.Template_Fields.Where(f => !f.IsDeleted).ToList()
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Personalize(TemplateDesignViewModel model, [FromServices] IViewRenderService viewRenderService, [FromServices] PdfService pdfService)
        {
            if (model == null || model.Id == Guid.Empty)
                return BadRequest("Invalid model");

            var template = await _context.Templates
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == model.Id);

            if (template == null)
                return NotFound();

            var userIdString = _userManager.GetUserId(User);
            Guid user_Id = Guid.Parse(userIdString);
            var user = await _userManager.FindByIdAsync(userIdString);

            Guid inviteId = model.Fields.First().Id; // ⚠️ make sure this exists in your model 

            try
            {
                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = user_Id,
                    Amount = template.BasePrice,
                    OrderType = "SingleInvite",
                    Status = "Paid",
                    CreatedAt = DateTime.UtcNow
                };

                var User_Invites = new User_Invite
                {
                    Id = Guid.NewGuid(),
                    UserId = user_Id,
                    TemplateId = model.Id,
                    Status = "Draft",
                    CreatedAt = DateTime.UtcNow,
                    AccessType = "Single Purchase"
                };

                _context.Orders.Add(order);
                _context.User_Invites.Add(User_Invites);

                var orderItem = new Order_Item
                {
                    OrderId = order.Id,
                    TemplateId = model.Id,
                    InviteId = User_Invites.Id,
                    Price = template.BasePrice,
                    Quantity = 1
                };

                _context.Order_Items.Add(orderItem);


                foreach (var field in model.Fields)
                {
                    var inviteField = new Invite_Field
                    {
                        Id = Guid.NewGuid(),
                        InviteId = User_Invites.Id,          // parent invite id
                        TemplateFieldId = field.Id,          // template field id
                        TextValue = field.DisplayLabel,      // user entered value
                        SortOrder = field.SortOrder,
                        ExtraMeta = field.DisplayLabel,
                        MediaUrl = field.DisplayLabel
                    };

                    _context.Invite_Fields.Add(inviteField);
                }

                await _context.SaveChangesAsync();

                // 1. Render the Razor view with the inline base64 image and styles
                var html = await _viewRenderService.RenderToStringAsync("Shared/InvitePdfTemplate", model);

                // 2. Generate PDF bytes
                var pdfBytes = await pdfService.GenerateInvitationPdfAsync(html);

                // 3️⃣ Save PDF to wwwroot
                var fileName = $"Invite_{Guid.NewGuid()}.pdf";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "invites", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

                // 4️⃣ Save URL to database
                var pdfUrl = $"/invites/{fileName}";
                var userInvite = await _context.User_Invites.FindAsync(User_Invites.Id);
                if (userInvite != null)
                {
                    userInvite.GeneratedFileUrl = pdfUrl;
                    _context.User_Invites.Update(userInvite);
                    await _context.SaveChangesAsync();
                }

                // 5️⃣ Send email with attachment (async)
                var userEmail = userInvite.User.Email; // replace with your logic
                var subject = "Your Invitation PDF";
                var body = "Please find your invitation attached.";

                using var stream = new MemoryStream(pdfBytes);
                await _emailService.SendWithAttachmentAsync(userEmail, subject, body, fileName);


                TempData["Success"] = "Invitation updated successfully!";
                return RedirectToAction("Personalize", new { id = User_Invites.Id });


            }
            catch (Exception e)
            {

                TempData["error"] = e.Message;
                return RedirectToAction("Index", "Templates");
            }
        }
        /*
        [HttpPost]
        public async Task<IActionResult> GeneratePdfFromCanvas(string base64Image)
        {
            if (string.IsNullOrEmpty(base64Image))
                return BadRequest();

            // Remove data:image/png;base64,
            var base64Data = base64Image.Split(',')[1];
            var imageBytes = Convert.FromBase64String(base64Data);

            using var ms = new MemoryStream();
            using (var doc = new iTextSharp.text.Document())
            {
                var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var img = iTextSharp.text.Image.GetInstance(imageBytes);
                img.ScaleToFit(doc.PageSize.Width, doc.PageSize.Height);

                doc.Add(img);
                doc.Close();
            }

            var pdfBytes = ms.ToArray();

            var fileName = $"Invite_{Guid.NewGuid()}.pdf";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "invites", fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

            // 5️⃣ Send email with attachment (async)
            var userEmail = "swapnilsarang0926@gmail.com"; // replace with your logic
            var subject = "Your Invitation PDF";
            var body = "Please find your invitation attached.";

            await _emailService.SendWithAttachmentAsync(userEmail, subject, body, pdfBytes, fileName);

            return Ok();
        }
        */
        [HttpPost]
        public async Task<IActionResult> GeneratePdfFromCanvas([FromBody] CanvasDto model)
        {
            if (string.IsNullOrEmpty(model.Base64Image))
                return BadRequest();

            // Remove base64 header
            var base64Data = model.Base64Image.Replace("data:image/png;base64,", "");
            byte[] imageBytes = Convert.FromBase64String(base64Data);

            using (MemoryStream ms = new MemoryStream())
            {
                using (var writer = new iText.Kernel.Pdf.PdfWriter(ms))
                {
                    var pdf = new iText.Kernel.Pdf.PdfDocument(writer);

                    var imageData = iText.IO.Image.ImageDataFactory.Create(imageBytes);

                    // Page size = image size
                    var pageSize = new iText.Kernel.Geom.PageSize(
                        imageData.GetWidth(),
                        imageData.GetHeight()
                    );

                    var document = new iText.Layout.Document(pdf, pageSize);
                    document.SetMargins(0, 0, 0, 0);

                    var image = new iText.Layout.Element.Image(imageData);
                    image.SetFixedPosition(0, 0);

                    document.Add(image);
                    document.Close();
                }

                // ✅ Get PDF bytes
                var pdfBytes = ms.ToArray();

                // ✅ Create file name
                var fileName = $"Invite_{Guid.NewGuid()}.pdf";

                // ✅ Save to wwwroot/invites
                var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "invites"
                );

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                await System.IO.File.WriteAllBytesAsync(filePath, pdfBytes);

                // ✅ Send Email with attachment
                var userEmail = "swapnilsarang0926@gmail.com"; // replace with dynamic email
                var subject = "Your Invitation PDF";
                var body = "Please find your invitation attached.";

                await _emailService.SendWithAttachmentAsync(
                    userEmail,
                    subject,
                    body,
                    pdfBytes,
                    fileName
                );

                // ✅ Return file for download (optional)
                return File(pdfBytes, "application/pdf", fileName);
            }
        }
        public class CanvasDto
        {
            public string Base64Image { get; set; }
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

                Fields = template.Template_Fields.Where(f => !f.IsDeleted).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFieldPosition(Guid id, decimal? posX, decimal? posY, decimal? width, decimal? height, string? textAlign, string? verticalAlign)
        {
            var field = await _context.Templates_Fields.FindAsync(id);

            if (field == null)
                return NotFound();

            if (posX.HasValue)
                field.PosX = posX.Value;

            if (posY.HasValue)
                field.PosY = posY.Value;

            if (width.HasValue)
                field.Width = width.Value;

            if (height.HasValue)
                field.Height = height.Value;

            if (!string.IsNullOrEmpty(textAlign))
                field.TextAlign = textAlign;

            if (!string.IsNullOrEmpty(verticalAlign))
                field.VerticalAlign = verticalAlign;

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
                IsDeleted = false,
                FontFamily = "Arial"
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
        public async Task<IActionResult> UpdateFieldStyle(Guid id, string fontColor, string fontFamily, int? fontSize)
        {
            var field = await _context.Templates_Fields.FindAsync(id);
            if (field == null) return NotFound();

            if (!string.IsNullOrEmpty(fontColor))
                field.FontColor = fontColor;

            if (!string.IsNullOrEmpty(fontFamily))
                field.FontFamily = fontFamily;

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
