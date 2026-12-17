using Microsoft.AspNetCore.Mvc;

namespace GaiaPressCoreV17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PressioController : ControllerBase
    {
        [HttpGet]
        public string GetValue()
        {
            return "GaiaPress API is running!";
        }
    }
}