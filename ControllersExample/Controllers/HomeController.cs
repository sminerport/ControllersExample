// HomeController.cs
using Microsoft.AspNetCore.Mvc;
using ControllersExample.Models;

namespace ControllersExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public ContentResult Index()
        {
            //return new ContentResult() { Content = "Hello from Index", ContentType = "text/plain" };

            return Content("<h1>Hello from Index</h1>", "text/html");
        }

        [Route("/about")]
        public string About()
        {
            return "Hello from About";
        }

        [Route("/file-download")]
        public VirtualFileResult FileDownload()
        {
            //return new VirtualFileResult(
            //    "/sample.pdf",
            //    "application/pdf");
            return File("/sample.pdf", "application/pdf");

        }

        [Route("/file-download2")]
        public PhysicalFileResult FileDownload2()
        {
            //return new PhysicalFileResult(@"C:\WindowsCode\ControllersExample\ControllersExample\sample.pdf", "application/pdf");
            return PhysicalFile(@"C:\WindowsCode\ControllersExample\ControllersExample\sample.pdf", "application/pdf");
        }

        [Route("/file-download3")]
        public FileContentResult FileDownload3()
        {
            byte[] bytes = System.IO.File.ReadAllBytes(@"C:\WindowsCode\ControllersExample\ControllersExample\sample.pdf");

            //return new FileContentResult(bytes, "application/pdf");
            return File(bytes, "application/pdf");
        }

        [Route("person")]
        public JsonResult Person()
        {
            Person person = new Person()
            {
                Id = Guid.NewGuid(),
                FirstName = "James",
                LastName = "Smith",
                Age = 25
            };

            return new JsonResult(person);

            //return "{ \"name\": \"John\" }";
        }

        [Route("/contact-us/{mobile:regex(^\\d{{10}}$)}")]
        public string Contact(string mobile)
        {
            return $"Hello from Contact. Your mobile number is {mobile}";
        }
    }
}