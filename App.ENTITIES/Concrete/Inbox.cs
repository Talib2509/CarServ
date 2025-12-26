using App.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.ENTITIES.Concrete
{
    public class Inbox:IEntity
    {
        public int Id { get; set; }
        public string  UserEmail { get; set; }
        public string UserName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime MesageTime { get; set; }
       
    }
}
