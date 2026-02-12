using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Models
{
    public class Timesheet
    {
        [Key]
        public int TimesheetId { get; set; }
        public int ServicePlanId{ get; set; }
        public DateTime StartDatetime { get; set; }
        public DateTime EndDateime { get; set; }
        public string Description { get; set; }
        public ServicePlan ServicePlan { get; set; }
    }
}
