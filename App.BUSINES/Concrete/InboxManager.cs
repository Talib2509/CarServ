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
    public class InboxManager : IInboxService
    {
        private readonly IInboxDal _inboxDal;

        public InboxManager(IInboxDal inboxDal)
        {
            _inboxDal = inboxDal;
        }

        // ADD
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(InboxValidator))]
        [CacheRemoveAspect("IInboxService.Get")]
        public IResult Add(Inbox entity)
        {
            var rulesResult = BusinessRules.Run(
                CheckIfMessageExists(entity.Subject, entity.UserEmail)
            );

            if (rulesResult != null)
                return rulesResult;

            _inboxDal.Add(entity);
            return new SuccessResult(Messages.InboxAdded);
        }

        // DELETE
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("IInboxService.Get")]
        public IResult Delete(int id)
        {
            var rulesResult = BusinessRules.Run(CheckIfInboxIdExists(id));
            if (rulesResult != null)
                return rulesResult;

            var entity = _inboxDal.Get(x => x.Id == id);
            _inboxDal.Delete(entity);

            return new SuccessResult(Messages.InboxDeleted);
        }

        // GET ALL
        [CacheAspect(5)]
        public IDataResult<List<Inbox>> GetAll()
        {
            var list = _inboxDal.GetAll();
            return new SuccessDataResult<List<Inbox>>(list, Messages.InboxListed);
        }

        // GET BY ID
        [CacheAspect(5)]
        public IDataResult<Inbox> GetById(int id)
        {
            var entity = _inboxDal.Get(x => x.Id == id);
            if (entity == null)
                return new ErrorDataResult<Inbox>(null, Messages.InboxNotFound);

            return new SuccessDataResult<Inbox>(entity, Messages.InboxFound);
        }

        // UPDATE
        [LogAspect(typeof(FileLogger))]
        [ValidationAspect(typeof(InboxValidator))]
        [CacheRemoveAspect("IInboxService.Get")]
        public IResult Update(Inbox entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfInboxIdExists(entity.Id));
            if (rulesResult != null)
                return rulesResult;

            _inboxDal.Update(entity);
            return new SuccessResult(Messages.InboxUpdated);
        }

        // ===========================
        // BUSINESS RULES
        // ===========================

        private IResult CheckIfInboxIdExists(int id)
        {
            bool exists = _inboxDal.GetAll(x => x.Id == id).Any();
            if (!exists)
                return new ErrorResult(Messages.InboxNotFound);

            return new SuccessResult();
        }

        private IResult CheckIfMessageExists(string subject, string email)
        {
            bool exists = _inboxDal.GetAll(x =>
                x.Subject.ToLower() == subject.ToLower() &&
                x.UserEmail.ToLower() == email.ToLower()
            ).Any();

            if (exists)
                return new ErrorResult(Messages.InboxDuplicate);

            return new SuccessResult();
        }
    }
}
