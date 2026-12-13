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
	public partial class MembersForm : Form
	{
		public MembersForm()
		{
			InitializeComponent();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();
		}

		private void label7_Click(object sender, EventArgs e)
		{

		}
	}
}
