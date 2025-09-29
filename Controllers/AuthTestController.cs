using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VuePorjectApi.Utility;

namespace VuePorjectApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
        public class AuthTestController : Controller
        {
            [HttpGet]
            [Authorize]
        public ActionResult<string> GetSomething()
            {
                return "You are authorized user";

            }
        
         [HttpGet("{somevalue:int}")]
         [Authorize(Roles =SD.Role_Admin)]
        public ActionResult<string> GetSomething(int someValue)
        {
            return "You are authorized user , with role of admin";

        }
    }

}
