using Microsoft.AspNetCore.Mvc;

namespace Assignment21.Controllers
{
    public class ProductsController : Controller
    {
        #region Done
        //public string Index()
        //{
        //    return "Hello!";
        //}

        //public string Index()
        //{
        //    return "<h1>Hello, World!</h1>"; // text/plain + 200 OK
        //}

        //public ContentResult Index()
        //{
        //    return new ContentResult
        //    {
        //        Content = "<h1>Hello, World!</h1>",
        //        ContentType = "text/html", // text/html + 200 OK
        //        //StatusCode = 5000 // text/html + 5000
        //    };
        //}

        //[NonAction]
        //public int Helper()
        //{
        //    return 21; // can't be reached from browser // No webpage was found for the web address: https://localhost:7026/products/Helper
        //}

        //public ContentResult Index()
        //{
        //    return Content("<h2>Hello Content</h2>","text/html");
        //}

        //public ViewResult Index()
        //{
        //    return View(); // InvalidOperationException: The view 'Index' was not found. The following locations were searched: /Views/Products/Index.cshtml
        //                   //                                                                                                   /Views/Shared/Index.cshtml
        //}
        #endregion

        public ViewResult Index()
        {
            return View(); // after creating view the page become reachable
        }
    }
}
