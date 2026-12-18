using Microsoft.AspNetCore.Mvc;

namespace GaiaPressShared.Controllers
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