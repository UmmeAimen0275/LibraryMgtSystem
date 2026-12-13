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
			((System.ComponentModel.ISupportInitialize)(this.dgvIssueRecord)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label1.AutoSize = true;
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(353, 135);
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
			this.cmbStatusFilter.Location = new System.Drawing.Point(538, 127);
			this.cmbStatusFilter.Name = "cmbStatusFilter";
			this.cmbStatusFilter.Size = new System.Drawing.Size(189, 31);
			this.cmbStatusFilter.TabIndex = 14;
			// 
			// dgvIssueRecord
			// 
			this.dgvIssueRecord.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.dgvIssueRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvIssueRecord.Location = new System.Drawing.Point(0, 238);
			this.dgvIssueRecord.Name = "dgvIssueRecord";
			this.dgvIssueRecord.RowHeadersWidth = 51;
			this.dgvIssueRecord.RowTemplate.Height = 24;
			this.dgvIssueRecord.Size = new System.Drawing.Size(1000, 409);
			this.dgvIssueRecord.TabIndex = 15;
			// 
			// btnBack
			// 
			this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBack.Location = new System.Drawing.Point(12, 12);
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
			this.label2.Font = new System.Drawing.Font("Segoe UI", 15F);
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(351, 15);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(167, 35);
			this.label2.TabIndex = 25;
			this.label2.Text = "Books Record";
			// 
			// RecordsForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
			this.ClientSize = new System.Drawing.Size(1000, 647);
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
	}
}