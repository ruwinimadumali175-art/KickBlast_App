using KickBlast.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastx.Core.UI
{
    public partial class BillForm : Form
    {
        KickBlastRepository ck = new KickBlastRepository();
        public BillForm()
        {
            InitializeComponent();
        }
        public void setupData(MonthlyPayment mon) {
            Athlete athlete = ck.GetAthleteById(mon.AthleteId);
            lblId.Text = mon.AthleteId.ToString();
            lblName.Text = athlete.FullName;
            LblTotPlan.Text=lblPlan.Text = ck.GetTrainingPlanByID(mon.PlanId).PlanCode;
            lblCompCat.Text = ck.GetWeightCategoryById(mon.CategoryId).CategoryCode;
            lblWeight.Text = athlete.CurrentWeightKg.ToString() + " kg";

            decimal planPrice = ck.GetTrainingPlanByID(athlete.PlanId).MonthlyBaseFee;
            LblTotMemFee.Text = "$"+planPrice.ToString("C2");
            lblTotMem.Text = "$"+mon.TrainingFeeAmount.ToString("C2");

            LblTotTutAmount.Text = (mon.PrivateCoachingHrsPerWeek*4).ToString();
            lblTotCompAmount.Text = athlete.JoinCompetition ? "1" : "0";
            lblTotTut.Text = "$"+mon.PrivateCoachingFeeAmount.ToString("C2");
            lblTotComp.Text = "$"+mon.CompetitionFeeAmount.ToString("C2");
            LblTot.Text = "$"+mon.TotalFeeAmount.ToString("C2");
        }
        private void label41_Click(object sender, EventArgs e)
        {

        }
    }
}
