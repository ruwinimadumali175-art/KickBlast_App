using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using KickBlast.Models;
using KickBlastApp.Repositories;
namespace KickBlastApp.Forms
{
    public partial class AthlateManager : Form
    {
        KickBlastRepository ck = new KickBlastRepository();
        public AthlateManager()
        {
            InitializeComponent();
            loadList();
        }
        private void loadList()
        {
            //remove all curret items
            listBox1.DataSource = null;
            List<Athlete> athletes = ck.GetAllActiveAthletes();
            listBox1.DataSource = athletes;
            listBox1.DisplayMember = "FullName";
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            // Validate Contact Number
            if (string.IsNullOrWhiteSpace(txtContactNo.Text))
            {
                MessageBox.Show("Please enter a contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNo.Focus();
                return;
            }

            // Validate that a Training Plan is selected
            if (!radBeg.Checked && !radInm.Checked && !radElite.Checked)
            {
                MessageBox.Show("Please select a training plan.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate Weight
            if (spiWeight.Value <= 0)
            {
                MessageBox.Show("Please enter a valid weight greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                spiWeight.Focus();
                return;
            }

            // Create Athlete object
            var athlete = new Athlete
            {
                FullName = txtName.Text.Trim(),
                ContactNumber = txtContactNo.Text.Trim(),
                PlanId = radBeg.Checked ? 1 : radInm.Checked ? 2 : 3, // 1=Beginner, 2=Intermediate, 3=Elite
                CurrentWeightKg = spiWeight.Value,
                CategoryId = RepositoryHelper.getCatagoryID(spiWeight.Value),
                JoinCompetition = tickCompetitions.Checked,
                PrivateCoachingHrsPerWeek = (int)spiCoach.Value,
                IsDeleted = false
            };

            try
            {
                var repository = new KickBlastRepository();
                repository.SaveAthlete(athlete);
                MessageBox.Show("Athlete added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string input = Interaction.InputBox("Enter athlete ID:", "Load Athlete");

            // Validate input is not empty
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter an athlete ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate input is a number
            if (!int.TryParse(input, out int athleteId) || athleteId <= 0)
            {
                MessageBox.Show("Please enter a valid athlete ID (positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var repository = new KickBlastRepository();
                var athlete = repository.GetAthleteById(athleteId);

                if (athlete == null)
                {
                    MessageBox.Show($"No athlete found with ID {athleteId}.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Load athlete data into form
                txtID.Text = athlete.AthleteId.ToString();
                txtName.Text = athlete.FullName;
                txtContactNo.Text = athlete.ContactNumber;
                spiWeight.Value = athlete.CurrentWeightKg;
                lblComCat.Text = ck.GetWeightCategoryById(athlete.CategoryId).CategoryCode;
                spiCoach.Value = athlete.PrivateCoachingHrsPerWeek;
                tickCompetitions.Checked = athlete.JoinCompetition;

                // Set training plan radio button based on PlanId
                switch (athlete.PlanId)
                {
                    case 1:
                        radBeg.Checked = true;
                        break;
                    case 2:
                        radInm.Checked = true;
                        break;
                    case 3:
                        radElite.Checked = true;
                        break;
                }

                MessageBox.Show("Athlete loaded successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtName.Clear();
            txtContactNo.Clear();
            spiWeight.Value = 0;
            spiCoach.Value = 0;
            tickCompetitions.Checked = false;
            radBeg.Checked = false;
            radInm.Checked = false;
            radElite.Checked = false;
            loadList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Validate ID is provided
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out int athleteId) || athleteId <= 0)
            {
                MessageBox.Show("Please load an athlete first using the Edit button.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            // Validate Contact Number
            if (string.IsNullOrWhiteSpace(txtContactNo.Text))
            {
                MessageBox.Show("Please enter a contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactNo.Focus();
                return;
            }

            // Validate that a Training Plan is selected
            if (!radBeg.Checked && !radInm.Checked && !radElite.Checked)
            {
                MessageBox.Show("Please select a training plan.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate Weight
            if (spiWeight.Value <= 0)
            {
                MessageBox.Show("Please enter a valid weight greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                spiWeight.Focus();
                return;
            }

            // Create Athlete object with ID
            var athlete = new Athlete
            {
                AthleteId = athleteId,
                FullName = txtName.Text.Trim(),
                ContactNumber = txtContactNo.Text.Trim(),
                PlanId = radBeg.Checked ? 1 : radInm.Checked ? 2 : 3,
                CurrentWeightKg = spiWeight.Value,
                CategoryId = RepositoryHelper.getCatagoryID(spiWeight.Value),
                JoinCompetition = tickCompetitions.Checked,
                PrivateCoachingHrsPerWeek = (int)spiCoach.Value,
                IsDeleted = false
            };

            try
            {
                var repository = new KickBlastRepository();
                repository.SaveAthlete(athlete);
                MessageBox.Show("Athlete updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Validate ID is provided
            if (string.IsNullOrWhiteSpace(txtID.Text) || !int.TryParse(txtID.Text, out int athleteId) || athleteId <= 0)
            {
                MessageBox.Show("Please load an athlete first using the Edit button.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm deletion
            var result = MessageBox.Show(
                $"Are you sure you want to delete athlete '{txtName.Text}'? This action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var repository = new KickBlastRepository();
                repository.SoftDeleteAthlete(athleteId);
                MessageBox.Show("Athlete deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void radBeg_CheckedChanged(object sender, EventArgs e)
        {
            if(radBeg.Checked)
                radElite.Checked = radInm.Checked = false;
        }

        private void radInm_CheckedChanged(object sender, EventArgs e)
        {
            if(radBeg.Checked)
                radElite.Checked = radBeg.Checked = false;
        }

        private void radElite_CheckedChanged(object sender, EventArgs e)
        {
            if(radElite.Checked)
                radBeg.Checked = radInm.Checked = false;
        }
        Athlete selectedAthlete = new Athlete();
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedAthlete = (Athlete)listBox1.SelectedItem;
            if (selectedAthlete != null)
            {
                // Populate input fields with athlete data
                txtID.Text = selectedAthlete.AthleteId.ToString();
                txtName.Text = selectedAthlete.FullName;
                txtContactNo.Text = selectedAthlete.ContactNumber;
                spiWeight.Value = selectedAthlete.CurrentWeightKg;
                spiCoach.Value = selectedAthlete.PrivateCoachingHrsPerWeek;
                tickCompetitions.Checked = selectedAthlete.JoinCompetition;

                // Set training plan radio button based on PlanId
                switch (selectedAthlete.PlanId)
                {
                    case 1:
                        radBeg.Checked = true;
                        break;
                    case 2:
                        radInm.Checked = true;
                        break;
                    case 3:
                        radElite.Checked = true;
                        break;
                }

                // Display competition category
                lblComCat.Text = ck.GetWeightCategoryById(selectedAthlete.CategoryId).CategoryCode;
            }
        }
    }
}
