namespace LibraryMgtSystem
{
	partial class BooksForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.dgvBooks = new System.Windows.Forms.DataGridView();
			this.panel1 = new System.Windows.Forms.Panel();
			this.txtTotalQuantity = new System.Windows.Forms.TextBox();
			this.txtPrice = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.button5 = new System.Windows.Forms.Button();
			this.btnClear = new System.Windows.Forms.Button();
			this.btnDeleteBook = new System.Windows.Forms.Button();
			this.btnUpdateBook = new System.Windows.Forms.Button();
			this.btnAddBook = new System.Windows.Forms.Button();
			this.txtISBN = new System.Windows.Forms.TextBox();
			this.txtBookTitle = new System.Windows.Forms.TextBox();
			this.txtPublisher = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.cmbAuthor = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvBooks
			// 
			this.dgvBooks.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.dgvBooks.BackgroundColor = System.Drawing.Color.White;
			this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvBooks.Location = new System.Drawing.Point(0, 497);
			this.dgvBooks.Name = "dgvBooks";
			this.dgvBooks.RowHeadersWidth = 51;
			this.dgvBooks.RowTemplate.Height = 24;
			this.dgvBooks.Size = new System.Drawing.Size(1000, 150);
			this.dgvBooks.TabIndex = 0;
			this.dgvBooks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBooks_CellClick);
			// 
			// panel1
			// 
			this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
			this.panel1.Controls.Add(this.cmbAuthor);
			this.panel1.Controls.Add(this.txtTotalQuantity);
			this.panel1.Controls.Add(this.txtPrice);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.btnClear);
			this.panel1.Controls.Add(this.btnDeleteBook);
			this.panel1.Controls.Add(this.btnUpdateBook);
			this.panel1.Controls.Add(this.btnAddBook);
			this.panel1.Controls.Add(this.txtISBN);
			this.panel1.Controls.Add(this.txtBookTitle);
			this.panel1.Controls.Add(this.txtPublisher);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1000, 497);
			this.panel1.TabIndex = 1;
			// 
			// txtTotalQuantity
			// 
			this.txtTotalQuantity.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtTotalQuantity.Location = new System.Drawing.Point(330, 289);
			this.txtTotalQuantity.Name = "txtTotalQuantity";
			this.txtTotalQuantity.Size = new System.Drawing.Size(121, 30);
			this.txtTotalQuantity.TabIndex = 27;
			// 
			// txtPrice
			// 
			this.txtPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtPrice.Location = new System.Drawing.Point(330, 252);
			this.txtPrice.Name = "txtPrice";
			this.txtPrice.Size = new System.Drawing.Size(121, 30);
			this.txtPrice.TabIndex = 27;
			// 
			// label6
			// 
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 15F);
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(380, 12);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(89, 35);
			this.label6.TabIndex = 26;
			this.label6.Text = "Books ";
			// 
			// button5
			// 
			this.button5.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.button5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button5.Location = new System.Drawing.Point(12, 12);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(94, 38);
			this.button5.TabIndex = 25;
			this.button5.Text = "← Back";
			this.button5.UseVisualStyleBackColor = true;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			// 
			// btnClear
			// 
			this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnClear.Location = new System.Drawing.Point(697, 349);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(143, 47);
			this.btnClear.TabIndex = 6;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = true;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// btnDeleteBook
			// 
			this.btnDeleteBook.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnDeleteBook.Location = new System.Drawing.Point(515, 349);
			this.btnDeleteBook.Name = "btnDeleteBook";
			this.btnDeleteBook.Size = new System.Drawing.Size(143, 47);
			this.btnDeleteBook.TabIndex = 6;
			this.btnDeleteBook.Text = "Delete BOOK";
			this.btnDeleteBook.UseVisualStyleBackColor = true;
			this.btnDeleteBook.Click += new System.EventHandler(this.btnDeleteBook_Click);
			// 
			// btnUpdateBook
			// 
			this.btnUpdateBook.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnUpdateBook.Location = new System.Drawing.Point(330, 349);
			this.btnUpdateBook.Name = "btnUpdateBook";
			this.btnUpdateBook.Size = new System.Drawing.Size(143, 47);
			this.btnUpdateBook.TabIndex = 6;
			this.btnUpdateBook.Text = "Update Book";
			this.btnUpdateBook.UseVisualStyleBackColor = true;
			this.btnUpdateBook.Click += new System.EventHandler(this.btnUpdateBook_Click);
			// 
			// btnAddBook
			// 
			this.btnAddBook.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnAddBook.Location = new System.Drawing.Point(141, 349);
			this.btnAddBook.Name = "btnAddBook";
			this.btnAddBook.Size = new System.Drawing.Size(143, 47);
			this.btnAddBook.TabIndex = 6;
			this.btnAddBook.Text = "Add Book";
			this.btnAddBook.UseVisualStyleBackColor = true;
			this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
			// 
			// txtISBN
			// 
			this.txtISBN.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtISBN.Location = new System.Drawing.Point(330, 128);
			this.txtISBN.Name = "txtISBN";
			this.txtISBN.Size = new System.Drawing.Size(121, 30);
			this.txtISBN.TabIndex = 4;
			// 
			// txtBookTitle
			// 
			this.txtBookTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtBookTitle.Location = new System.Drawing.Point(330, 86);
			this.txtBookTitle.Name = "txtBookTitle";
			this.txtBookTitle.Size = new System.Drawing.Size(121, 30);
			this.txtBookTitle.TabIndex = 2;
			// 
			// txtPublisher
			// 
			this.txtPublisher.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtPublisher.Location = new System.Drawing.Point(330, 211);
			this.txtPublisher.Name = "txtPublisher";
			this.txtPublisher.Size = new System.Drawing.Size(121, 30);
			this.txtPublisher.TabIndex = 1;
			// 
			// label7
			// 
			this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label7.AutoSize = true;
			this.label7.ForeColor = System.Drawing.Color.White;
			this.label7.Location = new System.Drawing.Point(137, 289);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(124, 23);
			this.label7.TabIndex = 0;
			this.label7.Text = "Total Quantity";
			// 
			// label5
			// 
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label5.AutoSize = true;
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(140, 252);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(49, 23);
			this.label5.TabIndex = 0;
			this.label5.Text = "Price";
			// 
			// label4
			// 
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label4.AutoSize = true;
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(140, 131);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(49, 23);
			this.label4.TabIndex = 0;
			this.label4.Text = "ISBN";
			// 
			// label3
			// 
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label3.AutoSize = true;
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(137, 173);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(71, 23);
			this.label3.TabIndex = 0;
			this.label3.Text = "Author ";
			// 
			// label2
			// 
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(140, 89);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(46, 23);
			this.label2.TabIndex = 0;
			this.label2.Text = "Title";
			// 
			// label1
			// 
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(137, 211);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(84, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Publisher";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// cmbAuthor
			// 
			this.cmbAuthor.FormattingEnabled = true;
			this.cmbAuthor.Location = new System.Drawing.Point(330, 165);
			this.cmbAuthor.Name = "cmbAuthor";
			this.cmbAuthor.Size = new System.Drawing.Size(121, 31);
			this.cmbAuthor.TabIndex = 28;
			// 
			// BooksForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1000, 647);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.dgvBooks);
			this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "BooksForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BooksForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvBooks;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnClear;
		private System.Windows.Forms.Button btnDeleteBook;
		private System.Windows.Forms.Button btnUpdateBook;
		private System.Windows.Forms.Button btnAddBook;
		private System.Windows.Forms.TextBox txtISBN;
		private System.Windows.Forms.TextBox txtBookTitle;
		private System.Windows.Forms.TextBox txtPublisher;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox txtPrice;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtTotalQuantity;
		private System.Windows.Forms.ComboBox cmbAuthor;
	}
}