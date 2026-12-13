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
	public partial class ReturnBookForm : Form
	{
		// Fine charged for each overdue day.
		private const decimal FinePerDay = 50;
		public ReturnBookForm()

		{
			
			InitializeComponent();
			// Add book condition choices.

			cmbCondition.Items.Clear();
			cmbCondition.Items.Add("Good");
			cmbCondition.Items.Add("Damaged");
			cmbCondition.Items.Add("Lost");

			// Set default selections.
			cmbCondition.SelectedIndex = 0;
			dtpReturnDate.Value = DateTime.Today;

			// Load books that have not been returned.
			LoadOutstandingIssues();
		}


		// Load currently issued books into the ComboBox.
		private void LoadOutstandingIssues()
		{
			string query = @"
                SELECT
                    I.IssueID,
                    B.Title + ' - ' + M.MemberName AS IssueDetails
                FROM Issues I
                INNER JOIN Books B ON I.BookID = B.BookID
                INNER JOIN Members M ON I.MemberID = M.MemberID
                WHERE I.Status = 'Issued'
                ORDER BY I.DueDate";

			DataTable dt = DBAccess.GetData(query);

			// Display book title and member name.
			cmbIssue.DataSource = dt;
			cmbIssue.DisplayMember = "IssueDetails";

			// Keep IssueID as the actual selected value.
			cmbIssue.ValueMember = "IssueID";

			cmbIssue.SelectedIndex = -1;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();
		}

		private void btnReturnBook_Click(object sender, EventArgs e)
		{
			// Check that an outstanding issue is selected.
			if (cmbIssue.SelectedIndex == -1)
			{
				MessageBox.Show("Please select an issued book.");
				return;
			}

			// Check that a condition is selected.
			if (cmbCondition.SelectedIndex == -1)
			{
				MessageBox.Show("Please select book condition.");
				return;
			}

			try
			{
				// Get IssueID from the selected ComboBox item.
				int issueID = Convert.ToInt32(cmbIssue.SelectedValue);

				// Call the Return Book stored procedure.
				// This procedure calculates the fine and updates stock.
				DataTable result = DBAccess.GetProcedureData(
					"dbo.sp_ReturnBook",
					new SqlParameter("@IssueID", issueID),
					new SqlParameter("@ReturnDate", dtpReturnDate.Value.Date),
					new SqlParameter("@FinePerDay", FinePerDay),
					new SqlParameter("@ReturnCondition",
						cmbCondition.SelectedItem.ToString())
				);

				// Display the fine returned by the procedure.
				if (result.Rows.Count > 0 &&
					result.Columns.Contains("FineAmount"))
				{
					decimal fine = Convert.ToDecimal(
						result.Rows[0]["FineAmount"]);

					MessageBox.Show(
						"Book returned successfully!\nFine Amount: Rs. " +
						fine.ToString("0.00"));
				}
				else
				{
					MessageBox.Show("Book returned successfully!");
				}

				// Reload outstanding issues.
				LoadOutstandingIssues();

				// Reset the form.
				ClearFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Return failed: " + ex.Message);
			}
		}

		private void ClearFields()
		{
			cmbIssue.SelectedIndex = -1;
			cmbCondition.SelectedIndex = 0;
			dtpReturnDate.Value = DateTime.Today;
		}
	}
}
