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
    public class FeatureManager : IFeatureService
    {
        private readonly IFeatureDal _featureDal;

        public FeatureManager(IFeatureDal featureDal)
        {
            _featureDal = featureDal;
        }

        // ADD
        [LogAspect(typeof(DatabaseLogger))] // və ya FileLogger də əlavə edə bilərsən
        [ValidationAspect(typeof(FeatureValidator))]
        [CacheRemoveAspect("IFeatureService.Get")]
        public IResult Add(Feature entity)
        {
            var result = BusinessRules.Run(
                CheckIfTitleExists(entity.Title)
            );

            if (result != null)
                return result;

            _featureDal.Add(entity);
            return new SuccessResult(Messages.FeatureAdded);
        }

        // DELETE
        [LogAspect(typeof(DatabaseLogger))]
        [CacheRemoveAspect("IFeatureService.Get")]
        public IResult Delete(int id)
        {
            {
                var result = BusinessRules.Run(CheckIfFeatureIdExists(id));
                if (result != null)
                    return result;

                var feature = _featureDal.Get(f => f.Id == id);
                _featureDal.Delete(feature);
                return new SuccessResult(Messages.FeatureDeleted);
            }
        }

        // GET ALL

        public IDataResult<List<Feature>> GetAll()
        {
            var data = _featureDal.GetAll();
            return new SuccessDataResult<List<Feature>>(data, Messages.FeatureListed);
        }

        // GET BY ID

        public IDataResult<Feature> GetById(int id)
        {
            var feature = _featureDal.Get(f => f.Id == id);
            if (feature == null)
                return new ErrorDataResult<Feature>(Messages.FeatureNotFound);

            return new SuccessDataResult<Feature>(feature);
        }

        // UPDATE
        [LogAspect(typeof(DatabaseLogger))]
        [ValidationAspect(typeof(FeatureValidator))]
        [CacheRemoveAspect("IFeatureService.Get")]
        public IResult Update(Feature entity)
        {
            var result = BusinessRules.Run(
                CheckIfFeatureIdExists(entity.Id),
                CheckIfTitleExistsForUpdate(entity.Id, entity.Title)
            );

            if (result != null)
                return result;

            _featureDal.Update(entity);
            return new SuccessResult(Messages.FeatureUpdated);
        }

        // ===========================
        // BUSINESS RULES
        // ===========================

        private IResult CheckIfFeatureIdExists(int id)
        {
            var exists = _featureDal.GetAll(x => x.Id == id).Any();
            if (!exists)
                return new ErrorResult(Messages.FeatureNotFound);

            return new SuccessResult();
        }

        private IResult CheckIfTitleExists(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return new ErrorResult("Başlıq boş ola bilməz.");

            var exists = _featureDal.GetAll(x => x.Title.ToLower() == title.ToLower()).Any();
            if (exists)
                return new ErrorResult(Messages.FeatureTitleAlreadyExists);

            return new SuccessResult();
        }

        private IResult CheckIfTitleExistsForUpdate(int id, string title)
        {
            var exists = _featureDal.GetAll(x =>
                x.Title.ToLower() == title.ToLower() &&
                x.Id != id
            ).Any();

            if (exists)
                return new ErrorResult(Messages.FeatureTitleAlreadyExists);

            return new SuccessResult();
        }
    }
}