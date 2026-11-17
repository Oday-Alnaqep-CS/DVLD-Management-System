using Course19;
using DVLD_Buisness;
using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
#pragma warning disable 

namespace DVLD_Project
{
    public partial class FrmListPeople : Form
    {

        private int _Records;

        DataTable _dtPerson = clsPerson.GetAllPersons();
        public FrmListPeople()
        {
            InitializeComponent();
        }

        private void frmPeople_Load(object sender, EventArgs e)
        {
            clsUI.ApplyCleanGridViewStyle(DataGridViewAllPerson);
            _LoadPersonsInfo();

          //  btnAddNewPerson.Image = IconChar.UserPlus.ToBitmap(Color.Blue);
        }

        private void _LoadPersonsInfo()
        {


            DataTable _dtPerson = clsPerson.GetAllPersons();
            if (_dtPerson != null && _dtPerson.Rows.Count > 0)
            {
                _Records = _dtPerson.Rows.Count;
                lblRecords.Text = "# Records : " + _Records;

                DataGridViewAllPerson.RowTemplate.Height = 35;
                DataGridViewAllPerson.DataSource = _dtPerson;
            }
            else
            {
                _Records = 0;
                lblRecords.Text = "# Records : 0";
                DataGridViewAllPerson.DataSource = null;  

                MessageBox.Show("No person found or an error occurred.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private  void _RefreshPeopleList()
        {

            _LoadPersonsInfo();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmShowPersonInfo frm = new FrmShowPersonInfo((int)DataGridViewAllPerson.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddUpdatePerson frm = new FrmAddUpdatePerson();
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddUpdatePerson frm = new FrmAddUpdatePerson((int)DataGridViewAllPerson.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPeopleList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete person [" + DataGridViewAllPerson.CurrentRow.Cells[0].Value.ToString() + "]", " ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.OK)
            { 
               
                if(clsPerson.DeletePerson((int)DataGridViewAllPerson.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person deleted successfully!","Successfully!", MessageBoxButtons.OK,MessageBoxIcon.Information);
                    _RefreshPeopleList();
                }

            }
            MessageBox.Show("Person was not Deleted because it has data link to it", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmSendToEmail frm = new FrmSendToEmail((int)DataGridViewAllPerson.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            //bool isSent = await clsEmailSender.SendPasswordToEmailAsync("alnaqepoday105@gmail.com", "HHHHH");
            //  bool isSent = await clsEmailSend.SendPasswordToEmailAsync("mohammedabdullahnomanqaid@gmail.com", "KOKO");
            //  bool isSent = await clsEmailSend.SendPasswordToEmailAsync("alnaqepoday105@gmail.com", "DVLD123");


          
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No Impelementation yet !!", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
             string FilterColumn = "";

            switch (cmbFilterBy.Text)
            {
                case "Person ID":
                    FilterColumn = "Person ID";
                    break;

                case "First Name":
                    FilterColumn = "First Name";
                    break;

                case "Second Name":
                    FilterColumn = "Second Name";
                    break;

                case "Third Name":
                    FilterColumn = "Third Name";
                    break;

                case "Last Name":
                    FilterColumn = "Last Name";
                    break;

                case "Country Name":
                    FilterColumn = "Country Name";
                    break;

                case "Gendor":
                    FilterColumn = "Gender";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;

                case "Email":
                    FilterColumn = "Email";
                    break;

                case "National No":
                    FilterColumn = "National No";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if (string.IsNullOrWhiteSpace(txtFilterValue.Text) || FilterColumn == "None")
            {
                _dtPerson.DefaultView.RowFilter = "";
                lblRecords.Text = DataGridViewAllPerson.Rows.Count.ToString();
                return;
            }

             
            if (FilterColumn == "Person ID")
                _dtPerson.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text);
            else
                _dtPerson.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text);

            lblRecords.Text = DataGridViewAllPerson.Rows.Count.ToString();
        }

        private void DataGridViewAllPerson_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                DataGridViewAllPerson.ClearSelection();

                DataGridViewAllPerson.Rows[e.RowIndex].Selected = true;

                DataGridViewAllPerson.CurrentCell = DataGridViewAllPerson.Rows[e.RowIndex].Cells[0];
            }

        }

        private void btnAddNewPerson_Click_1(object sender, EventArgs e)
        {
            FrmAddUpdatePerson frm = new FrmAddUpdatePerson();
            frm.ShowDialog();
        }

        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cmbFilterBy.Text != "None");
            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

        }

        protected override CreateParams CreateParams


        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

     
    }
}
