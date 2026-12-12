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
	public partial class SignUpForm : Form
	{
		public SignUpForm()
		{
			InitializeComponent();
		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			LoginForm loginForm = new LoginForm();
			loginForm.Show();
			this.Hide();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			WelcomeForm welcomeForm = new WelcomeForm();
			welcomeForm.Show();
			this.Hide();
		}

		private void SignUpForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
