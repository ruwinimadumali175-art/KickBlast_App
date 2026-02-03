using KickBlast.Models;
using KickBlastApp;
using KickBlastApp.Repositories;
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
    public partial class PaymentWindow : Form
    {
        KickBlastRepository ck = new KickBlastRepository();
        public PaymentWindow()
        {
            InitializeComponent();
            loadList();
        }
        private void loadList() {
            //remove all curret items
            listBox1.DataSource = null;
            List<Athlete> athletes = ck.GetAllActiveAthletes();
            listBox1.DataSource = athletes;
            listBox1.DisplayMember = "FullName";
        }

        private void PaymentWindow_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        Athlete selectedAthlete=new Athlete();
        private void button1_Click(object sender, EventArgs e)
        {
            MonthlyPayment mp = ck.GetMonthlyPayment(selectedAthlete.AthleteId,UtilityHelper.GetBillingMonthYear());
            if (mp == null)
            {
                mp = new MonthlyPayment();
                mp.AthleteId = selectedAthlete.AthleteId;
                mp.BillingMonth = UtilityHelper.GetBillingMonthYear();
                mp.PlanId = selectedAthlete.PlanId;
                mp.CategoryId = RepositoryHelper.getCatagoryID(selectedAthlete.CurrentWeightKg);
                mp.PrivateCoachingHrsPerWeek = selectedAthlete.PrivateCoachingHrsPerWeek;
                mp.JoinCompetition = selectedAthlete.JoinCompetition;
                mp.TrainingFeeAmount = decimal.Parse(lblTotPlanFee.Text.TrimStart('$'));
                mp.PrivateCoachingFeeAmount = decimal.Parse(LblTotTution.Text.TrimStart('$'));
                mp.CompetitionFeeAmount = decimal.Parse(LblTotalComp.Text.TrimStart('$'));
                mp.TotalFeeAmount = decimal.Parse(LblTotal.Text.TrimStart('$'));
                mp.CalculatedTimestamp = DateTime.Now;
                ck.SaveMonthlyPayment(mp);
                MessageBox.Show("Monthly payment record created successfully.");
            }
            else
            {
                if(MessageBox.Show("Monthly payment record already exists for this athlete for the current month. Override or skip?", "Info", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    mp = new MonthlyPayment();
                    mp.AthleteId = selectedAthlete.AthleteId;
                    mp.BillingMonth = UtilityHelper.GetBillingMonthYear();
                    mp.PlanId = selectedAthlete.PlanId;
                    mp.CategoryId = RepositoryHelper.getCatagoryID(selectedAthlete.CurrentWeightKg);
                    mp.PrivateCoachingHrsPerWeek = selectedAthlete.PrivateCoachingHrsPerWeek;
                    mp.JoinCompetition = selectedAthlete.JoinCompetition;
                    mp.TrainingFeeAmount = decimal.Parse(lblTotPlanFee.Text.TrimStart('$'));
                    mp.PrivateCoachingFeeAmount = decimal.Parse(LblTotTution.Text.TrimStart('$'));
                    mp.CompetitionFeeAmount = decimal.Parse(LblTotalComp.Text.TrimStart('$'));
                    mp.TotalFeeAmount = decimal.Parse(LblTotal.Text.TrimStart('$'));
                    mp.CalculatedTimestamp = DateTime.Now;
                    ck.SaveMonthlyPayment(mp);
                    MessageBox.Show("Monthly payment record created successfully.");
                }
                //TODO: Change Msgbox to Yes no, update send update to db if Yes, do nothing if No

            }
            BillForm billForm = new BillForm();
            billForm.setupData(mp);
            billForm.ShowDialog();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedAthlete = (Athlete)listBox1.SelectedItem;
            if (selectedAthlete != null)
            {
                lblName.Text = selectedAthlete.FullName;
                lblID.Text = selectedAthlete.AthleteId.ToString();
                lblWeight.Text = selectedAthlete.CurrentWeightKg.ToString() + " kg";
                lblPlan.Text = lblPlanType.Text = ck.GetTrainingPlanByID(selectedAthlete.PlanId).PlanCode;
                lblComCat.Text = ck.GetWeightCategoryById(selectedAthlete.CategoryId).CategoryCode;

                lblCoach.Text = selectedAthlete.PrivateCoachingHrsPerWeek.ToString() + " hrs/week";
                lblTutMonth.Text = (selectedAthlete.PrivateCoachingHrsPerWeek * 4).ToString();
                decimal planPrice = ck.GetTrainingPlanByID(selectedAthlete.PlanId).MonthlyBaseFee;
                lblPlanPrice.Text = "$" + planPrice.ToString("F2");

                lblComp.Text = selectedAthlete.JoinCompetition ? "Yes" : "No";

                lblTotPlanFee.Text = "$" + planPrice.ToString("F2");
                LblTotalComp.Text = selectedAthlete.JoinCompetition ? "$220.00" : "$0.00";
                decimal coachingFee = selectedAthlete.PrivateCoachingHrsPerWeek * 4 * 90.50m;
                LblTotTution.Text = "$" + coachingFee.ToString("F2");
                decimal totalFee = planPrice + (selectedAthlete.JoinCompetition ? 220.00m : 0.00m) + coachingFee;
                LblTotal.Text = "$" + totalFee.ToString("F2");
            }
        }
    }
}
