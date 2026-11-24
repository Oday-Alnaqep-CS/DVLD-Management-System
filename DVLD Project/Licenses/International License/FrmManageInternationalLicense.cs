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
    public partial class FrmManageInternationalLicense : Form
    {

        private static DataTable _dtInternationalLicense;

        private void _RefreshData()
        {
            _dtInternationalLicense = clsInternationalLicense.GetAllInternationalLicenses();
            dgvInternationalDrivingLicenseApplications.DataSource = _dtInternationalLicense;
            lblRecords.Text = "#Records : " + dgvInternationalDrivingLicenseApplications.Rows.Count.ToString();
        }

        public FrmManageInternationalLicense()
        {
            InitializeComponent();
        }

        private void _ApplyCleanGridViewStyle()
        {

            dgvInternationalDrivingLicenseApplications.EnableHeadersVisualStyles = true;
            dgvInternationalDrivingLicenseApplications.BackgroundColor = Color.White;
            dgvInternationalDrivingLicenseApplications.BorderStyle = BorderStyle.Fixed3D;
            dgvInternationalDrivingLicenseApplications.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvInternationalDrivingLicenseApplications.GridColor = Color.FromArgb(224, 224, 224);
            dgvInternationalDrivingLicenseApplications.AllowUserToAddRows = false;


            dgvInternationalDrivingLicenseApplications.ColumnHeadersHeight = 30;
            dgvInternationalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvInternationalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvInternationalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle.Font = new Font("Georgia", 11F, FontStyle.Bold);
            dgvInternationalDrivingLicenseApplications.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);


            dgvInternationalDrivingLicenseApplications.RowTemplate.Height = 20;
            dgvInternationalDrivingLicenseApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInternationalDrivingLicenseApplications.DefaultCellStyle.BackColor = Color.White;
            dgvInternationalDrivingLicenseApplications.DefaultCellStyle.ForeColor = Color.Black;
            dgvInternationalDrivingLicenseApplications.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
            dgvInternationalDrivingLicenseApplications.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvInternationalDrivingLicenseApplications.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dgvInternationalDrivingLicenseApplications.DefaultCellStyle.WrapMode = DataGridViewTriState.False;


            dgvInternationalDrivingLicenseApplications.RowHeadersVisible = false;
            dgvInternationalDrivingLicenseApplications.AllowUserToResizeRows = false;
            dgvInternationalDrivingLicenseApplications.AllowUserToResizeColumns = true;
            dgvInternationalDrivingLicenseApplications.ScrollBars = ScrollBars.Both;
        }


        private void FrmManageInternationalLicense_Load(object sender, EventArgs e)
        {
            _ApplyCleanGridViewStyle();

            _dtInternationalLicense = clsInternationalLicense.GetAllInternationalLicenses();
            if (_dtInternationalLicense == null)
            {
                MessageBox.Show("no license" + _dtInternationalLicense);
            }
            
            cbFilterBy.SelectedIndex = 0;

            dgvInternationalDrivingLicenseApplications.DataSource = _dtInternationalLicense;
            if (dgvInternationalDrivingLicenseApplications.Rows.Count > 0)
            {
                dgvInternationalDrivingLicenseApplications.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalDrivingLicenseApplications.Columns[0].Width = 120;

                dgvInternationalDrivingLicenseApplications.Columns[1].HeaderText = "Application ID";
                dgvInternationalDrivingLicenseApplications.Columns[1].Width = 130;

                dgvInternationalDrivingLicenseApplications.Columns[2].HeaderText = "Driver ID";
                dgvInternationalDrivingLicenseApplications.Columns[2].Width = 130;

                dgvInternationalDrivingLicenseApplications.Columns[3].HeaderText = "License ID";
                dgvInternationalDrivingLicenseApplications.Columns[3].Width = 130;

                dgvInternationalDrivingLicenseApplications.Columns[4].HeaderText = "Issue Date";
                dgvInternationalDrivingLicenseApplications.Columns[4].Width = 270;

                dgvInternationalDrivingLicenseApplications.Columns[5].HeaderText = "Expiration Date";
                dgvInternationalDrivingLicenseApplications.Columns[5].Width = 250;

                dgvInternationalDrivingLicenseApplications.Columns[6].HeaderText = "Is Active";
                dgvInternationalDrivingLicenseApplications.Columns[6].Width = 125;
            }
            lblRecords.Text = "#Records : " + dgvInternationalDrivingLicenseApplications.Rows.Count.ToString();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            Form frm = new FrmAddInternationalLicenseApplicaiton();
            frm.ShowDialog();
            FrmManageInternationalLicense_Load(null, null);
            _RefreshData();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInternationalDrivingLicenseApplications.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object rawValue = dgvInternationalDrivingLicenseApplications.CurrentRow.Cells[3].Value;
            if (rawValue == null || rawValue == DBNull.Value || !int.TryParse(rawValue.ToString(), out int licenseId))
            {
                MessageBox.Show("Invalid license ID in the selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsLicense license = clsLicense.Find(licenseId);
            if (license == null || license.DriverInfo == null)
            {
                MessageBox.Show("Associated license or driver information was not found.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form frm = new FrmShowPersonInfo(license.DriverInfo.PersonID);
            frm.ShowDialog();

        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new FrmShowInternationalDrivingLicenseInfo((int)dgvInternationalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInternationalDrivingLicenseApplications.CurrentRow == null)
            {
                MessageBox.Show("Please select a row first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object rawValue = dgvInternationalDrivingLicenseApplications.CurrentRow.Cells[3].Value;
            if (rawValue == null || rawValue == DBNull.Value || !int.TryParse(rawValue.ToString(), out int licenseId))
            {
                MessageBox.Show("Invalid license ID in the selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsLicense license = clsLicense.Find(licenseId);
            if (license == null || license.DriverInfo == null)
            {
                MessageBox.Show("Associated license or driver information was not found.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm whether FrmShowPersonLicenseHistory expects PersonID or DriverID
            Form frm = new FrmShowPersonLicenseHistory(license.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string ColumnFilter = string.Empty;
            switch (cbFilterBy.Text.Trim())
            {
                case "International License ID":
                    ColumnFilter = "InternationalLicenseID";
                    break;

                case "Application ID":
                    ColumnFilter = "ApplicationID";
                    break;

                case "Driver ID":
                    ColumnFilter = "DriverID";
                    break;

                case "Local License ID":
                    ColumnFilter = "IssuedUsingLocalLicenseID";
                    break;
            }
            if (txtFilter.Text.Trim() == "")
            {
                _dtInternationalLicense.DefaultView.RowFilter = "";
                return;
            }

            _dtInternationalLicense.DefaultView.RowFilter = $"{ColumnFilter} ={txtFilter.Text.Trim()}";
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilterBy.Text.Trim() != "None" && cbFilterBy.Text.Trim() != "Is Active");

            cbStatus.Visible = (cbFilterBy.Text.Trim() == "Is Active");

            txtFilter.Clear();
            txtFilter.Focus();
            cbStatus.SelectedIndex = 0;
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbStatus.Text.Trim())
            {
                case "Yes":
                    _dtInternationalLicense.DefaultView.RowFilter = $"IsActive=1";
                    break;

                case "No":
                    _dtInternationalLicense.DefaultView.RowFilter = $"IsActive=0";
                    break;
            }
            if (cbStatus.Text.Trim() == "All")
                _dtInternationalLicense.DefaultView.RowFilter = "";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvInternationalDrivingLicenseApplications_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvInternationalDrivingLicenseApplications.ClearSelection();

                dgvInternationalDrivingLicenseApplications.Rows[e.RowIndex].Selected = true;

                dgvInternationalDrivingLicenseApplications.CurrentCell = dgvInternationalDrivingLicenseApplications.Rows[e.RowIndex].Cells[0];
            }
        }
    }
}
