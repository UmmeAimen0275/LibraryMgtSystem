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
	public partial class RecordsForm : Form
	{
		public RecordsForm()
		{
			InitializeComponent();
			// Add status filter options.
			cmbStatusFilter.Items.Clear();
			cmbStatusFilter.Items.Add("All");
			cmbStatusFilter.Items.Add("Issued");
			cmbStatusFilter.Items.Add("Returned");

			// Select All by default.
			cmbStatusFilter.SelectedIndex = 0;

	

			// Payment method options.
			cmbPaymentMethod.Items.Clear();
			cmbPaymentMethod.Items.Add("Cash");
			cmbPaymentMethod.Items.Add("Card");
			cmbPaymentMethod.Items.Add("Other");
			cmbPaymentMethod.SelectedIndex = -1;

			// Load data when form opens.
			LoadIssueRecords();
			LoadOutstandingFines();
		}


		// Load returned issues that still have unpaid fines.
		private void LoadOutstandingFines()
		{
			string query = @"
        SELECT
            I.IssueID,
            B.Title + ' - ' + M.MemberName AS PaymentDetails
        FROM Issues I
        INNER JOIN Books B ON I.BookID = B.BookID
        INNER JOIN Members M ON I.MemberID = M.MemberID
        LEFT JOIN
        (
            SELECT IssueID, SUM(AmountPaid) AS TotalPaid
            FROM FinePayments
            GROUP BY IssueID
        ) P ON I.IssueID = P.IssueID
        WHERE I.Status = 'Returned'
          AND I.FineAmount > ISNULL(P.TotalPaid, 0)";

			DataTable dt = DBAccess.GetData(query);

			// Display book and member details.
			cmbPaymentIssue.DataSource = dt;
			cmbPaymentIssue.DisplayMember = "PaymentDetails";

			// Store IssueID internally.
			cmbPaymentIssue.ValueMember = "IssueID";

			cmbPaymentIssue.SelectedIndex = -1;
		}



		// Load issue records using stored procedure.
		private void LoadIssueRecords()
		{
			try
			{
				// Get selected status.
				string status = cmbStatusFilter.SelectedItem.ToString();

				// If All is selected, send NULL to SQL Server.
				object statusParameter =
					status == "All" ? (object)DBNull.Value : status;

				// Call the Get Issue Records procedure.
				DataTable dt = DBAccess.GetProcedureData(
					"dbo.sp_GetIssueRecords",
					new SqlParameter("@MemberID", DBNull.Value),
					new SqlParameter("@Status", statusParameter)
				);

				// Display records in DataGridView.
				dgvIssueRecord.DataSource = dt;
				

				// Prevent users from adding empty rows.
				dgvIssueRecord.AllowUserToAddRows = false;

				// Make columns fit the available width.
				dgvIssueRecord.AutoSizeColumnsMode =
					DataGridViewAutoSizeColumnsMode.Fill;

				// Make records read-only.
				dgvIssueRecord.ReadOnly = true;

				// Select complete rows.
				dgvIssueRecord.SelectionMode =
					DataGridViewSelectionMode.FullRowSelect;

				// Hide unnecessary row headers.
				dgvIssueRecord.RowHeadersVisible = false;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Unable to load records: " + ex.Message);
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();
		}

		// Refresh button.
		private void button1_Click(object sender, EventArgs e)
		{
			LoadIssueRecords();
			LoadOutstandingFines();

			MessageBox.Show("Records refreshed successfully.");
		}


		// Clear/refresh records when status changes.
		private void cmbStatusFilter_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (cmbStatusFilter.SelectedIndex != -1)
			{
				LoadIssueRecords();
			}
		}

		private void btnPayFine_Click(object sender, EventArgs e)
		{
			try
			{
				// Check issue selection.
				if (cmbPaymentIssue.SelectedIndex == -1)
				{
					MessageBox.Show("Please select an outstanding fine.");
					return;
				}

				// Check amount.
				decimal amount;

				if (!decimal.TryParse(txtAmountPaid.Text.Trim(), out amount)
					|| amount <= 0)
				{
					MessageBox.Show("Please enter a valid payment amount.");
					txtAmountPaid.Focus();
					return;
				}

				// Check payment method.
				if (cmbPaymentMethod.SelectedIndex == -1)
				{
					MessageBox.Show("Please select a payment method.");
					return;
				}

				// Get selected IssueID.
				int issueID = Convert.ToInt32(
					cmbPaymentIssue.SelectedValue);

				string paymentMethod =
					cmbPaymentMethod.SelectedItem.ToString();

				// Call fine payment stored procedure.
				DBAccess.ExecuteProcedure(
					"dbo.sp_AddFinePayment",

					new SqlParameter("@IssueID", issueID),

					new SqlParameter("@AmountPaid", amount),

					new SqlParameter("@PaymentMethod", paymentMethod)
				);

				MessageBox.Show(
					"Fine payment recorded successfully!",
					"Payment",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information
				);

				// Clear payment fields.
				txtAmountPaid.Clear();
				cmbPaymentIssue.SelectedIndex = -1;
				cmbPaymentMethod.SelectedIndex = -1;

				// Reload remaining fines and records.
				LoadOutstandingFines();
				LoadIssueRecords();
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					"Unable to record payment: " + ex.Message);
			}
		} }
	}
