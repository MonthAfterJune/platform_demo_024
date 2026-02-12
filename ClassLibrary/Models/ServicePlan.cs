using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Models
{
    public class ServicePlan
    {

        [Key]
        public int ServicePlanId { get; set; }

        public string? ServicePlanDescription { get; set; }

        public DateTime PurchaseDate { get; set; }
        
        public List<Timesheet> Timesheets { get; set; } = new List<Timesheet>();

        public int NumberOfTimesheets()
        {
            return Timesheets.Count();
        }

    }
}
