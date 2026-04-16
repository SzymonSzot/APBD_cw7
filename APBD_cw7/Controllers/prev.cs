using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APBD_cw7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class prev : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            //nie dodawać logiki w kontrolerze
            return Ok("Hello World");
        }
    }
}
