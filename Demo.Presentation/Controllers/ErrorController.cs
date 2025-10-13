using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class ErrorController : Controller
    {
        // Route to capture any error status code from the URL
        [Authorize]
        [Route("Error/{statusCode}")]
        public IActionResult Index([FromRoute] int statusCode)
        {
            // Clear any pre-existing response content
            Response.Clear();
            // Explicitly set the response status code
            Response.StatusCode = statusCode;
            // Render the appropriate error view based on the status code
            switch (statusCode)
            {
                case 400:
                    return View("Errors/BadRequestError");          // For Bad Request errors
                case 401:
                    return View("Errors/UnauthorizedError");        // For Unauthorized Access
                case 403:
                    return View("Errors/ForbiddenError");           // For Forbidden Access 
                case 404:
                    return View("Errors/PageNotFoundError");        // For Not Found errors
                case 500:
                    return View("Errors/InternalServerError");      // For Internal Server errors
                default:
                    return View("Errors/GenericError");             // For any other error codes
            }
        }
        //[Route("Error/400")]
        //public IActionResult BadRequestError()
        //{
        //    Response.StatusCode = 400;
        //    return View("BadRequest");
        //}

        //[Route("Error/401")]
        //public IActionResult UnauthorizedError()
        //{
        //    Response.StatusCode = 401;
        //    return View("Unauthorized");
        //}

        //[Route("Error/404")]
        //public IActionResult NotFoundError()
        //{
        //    Response.StatusCode = 404;
        //    return View("NotFound");
        //}

        //[Route("Error/500")]
        //public IActionResult ServerError()
        //{
        //    Response.StatusCode = 500;
        //    return View("ServerError");
        //}

    }
}
