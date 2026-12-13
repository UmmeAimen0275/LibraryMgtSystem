namespace LibraryMgtSystem
{
	partial class ReturnBookForm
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
			this.panel1 = new System.Windows.Forms.Panel();
			this.cmbIssue = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.btnBack = new System.Windows.Forms.Button();
			this.btnReturnBook = new System.Windows.Forms.Button();
			this.btnCalculateFine = new System.Windows.Forms.Button();
			this.cmbCondition = new System.Windows.Forms.ComboBox();
			this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.dgvIssuedBooks = new System.Windows.Forms.DataGridView();
			this.label4 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvIssuedBooks)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.dgvIssuedBooks);
			this.panel1.Controls.Add(this.cmbIssue);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.btnBack);
			this.panel1.Controls.Add(this.btnReturnBook);
			this.panel1.Controls.Add(this.btnCalculateFine);
			this.panel1.Controls.Add(this.cmbCondition);
			this.panel1.Controls.Add(this.dtpReturnDate);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1000, 647);
			this.panel1.TabIndex = 0;
			// 
			// cmbIssue
			// 
			this.cmbIssue.FormattingEnabled = true;
			this.cmbIssue.Location = new System.Drawing.Point(283, 85);
			this.cmbIssue.Name = "cmbIssue";
			this.cmbIssue.Size = new System.Drawing.Size(200, 31);
			this.cmbIssue.TabIndex = 27;
			// 
			// label5
			// 
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 15F);
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(357, 15);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(150, 35);
			this.label5.TabIndex = 26;
			this.label5.Text = "Return Book";
			// 
			// btnBack
			// 
			this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBack.Location = new System.Drawing.Point(12, 12);
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(94, 38);
			this.btnBack.TabIndex = 25;
			this.btnBack.Text = "← Back";
			this.btnBack.UseVisualStyleBackColor = true;
			this.btnBack.Click += new System.EventHandler(this.button3_Click);
			// 
			// btnReturnBook
			// 
			this.btnReturnBook.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnReturnBook.Location = new System.Drawing.Point(283, 278);
			this.btnReturnBook.Name = "btnReturnBook";
			this.btnReturnBook.Size = new System.Drawing.Size(142, 47);
			this.btnReturnBook.TabIndex = 18;
			this.btnReturnBook.Text = "Return Book";
			this.btnReturnBook.UseVisualStyleBackColor = true;
			this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);
			// 
			// btnCalculateFine
			// 
			this.btnCalculateFine.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnCalculateFine.Location = new System.Drawing.Point(512, 278);
			this.btnCalculateFine.Name = "btnCalculateFine";
			this.btnCalculateFine.Size = new System.Drawing.Size(142, 47);
			this.btnCalculateFine.TabIndex = 17;
			this.btnCalculateFine.Text = "Clear";
			this.btnCalculateFine.UseVisualStyleBackColor = true;
			this.btnCalculateFine.Click += new System.EventHandler(this.btnCalculateFine_Click);
			// 
			// cmbCondition
			// 
			this.cmbCondition.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cmbCondition.FormattingEnabled = true;
			this.cmbCondition.Location = new System.Drawing.Point(283, 214);
			this.cmbCondition.Name = "cmbCondition";
			this.cmbCondition.Size = new System.Drawing.Size(200, 31);
			this.cmbCondition.TabIndex = 15;
			// 
			// dtpReturnDate
			// 
			this.dtpReturnDate.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.dtpReturnDate.Location = new System.Drawing.Point(283, 151);
			this.dtpReturnDate.Name = "dtpReturnDate";
			this.dtpReturnDate.Size = new System.Drawing.Size(200, 30);
			this.dtpReturnDate.TabIndex = 13;
			// 
			// label3
			// 
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label3.AutoSize = true;
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(78, 222);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(135, 23);
			this.label3.TabIndex = 12;
			this.label3.Text = "Book Condition";
			// 
			// label2
			// 
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(78, 158);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(105, 23);
			this.label2.TabIndex = 12;
			this.label2.Text = "Return date";
			// 
			// label1
			// 
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(78, 93);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(94, 23);
			this.label1.TabIndex = 12;
			this.label1.Text = "Issue Book";
			// 
			// dgvIssuedBooks
			// 
			this.dgvIssuedBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvIssuedBooks.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvIssuedBooks.Location = new System.Drawing.Point(0, 459);
			this.dgvIssuedBooks.Name = "dgvIssuedBooks";
			this.dgvIssuedBooks.RowHeadersWidth = 51;
			this.dgvIssuedBooks.RowTemplate.Height = 24;
			this.dgvIssuedBooks.Size = new System.Drawing.Size(1000, 188);
			this.dgvIssuedBooks.TabIndex = 28;
			// 
			// label4
			// 
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(74, 388);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(387, 46);
			this.label4.TabIndex = 29;
			this.label4.Text = "Currently Issued Books\r\n";
			// 
			// ReturnBookForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1000, 647);
			this.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "ReturnBookForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "ReturnBookForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvIssuedBooks)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.ComboBox cmbCondition;
		private System.Windows.Forms.DateTimePicker dtpReturnDate;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnReturnBook;
		private System.Windows.Forms.Button btnCalculateFine;
		private System.Windows.Forms.Button btnBack;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.ComboBox cmbIssue;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.DataGridView dgvIssuedBooks;
	}
}