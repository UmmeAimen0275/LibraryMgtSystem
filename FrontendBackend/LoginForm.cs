
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryMgtSystem
{
	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();

			// Hide the password while typing.
			txtPassword.UseSystemPasswordChar = true;
		}

		// Login button event.
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				// Read values entered by the user.
				string userName = txtUserName.Text.Trim();
				string password = txtPassword.Text;

				// Check empty fields.
				if (userName == "" || password == "")
				{
					MessageBox.Show("Please enter username and password.");
					return;
				}

				// Call the Login stored procedure.
				DataTable dt = DBAccess.GetProcedureData(
					"sp_LoginUser",
					new SqlParameter("@UserName", userName)
				);

				// Check whether the username exists.
				if (dt.Rows.Count == 0)
				{
					MessageBox.Show("Invalid username or inactive account.");
					return;
				}

				// Get the saved password hash from the database.
				string savedHash =
					dt.Rows[0]["PasswordHash"].ToString();

				// Verify the entered password.
				if (!PasswordHelper.VerifyPassword(password, savedHash))
				{
					MessageBox.Show("Incorrect password.");
					return;
				}

				// Store logged-in user information.
				LoggedInUser.UserID =
					Convert.ToInt32(dt.Rows[0]["UserID"]);

				LoggedInUser.UserName =
					dt.Rows[0]["UserName"].ToString();

				LoggedInUser.Role =
					dt.Rows[0]["Role"].ToString();

				// Open Dashboard after successful login.
				MessageBox.Show("Login successful!");

				DashboardForm dashboard = new DashboardForm();
				dashboard.Show();

				this.Hide();
			}
			catch (SqlException ex)
			{
				MessageBox.Show("Database error: " + ex.Message);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		// Open Sign Up form.
		private void linkLabel1_LinkClicked(
			object sender, LinkLabelLinkClickedEventArgs e)
		{
			SignUpForm signup = new SignUpForm();
			signup.Show();
			this.Hide();
		}

		// Back button.
		private void button2_Click(object sender, EventArgs e)
		{
			WelcomeForm welcomeForm = new WelcomeForm();
			welcomeForm.Show();
			this.Hide();
		}

		private void LoginForm_FormClosed(
			object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
