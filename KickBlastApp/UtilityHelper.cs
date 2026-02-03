using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlastApp
{
    internal class UtilityHelper
    {
        public static string GetBillingMonthYear()
        {
            return DateTime.Today.ToString("yyyy-MM");
        }
    }
}
