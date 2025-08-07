using Contacts.Interfaces;
using Contacts.Repositories;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Contacts
{
    public partial class Contacts : Form
    {
        IContact contact;
        public List<string> listOfGroupNames;

        public Contacts()
        {
            InitializeComponent();
            contact = new Contact();
        }

        private void Contacts_Load(object sender, EventArgs e)
        {
            LoadContacts();
        }

        private void LoadContacts()
        {
            try
            {
                dgvContactsList.Columns[0].Visible = false;
                dgvContactsList.AutoGenerateColumns = false;
                dgvContactsList.DataSource = contact.GetAllContacts();

                dgvContactsList.Columns[1].DataPropertyName = "FirstName";
                dgvContactsList.Columns[2].DataPropertyName = "PhoneNumber";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading contacts: {ex.Message}",
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadContacts();
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dgvContactsList.DataSource = contact.SearchedContact(tbSearch.Text.ToLower());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching: {ex.Message}",
                                "Search Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void tbSearch_Click(object sender, EventArgs e)
        {
            tbSearch.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvContactsList.CurrentRow != null && dgvContactsList.CurrentRow.Cells.Count > 1)
                {
                    // Manage NULL value for contact first name
                    string contactName = dgvContactsList.CurrentRow.Cells[1].Value?.ToString() ?? "Unknown Contact";

                    if (MessageBox.Show($"Are you sure you want to delete '{contactName.ToUpper()}'?",
                                        "Delete Contact",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Validate ID
                        if (dgvContactsList.CurrentRow.Cells[0].Value != null &&
                            int.TryParse(dgvContactsList.CurrentRow.Cells[0].Value.ToString(), out int contactId))
                        {
                            bool isDeleted = contact.DeleteSelectedContact(contactId);

                            if (isDeleted)
                            {
                                MessageBox.Show($"{contactName.ToUpper()} deleted successfully.",
                                                "Deleted",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);

                                LoadContacts();
                            }
                            else
                            {
                                MessageBox.Show($"Failed to delete {contactName}.",
                                                "Operation Failed",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid contact ID.",
                                            "Error",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a contact to delete.",
                                    "Select Contact",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting contact: {ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnUpdateContact_Click(object sender, EventArgs e)
        {
            if (dgvContactsList.CurrentRow != null && dgvContactsList.CurrentRow.Cells.Count > 1)
            {
                FrmAddContact frm = new FrmAddContact();

                frm.contactId = Convert.ToInt32(dgvContactsList.CurrentRow.Cells[0].Value.ToString());

                frm.Show();

                if (frm.DialogResult == DialogResult.OK) LoadContacts();
            }
        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {
            try
            {
                FrmAddContact frm = new FrmAddContact();
                frm.ShowDialog();

                if (frm.DialogResult == DialogResult.OK)
                    LoadContacts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding contact: {ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnViewContact_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvContactsList.CurrentRow != null && dgvContactsList.CurrentRow.Cells.Count > 1)
                {
                    FrmContactDetails frm = new FrmContactDetails();

                    if (dgvContactsList.CurrentRow.Cells[0].Value != null &&
                        int.TryParse(dgvContactsList.CurrentRow.Cells[0].Value.ToString(), out int contactId))
                    {
                        frm.contactId = contactId;
                    }
                    frm.Show();

                }
                else MessageBox.Show("Please select a contact to see info", "Choose Contact", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to find contact info: {ex.Message}",
                    "No Access",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void updateContactToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}