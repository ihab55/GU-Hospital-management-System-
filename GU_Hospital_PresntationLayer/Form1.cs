using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GU_Hospital_PresntationLayer
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            btnSetting.BackColor = Color.FromArgb(189, 180, 8);
            btnSetting.Image = Properties.Resources.settings72Navy;
            btnSetting.ForeColor = Color.Navy;

        }

        private void btnSetting_MouseLeave(object sender, EventArgs e)
        {
            btnSetting.BackColor = Color.FromArgb(0, 192, 0);
            btnSetting.Image = Properties.Resources.settings72;
            btnSetting.ForeColor = Color.White;
        }

        //private void lbMail_Click(object sender, EventArgs e)
        //{
        //    string email = lbMail.Text;

        //    string mailtoUri = $"mailto:{email}?";

        //    try
        //    {
        //        System.Diagnostics.Process.Start(mailtoUri);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Could not open Outlook: {ex.Message}");
        //    }
        //}
    }
}
