using HiringSonda.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace HiringSonda.Controllers
{
    /// <summary>
    /// Product controller destinated for managing products.
    /// </summary>
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class HomeController(ILogger<HomeController> logger) : Controller
    {

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <param name="id">The ID of the promotion to be updated (must be greater than 0).</param>
        /// <param name="request">The updated promotion data.</param>
        /// <returns>A list of products paginated</returns>
        [HttpGet]
        public IActionResult Challenge()
        {
            return View();
        }

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <param name="id">The ID of the promotion to be updated (must be greater than 0).</param>
        /// <param name="request">The updated promotion data.</param>
        /// <returns>A list of products paginated</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
