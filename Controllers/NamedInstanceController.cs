using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NamedInstancesViaFactoryDelegate.Serivices.Contracts;

namespace NamedInstancesViaFactoryDelegate.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NamedInstanceController : ControllerBase
    {
        Func<string, IMyService> _myServiceFactory;

        public NamedInstanceController(Func<string, IMyService> myServiceFactory)
        {
            _myServiceFactory = myServiceFactory;

        }
        [HttpGet("CallNameInstanceMethod")]
        public IActionResult Get(string key)
        {
            var serviceInstacne = _myServiceFactory(key);
            return Ok(serviceInstacne.GetName());
        }
    }
}
