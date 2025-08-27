using Microsoft.AspNetCore.Mvc;
using NamedInstancesViaFactoryDelegate.Serivices.Contracts;
using NamedInstancesViaFactoryDelegate.Serivices.Implemenation;

namespace NamedInstancesViaFactoryDelegate.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ManualNamedInstanceController : ControllerBase
    {
        private readonly List<string> instances;
        private readonly ILogger<ManualNamedInstanceController> _logger;
        private IMyService? instanceA;
        private IMyService? instanceB;

        public ManualNamedInstanceController(IServiceProvider provider, ILogger<ManualNamedInstanceController> logger)
        {
            _logger = logger;
            instances = new List<string>();
            var getServices = provider.GetServices<IMyService>();
            foreach (var s in getServices)
            {
                switch (s.GetType().Name)
                {
                    case "ServiceA":
                        instances.Add("ServiceA");
                        instanceA = s;
                        break;
                    case "ServiceB":
                        instances.Add("ServiceB");
                        instanceB = s;
                        break;
                    default:
                        instances.Add("Unknown Service");
                        break;
                }
            }
        }   


        [HttpGet(Name = "GetInstances")] // GET /ManualNamedInstance?callInstance=A
        public IEnumerable<string> Get(string callInstance)
        {
            var allIstanceResult = new List<string>()
            {
                instanceA?.GetName() ?? "ServiceA not available",
                instanceB?.GetName() ?? "ServiceB not available",
                string.Join(',', instances)
            };
            if (string.IsNullOrWhiteSpace(callInstance))
            {
                return allIstanceResult;
            }
            return callInstance switch
            {
                "A" => new List<string>() { "Manual -> " + (instanceA?.GetName() ?? "ServiceA not available") },
                "B" => new List<string>() { "Manual -> " + (instanceB?.GetName() ?? "ServiceB not available") },
                _ => allIstanceResult,
            };
        }
    }
}
