using App.BUSINES.Abstract;
using App.BUSINES.Constants;
using App.BUSINES.ValidationRules.FluentValidation;
using App.CORE.Aspects.Autofac.Caching;
using App.CORE.Aspects.Autofac.Validation;
using App.CORE.Utilities.Business;
using App.CORE.Utilities.Result.Abstract;
using App.CORE.Utilities.Result.Concrete;
using App.DAL.Abstract;
using App.ENTITIES.Concrete;

namespace App.BUSINES.Concrete
{

    public class HeaderBackgroundManager : IHeaderBackgroundService
    {
        private readonly IHeaderBackgroundDal _headerBackgroundDal;

        public HeaderBackgroundManager(IHeaderBackgroundDal headerBackgroundDal)
        {
            _headerBackgroundDal = headerBackgroundDal;
        }

        // ============= ADD =============
        [ValidationAspect(typeof(HeaderBackgroundValidator))]
        [CacheRemoveAspect("IHeaderBackgroundService.Get")]
        public IResult Add(HeaderBackground entity)
        {
            var rulesResult = BusinessRules.Run(
                CheckIfNameExists(entity.Name)
            );

            if (rulesResult != null)
                return rulesResult;

            _headerBackgroundDal.Add(entity);
            return new SuccessResult(Messages.HeaderBackgroundAdded);
        }

        // ============= DELETE =============
        [CacheRemoveAspect("IHeaderBackgroundService.Get")]
        public IResult Delete(int id)
        {
            var rulesResult = BusinessRules.Run(CheckIfIdExists(id));
            if (rulesResult != null)
                return rulesResult;

            var entity = _headerBackgroundDal.Get(x => x.Id == id);
            _headerBackgroundDal.Delete(entity);
            return new SuccessResult(Messages.HeaderBackgroundDeleted);
        }

        // ============= GET ALL =============
        [CacheRemoveAspect("IHeaderBackgroundService.Get*")]
        public IDataResult<List<HeaderBackground>> GetAll()
        {
            var list = _headerBackgroundDal.GetAll();
            return new SuccessDataResult<List<HeaderBackground>>(list, Messages.HeaderBackgroundListed);
        }

        // ============= GET BY ID =============

        public IDataResult<HeaderBackground> GetById(int id)
        {
            var entity = _headerBackgroundDal.Get(x => x.Id == id);
            if (entity == null)
                return new ErrorDataResult<HeaderBackground>(null, Messages.HeaderBackgroundNotFound);

            return new SuccessDataResult<HeaderBackground>(entity, Messages.HeaderBackgroundFound);
        }

        // ============= UPDATE =============


        public IResult Update(HeaderBackground entity)
        {
            var rulesResult = BusinessRules.Run(
                CheckIfIdExists(entity.Id),
                CheckIfNameExistsForUpdate(entity.Id, entity.Name)
            );

            if (rulesResult != null)
                return rulesResult;

            _headerBackgroundDal.Update(entity);
            return new SuccessResult(Messages.HeaderBackgroundUpdated);
        }

        // ===========================
        // BUSINESS RULES
        // ===========================
        private IResult CheckIfIdExists(int id)
        {
            var exists = _headerBackgroundDal.GetAll(x => x.Id == id).Any();
            if (!exists)
                return new ErrorResult(Messages.HeaderBackgroundNotFound);
            return new SuccessResult();
        }

        private IResult CheckIfNameExists(string name)
        {
            var exists = _headerBackgroundDal.GetAll(x =>
                x.Name.ToLower() == name.ToLower()).Any();
            if (exists)
                return new ErrorResult(Messages.HeaderBackgroundNameExists);
            return new SuccessResult();
        }

        private IResult CheckIfNameExistsForUpdate(int id, string name)
        {
            var exists = _headerBackgroundDal.GetAll(x =>
                x.Id != id && x.Name.ToLower() == name.ToLower()).Any();
            if (exists)
                return new ErrorResult(Messages.HeaderBackgroundNameExists);
            return new SuccessResult();
        }
    }
}