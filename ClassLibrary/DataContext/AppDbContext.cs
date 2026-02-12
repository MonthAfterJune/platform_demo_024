using ClassLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DataContext
{
    public class AppDbContext : DbContext
    {
        public DbSet<ServicePlan> ServicePlans { get; set; }
        public DbSet<Timesheet> Timesheets { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<ServicePlan>(serviceplan =>
        //    {
        //        serviceplan.HasAlternateKey(a => a.ServicePlanId);
        //        serviceplan.Property(a => a.PurchaseDate);
        //    });

        //    modelBuilder.Entity<Timesheet>(timesheet => 
        //    {
        //        timesheet.HasKey(a => a.TimesheetId)
        //    });
        //}
    }
}
