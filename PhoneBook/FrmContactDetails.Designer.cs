namespace Contacts
{
    partial class FrmContactDetails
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
            this.grpbInfo = new System.Windows.Forms.GroupBox();
            this.dgvContactDetails = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhoneNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NickName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Photo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsFavorite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContactGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Note = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpbInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // grpbInfo
            // 
            this.grpbInfo.Controls.Add(this.dgvContactDetails);
            this.grpbInfo.Location = new System.Drawing.Point(12, 12);
            this.grpbInfo.Name = "grpbInfo";
            this.grpbInfo.Size = new System.Drawing.Size(1131, 217);
            this.grpbInfo.TabIndex = 0;
            this.grpbInfo.TabStop = false;
            this.grpbInfo.Text = "Details";
            // 
            // dgvContactDetails
            // 
            this.dgvContactDetails.AllowUserToAddRows = false;
            this.dgvContactDetails.AllowUserToDeleteRows = false;
            this.dgvContactDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContactDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.FirstName,
            this.LastName,
            this.PhoneNumber,
            this.NickName,
            this.Email,
            this.Photo,
            this.IsFavorite,
            this.ContactGroup,
            this.Note});
            this.dgvContactDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvContactDetails.Location = new System.Drawing.Point(3, 22);
            this.dgvContactDetails.Name = "dgvContactDetails";
            this.dgvContactDetails.ReadOnly = true;
            this.dgvContactDetails.RowHeadersWidth = 62;
            this.dgvContactDetails.RowTemplate.Height = 28;
            this.dgvContactDetails.Size = new System.Drawing.Size(1125, 192);
            this.dgvContactDetails.TabIndex = 0;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "Id";
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 8;
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Width = 150;
            // 
            // FirstName
            // 
            this.FirstName.DataPropertyName = "FirstName";
            this.FirstName.HeaderText = "First Name";
            this.FirstName.MinimumWidth = 8;
            this.FirstName.Name = "FirstName";
            this.FirstName.ReadOnly = true;
            this.FirstName.Width = 150;
            // 
            // LastName
            // 
            this.LastName.DataPropertyName = "LastName";
            this.LastName.HeaderText = "Last Name";
            this.LastName.MinimumWidth = 8;
            this.LastName.Name = "LastName";
            this.LastName.ReadOnly = true;
            this.LastName.Width = 150;
            // 
            // PhoneNumber
            // 
            this.PhoneNumber.DataPropertyName = "PhoneNumber";
            this.PhoneNumber.HeaderText = "PhoneNumber";
            this.PhoneNumber.MinimumWidth = 8;
            this.PhoneNumber.Name = "PhoneNumber";
            this.PhoneNumber.ReadOnly = true;
            this.PhoneNumber.Width = 150;
            // 
            // NickName
            // 
            this.NickName.DataPropertyName = "NickName";
            this.NickName.HeaderText = "Nick Name";
            this.NickName.MinimumWidth = 8;
            this.NickName.Name = "NickName";
            this.NickName.ReadOnly = true;
            this.NickName.Width = 150;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "Email";
            this.Email.HeaderText = "Email";
            this.Email.MinimumWidth = 8;
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            this.Email.Width = 150;
            // 
            // Photo
            // 
            this.Photo.DataPropertyName = "Photo";
            this.Photo.HeaderText = "Photo";
            this.Photo.MinimumWidth = 8;
            this.Photo.Name = "Photo";
            this.Photo.ReadOnly = true;
            this.Photo.Width = 150;
            // 
            // IsFavorite
            // 
            this.IsFavorite.DataPropertyName = "IsFavorite";
            this.IsFavorite.HeaderText = "Favorite";
            this.IsFavorite.MinimumWidth = 8;
            this.IsFavorite.Name = "IsFavorite";
            this.IsFavorite.ReadOnly = true;
            this.IsFavorite.Width = 150;
            // 
            // ContactGroup
            // 
            this.ContactGroup.DataPropertyName = "ContactGroup";
            this.ContactGroup.HeaderText = "ContactGroup";
            this.ContactGroup.MinimumWidth = 8;
            this.ContactGroup.Name = "ContactGroup";
            this.ContactGroup.ReadOnly = true;
            this.ContactGroup.Width = 150;
            // 
            // Note
            // 
            this.Note.DataPropertyName = "Note";
            this.Note.HeaderText = "Note";
            this.Note.MinimumWidth = 8;
            this.Note.Name = "Note";
            this.Note.ReadOnly = true;
            this.Note.Width = 150;
            // 
            // FrmContactDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1156, 246);
            this.Controls.Add(this.grpbInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmContactDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Load += new System.EventHandler(this.FrmContactDetails_Load);
            this.grpbInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpbInfo;
        private System.Windows.Forms.DataGridView dgvContactDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn FirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn LastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhoneNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn NickName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Photo;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsFavorite;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContactGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn Note;
    }
}