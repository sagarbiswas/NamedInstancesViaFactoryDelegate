using NamedInstancesViaFactoryDelegate.Serivices.Contracts;

namespace NamedInstancesViaFactoryDelegate.Serivices.Implemenation
{
    public class ServiceB : IMyService
    {
        public string GetName()=> "retun value from GetName method of ServiceB that implmented IMyService";
    }
}
