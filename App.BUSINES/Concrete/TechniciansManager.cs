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
    public class TechniciansManager : ITechniciansService
    {
        private readonly ITechniciansDal _techniciansDal;

        public TechniciansManager(ITechniciansDal techniciansDal)
        {
            _techniciansDal = techniciansDal;
        }

        // ============= ADD =============
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(TechnicianValidator))]
        [CacheRemoveAspect("ITechniciansService.Get")]
        public IResult Add(Technicians entity)
        {
            var rulesResult = BusinessRules.Run(
                CheckIfTechnicianNameExists(entity.Name)
            );

            if (rulesResult != null)
                return rulesResult;

            _techniciansDal.Add(entity);
            return new SuccessResult(Messages.TechnicianAdded);
        }

        // ============= DELETE =============
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("ITechniciansService.Get")]
        public IResult Delete(int id)
        {
            var rulesResult = BusinessRules.Run(CheckIfTechnicianIdExists(id));
            if (rulesResult != null)
                return rulesResult;

            var entity = _techniciansDal.Get(x => x.Id == id);
            _techniciansDal.Delete(entity);

            return new SuccessResult(Messages.TechnicianDeleted);
        }

        // ============= GET ALL =============
        [CacheRemoveAspect("ITechniciansService.Get*")]
        public IDataResult<List<Technicians>> GetAll()
        {
            var list = _techniciansDal.GetAll();
            return new SuccessDataResult<List<Technicians>>(list, Messages.TechnicianListed);
        }

        // ============= GET BY ID =============
        [CacheRemoveAspect("ITechniciansService.Get*")]
        public IDataResult<Technicians> GetById(int id)
        {
            var entity = _techniciansDal.Get(x => x.Id == id);

            if (entity == null)
                return new ErrorDataResult<Technicians>(null, Messages.TechnicianNotFound);

            return new SuccessDataResult<Technicians>(entity, Messages.TechnicianFound);
        }

        // ============= UPDATE =============
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(TechnicianValidator))]

        public IResult Update(Technicians entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfTechnicianIdExists(entity.Id));
            if (rulesResult != null)
                return rulesResult;

            _techniciansDal.Update(entity);
            return new SuccessResult(Messages.TechnicianUpdated);
        }

        // ===========================
        // BUSINESS RULES
        // ===========================

        private IResult CheckIfTechnicianIdExists(int id)
        {
            bool exists = _techniciansDal.GetAll(x => x.Id == id).Any();
            if (!exists)
                return new ErrorResult(Messages.TechnicianNotFound);

            return new SuccessResult();
        }

        private IResult CheckIfTechnicianNameExists(string name)
        {
            bool exists = _techniciansDal.GetAll(x =>
                x.Name.ToLower() == name.ToLower()).Any();

            if (exists)
                return new ErrorResult(Messages.TechnicianNameExists);

            return new SuccessResult();
        }
    }
}
