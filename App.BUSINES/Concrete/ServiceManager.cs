using App.BUSINES.Abstract;
using App.BUSINES.Constants;
using App.BUSINES.ValidationRules.FluentValidation;
using App.CORE.Aspects.Autofac.Caching;
using App.CORE.Aspects.Autofac.Logging;
using App.CORE.Aspects.Autofac.Validation;
using App.CORE.CrossCuttingconcerns.Logging.Log4Net.Loggers;
using App.CORE.Utilities.Business;
using App.CORE.Utilities.Result.Abstract;
using App.CORE.Utilities.Result.Concrete;
using App.DAL.Abstract;
using App.ENTITIES.Concrete;

namespace App.BUSINES.Concrete
{
    public class ServiceManager : IServicesService
    {
        private readonly IServicesDal _servicesDal;

        public ServiceManager(IServicesDal servicesDal)
        {
            _servicesDal = servicesDal;
        }

        // ============= ADD =============
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(ServiceValidator))]
        [CacheRemoveAspect("IServicesService.Get")]
        public IResult Add(Services entity)
        {
            var rulesResult = BusinessRules.Run(
                CheckIfServiceNameExists(entity.ServicesName)
            );

            if (rulesResult != null)
                return rulesResult;

            _servicesDal.Add(entity);
            return new SuccessResult(Messages.ServiceAdded);
        }

        // ============= DELETE =============
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("IServicesService.Get")]
        public IResult Delete(int id)
        {
            var rulesResult = BusinessRules.Run(CheckIfServiceIdExists(id));
            if (rulesResult != null)
                return rulesResult;

            var entity = _servicesDal.Get(x => x.Id == id);
            _servicesDal.Delete(entity);

            return new SuccessResult(Messages.ServiceDeleted);
        }

        // ============= GET ALL =============
        [CacheRemoveAspect("IServicesService.Get")]
        public IDataResult<List<Services>> GetAll()
        {
            var list = _servicesDal.GetAll();
            return new SuccessDataResult<List<Services>>(list, Messages.ServiceListed);
        }

        // ============= GET BY ID =============
        [CacheRemoveAspect("IServicesService.Get")]
        public IDataResult<Services> GetById(int id)
        {
            var entity = _servicesDal.Get(x => x.Id == id);

            if (entity == null)
                return new ErrorDataResult<Services>(null, Messages.ServiceNotFound);

            return new SuccessDataResult<Services>(entity, Messages.ServiceFound);
        }

        // ============= UPDATE =============
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(ServiceValidator))]
        [CacheRemoveAspect("IServicesService.Get")]
        public IResult Update(Services entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfServiceIdExists(entity.Id));
            if (rulesResult != null)
                return rulesResult;

            _servicesDal.Update(entity);
            return new SuccessResult(Messages.ServiceUpdated);
        }



        public IDataResult<List<Services>> GetByServiceType(string serviceType)
        {
            var list = _servicesDal.GetAll(x => x.ServiceType == serviceType);
            return new SuccessDataResult<List<Services>>(list);
        }

        public IDataResult<List<string>> GetAllServiceTypes()
        {
            var types = _servicesDal.GetAll()
                                    .Select(x => x.ServiceType)
                                    .Distinct()
                                    .OrderBy(x => x)
                                    .ToList();
            return new SuccessDataResult<List<string>>(types);
        }

        private IResult CheckIfServiceIdExists(int id)
        {
            bool exists = _servicesDal.GetAll(x => x.Id == id).Any();
            if (!exists)
                return new ErrorResult(Messages.ServiceNotFound);

            return new SuccessResult();
        }

        private IResult CheckIfServiceNameExists(string name)
        {
            bool exists = _servicesDal.GetAll(x =>
                x.ServicesName.ToLower() == name.ToLower()).Any();

            if (exists)
                return new ErrorResult(Messages.ServiceNameExists);

            return new SuccessResult();
        }
    }
}
