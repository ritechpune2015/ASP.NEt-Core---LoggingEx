using Microsoft.AspNetCore.Mvc;

namespace LoggingEx.Controllers
{
	public class HomeController : Controller
	{
		ILogger<HomeController> logger;
		public HomeController(ILogger<HomeController> logger)
		{ 
			this.logger = logger;
		}
		public IActionResult Index()
		{
			this.logger.LogInformation("Your are in Index Action");
			return View();
		}

		public string About()
		{
			this.logger.LogWarning("Your are in about Action");
			return "abou called!";
		}

		public string Contact()
		{
			this.logger.LogError("Your are in Contact Action");
			return "abou called!";
		}
	}
}
