using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using WebApp.ViewModels;

namespace WebApp.Controllers
{
    public class StatusCodesController : Controller
    {
        [Route("StatusCodes/404")]
        public IActionResult NotFound404()
        {
            Response.StatusCode = (int)HttpStatusCode.NotFound;
            return View();
        }

        [Route("StatusCodes/403")]
        public IActionResult Forbidden403()
        {
            Response.StatusCode = (int)HttpStatusCode.NotFound;
            return View();
        }

        [Route("StatusCodes/500")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Unexpected500()
        {
            return View(new ErrorVm { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
