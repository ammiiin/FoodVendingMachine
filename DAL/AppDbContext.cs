using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AppDbContext : DbContext
    {

        #region DbSet

        public DbSet<Entities.Security.Action> Action { get; set; }
        public DbSet<Entities.Security.ActionResource> ActionResource { get; set; }
        public DbSet<Entities.Security.Permission> Permission { get; set; }
        public DbSet<Entities.Security.Resource> Resource { get; set; }
        public DbSet<Entities.Security.User> User { get; set; }
        public DbSet<Entities.Basic.CashRegister> CashRegister { get; set; }
        public DbSet<Entities.Basic.CashType> CashType { get; set; }
        public DbSet<Entities.Basic.Device> Device { get; set; }
        public DbSet<Entities.Basic.Transaction> Transaction { get; set; }
        public DbSet<Entities.Basic.TransactionCashType> TransactionCashType { get; set; }
        public DbSet<Entities.Basic.TransactionType> TransactionType { get; set; }


        #endregion

        #region Constructors

        public AppDbContext() : base()
        {

        }

        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        #endregion

        #region Methods

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Common.Utilities.ConfigManager.Instance.GetConnectionString());
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.ApplyConfiguration(new Entities.Security.Action.ActionConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Security.ActionResource.ActionResourceConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Security.Permission.PermissionConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Security.Resource.ResourceConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Security.User.UserConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Basic.CashRegister.CashRegisterConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Basic.CashType.CashTypeConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Basic.Device.DeviceConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Basic.Transaction.TransactionConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Basic.TransactionCashType.TransactionCashTypeConfiguration());
            modelBuilder.ApplyConfiguration(new Entities.Basic.TransactionType.TransactionTypeConfiguration());


            modelBuilder.Entity<Entities.Basic.CashType>().HasData(new Entities.Basic.CashType { ID = 1, CashTypeName = Common.Utilities.CashType.Hezar.ToString(), CashTypeValue = (decimal)Common.Utilities.CashType.Hezar });
            modelBuilder.Entity<Entities.Basic.CashType>().HasData(new Entities.Basic.CashType { ID = 2, CashTypeName = Common.Utilities.CashType.DoHezar.ToString(), CashTypeValue = (decimal)Common.Utilities.CashType.DoHezar });
            modelBuilder.Entity<Entities.Basic.CashType>().HasData(new Entities.Basic.CashType { ID = 3, CashTypeName = Common.Utilities.CashType.PanjHezar.ToString(), CashTypeValue = (decimal)Common.Utilities.CashType.PanjHezar });
            modelBuilder.Entity<Entities.Basic.CashType>().HasData(new Entities.Basic.CashType { ID = 4, CashTypeName = Common.Utilities.CashType.DahHezar.ToString(), CashTypeValue = (decimal)Common.Utilities.CashType.DahHezar });
            modelBuilder.Entity<Entities.Basic.CashType>().HasData(new Entities.Basic.CashType { ID = 5, CashTypeName = Common.Utilities.CashType.PanjahHezar.ToString(), CashTypeValue = (decimal)Common.Utilities.CashType.PanjahHezar });
            modelBuilder.Entity<Entities.Basic.CashType>().HasData(new Entities.Basic.CashType { ID = 6, CashTypeName = Common.Utilities.CashType.SadHezar.ToString(), CashTypeValue = (decimal)Common.Utilities.CashType.SadHezar });

            modelBuilder.Entity<Entities.Basic.TransactionType>().HasData(new Entities.Basic.TransactionType { ID = (long)Common.Utilities.TransactionType.Income, Title = Common.Utilities.TransactionType.Income.ToString() });
            modelBuilder.Entity<Entities.Basic.TransactionType>().HasData(new Entities.Basic.TransactionType { ID = (long)Common.Utilities.TransactionType.Spend, Title = Common.Utilities.TransactionType.Spend.ToString() });
        }

        #endregion


    }
}
