using Contacts.Interfaces;
using Contacts.Repositories;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Contacts
{
    public partial class FrmAddContact : Form
    {
        // Variables
        private byte[] _selectedPhotoBytes;
        private readonly IContact contact;
        public int contactId = 0;

        public FrmAddContact()
        {
            InitializeComponent();
            contact = new Contact();
        }

        private void FrmAddContact_Load(object sender, EventArgs e)
        {
            if (contactId == 0)
            {
                this.Text = "Add New Contact";
                InitializeComboBox();
                InitializeTextBoxes();
            }
            else
            {
                this.Text = "Modify Contact";
                InitializeComboBox(); // Initialize for update too
                InitializeTextBoxes(); // Initialize for update too
                UpdateContact();
            }
        }

        private void UpdateContact()
        {
            DataTable data = contact.GetSelectedContact(contactId);

            if (data.Rows.Count == 0)
            {
                MessageBox.Show("Contact not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            DataRow row = data.Rows[0];
            tbFirstName.Text = row["FirstName"].ToString();
            tbLastName.Text = row["LastName"].ToString();
            tbNumber.Text = row["PhoneNumber"].ToString();
            tbNickName.Text = row["NickName"].ToString();
            tbEmail.Text = row["Email"].ToString();

            string group = row["ContactGroup"].ToString();
            if (cmbGroups.Items.Contains(group)) cmbGroups.SelectedItem = group;
            else cmbGroups.Text = group;

            if (bool.TryParse(row["IsFavorite"].ToString(), out bool isFavorite)) 
                cbIsFavorite.Checked = isFavorite;

            tbNote.Text = row["Note"].ToString();
        }

        private void InitializeComboBox()
        {
            cmbGroups.Items.Clear();

            cmbGroups.Items.AddRange(new object[] { "My Contact", "Family", "Friends", "Work", "Partners" });

            cmbGroups.Items.Add("Add New Group");

            cmbGroups.SelectedIndex = 0;
        }

        private void InitializeTextBoxes()
        {
            if (contactId == 0)
            {
                SetDefaultTextBox(tbFirstName, "First Name*");
                SetDefaultTextBox(tbLastName, "Last Name");
                SetDefaultTextBox(tbNumber, "Number*");
                SetDefaultTextBox(tbEmail, "Email");
                SetDefaultTextBox(tbNickName, "Nick Name");
            }

            // Events
            tbFirstName.Click += TextBox_Click;
            tbLastName.Click += TextBox_Click;
            tbNumber.Click += TextBox_Click;
            tbEmail.Click += TextBox_Click;
            tbNickName.Click += TextBox_Click;

            tbLastName.Leave += TextBox_Leave;
            tbNickName.Leave += TextBox_Leave;
            tbEmail.Leave += TextBox_Leave;
        }

        private void SetDefaultTextBox(TextBox textBox, string defaultText)
        {
            textBox.Text = defaultText;
            textBox.Tag = defaultText;
            textBox.ForeColor = SystemColors.GrayText;
        }

        private void TextBox_Click(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (txt.Text == txt.Tag?.ToString())
            {
                txt.Text = "";
                txt.ForeColor = SystemColors.WindowText;
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox txt = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = txt.Tag?.ToString();
                txt.ForeColor = SystemColors.GrayText;
            }
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = dialog.FileName;
                _selectedPhotoBytes = File.ReadAllBytes(filePath);
            }
        }

        private void cmbGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGroups.SelectedItem?.ToString() == "Add New Group")
            {
                FrmAddNewGroup form = new FrmAddNewGroup();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    string newGroup = form.newGroupName;
                    if (!cmbGroups.Items.Contains(newGroup))
                    {
                        cmbGroups.Items.Insert(cmbGroups.Items.Count - 1, newGroup);
                        cmbGroups.SelectedItem = newGroup;
                    }
                    else
                    {
                        cmbGroups.SelectedItem = newGroup;
                    }
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (IsValid())
            {
                string isFavorite = cbIsFavorite.Checked ? "true" : "false";

                string lastName = (tbLastName.Text == "Last Name" || string.IsNullOrWhiteSpace(tbLastName.Text))
                    ? null : tbLastName.Text.Trim();

                string nickName = (tbNickName.Text == "Nick Name" || string.IsNullOrWhiteSpace(tbNickName.Text))
                    ? null : tbNickName.Text.Trim();

                string email = (tbEmail.Text == "Email" || string.IsNullOrWhiteSpace(tbEmail.Text))
                    ? null : tbEmail.Text.Trim();

                string note = string.IsNullOrWhiteSpace(tbNote.Text) ? null : tbNote.Text.Trim();

                if (contactId == 0) // Add new contact
                {
                    bool isAdded = contact.AddNewContact(
                        tbFirstName.Text.Trim(),
                        lastName,
                        tbNumber.Text.Trim(),
                        nickName,
                        email,
                        _selectedPhotoBytes,
                        cmbGroups.SelectedItem?.ToString() ?? cmbGroups.Text, // Set default value if it's null
                        isFavorite,
                        note
                    );

                    if (isAdded)
                    {
                        MessageBox.Show($"{tbFirstName.Text} added successfully!",
                                        "Contact Saved",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Failed to add contact. Please try again.",
                                        "Failed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
                else // Edit contact
                {
                    bool isUpdated = contact.UpdateContact(
                        contactId,
                        tbFirstName.Text.Trim(),
                        lastName,
                        tbNumber.Text.Trim(),
                        nickName,
                        email,
                        _selectedPhotoBytes,
                        cmbGroups.SelectedItem?.ToString() ?? cmbGroups.Text, // Set default value if it's null
                        isFavorite,
                        note
                    );

                    if (isUpdated)
                    {
                        MessageBox.Show($"{tbFirstName.Text} updated successfully!",
                                        "Updated",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Failed to update contact.",
                                        "Failed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }
        }

        private bool IsValid()
        {
            // Validate name (first name only)
            if (string.IsNullOrWhiteSpace(tbFirstName.Text) || tbFirstName.Text == "First Name*")
            {
                MessageBox.Show("Please enter contact first name",
                                "First Name",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                return false;
            }

            // Validate phone number
            if (string.IsNullOrWhiteSpace(tbNumber.Text) || tbNumber.Text == "Number*")
            {
                MessageBox.Show("Please enter contact number",
                                "Number",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                return false;
            }

            return true;
        }
    }
}