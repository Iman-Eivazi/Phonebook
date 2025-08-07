namespace Contacts
{
    partial class FrmAddContact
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbIsFavorite = new System.Windows.Forms.CheckBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tbNote = new System.Windows.Forms.TextBox();
            this.cmbGroups = new System.Windows.Forms.ComboBox();
            this.btnSelectPhoto = new System.Windows.Forms.Button();
            this.tbNickName = new System.Windows.Forms.TextBox();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.tbNumber = new System.Windows.Forms.TextBox();
            this.tbLastName = new System.Windows.Forms.TextBox();
            this.tbFirstName = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbIsFavorite);
            this.groupBox1.Controls.Add(this.btnSubmit);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.cmbGroups);
            this.groupBox1.Controls.Add(this.btnSelectPhoto);
            this.groupBox1.Controls.Add(this.tbNickName);
            this.groupBox1.Controls.Add(this.tbEmail);
            this.groupBox1.Controls.Add(this.tbNumber);
            this.groupBox1.Controls.Add(this.tbLastName);
            this.groupBox1.Controls.Add(this.tbFirstName);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(410, 404);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Contact Details";
            // 
            // cbIsFavorite
            // 
            this.cbIsFavorite.AutoSize = true;
            this.cbIsFavorite.BackColor = System.Drawing.SystemColors.Control;
            this.cbIsFavorite.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbIsFavorite.Location = new System.Drawing.Point(207, 164);
            this.cbIsFavorite.Name = "cbIsFavorite";
            this.cbIsFavorite.Size = new System.Drawing.Size(152, 24);
            this.cbIsFavorite.TabIndex = 11;
            this.cbIsFavorite.Text = "Favorite Contact";
            this.cbIsFavorite.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbIsFavorite.UseVisualStyleBackColor = false;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(6, 347);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(398, 49);
            this.btnSubmit.TabIndex = 10;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tbNote);
            this.groupBox2.Location = new System.Drawing.Point(7, 201);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(397, 139);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Note";
            // 
            // tbNote
            // 
            this.tbNote.Location = new System.Drawing.Point(7, 25);
            this.tbNote.Multiline = true;
            this.tbNote.Name = "tbNote";
            this.tbNote.Size = new System.Drawing.Size(384, 107);
            this.tbNote.TabIndex = 0;
            // 
            // cmbGroups
            // 
            this.cmbGroups.BackColor = System.Drawing.SystemColors.Window;
            this.cmbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroups.FormattingEnabled = true;
            this.cmbGroups.Location = new System.Drawing.Point(196, 117);
            this.cmbGroups.Margin = new System.Windows.Forms.Padding(10);
            this.cmbGroups.Name = "cmbGroups";
            this.cmbGroups.Size = new System.Drawing.Size(183, 28);
            this.cmbGroups.TabIndex = 6;
            this.cmbGroups.SelectedIndexChanged += new System.EventHandler(this.cmbGroups_SelectedIndexChanged);
            // 
            // btnSelectPhoto
            // 
            this.btnSelectPhoto.Location = new System.Drawing.Point(7, 156);
            this.btnSelectPhoto.Name = "btnSelectPhoto";
            this.btnSelectPhoto.Size = new System.Drawing.Size(183, 38);
            this.btnSelectPhoto.TabIndex = 5;
            this.btnSelectPhoto.Text = "Select Photo";
            this.btnSelectPhoto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelectPhoto.UseVisualStyleBackColor = true;
            this.btnSelectPhoto.Click += new System.EventHandler(this.btnSelectPhoto_Click);
            // 
            // tbNickName
            // 
            this.tbNickName.BackColor = System.Drawing.SystemColors.Window;
            this.tbNickName.Location = new System.Drawing.Point(7, 117);
            this.tbNickName.Margin = new System.Windows.Forms.Padding(10);
            this.tbNickName.Name = "tbNickName";
            this.tbNickName.Size = new System.Drawing.Size(183, 26);
            this.tbNickName.TabIndex = 4;
            this.tbNickName.Click += new System.EventHandler(this.TextBox_Click);
            this.tbNickName.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // tbEmail
            // 
            this.tbEmail.BackColor = System.Drawing.SystemColors.Window;
            this.tbEmail.Location = new System.Drawing.Point(196, 71);
            this.tbEmail.Margin = new System.Windows.Forms.Padding(10);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(183, 26);
            this.tbEmail.TabIndex = 3;
            this.tbEmail.Click += new System.EventHandler(this.TextBox_Click);
            this.tbEmail.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // tbNumber
            // 
            this.tbNumber.BackColor = System.Drawing.SystemColors.Window;
            this.tbNumber.Location = new System.Drawing.Point(7, 72);
            this.tbNumber.Margin = new System.Windows.Forms.Padding(10);
            this.tbNumber.Name = "tbNumber";
            this.tbNumber.Size = new System.Drawing.Size(183, 26);
            this.tbNumber.TabIndex = 2;
            this.tbNumber.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // tbLastName
            // 
            this.tbLastName.BackColor = System.Drawing.SystemColors.Window;
            this.tbLastName.Location = new System.Drawing.Point(196, 25);
            this.tbLastName.Margin = new System.Windows.Forms.Padding(10);
            this.tbLastName.Name = "tbLastName";
            this.tbLastName.Size = new System.Drawing.Size(183, 26);
            this.tbLastName.TabIndex = 1;
            this.tbLastName.Click += new System.EventHandler(this.TextBox_Click);
            this.tbLastName.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // tbFirstName
            // 
            this.tbFirstName.BackColor = System.Drawing.SystemColors.Window;
            this.tbFirstName.Location = new System.Drawing.Point(7, 26);
            this.tbFirstName.Margin = new System.Windows.Forms.Padding(10);
            this.tbFirstName.Name = "tbFirstName";
            this.tbFirstName.Size = new System.Drawing.Size(183, 26);
            this.tbFirstName.TabIndex = 0;
            this.tbFirstName.Click += new System.EventHandler(this.TextBox_Click);
            // 
            // FrmAddContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 404);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FrmAddContact";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Contact";
            this.Load += new System.EventHandler(this.FrmAddContact_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbNickName;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.TextBox tbNumber;
        private System.Windows.Forms.TextBox tbLastName;
        private System.Windows.Forms.TextBox tbFirstName;
        private System.Windows.Forms.Button btnSelectPhoto;
        private System.Windows.Forms.ComboBox cmbGroups;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tbNote;
        private System.Windows.Forms.CheckBox cbIsFavorite;
    }
}