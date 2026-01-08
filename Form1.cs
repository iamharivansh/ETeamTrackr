using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ETeamTrackr
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Admin.Text == "" || Password.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else if (Admin.Text =="Admin" && Password.Text == "123")
            {
                Home h = new Home();    
                h.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please Enter Correct Details");
            }
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            Admin.Text = "";
            Password.Text = "";
        }
    }
}
