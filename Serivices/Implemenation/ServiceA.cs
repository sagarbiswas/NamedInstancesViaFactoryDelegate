using NamedInstancesViaFactoryDelegate.Serivices.Contracts;

namespace NamedInstancesViaFactoryDelegate.Serivices.Implemenation
{
    public class ServiceA: IMyService
    {
        public string GetName()=> "retun value from GetName method of ServiceA that implmented IMyService";
    }
}