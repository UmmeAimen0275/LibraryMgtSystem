namespace LibraryMgtSystem
{
	partial class RecordsForm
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
			this.label1 = new System.Windows.Forms.Label();
			this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
			this.dgvIssueRecord = new System.Windows.Forms.DataGridView();
			this.btnBack = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.btnRefresh = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.cmbPaymentIssue = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.txtAmountPaid = new System.Windows.Forms.TextBox();
			this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.btnPayFine = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvIssueRecord)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(390, 382);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(52, 23);
			this.label1.TabIndex = 13;
			this.label1.Text = "Filter";
			// 
			// cmbStatusFilter
			// 
			this.cmbStatusFilter.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cmbStatusFilter.FormattingEnabled = true;
			this.cmbStatusFilter.Location = new System.Drawing.Point(550, 374);
			this.cmbStatusFilter.Name = "cmbStatusFilter";
			this.cmbStatusFilter.Size = new System.Drawing.Size(232, 31);
			this.cmbStatusFilter.TabIndex = 14;
			this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbStatusFilter_SelectedIndexChanged_1);
			// 
			// dgvIssueRecord
			// 
			this.dgvIssueRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvIssueRecord.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dgvIssueRecord.Location = new System.Drawing.Point(0, 423);
			this.dgvIssueRecord.Name = "dgvIssueRecord";
			this.dgvIssueRecord.RowHeadersWidth = 51;
			this.dgvIssueRecord.RowTemplate.Height = 24;
			this.dgvIssueRecord.Size = new System.Drawing.Size(1000, 224);
			this.dgvIssueRecord.TabIndex = 15;
			// 
			// btnBack
			// 
			this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBack.Location = new System.Drawing.Point(74, 12);
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(94, 38);
			this.btnBack.TabIndex = 24;
			this.btnBack.Text = "← Back";
			this.btnBack.UseVisualStyleBackColor = true;
			this.btnBack.Click += new System.EventHandler(this.button2_Click);
			// 
			// label2
			// 
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(351, 15);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(268, 46);
			this.label2.TabIndex = 25;
			this.label2.Text = "Library Records";
			// 
			// btnRefresh
			// 
			this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnRefresh.Location = new System.Drawing.Point(914, 382);
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.Size = new System.Drawing.Size(96, 35);
			this.btnRefresh.TabIndex = 26;
			this.btnRefresh.Text = "Refresh";
			this.btnRefresh.UseVisualStyleBackColor = true;
			this.btnRefresh.Click += new System.EventHandler(this.button1_Click);
			// 
			// label3
			// 
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label3.AutoSize = true;
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(390, 190);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(153, 23);
			this.label3.TabIndex = 27;
			this.label3.Text = "Outstanding Fine ";
			// 
			// cmbPaymentIssue
			// 
			this.cmbPaymentIssue.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cmbPaymentIssue.FormattingEnabled = true;
			this.cmbPaymentIssue.Location = new System.Drawing.Point(550, 180);
			this.cmbPaymentIssue.Name = "cmbPaymentIssue";
			this.cmbPaymentIssue.Size = new System.Drawing.Size(232, 31);
			this.cmbPaymentIssue.TabIndex = 28;
			// 
			// label5
			// 
			this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label5.AutoSize = true;
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(390, 330);
			this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(148, 23);
			this.label5.TabIndex = 30;
			this.label5.Text = "Payment Method";
			// 
			// label6
			// 
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label6.AutoSize = true;
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(390, 260);
			this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(65, 23);
			this.label6.TabIndex = 31;
			this.label6.Text = "Amout";
			// 
			// txtAmountPaid
			// 
			this.txtAmountPaid.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtAmountPaid.Location = new System.Drawing.Point(550, 250);
			this.txtAmountPaid.Name = "txtAmountPaid";
			this.txtAmountPaid.Size = new System.Drawing.Size(232, 30);
			this.txtAmountPaid.TabIndex = 32;
			// 
			// cmbPaymentMethod
			// 
			this.cmbPaymentMethod.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cmbPaymentMethod.FormattingEnabled = true;
			this.cmbPaymentMethod.Location = new System.Drawing.Point(550, 320);
			this.cmbPaymentMethod.Name = "cmbPaymentMethod";
			this.cmbPaymentMethod.Size = new System.Drawing.Size(232, 31);
			this.cmbPaymentMethod.TabIndex = 33;
			// 
			// label4
			// 
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label4.AutoSize = true;
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(70, 382);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(188, 23);
			this.label4.TabIndex = 34;
			this.label4.Text = "Issue / Return Records";
			// 
			// btnPayFine
			// 
			this.btnPayFine.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnPayFine.Location = new System.Drawing.Point(930, 250);
			this.btnPayFine.Name = "btnPayFine";
			this.btnPayFine.Size = new System.Drawing.Size(100, 31);
			this.btnPayFine.TabIndex = 35;
			this.btnPayFine.Text = "Pay Fine";
			this.btnPayFine.UseVisualStyleBackColor = true;
			this.btnPayFine.Click += new System.EventHandler(this.btnPayFine_Click);
			// 
			// RecordsForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
			this.ClientSize = new System.Drawing.Size(1000, 647);
			this.Controls.Add(this.btnPayFine);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.cmbPaymentMethod);
			this.Controls.Add(this.txtAmountPaid);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.cmbPaymentIssue);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.btnRefresh);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.btnBack);
			this.Controls.Add(this.dgvIssueRecord);
			this.Controls.Add(this.cmbStatusFilter);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "RecordsForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "RecordsForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)(this.dgvIssueRecord)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.ComboBox cmbStatusFilter;
		private System.Windows.Forms.DataGridView dgvIssueRecord;
		private System.Windows.Forms.Button btnBack;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button btnRefresh;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.ComboBox cmbPaymentIssue;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox txtAmountPaid;
		private System.Windows.Forms.ComboBox cmbPaymentMethod;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Button btnPayFine;
	}
}