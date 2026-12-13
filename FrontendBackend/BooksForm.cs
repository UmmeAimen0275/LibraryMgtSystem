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
	public partial class BooksForm : Form
	{
		public BooksForm()
		{
			InitializeComponent();

			LoadAuthors();
			LoadBooks();
		}
		private void LoadAuthors()
		{
			// Get all authors from the database.
			DataTable dt = DBAccess.GetData(
				"SELECT AuthorID, AuthorName FROM Authors");

			// Display the author name in the ComboBox.
			cmbAuthor.DataSource = dt;
			cmbAuthor.DisplayMember = "AuthorName";

			// Store the AuthorID internally.
			cmbAuthor.ValueMember = "AuthorID";

			// Initially, no author is selected.
			cmbAuthor.SelectedIndex = -1;
		}

		private void LoadBooks()
		{
			string query = @"
        SELECT B.BookID, B.Title, B.ISBN,
               A.AuthorName, B.AuthorID,
               B.Publisher, B.Price,
               B.TotalQuantity, B.AvailableQuantity
        FROM Books B
        INNER JOIN Authors A
        ON B.AuthorID = A.AuthorID";

			dgvBooks.DataSource = DBAccess.GetData(query);
		}

		private int selectedBookID = 0;

		private void button5_Click(object sender, EventArgs e)
		{
			DashboardForm dashboardForm = new DashboardForm();
			dashboardForm.Show();
			this.Hide();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void btnAddBook_Click(object sender, EventArgs e)
		{
			// Validate required inputs.
			if (string.IsNullOrWhiteSpace(txtBookTitle.Text) ||
				cmbAuthor.SelectedIndex == -1 ||
				string.IsNullOrWhiteSpace(txtPrice.Text) ||
				string.IsNullOrWhiteSpace(txtTotalQuantity.Text))
			{
				MessageBox.Show("Please fill all required fields.");
				return;
			}

			// Validate numeric inputs.
			if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
				!int.TryParse(txtTotalQuantity.Text, out int quantity) ||
				price < 0 || quantity < 0)
			{
				MessageBox.Show("Enter a valid price and quantity.");
				return;
			}

			try
			{
				// Call the Add Book stored procedure.
				DBAccess.ExecuteProcedure(
					"dbo.sp_AddBook",
					new SqlParameter("@Title", txtBookTitle.Text.Trim()),
					new SqlParameter("@ISBN",
						string.IsNullOrWhiteSpace(txtISBN.Text)
						? (object)DBNull.Value : txtISBN.Text.Trim()),
					new SqlParameter("@AuthorID", cmbAuthor.SelectedValue),
					new SqlParameter("@Publisher",
						string.IsNullOrWhiteSpace(txtPublisher.Text)
						? (object)DBNull.Value : txtPublisher.Text.Trim()),
					new SqlParameter("@Price", price),
					new SqlParameter("@TotalQuantity", quantity)
				);

				MessageBox.Show("Book added successfully!");

				LoadBooks();
				ClearFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			// Ignore the header.
			if (e.RowIndex < 0)
				return;

			// Get selected row.
			DataGridViewRow row = dgvBooks.Rows[e.RowIndex];

			// Store BookID internally.
			selectedBookID =
				Convert.ToInt32(row.Cells["BookID"].Value);

			// Fill textboxes.
			txtBookTitle.Text = row.Cells["Title"].Value.ToString();
			txtISBN.Text = row.Cells["ISBN"].Value?.ToString() ?? "";
			txtPublisher.Text = row.Cells["Publisher"].Value?.ToString() ?? "";
			txtPrice.Text = row.Cells["Price"].Value.ToString();
			txtTotalQuantity.Text =
				row.Cells["TotalQuantity"].Value.ToString();

			// Select the author associated with this book.
			cmbAuthor.SelectedValue = row.Cells["AuthorID"].Value;
		}

		private void btnUpdateBook_Click(object sender, EventArgs e)
		{
			// A book must be selected first.
			if (selectedBookID == 0)
			{
				MessageBox.Show("Please select a book from the table.");
				return;
			}

			if (cmbAuthor.SelectedIndex == -1 ||
				!decimal.TryParse(txtPrice.Text, out decimal price) ||
				!int.TryParse(txtTotalQuantity.Text, out int quantity) ||
				price < 0 || quantity < 0 ||
				string.IsNullOrWhiteSpace(txtBookTitle.Text))
			{
				MessageBox.Show("Please enter valid book information.");
				return;
			}

			try
			{
				DBAccess.ExecuteProcedure(
					"dbo.sp_UpdateBook",
					new SqlParameter("@BookID", selectedBookID),
					new SqlParameter("@Title", txtBookTitle.Text.Trim()),
					new SqlParameter("@ISBN",
						string.IsNullOrWhiteSpace(txtISBN.Text)
						? (object)DBNull.Value : txtISBN.Text.Trim()),
					new SqlParameter("@AuthorID", cmbAuthor.SelectedValue),
					new SqlParameter("@Publisher",
						string.IsNullOrWhiteSpace(txtPublisher.Text)
						? (object)DBNull.Value : txtPublisher.Text.Trim()),
					new SqlParameter("@Price", price),
					new SqlParameter("@TotalQuantity", quantity)
				);

				MessageBox.Show("Book updated successfully!");

				LoadBooks();
				ClearFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnDeleteBook_Click(object sender, EventArgs e)
		{
			if (selectedBookID == 0)
			{
				MessageBox.Show("Please select a book first.");
				return;
			}

			// Ask before deleting.
			DialogResult result = MessageBox.Show(
				"Are you sure you want to delete this book?",
				"Confirm Delete",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Warning);

			if (result == DialogResult.Yes)
			{
				try
				{
					DBAccess.ExecuteProcedure(
						"dbo.sp_DeleteBook",
						new SqlParameter("@BookID", selectedBookID));

					MessageBox.Show("Book deleted successfully!");

					LoadBooks();
					ClearFields();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error: " + ex.Message);
				}
			}
		}


		private void ClearFields()
		{
			txtBookTitle.Clear();
			txtISBN.Clear();
			txtPublisher.Clear();
			txtPrice.Clear();
			txtTotalQuantity.Clear();

			cmbAuthor.SelectedIndex = -1;

			selectedBookID = 0;
			dgvBooks.ClearSelection();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			ClearFields();
		}
	}
}