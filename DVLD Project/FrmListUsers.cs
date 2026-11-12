using Course19;
using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class FrmListUsers : Form
    {
        public static DataTable _dtAllUsers;
        private int _Records;
        public FrmListUsers()
        {
            InitializeComponent();
        }

        private void FrmListUsers_Load(object sender, EventArgs e)
        {
            ApplyCleanGridViewStyle();
            _LoadPersonsInfo();
            

            _dtAllUsers = clsUser.GetAllUsers(); 
            dgvUsers.DataSource = _dtAllUsers;
            cbFilterBy.SelectedIndex = 0; 
            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 110;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 350;

                dgvUsers.Columns[3].HeaderText = "UserName";
                dgvUsers.Columns[3].Width = 120;

               
                if (dgvUsers.Columns.Count > 4)
                {
                    dgvUsers.Columns[4].HeaderText = "Is Active";
                    dgvUsers.Columns[4].Width = 100;
                }
            }
        }

        private void ApplyCleanGridViewStyle()
        {
            
            dgvUsers.EnableHeadersVisualStyles = true;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.Fixed3D;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvUsers.GridColor = Color.FromArgb(224, 224, 224);
            dgvUsers.AllowUserToAddRows = false;

           
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);

            
            dgvUsers.RowTemplate.Height = 40;
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = Color.Black;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvUsers.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

          
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.AllowUserToResizeColumns = true;
            dgvUsers.ScrollBars = ScrollBars.Both;
        }    

        private void _LoadPersonsInfo()
        {

           _dtAllUsers = clsUser.GetAllUsers();
            if (_dtAllUsers != null && _dtAllUsers.Rows.Count > 0)
            {
                _Records = _dtAllUsers.Rows.Count;
                lblRecords.Text = "# Records : " + _Records;

                dgvUsers.RowTemplate.Height = 35;
                dgvUsers.DataSource = _dtAllUsers;
            }
            else
            {
                _Records = 0;
                lblRecords.Text = "# Records : 0";
                dgvUsers.DataSource = null;

                MessageBox.Show("No User found or an error occurred.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
         
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                txtFilterValue.Visible = false;
                cbFilterIsActive.Visible = true;
                cbFilterIsActive.Focus();
                cbFilterIsActive.SelectedIndex = 0;

            }
            else
            {
                txtFilterValue.Visible = (cbFilterBy.Text != "None");
                cbFilterIsActive.Visible = false;

                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

             
        }

        private void cbFilterIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {

            string FilterColumn = "IsActive";
            string FilterValue = cbFilterIsActive.Text;

            if (FilterValue == "All")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
            }
            else
            {
               
                int Val = (FilterValue == "Yes") ? 1 : 0; 

                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, Val);
            }
            lblRecords.Text = "# Records : " + dgvUsers.Rows.Count.ToString();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            string FilterColumn = "";
            switch(cbFilterBy.Text)
            {

                case "User ID":
                    FilterColumn = "User ID";
                    break;

                case "UserName":
                    FilterColumn = "UserName";

                    break;
                case "Person ID":
                    FilterColumn = "Person ID";
                    break;

                case "Full Name":
                    FilterColumn = "Full Name";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblRecords.Text = "# Records : " + dgvUsers.Rows.Count.ToString();
                return;
            }

            if (FilterColumn != "Full Name" && FilterColumn != "UserName")
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text);

            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text);

            lblRecords.Text = "# Records : " + dgvUsers.Rows.Count.ToString();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmShowPersonInfo frm = new FrmShowPersonInfo((int)dgvUsers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddUpdateUser frm = new FrmAddUpdateUser();
            frm.ShowDialog();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddUpdateUser frm = new FrmAddUpdateUser((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            FrmListUsers_Load(null, null);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            if (clsUser.DeleteUser(UserID))
            {
                MessageBox.Show("User has been deleted Successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FrmListUsers_Load(null, null);
            }
            else 
                MessageBox.Show("User is not deleted!", "Falid", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void ChangePassword_Click(object sender, EventArgs e)
        {
            FrmChangePassword frm = new FrmChangePassword((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSendToEmail frm = new FrmSendToEmail((int)dgvUsers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
        }

        private void dgvUsers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvUsers.ClearSelection();

                dgvUsers.Rows[e.RowIndex].Selected = true;

                dgvUsers.CurrentCell = dgvUsers.Rows[e.RowIndex].Cells[0];
            }
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            FrmAddUpdateUser frm = new FrmAddUpdateUser();
            frm.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
