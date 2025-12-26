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
    public class BookingManager : IBookingService
    {
        private readonly IBookingDal _bookingDal;

        public BookingManager(IBookingDal bookingDal)
        {
            _bookingDal = bookingDal;
        }

        public IResult Add(Booking entity)
        {
            throw new NotImplementedException();
        }

        [ValidationAspect(typeof(BookingValidator))]
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("IBookingService.Get")]
        public IResult AddBooking(Booking entity, int userId)
        {
            entity.UserId = userId;  // kim edib

            _bookingDal.Add(entity);
            return new SuccessResult(Messages.BookingAdded);
        }

        public IResult Delete(int id)
        {
            throw new NotImplementedException();
        }

        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("IBookingService.Get")]
        public IResult DeleteBooking(int id)
        {
            var entity = _bookingDal.Get(x => x.BookingId == id);

            if (entity == null)
                return new ErrorResult("Booking not found.");

            _bookingDal.Delete(entity);
            return new SuccessResult("Booking deleted.");
        }

        public IDataResult<List<Booking>> GetAll()
        {
            throw new NotImplementedException();
        }


        public IDataResult<List<Booking>> GetAllBooking()
        {
            return new SuccessDataResult<List<Booking>>(_bookingDal.GetAll());
        }

        public IDataResult<Booking> GetById(int id)
        {
            throw new NotImplementedException();
        }


        public IDataResult<Booking> GetByIdBooking(int id)
        {
            var booking = _bookingDal.Get(b => b.BookingId == id);

            return booking == null
                ? new ErrorDataResult<Booking>(Messages.BookingNotFound)
                : new SuccessDataResult<Booking>(booking);
        }

        public IDataResult<List<Booking>> GetByUserId(int userId)
        {
            return new SuccessDataResult<List<Booking>>(
                _bookingDal.GetAll(b => b.UserId == userId)
            );
        }

        public IResult Update(Booking entity)
        {
            throw new NotImplementedException();
        }

        [ValidationAspect(typeof(BookingValidator))]
        [LogAspect(typeof(FileLogger))]
        [CacheRemoveAspect("IBookingService.Get")]
        public IResult UpdateBooking(Booking entity)
        {
            var rulesResult = BusinessRules.Run(CheckIfInboxIdExists(entity.BookingId));
            if (rulesResult != null)
                return rulesResult;

            _bookingDal.Update(entity);
            return new SuccessResult(Messages.InboxUpdated);
        }
        private IResult CheckIfInboxIdExists(int id)
        {
            bool exists = _bookingDal.GetAll(x => x.BookingId == id).Any();
            if (!exists)
                return new ErrorResult(Messages.InboxNotFound);

            return new SuccessResult();
        }


    }

}