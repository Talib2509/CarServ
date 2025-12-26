using App.CORE.Entities.Concrete;

namespace CarServ.Models
{
    public class UserWithRolesViewModel
    {
        public User User { get; set; }
        public List<string> Roles { get; set; }
    }
}
