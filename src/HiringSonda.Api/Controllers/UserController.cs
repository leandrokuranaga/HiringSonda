using HiringSonda.Application.Person.Services;
using HiringSonda.Domain.Common;
using HiringSonda.Domain.UserAggregate;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace HiringSonda.Controllers
{
    /// <summary>
    /// Product controller destinated for managing products.
    /// </summary>
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class UserController(
        ILogger<UserController> logger,
        IUserService personService
            ) : Controller
    {
        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <param name="id">The ID of the promotion to be updated (must be greater than 0).</param>
        /// <param name="request">The updated promotion data.</param>
        /// <returns>A list of products paginated</returns>
        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var allUsers = await personService.GetAllUsers();
            return View("~/Views/User/Index.cshtml", allUsers);
        }

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <param name="id">The ID of the promotion to be updated (must be greater than 0).</param>
        /// <param name="request">The updated promotion data.</param>
        /// <returns>A list of products paginated</returns>
        [HttpGet("page")]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <param name="id">The ID of the promotion to be updated (must be greater than 0).</param>
        /// <param name="request">The updated promotion data.</param>
        /// <returns>A list of products paginated</returns>
        [HttpPost("register")]
        public async Task<ActionResult> Register(User user)
        {
            await personService.RegisterAddress(user);
            return View("~/Views/Home/Index.cshtml");            
        }

        /// <summary>
        /// Gets all products.
        /// </summary>
        /// <param name="id">The ID of the promotion to be updated (must be greater than 0).</param>
        /// <param name="request">The updated promotion data.</param>
        /// <returns>A list of products paginated</returns>
        [HttpGet("{id:int:min(1)}")]
        public async Task<ActionResult> Details(int id)
        {
            var user = await personService.GetAddressById(id);

            if (user == null)
            {
                logger.LogError($"User with id: {id}, not found.");
                return NotFound();
            }

            return View("~/Views/User/Details.cshtml", user);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
