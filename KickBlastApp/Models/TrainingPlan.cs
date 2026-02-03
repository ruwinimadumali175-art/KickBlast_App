using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlast.Models
{
    public class TrainingPlan
    {
        public int PlanId { get; set; }
        public string PlanCode { get; set; } = string.Empty;
        public decimal MonthlyBaseFee { get; set; }
    }
}
