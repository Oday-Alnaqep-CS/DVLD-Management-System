using BussinseLayer;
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
    public partial class FrmListDrivers : Form
    {

        private static DataTable _dtAllDrivers;

        private clsLicense License;

        public FrmListDrivers()
        {
            InitializeComponent();
        }

        private void FrmListDrivers_Load(object sender, EventArgs e)
        {

            ApplyCleanGridViewStyle();
            cbFilterBy.SelectedIndex = 0;
            _dtAllDrivers = clsDriver.GetAllDrivers();
            dgvDrivers.DataSource = _dtAllDrivers;
            lblRecords.Text = "#Records : " + dgvDrivers.Rows.Count.ToString();


            if (dgvDrivers.Rows.Count > 0)
            {
                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[0].Width = 100;

                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[1].Width = 120;

                dgvDrivers.Columns[2].HeaderText = "National No";
                dgvDrivers.Columns[2].Width = 130;

                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[3].Width = 300;

                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[4].Width = 150;

                dgvDrivers.Columns[5].HeaderText = "Active License";
                dgvDrivers.Columns[5].Width = 150;
            }


        }

        private void ApplyCleanGridViewStyle()
        {

            dgvDrivers.EnableHeadersVisualStyles = true;
            dgvDrivers.BackgroundColor = Color.White;
            dgvDrivers.BorderStyle = BorderStyle.Fixed3D;
            dgvDrivers.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvDrivers.GridColor = Color.FromArgb(224, 224, 224);
            dgvDrivers.AllowUserToAddRows = false;
                
                
            dgvDrivers.ColumnHeadersHeight = 40;
            dgvDrivers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDrivers.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvDrivers.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvDrivers.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
                
                
            dgvDrivers.RowTemplate.Height = 30;
            dgvDrivers.DefaultCellStyle.BackColor = Color.White;
            dgvDrivers.DefaultCellStyle.ForeColor = Color.Black;
            dgvDrivers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvDrivers.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvDrivers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvDrivers.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                
                
            dgvDrivers.RowHeadersVisible = false;
            dgvDrivers.AllowUserToResizeRows = false;
            dgvDrivers.AllowUserToResizeColumns = true;
            dgvDrivers.ScrollBars = ScrollBars.Both;
        }

        private void dgvDrivers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvDrivers.ClearSelection();

                dgvDrivers.Rows[e.RowIndex].Selected = true;

                dgvDrivers.CurrentCell = dgvDrivers.Rows[e.RowIndex].Cells[0];
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFilter.Visible = (cbFilterBy.Text != "None");
            tbFilter.Clear();
            tbFilter.Focus();
        }

        private void tbFilter_TextChanged(object sender, EventArgs e)
        {
            string columnFilter = string.Empty;

            switch (cbFilterBy.Text)
            {
                case "Driver ID":
                    columnFilter = "DriverID";
                    break;

                case "Person ID":
                    columnFilter = "PersonID";
                    break;

                case "Full Name":
                    columnFilter = "FullName";
                    break;

                case "National No":
                    columnFilter = "NationalNo";
                    break;

                default:
                    columnFilter = "None";
                    break;
            }

            string filterText = tbFilter.Text.Trim();

            if (string.IsNullOrEmpty(filterText) || columnFilter == "None" || _dtAllDrivers == null)
            {
                if (_dtAllDrivers != null)
                    _dtAllDrivers.DefaultView.RowFilter = "";

                lblRecords.Text = "# Records : " + dgvDrivers.Rows.Count.ToString();
                return;
            }

            if (columnFilter == "DriverID" || columnFilter == "PersonID")
            {
                if (!int.TryParse(filterText, out int idValue))
                {
                    _dtAllDrivers.DefaultView.RowFilter = "1 = 0";
                    lblRecords.Text = "# Records : " + dgvDrivers.Rows.Count.ToString();
                    return;
                }

                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", columnFilter, idValue);
            }
            else
            {
                string safeText = filterText.Replace("'", "''");
                _dtAllDrivers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", columnFilter, safeText);
            }

            lblRecords.Text = "#Records : " + dgvDrivers.Rows.Count.ToString();

        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow == null ||
                dgvDrivers.CurrentRow.Cells["PersonID"].Value == null ||
                dgvDrivers.CurrentRow.Cells["PersonID"].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid driver first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dgvDrivers.CurrentRow.Cells["PersonID"].Value.ToString(), out int personId))
            {
                MessageBox.Show("Invalid Person ID.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form frm = new FrmShowPersonInfo(personId);
            frm.ShowDialog();
        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (dgvDrivers.CurrentRow == null ||
                dgvDrivers.CurrentRow.Cells["PersonID"].Value == null ||
                dgvDrivers.CurrentRow.Cells["PersonID"].Value == DBNull.Value ||
                dgvDrivers.CurrentRow.Cells["DriverID"].Value == null ||
                dgvDrivers.CurrentRow.Cells["DriverID"].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid driver first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dgvDrivers.CurrentRow.Cells["PersonID"].Value.ToString(), out int personId))
            {
                MessageBox.Show("Invalid Person ID.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dgvDrivers.CurrentRow.Cells["DriverID"].Value.ToString(), out int driverId))
            {
                MessageBox.Show("Invalid Driver ID.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            const int ordinaryLicenseClassID = 3;

            int localLicenseID = clsLicense.GetActiveLicenseIDByPersonID(personId, ordinaryLicenseClassID);
            if (localLicenseID == -1)
            {
                MessageBox.Show(
                    "An International driving license can not be issued. Please ensure that the driver has an active ordinary local license.",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            Form frm = new FrmAddInternationalLicenseApplicaiton(localLicenseID);
            frm.ShowDialog();
        }

        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (dgvDrivers.CurrentRow == null ||
                dgvDrivers.CurrentRow.Cells["PersonID"].Value == null ||
                dgvDrivers.CurrentRow.Cells["PersonID"].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid driver first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(dgvDrivers.CurrentRow.Cells["PersonID"].Value.ToString(), out int personId))
            {
                MessageBox.Show("Invalid Person ID.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form frm = new FrmShowPersonLicenseHistory(personId);
            frm.ShowDialog();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
