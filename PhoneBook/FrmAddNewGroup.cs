using System;
using System.Windows.Forms;

namespace Contacts
{
    public partial class FrmAddNewGroup : Form
    {
        // fields
        public string newGroupName;

        public FrmAddNewGroup()
        {
            InitializeComponent();
        }

        private void FrmAddNewGroup_Load(object sender, EventArgs e)
        {
            tbNewGroup.Text = "For example gym, party, etc";
        }

        private void tbNewGroup_Click(object sender, EventArgs e)
        {
            tbNewGroup.Text = "";
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            if (tbNewGroup.Text == "For example gym, party, etc")
            {
                MessageBox.Show("NICE TRY.");
            }
            else if (tbNewGroup.Text != "")
            {
                newGroupName = tbNewGroup.Text;

                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Please enter group name.", "Invalid group name", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
