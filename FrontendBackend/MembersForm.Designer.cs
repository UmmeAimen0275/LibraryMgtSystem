namespace LibraryMgtSystem
{
	partial class MembersForm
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
			this.dgvMembers = new System.Windows.Forms.DataGridView();
			this.panel1 = new System.Windows.Forms.Panel();
			this.btnClear = new System.Windows.Forms.Button();
			this.label6 = new System.Windows.Forms.Label();
			this.btnBack = new System.Windows.Forms.Button();
			this.btnUpdateMember = new System.Windows.Forms.Button();
			this.btnAddMember = new System.Windows.Forms.Button();
			this.txtMemberAddress = new System.Windows.Forms.TextBox();
			this.textMemberPhone = new System.Windows.Forms.TextBox();
			this.textMemberEmail = new System.Windows.Forms.TextBox();
			this.txtMemberName = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// dgvMembers
			// 
			this.dgvMembers.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.dgvMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMembers.Location = new System.Drawing.Point(0, 431);
			this.dgvMembers.Margin = new System.Windows.Forms.Padding(4);
			this.dgvMembers.Name = "dgvMembers";
			this.dgvMembers.ReadOnly = true;
			this.dgvMembers.RowHeadersWidth = 51;
			this.dgvMembers.RowTemplate.Height = 24;
			this.dgvMembers.Size = new System.Drawing.Size(1000, 216);
			this.dgvMembers.TabIndex = 0;
			this.dgvMembers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMembers_CellClick);
			this.dgvMembers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMembers_CellContentClick);
			// 
			// panel1
			// 
			this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
			this.panel1.Controls.Add(this.btnClear);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.btnBack);
			this.panel1.Controls.Add(this.btnUpdateMember);
			this.panel1.Controls.Add(this.btnAddMember);
			this.panel1.Controls.Add(this.txtMemberAddress);
			this.panel1.Controls.Add(this.textMemberPhone);
			this.panel1.Controls.Add(this.textMemberEmail);
			this.panel1.Controls.Add(this.txtMemberName);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(4);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1000, 431);
			this.panel1.TabIndex = 1;
			// 
			// btnClear
			// 
			this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnClear.Location = new System.Drawing.Point(535, 345);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new System.Drawing.Size(128, 51);
			this.btnClear.TabIndex = 27;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = true;
			this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
			// 
			// label6
			// 
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 15F);
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(376, 15);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(162, 35);
			this.label6.TabIndex = 26;
			this.label6.Text = "Add Member";
			// 
			// btnBack
			// 
			this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBack.Location = new System.Drawing.Point(12, 12);
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(94, 38);
			this.btnBack.TabIndex = 25;
			this.btnBack.Text = "← Back";
			this.btnBack.UseVisualStyleBackColor = true;
			this.btnBack.Click += new System.EventHandler(this.button3_Click);
			// 
			// btnUpdateMember
			// 
			this.btnUpdateMember.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnUpdateMember.Location = new System.Drawing.Point(326, 345);
			this.btnUpdateMember.Name = "btnUpdateMember";
			this.btnUpdateMember.Size = new System.Drawing.Size(172, 51);
			this.btnUpdateMember.TabIndex = 17;
			this.btnUpdateMember.Text = "Update Member";
			this.btnUpdateMember.UseVisualStyleBackColor = true;
			this.btnUpdateMember.Click += new System.EventHandler(this.btnUpdateMember_Click);
			// 
			// btnAddMember
			// 
			this.btnAddMember.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.btnAddMember.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.btnAddMember.Location = new System.Drawing.Point(130, 345);
			this.btnAddMember.Name = "btnAddMember";
			this.btnAddMember.Size = new System.Drawing.Size(128, 51);
			this.btnAddMember.TabIndex = 16;
			this.btnAddMember.Text = "Add Member";
			this.btnAddMember.UseVisualStyleBackColor = true;
			this.btnAddMember.Click += new System.EventHandler(this.btnAddMember_Click);
			// 
			// txtMemberAddress
			// 
			this.txtMemberAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtMemberAddress.Location = new System.Drawing.Point(326, 258);
			this.txtMemberAddress.Name = "txtMemberAddress";
			this.txtMemberAddress.Size = new System.Drawing.Size(121, 30);
			this.txtMemberAddress.TabIndex = 14;
			// 
			// textMemberPhone
			// 
			this.textMemberPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.textMemberPhone.Location = new System.Drawing.Point(326, 210);
			this.textMemberPhone.Name = "textMemberPhone";
			this.textMemberPhone.Size = new System.Drawing.Size(121, 30);
			this.textMemberPhone.TabIndex = 14;
			// 
			// textMemberEmail
			// 
			this.textMemberEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.textMemberEmail.Location = new System.Drawing.Point(326, 163);
			this.textMemberEmail.Name = "textMemberEmail";
			this.textMemberEmail.Size = new System.Drawing.Size(121, 30);
			this.textMemberEmail.TabIndex = 13;
			// 
			// txtMemberName
			// 
			this.txtMemberName.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtMemberName.Location = new System.Drawing.Point(326, 115);
			this.txtMemberName.Name = "txtMemberName";
			this.txtMemberName.Size = new System.Drawing.Size(121, 30);
			this.txtMemberName.TabIndex = 12;
			// 
			// label7
			// 
			this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label7.AutoSize = true;
			this.label7.ForeColor = System.Drawing.Color.White;
			this.label7.Location = new System.Drawing.Point(126, 213);
			this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(59, 23);
			this.label7.TabIndex = 7;
			this.label7.Text = "Phone";
			this.label7.Click += new System.EventHandler(this.label7_Click);
			// 
			// label4
			// 
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label4.AutoSize = true;
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(126, 265);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(74, 23);
			this.label4.TabIndex = 7;
			this.label4.Text = "Address";
			// 
			// label3
			// 
			this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label3.AutoSize = true;
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(126, 163);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(54, 23);
			this.label3.TabIndex = 8;
			this.label3.Text = "Email";
			// 
			// label2
			// 
			this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.label2.AutoSize = true;
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(118, 115);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(62, 23);
			this.label2.TabIndex = 9;
			this.label2.Text = " Name";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// MembersForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1000, 647);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.dgvMembers);
			this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "MembersForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MembersForm";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataGridView dgvMembers;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox textMemberPhone;
		private System.Windows.Forms.TextBox textMemberEmail;
		private System.Windows.Forms.TextBox txtMemberName;
		private System.Windows.Forms.Button btnUpdateMember;
		private System.Windows.Forms.Button btnAddMember;
		private System.Windows.Forms.Button btnBack;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtMemberAddress;
		private System.Windows.Forms.Button btnClear;
	}
}