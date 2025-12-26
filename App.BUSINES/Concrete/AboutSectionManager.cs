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
    public class AboutSectionManager : IAboutSectionService
    {
        private readonly IAboutSectionDal _aboutSectionDal;

        public AboutSectionManager(IAboutSectionDal aboutSectionDal)
        {
            _aboutSectionDal = aboutSectionDal;
        }

        // ============= ADD =============
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(AboutSectionValidator))]
        [CacheRemoveAspect("IAboutSectionService.Get")]
        public IResult Add(AboutSection entity)
        {
            var rulesResult = BusinessRules.Run(
                CheckIfAboutSectionMainTitleExists(entity.MainTitle)
            );
            if (rulesResult != null)
                return rulesResult;

            _aboutSectionDal.Add(entity);
            return new SuccessResult(Messages.AboutSectionAdded);
        }

        // ============= DELETE =============
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("IAboutSectionService.Get")]
        public IResult Delete(int id)
        {
            var rulesResult = BusinessRules.Run(CheckIfAboutSectionIdExists(id));
            if (rulesResult != null)
                return rulesResult;

            var entity = _aboutSectionDal.Get(x => x.Id == id);
            _aboutSectionDal.Delete(entity);
            return new SuccessResult(Messages.AboutSectionDeleted);
        }

        // ============= GET ALL =============
        [CacheRemoveAspect("IAboutSectionService.Get*")]
        public IDataResult<List<AboutSection>> GetAll()
        {
            var list = _aboutSectionDal.GetAll();
            return new SuccessDataResult<List<AboutSection>>(list, Messages.AboutSectionListed);
        }

        // ============= GET BY ID =============
        [CacheRemoveAspect("IAboutSectionService.Get*")]
        public IDataResult<AboutSection> GetById(int id)
        {
            var entity = _aboutSectionDal.Get(x => x.Id == id);
            if (entity == null)
                return new ErrorDataResult<AboutSection>(null, Messages.AboutSectionNotFound);

            return new SuccessDataResult<AboutSection>(entity, Messages.AboutSectionFound);
        }

        // ============= UPDATE =============
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(AboutSectionValidator))]
        public IResult Update(AboutSection entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfAboutSectionIdExists(entity.Id));
            if (rulesResult != null)
                return rulesResult;

            _aboutSectionDal.Update(entity);
            return new SuccessResult(Messages.AboutSectionUpdated);
        }

        // ===========================
        // BUSINESS RULES
        // ===========================
        private IResult CheckIfAboutSectionIdExists(int id)
        {
            bool exists = _aboutSectionDal.GetAll(x => x.Id == id).Any();
            if (!exists)
                return new ErrorResult(Messages.AboutSectionNotFound);

            return new SuccessResult();
        }

        private IResult CheckIfAboutSectionMainTitleExists(string mainTitle)
        {
            bool exists = _aboutSectionDal.GetAll(x => x.MainTitle.ToLower() == mainTitle.ToLower()).Any();
            if (exists)
                return new ErrorResult(Messages.AboutSectionMainTitleExists);

            return new SuccessResult();
        }
    }
}