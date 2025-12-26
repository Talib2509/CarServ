using App.CORE.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.DTOs
{
    public class UserDto : IDto
    {
        public int Id { get; set; }
        public int? ImageId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? ImagePath { get; set; }
    }

}
