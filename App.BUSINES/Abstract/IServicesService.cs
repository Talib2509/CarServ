using App.CORE.Service;
using App.CORE.Utilities.Result.Abstract;
using App.ENTITIES.Concrete;

namespace App.BUSINES.Abstract
{
    public interface IServicesService : IServiceRepository<Services>
    {
        IDataResult<List<Services>> GetByServiceType(string serviceType);
        IDataResult<List<string>> GetAllServiceTypes();
    }
}
