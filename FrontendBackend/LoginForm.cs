using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMgtSystem
{
	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			DashboardForm dashboard = new DashboardForm();
			dashboard.Show();
			this.Hide();

		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			SignUpForm signup = new SignUpForm();
			signup.Show();
			this.Hide();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			WelcomeForm welcomeForm = new WelcomeForm();
			welcomeForm.Show();
			this.Hide();
		}

		private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
