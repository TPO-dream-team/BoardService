using Microsoft.AspNetCore.Mvc;

namespace src.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BoardController : ControllerBase
    {
        [HttpGet(Name = "xyz")]
        public int Get()
        {
            return -1;
        }
    }
}
