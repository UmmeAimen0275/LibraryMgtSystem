
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryMgtSystem
{
	public partial class SignUpForm : Form
	{
		public SignUpForm()
		{
			InitializeComponent();

			// Hide password characters.
			txtPassword.UseSystemPasswordChar = true;

			// Add roles supported by the database.
			cmbRole.Items.Clear();
			cmbRole.Items.Add("Admin");
			cmbRole.Items.Add("Librarian");

			// User must select one of these roles.
			cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
		}

		// Register button event.
		private void button1_Click(object sender, EventArgs e)
		{
			try
			{
				// Read information from textboxes.
				string userName = txtUserName.Text.Trim();
				string fullName = txtFullName.Text.Trim();
				string email = txtEmail.Text.Trim();
				string password = txtPassword.Text;
				string role = cmbRole.Text;

				// Check required fields.
				if (userName == "" || fullName == "" ||
					email == "" || password == "" || role == "")
				{
					MessageBox.Show("Please fill all fields.");
					return;
				}

				// Basic email validation.
				if (!email.Contains("@") || !email.Contains("."))
				{
					MessageBox.Show("Please enter a valid email.");
					return;
				}

				// Create a secure password hash.
				string passwordHash =
					PasswordHelper.HashPassword(password);

				// Call the Add User stored procedure.
				DBAccess.ExecuteProcedure(
		"dbo.usp_AddUser",

		new SqlParameter("@UserName", SqlDbType.VarChar, 50)
		{ Value = userName },

		new SqlParameter("@FullName", SqlDbType.VarChar, 100)
		{ Value = fullName },

		new SqlParameter("@Email", SqlDbType.VarChar, 100)
		{ Value = email },

		new SqlParameter("@PasswordHash", SqlDbType.VarChar, 255)
		{ Value = passwordHash },

		new SqlParameter("@Role", SqlDbType.VarChar, 20)
		{ Value = role }
	);

				MessageBox.Show("Account registered successfully!");

				// Clear input fields.
				txtUserName.Clear();
				txtFullName.Clear();
				txtEmail.Clear();
				txtPassword.Clear();
				cmbRole.SelectedIndex = -1;

				// Return to Login form.
				LoginForm login = new LoginForm();
				login.Show();
				this.Hide();
			}
			catch (SqlException ex)
			{
				// Display validation errors raised by SQL Server.
				MessageBox.Show("Registration failed: " + ex.Message);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		// Open Login form.
		private void linkLabel1_LinkClicked(
			object sender, LinkLabelLinkClickedEventArgs e)
		{
			LoginForm login = new LoginForm();
			login.Show();
			this.Hide();
		}

		// Back button.
		private void button2_Click(object sender, EventArgs e)
		{
			WelcomeForm welcomeForm = new WelcomeForm();
			welcomeForm.Show();
			this.Hide();
		}

		private void SignUpForm_FormClosed(
			object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
