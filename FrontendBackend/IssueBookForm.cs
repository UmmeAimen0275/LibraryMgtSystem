using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryMgtSystem
{
	public partial class IssueBookForm : Form
	{
		public IssueBookForm()
		{
			InitializeComponent();
			// Load available books and active members.
			LoadBooks();
			LoadMembers();

			// Set today's date as the issue date.
			dtpIssueDate.Value = DateTime.Today;

			// Set the default due date to 14 days later.
			dtpDueDate.Value = DateTime.Today.AddDays(14);
		}

		private void LoadBooks()
		{
			string query = @"
                SELECT BookID, Title
                FROM Books
                WHERE AvailableQuantity > 0";

			DataTable dt = DBAccess.GetData(query);

			// Display book titles.
			cmbBook.DataSource = dt;
			cmbBook.DisplayMember = "Title";

			// Store BookID internally.
			cmbBook.ValueMember = "BookID";

			cmbBook.SelectedIndex = -1;
		}

		// Load active members.
		private void LoadMembers()
		{
			string query = @"
                SELECT MemberID, MemberName
                FROM Members
                WHERE Status = 'Active'";

			DataTable dt = DBAccess.GetData(query);

			// Display member names.
			cmbMember.DataSource = dt;
			cmbMember.DisplayMember = "MemberName";

			// Store MemberID internally.
			cmbMember.ValueMember = "MemberID";

			cmbMember.SelectedIndex = -1;
		}


		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void button3_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();

		}

		private void btnIssueBook_Click(object sender, EventArgs e)
		{
			// Check that a book has been selected.
			if (cmbBook.SelectedIndex == -1)
			{
				MessageBox.Show("Please select a book.");
				return;
			}

			// Check that a member has been selected.
			if (cmbMember.SelectedIndex == -1)
			{
				MessageBox.Show("Please select a member.");
				return;
			}

			// Check due date.
			if (dtpDueDate.Value.Date < dtpIssueDate.Value.Date)
			{
				MessageBox.Show("Due date cannot be before issue date.");
				return;
			}

			try
			{
				// Get the selected IDs from ComboBoxes.
				int bookID = Convert.ToInt32(cmbBook.SelectedValue);
				int memberID = Convert.ToInt32(cmbMember.SelectedValue);

				// Get the currently logged-in librarian/admin ID.
				int userID = LoggedInUser.UserID;

				// Call the Issue Book stored procedure.
				DBAccess.ExecuteProcedure(
					"dbo.sp_IssueBook",
					new SqlParameter("@BookID", bookID),
					new SqlParameter("@MemberID", memberID),
					new SqlParameter("@UserID", userID),
					new SqlParameter("@IssueDate", dtpIssueDate.Value.Date),
					new SqlParameter("@DueDate", dtpDueDate.Value.Date)
				);

				MessageBox.Show("Book issued successfully!");

				// Refresh the available books list.
				LoadBooks();

				// Reset the form.
				ClearFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Issue failed: " + ex.Message);
			}
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			ClearFields();

		} 
		private void ClearFields()
		{
			cmbBook.SelectedIndex = -1;
			cmbMember.SelectedIndex = -1;

			dtpIssueDate.Value = DateTime.Today;
			dtpDueDate.Value = DateTime.Today.AddDays(14);
		}
	}
	}
	