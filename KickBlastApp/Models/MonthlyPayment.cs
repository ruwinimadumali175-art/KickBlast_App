using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlast.Models
{
    public class MonthlyPayment
    {
        public int AthleteId { get; set; }
        public string BillingMonth { get; set; } = "0000-00"; // Format: "YYYY-MM"

        public int PlanId { get; set; }
        public int CategoryId { get; set; }
        public int PrivateCoachingHrsPerWeek { get; set; }
        public bool JoinCompetition { get; set; }

        public decimal TrainingFeeAmount { get; set; }
        public decimal PrivateCoachingFeeAmount { get; set; }
        public decimal CompetitionFeeAmount { get; set; }
        public decimal TotalFeeAmount { get; set; }

        public DateTime CalculatedTimestamp { get; set; }
    }
}
