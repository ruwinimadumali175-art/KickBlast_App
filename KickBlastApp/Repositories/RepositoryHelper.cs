using KickBlast.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KickBlastApp.Repositories
{
    internal class RepositoryHelper
    {
        static List<WeightCategory> weightCategories;
        static List<TrainingPlan> trainingPlans;
        static bool isInitialized = false;
        private static void Initialize()
        {
            if (isInitialized) return;
            KickBlastRepository ck = new KickBlastRepository();
            weightCategories = ck.GetAllWeightCategories();
            trainingPlans = ck.GetAllTrainingPlans();
            isInitialized = true;
        }
        public static int getCatagoryID(decimal weight)
        {
            Initialize();
            foreach (var category in weightCategories)
            {
                if (weight >= category.MinWeightKg && weight <= category.MaxWeightKg)
                {
                    return category.CategoryId;
                }
            }
            return -1; // Not found
        }
    }
}
