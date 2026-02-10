using LetsInvitesWorld.Models;
using Microsoft.AspNetCore.Mvc;

namespace LetsInvitesWorld.Controllers
{
    public class TemplatesController : Controller
    {
        private static readonly List<InviteTemplate> Templates = new()
            {
                new() { Id = Guid.NewGuid(), Title = "Royal Wedding", MediaUrl = "/media/wedding1.jpg", MediaType = "image", Category = "Wedding" },
                //new() { Id = 2, Title = "Birthday Bash", MediaUrl = "/media/birthday1.mp4", MediaType = "video", Category = "Birthday" },
                new() { Id = Guid.NewGuid(), Title = "Birthday Bash", MediaUrl = "/media/birthday1.jpg", MediaType = "image", Category = "Birthday" },
                new() { Id = Guid.NewGuid(), Title = "Corporate Meet", MediaUrl = "/media/corporate1.jpg", MediaType = "image", Category = "Corporate" },
                new() { Id = Guid.NewGuid(), Title = "Elegant Wedding", MediaUrl = "/media/wedding2.jpg", MediaType = "image", Category = "Wedding" },
                new() { Id = Guid.NewGuid(), Title = "Kids Party", MediaUrl = "/media/birthday2.jpg", MediaType = "image", Category = "Birthday" },
                //new() { Id = 6, Title = "Startup Launch", MediaUrl = "/media/corporate2.mp4", MediaType = "video", Category = "Corporate" },
                new() { Id = Guid.NewGuid(), Title = "Startup Launch", MediaUrl = "/media/corporate2.jpg", MediaType = "image", Category = "Corporate" },
                // duplicate more if needed
            };

        public IActionResult LoadTemplates(int page = 1, string category = "All")
        {
            int pageSize = 6;

            var query = Templates.AsQueryable();

            if (category != "All")
                query = query.Where(x => x.Category == category);

            var data = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return PartialView("_TemplateCards", data);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetTemplateById(Guid id)
        {
            var template = Templates.FirstOrDefault(t => t.Id == id);

            if (template == null)
            {
                NotFound();
            }

            return View("Create", template);
        }


        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Update()
        {
            return View();
        }

        public IActionResult Delete()
        {
            return View();
        }
    }
}
