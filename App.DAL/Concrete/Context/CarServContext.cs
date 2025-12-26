using App.CORE.Entities.Concrete;
using App.ENTITIES.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Concrete.Context
{
    public class CarServContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

        

            optionsBuilder.UseSqlServer(@"Data Source=SQL8020.site4now.net;Initial Catalog=db_ac2d61_carservdb;User Id=db_ac2d61_carservdb_admin;Password=carServ2002");
        
        }
        public virtual DbSet<OperationClaim> OperationClaims { get; set; }
        public virtual DbSet<UserOperationClaim> UserOperationClaims { get; set; }
        public virtual DbSet<UserImage> UserImages { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Inbox> Inboxs { get; set; }
        public virtual DbSet<Booking> Bookings { get; set; }
   
        public virtual DbSet<Services> Servicess { get; set; }
        public virtual DbSet<HeaderBackground> HeaderBackgrounds { get; set; }
        public virtual DbSet<Feature> Features { get; set; } 
        public virtual DbSet<Technicians> Technicianss { get; set; }
        public virtual DbSet<Testimonial> Testimonials { get; set; }
        public virtual  DbSet<AboutSection> AboutSections { get; set; }
        public virtual DbSet<VerificationCode> VerificationCodes { get; set; }
       
    }
}
