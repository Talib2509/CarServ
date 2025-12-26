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
    public class TestimonialManager : ITestimonialService
    {
        private readonly ITestimonialDal _testimonialDal;

        public TestimonialManager(ITestimonialDal testimonialDal)
        {
            _testimonialDal = testimonialDal;
        }

        // === ADD ===
        [ValidationAspect(typeof(TestimonialValidator))] // Əgər validator yaratmısansa
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("ITestimonialService.Get")]
        public IResult Add(Testimonial entity)
        {
            // Biznes qaydası: eyni şəxs birdən çox rəy yazmasın (istəyə görə silə bilərsən)
            var ruleResult = BusinessRules.Run(CheckIfSamePersonAlreadyCommented(entity.FullName, entity.Comment));
            if (ruleResult != null)
                return ruleResult;

            _testimonialDal.Add(entity);
            return new SuccessResult(Messages.TestimonialAdded);
        }

        // === DELETE ===
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("ITestimonialService.Get")]
        public IResult Delete(int id)
        {
            var testimonial = _testimonialDal.Get(t => t.Id == id);
            if (testimonial == null)
                return new ErrorResult(Messages.TestimonialNotFound);

            _testimonialDal.Delete(testimonial);
            return new SuccessResult(Messages.TestimonialDeleted);
        }

        [CacheRemoveAspect("ITestimonialService.Get")]

        public IDataResult<List<Testimonial>> GetAll()
        {
            var data = _testimonialDal.GetAll();
            return new SuccessDataResult<List<Testimonial>>(data);
        }





        // === GET BY ID ===
        [CacheRemoveAspect("ITestimonialService.Get")]
        public IDataResult<Testimonial> GetById(int id)
        {
            var testimonial = _testimonialDal.Get(t => t.Id == id);
            if (testimonial == null)
                return new ErrorDataResult<Testimonial>(Messages.TestimonialNotFound);

            return new SuccessDataResult<Testimonial>(testimonial);
        }



        // === UPDATE ===
        [ValidationAspect(typeof(TestimonialValidator))]
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("ITestimonialService.Get")]
        public IResult Update(Testimonial entity)
        {
            var exists = _testimonialDal.Get(t => t.Id == entity.Id);
            if (exists == null)
                return new ErrorResult(Messages.TestimonialNotFound);

            _testimonialDal.Update(entity);
            return new SuccessResult(Messages.TestimonialUpdated);
        }

        // === BIZNES QAYDASI ===
        private IResult CheckIfSamePersonAlreadyCommented(string fullName, string comment)
        {
            var exists = _testimonialDal.GetAll(t =>
                t.FullName.ToLower() == fullName.ToLower() &&
                t.Comment.ToLower() == comment.ToLower()).Any();

            if (exists)
                return new ErrorResult("Bu şəxs artıq eyni rəyi yazmışdır.");

            return new SuccessResult();
        }
    }
}