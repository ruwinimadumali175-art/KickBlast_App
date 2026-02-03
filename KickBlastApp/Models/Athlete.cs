using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlast.Models
{
    public class Athlete
    {
        public int AthleteId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public int PlanId { get; set; }
        public decimal CurrentWeightKg { get; set; }
        public int CategoryId { get; set; }
        public bool JoinCompetition { get; set; }
        public int PrivateCoachingHrsPerWeek { get; set; }
        public bool IsDeleted { get; set; }
    }
}
