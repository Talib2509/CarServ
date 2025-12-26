using App.CORE.Service;
using App.CORE.Utilities.Result.Abstract;
using App.ENTITIES.Concrete;

namespace App.BUSINES.Abstract
{
    public interface IBookingService : IServiceRepository<Booking>
    {
        IResult AddBooking(Booking entity, int userId);
        IResult UpdateBooking(Booking entity);
        IResult DeleteBooking(int id);

        IDataResult<List<Booking>> GetAllBooking();
        IDataResult<Booking> GetByIdBooking(int id);
        IDataResult<List<Booking>> GetByUserId(int userId);
    }

}
