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
	public partial class DashboardForm : Form
	{
		public DashboardForm()
		{
			InitializeComponent();
		}

		

	

		private void btndashboard_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();
		}

		private void btnbooks_Click(object sender, EventArgs e)
		{
			BooksForm booksForm = new BooksForm();
			booksForm.Show();
			this.Hide();
		}

		private void btnMembers_Click(object sender, EventArgs e)
		{
			MembersForm membersForm = new MembersForm();
			membersForm.Show();
			this.Hide();
		}

		private void btnIssueBook_Click(object sender, EventArgs e)
		{
			IssueBookForm issue = new IssueBookForm();
			issue.Show();
			this.Hide();
		}

		private void btnReturnBook_Click(object sender, EventArgs e)
		{
			ReturnBookForm returnb= new ReturnBookForm();
			returnb.Show();
			this.Hide();
		}

		private void button8_Click(object sender, EventArgs e)
		{
			RecordsForm re = new RecordsForm();
			re.Show();
			this.Hide();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			WelcomeForm welcomeForm = new WelcomeForm();
			welcomeForm.Show();
			this.Hide();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			 DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", 
                                          "Exit App", 
                                          MessageBoxButtons.YesNo, 
                                          MessageBoxIcon.Warning);
    
    if (result == DialogResult.Yes)
    {
        Application.Exit(); // Closes everything
    }
		}
	}
}
