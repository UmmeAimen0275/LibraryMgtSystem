namespace LibraryMgtSystem
{
	partial class IssueBookForm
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
			this.label6 = new System.Windows.Forms.Label();
			this.btnBack = new System.Windows.Forms.Button();
			this.btnClear = new System.Windows.Forms.Button();
			this.btnIssueBook = new System.Windows.Forms.Button();
			this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
			this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
			this.cmbMember = new System.Windows.Forms.ComboBox();
			this.cmbBook = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.btnBack);
			this.panel1.Controls.Add(this.btnClear);
			this.panel1.Controls.Add(this.btnIssueBook);
			this.panel1.Controls.Add(this.dtpDueDate);
			this.panel1.Controls.Add(this.dtpIssueDate);
			this.panel1.Controls.Add(this.cmbMember);
			this.panel1.Controls.Add(this.cmbBook);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1000, 647);
			this.panel1.TabIndex = 0;
			// 
			// label6
			// 
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 15F);
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(373, 15);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(134, 35);
			this.label6.TabIndex = 26;
			this.label6.Text = "Issue Book";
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
			// btnClear
			// 
			this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnClear.Location = new System.Drawing.Point(379, 455);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(140, 60);
			this.btnClear.TabIndex = 18;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = true;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// btnIssueBook
			// 
			this.btnIssueBook.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnIssueBook.Location = new System.Drawing.Point(92, 455);
			this.btnIssueBook.Name = "btnIssueBook";
			this.btnIssueBook.Size = new System.Drawing.Size(140, 60);
			this.btnIssueBook.TabIndex = 17;
			this.btnIssueBook.Text = "Issue Book";
			this.btnIssueBook.UseVisualStyleBackColor = true;
			this.btnIssueBook.Click += new System.EventHandler(this.btnIssueBook_Click);
			// 
			// dtpDueDate
			// 
			this.dtpDueDate.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.dtpDueDate.Location = new System.Drawing.Point(379, 283);
			this.dtpDueDate.Name = "dtpDueDate";
			this.dtpDueDate.Size = new System.Drawing.Size(200, 30);
			this.dtpDueDate.TabIndex = 16;
			// 
			// dtpIssueDate
			// 
			this.dtpIssueDate.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.dtpIssueDate.Location = new System.Drawing.Point(379, 233);
			this.dtpIssueDate.Name = "dtpIssueDate";
			this.dtpIssueDate.Size = new System.Drawing.Size(200, 30);
			this.dtpIssueDate.TabIndex = 15;
			// 
			// cmbMember
			// 
			this.cmbMember.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cmbMember.FormattingEnabled = true;
			this.cmbMember.Location = new System.Drawing.Point(379, 178);
			this.cmbMember.Name = "cmbMember";
			this.cmbMember.Size = new System.Drawing.Size(200, 31);
			this.cmbMember.TabIndex = 14;
			// 
			// cmbBook
			// 
			this.cmbBook.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cmbBook.FormattingEnabled = true;
			this.cmbBook.Location = new System.Drawing.Point(379, 122);
			this.cmbBook.Name = "cmbBook";
			this.cmbBook.Size = new System.Drawing.Size(200, 31);
			this.cmbBook.TabIndex = 13;
			// 
			// label5
			// 
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label5.AutoSize = true;
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(92, 283);
			this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(85, 23);
			this.label5.TabIndex = 11;
			this.label5.Text = "Due Date";
			this.label5.Click += new System.EventHandler(this.label1_Click);
			// 
			// label4
			// 
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label4.AutoSize = true;
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(92, 233);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(91, 23);
			this.label4.TabIndex = 11;
			this.label4.Text = "Issue Date";
			this.label4.Click += new System.EventHandler(this.label1_Click);
			// 
			// label3
			// 
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label3.AutoSize = true;
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(92, 178);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(131, 23);
			this.label3.TabIndex = 11;
			this.label3.Text = "Select Member";
			this.label3.Click += new System.EventHandler(this.label1_Click);
			// 
			// label2
			// 
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(92, 125);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(163, 23);
			this.label2.TabIndex = 11;
			this.label2.Text = "Select Issued  Book";
			this.label2.Click += new System.EventHandler(this.label1_Click);
			// 
			// IssueBookForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1000, 647);
			this.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "IssueBookForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "IssueBookForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button btnClear;
		private System.Windows.Forms.Button btnIssueBook;
		private System.Windows.Forms.DateTimePicker dtpDueDate;
		private System.Windows.Forms.DateTimePicker dtpIssueDate;
		private System.Windows.Forms.ComboBox cmbMember;
		private System.Windows.Forms.ComboBox cmbBook;
		private System.Windows.Forms.Button btnBack;
		private System.Windows.Forms.Label label6;
	}
}