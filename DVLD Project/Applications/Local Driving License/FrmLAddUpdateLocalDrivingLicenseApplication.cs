using BussinseLayer;
using Course19;
using DVLD_Buisness;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class FrmLAddUpdateLocalDrivingLicenseApplication : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _SelectedPersonID = -1;
        private clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

         private static DataTable _dtLicenseClass = clsLicenseClass.GetAllLicenseClass();

        public FrmLAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public FrmLAddUpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _Mode = enMode.Update;
        }

        private void _FillLicenseClassesInComboBox()
        {
            cbLicenseClasses.DataSource = _dtLicenseClass;
            cbLicenseClasses.DisplayMember = "ClassName";
            cbLicenseClasses.ValueMember = "LicenseClassID";
        }

        private void _ResetDefaultValue()
        {
            _FillLicenseClassesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplication();
                ctrlPersonCardWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;
                btnSave.Enabled = false;

                cbLicenseClasses.SelectedIndex = 2;
                lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees.ToString();
                lblApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
               // lblCreatedByUserID.Text = ClsGlobal.CurrentUser.UserName;
            }
            else
            {
                lblTitel.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void _LoadData()
        {
            ctrlPersonCardWithFilter1.FilterEnabled = false;
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.FindByLocalDrivingLicenseApplicatioID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application with ID " + _LocalDrivingLicenseApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            
            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicatPersonID);
            _SelectedPersonID = _LocalDrivingLicenseApplication.ApplicatPersonID;

            lblDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblApplicationDate.Text = clsFormat.DateToShort(_LocalDrivingLicenseApplication.ApplicationDate);

            
            clsUser CreatedByUser = clsUser.FindUserByUserID(_LocalDrivingLicenseApplication.CreatedByUser);
            lblCreatedByUserID.Text = (CreatedByUser != null) ? CreatedByUser.UserName : ClsGlobal.CurrentUser.UserName;

            lblFees.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
            cbLicenseClasses.SelectedIndex = cbLicenseClasses.FindString(clsLicenseClass.Find(_LocalDrivingLicenseApplication.LicenseClassID).ClassName);
        }

        private void FrmLAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            
            _ResetDefaultValue();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"]; // تأكد من مطابقة اسم الـ TabPage الفعلي
                return;
            }

             
            if (ctrlPersonCardWithFilter1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
            }
            else
            {
                MessageBox.Show("Please Select a Person!", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }
        }

        private bool _IsAgeMatchAllowedAge()
        {
            if (cbLicenseClasses.SelectedValue == null || ctrlPersonCardWithFilter1.SelectedPersonInfo == null)
                return false;

            int SelectedLicenseClassID = Convert.ToInt32(cbLicenseClasses.SelectedValue);
            clsLicenseClass LicenseClass = clsLicenseClass.Find(SelectedLicenseClassID);

            if (LicenseClass == null)
                return false;

            DateTime DateOfBirth = ctrlPersonCardWithFilter1.SelectedPersonInfo.DateOfBirth;
            int PersonAge = DateTime.Today.Year - DateOfBirth.Year;

            if (DateOfBirth.Date > DateTime.Today.AddYears(-PersonAge))
                PersonAge--;

            return PersonAge >= LicenseClass.MinimiumAllowedAge;
        }

      
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            if (!_IsAgeMatchAllowedAge())
            {
                MessageBox.Show("Person's age does not meet the minimum allowed age for this license class.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int LicenseClassID = Convert.ToInt32(cbLicenseClasses.SelectedValue);

 
            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplication.enApplicationType.NewDrivingLicense, LicenseClassID);

            if (ActiveApplicationID != -1 && ActiveApplicationID != _LocalDrivingLicenseApplication.ApplicationID)
            {
                MessageBox.Show("Choose another license class, the selected Person already has an active application for the selected class with ID = " + ActiveApplicationID, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClasses.Focus();
                return;
            }

            int LicenseClass = Convert.ToInt32(cbLicenseClasses.SelectedValue);
            int ActiveApplication = clsApplication.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplication.enApplicationType.NewDrivingLicense, LicenseClass);

            if (ActiveApplication != -1)
            {
                MessageBox.Show("Choose another license class ,the selected Person Already have an active application for the selected class with id=" + ctrlPersonCardWithFilter1.PersonID, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClasses.Focus();
                return;
            }

            //if (clsLicense.IsLicenseExistByPersonID(_SelectedPersonID, LicenseClass))
            //{
            //    MessageBox.Show("Person Already have a License with the same applied driving class,choose diffrent driving class.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    cbLicenseClass.Focus();
            //    return;
            //}



            //if (clsLicenseClass.Find(LicenseClassID))
            //{
            //    MessageBox.Show("Person already has a license with the same applied driving class, Choose different driving class.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            _LocalDrivingLicenseApplication.ApplicatPersonID = ctrlPersonCardWithFilter1.PersonID;
            _LocalDrivingLicenseApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense;
            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;
            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;

            if (_Mode == enMode.AddNew)
            {
                _LocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
                _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
                _LocalDrivingLicenseApplication.CreatedByUser = ClsGlobal.CurrentUser.UserID;
                _LocalDrivingLicenseApplication.PaidFees = Convert.ToDecimal(lblFees.Text.Trim());
            }

            if (_LocalDrivingLicenseApplication.Save())
            {
                lblDrivingLicenseApplicationID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                lblTitel.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected_1(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void FrmLAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }
    }
}