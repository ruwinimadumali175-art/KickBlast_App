using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlast.Models
{
    public class WeightCategory
    {
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public decimal? MinWeightKg { get; set; }
        public decimal? MaxWeightKg { get; set; }
    }
}
