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
	public partial class MembersForm : Form
	{
		// Store the ID of the selected member.
		private int selectedMemberID = 0;
		public MembersForm()
		{
			InitializeComponent();
			// Load all members when the form opens.
			LoadMembers();
		}


		// Display all members in the DataGridView.
		private void LoadMembers()
		{
			string query = @"SELECT MemberID, MemberName, Email,
                             Phone, Address, RegistrationDate, Status
                             FROM Members";

			dgvMembers.DataSource = DBAccess.GetData(query);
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

		private void btnUpdateMember_Click(object sender, EventArgs e)
		{
			if (selectedMemberID == 0)
			{
				MessageBox.Show("Please select a member first.");
				return;
			}

			try
			{
				DBAccess.ExecuteProcedure(
					"dbo.sp_UpdateMember",
					new SqlParameter("@MemberID", selectedMemberID),
					new SqlParameter("@MemberName", txtMemberName.Text.Trim()),
					new SqlParameter("@Email",
						string.IsNullOrWhiteSpace(textMemberEmail.Text)
						? (object)DBNull.Value
						: textMemberEmail.Text.Trim()),
					new SqlParameter("@Phone", textMemberPhone.Text.Trim()),
					new SqlParameter("@Address",
						string.IsNullOrWhiteSpace(txtMemberAddress.Text)
						? (object)DBNull.Value
						: txtMemberAddress.Text.Trim())
				);

				MessageBox.Show("Member updated successfully!");

				LoadMembers();
				ClearFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			ClearFields();
		}
		//// Add a new member using the stored procedure.
		private void btnAddMember_Click(object sender, EventArgs e)
		{
			// Check required fields.
			if (txtMemberName.Text.Trim() == "" ||
				textMemberPhone.Text.Trim() == "")
			{
				MessageBox.Show("Please enter member name and phone.");
				return;
			}

			try
			{
				// Send textbox values to the stored procedure.
				DBAccess.ExecuteProcedure(
					"dbo.sp_AddMember",
					new SqlParameter("@MemberName", txtMemberName.Text.Trim()),
					new SqlParameter("@Email",
						string.IsNullOrWhiteSpace(textMemberEmail.Text)
						? (object)DBNull.Value
						: textMemberEmail.Text.Trim()),
					new SqlParameter("@Phone", textMemberPhone.Text.Trim()),
					new SqlParameter("@Address",
						string.IsNullOrWhiteSpace(txtMemberAddress.Text)
						? (object)DBNull.Value
						: txtMemberAddress.Text.Trim())
				);

				MessageBox.Show("Member added successfully!");

				// Refresh the grid after insertion.
				LoadMembers();

				// Empty the textboxes.
				ClearFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}




		private void ClearFields()
		{
			txtMemberName.Clear();
			textMemberEmail.Clear();
			textMemberPhone.Clear();
			txtMemberAddress.Clear();

			selectedMemberID = 0;
			dgvMembers.ClearSelection();
		}

		private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			
		}

		private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			// Ignore the column header and row header.
			if (e.RowIndex < 0)
				return;

			// Get the clicked row.
			DataGridViewRow row = dgvMembers.Rows[e.RowIndex];

			// Get MemberID from the selected row.
			selectedMemberID = Convert.ToInt32(
				row.Cells["MemberID"].Value);

			// Fill the textboxes with selected member information.
			txtMemberName.Text = row.Cells["MemberName"].Value.ToString();

			textMemberEmail.Text =
				row.Cells["Email"].Value == DBNull.Value
				? ""
				: row.Cells["Email"].Value.ToString();

			textMemberPhone.Text = row.Cells["Phone"].Value.ToString();

			txtMemberAddress.Text =
				row.Cells["Address"].Value == DBNull.Value
				? ""
				: row.Cells["Address"].Value.ToString();

			// Temporary: confirm the selected member ID.
			MessageBox.Show("Selected Member ID: " + selectedMemberID);
		}
	}
}
