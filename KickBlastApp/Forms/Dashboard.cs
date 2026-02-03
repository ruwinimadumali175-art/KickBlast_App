using KickBlastx.Core.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KickBlastApp.Forms
{
    public partial class Dashboard : Form
    {
        PaymentWindow pw = new PaymentWindow();
        AthlateManager am = new AthlateManager();
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (pw == null || pw.IsDisposed)
            {
                pw = new PaymentWindow();
            }
            pw.ShowDialog();
            pw.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (am == null || am.IsDisposed)
            {
                am = new AthlateManager();
            }
            am.ShowDialog();
            am.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ReportForm rp = new ReportForm();
            rp.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
