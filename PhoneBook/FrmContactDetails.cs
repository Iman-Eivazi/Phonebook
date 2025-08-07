using Contacts.Interfaces;
using Contacts.Repositories;
using System;
using System.Windows.Forms;

namespace Contacts
{
    public partial class FrmContactDetails : Form
    {
        IContact contact;

        public int contactId;

        public FrmContactDetails()
        {
            InitializeComponent();

            contact = new Contact();

            this.Text = "Contact Details";
        }

        private void FrmContactDetails_Load(object sender, EventArgs e)
        {
            LoadContact();
        }

        private void LoadContact()
        {
            dgvContactDetails.DataSource = contact.GetSelectedContact(contactId);

            dgvContactDetails.AutoGenerateColumns = false;

            dgvContactDetails.Columns[0].Visible = false;
        }
    }
}
