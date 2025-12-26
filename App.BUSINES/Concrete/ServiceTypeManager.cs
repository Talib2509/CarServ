//using App.BUSINES.Abstract;
//using App.BUSINES.Constants;
//using App.BUSINES.ValidationRules.FluentValidation;
//using App.CORE.Aspects.Autofac.Caching;
//using App.CORE.Aspects.Autofac.Logging;
//using App.CORE.Aspects.Autofac.Validation;
//using App.CORE.CrossCuttingconcerns.Logging.Log4Net.Loggers;
//using App.CORE.Utilities.Business;
//using App.CORE.Utilities.Result.Abstract;
//using App.CORE.Utilities.Result.Concrete;
//using App.DAL.Abstract;
//using App.DAL.Concrete.EntityFramework;
//using App.ENTITIES.Concrete;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace App.BUSINES.Concrete
//{
//    public class ServiceTypeManager : IServiceTypeService
//    {
//        private readonly IServiceTypeDal _serviceTypeDal;

//        public ServiceTypeManager(IServiceTypeDal serviceTypeDal)
//        {
//            _serviceTypeDal = serviceTypeDal;
//        }
//        [LogAspect(typeof(FileLogger))]
//        [ValidationAspect(typeof(ServiceTypeValidator))]
//        [CacheRemoveAspect("IServicesService.Get")]
//        public IResult Add(ServiceType entity)
//        {
//            var rulesResult = BusinessRules.Run(
//                CheckIfServiceTypeNameExists(entity.TypeName)
//            );

//            if (rulesResult != null)
//                return rulesResult;

//            _serviceTypeDal.Add(entity);
//            return new SuccessResult(Messages.ServiceAdded);
//        }

//        // ============= DELETE =============
//        [LogAspect(typeof(FileLogger))]
//        [CacheRemoveAspect("IServicesService.Get")]
//        public IResult Delete(int id)
//        {
//            var rulesResult = BusinessRules.Run(CheckIfServiceIdExists(id));
//            if (rulesResult != null)
//                return rulesResult;

//            var entity = _serviceTypeDal.Get(x => x.Id == id);
//            _serviceTypeDal.Delete(entity);

//            return new SuccessResult(Messages.ServiceDeleted);
//        }

//        // ============= GET ALL =============
//        [CacheAspect(5)]
//        public IDataResult<List<ServiceType>> GetAll()
//        {
//            var list = _serviceTypeDal.GetAll();
//            return new SuccessDataResult<List<ServiceType>>(list, Messages.ServiceListed);
//        }

//        // ============= GET BY ID =============
//        [CacheAspect(5)]
//        public IDataResult<ServiceType> GetById(int id)
//        {
//            var entity = _serviceTypeDal.Get(x => x.Id == id);

//            if (entity == null)
//                return new ErrorDataResult<ServiceType>(null, Messages.ServiceTypeNotFound);

//            return new SuccessDataResult<ServiceType>(entity, Messages.ServiceTypeFound);
//        }

//        // ============= UPDATE =============
//        [LogAspect(typeof(FileLogger))]
//        [ValidationAspect(typeof(ServiceValidator))]
//        [CacheRemoveAspect("IServicesService.Get")]
//        public IResult Update(ServiceType entity)
//        {
//            var rulesResult = BusinessRules.Run(CheckIfServiceIdExists(entity.Id));
//            if (rulesResult != null)
//                return rulesResult;

//            _serviceTypeDal.Update(entity);
//            return new SuccessResult(Messages.ServiceUpdated);
//        }

//        // ===========================
//        // BUSINESS RULES
//        // ===========================




//        private IResult CheckIfServiceIdExists(int id)
//        {
//            bool exists = _serviceTypeDal.GetAll(x => x.Id == id).Any();
//            if (!exists)
//                return new ErrorResult(Messages.ServiceNotFound);

//            return new SuccessResult();
//        }

//        private IResult CheckIfServiceTypeNameExists(string name)
//        {
//            bool exists = _serviceTypeDal.GetAll(x =>
//                x.TypeName.ToLower() == name.ToLower()).Any();

//            if (exists)
//                return new ErrorResult(Messages.ServiceNameExists);

//            return new SuccessResult();
//        }
//    }
//}
