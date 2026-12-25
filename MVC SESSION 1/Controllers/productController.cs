using Microsoft.AspNetCore.Mvc;

namespace MVC_SESSION_1.Controllers
{
    public class productController : Controller
    {
        [HttpGet]
        public ContentResult Index()
        {
            return Content("<h1>Ahmed Shaker</h1>", "text/html");
        }

        [HttpGet]
        public JsonResult GetProducts()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Product 1" },
                new { Id = 2, Name = "Product 2" }
            };

            return Json(products);
        }

        public IActionResult GetProductsByID(int id)
        {
            if (id < 0) return BadRequest();
            if (id == 0) return RedirectToAction(nameof(Index));
            if (id < 10) return NotFound();

            return Json(new { Id = 10, Name = "Laptop" });
        }



        [HttpGet]
        public IActionResult FileAction()
        {
            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "files",
                "Assign-Graphics-Solution-Mariam-Nasser-Omara.pdf");
            var fileBytes = System.IO.File.ReadAllBytes(filePath);

            return File(fileBytes, "application/pdf", "COOP-Sessionel.pdf");
        }

        [HttpGet]
        public IActionResult RedirectToLink()
        {
            return Redirect("https://www.google.com");
        }
    }
}