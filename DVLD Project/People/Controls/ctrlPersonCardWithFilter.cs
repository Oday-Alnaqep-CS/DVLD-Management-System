using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using TheArtOfDevHtmlRenderer.Adapters;

namespace DVLD_Project
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        // Define a custom event to notify subscribers when a person is selected
        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> Handeler = OnPersonSelected;
            if (Handeler != null)
            {
                Handeler(PersonID); // Raise the event with the parameter.
            }

            //    if (PersonID <= 0)
            //        return;
            //    OnPersonSelected?.Invoke(PersonID);

        }

        // Property to control the visibility of the Add Person button
        private bool _ShowAddPerson = true;
        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }
            set { _ShowAddPerson = value; btnAddPerson.Visible = _ShowAddPerson; }
        }

        // Property to enable or disable filtering controls
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set { _FilterEnabled = value; cbFilterBy.Enabled = _FilterEnabled; }
        }

        public void SetEnabled()
        {
            txtFilterValue.Visible = false;
            btnAddPerson.Visible = false;
            btnFind.Visible = false;
        }
        public int _PersonID = -1;

        // Expose PersonID from the underlying person card control
        public int PersonID
        {
            get { return ctrlPersonCard1.PersonID; }
        }

        // Expose SelectedPersonInfo object
        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard1.SelectedPersonInfo; }
        }

        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();

        }

        // Load person info programmatically using ID
        public void LoadPersonInfo(int PersonID)
        {
            SetEnabled();
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = PersonID.ToString();
            FindNow();
        }

        // Core search logic based on selected filter type (Person ID or National No)
        public void FindNow()
        {
            string Choice = cbFilterBy.Text;
            switch (Choice)
            {
                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilterValue.Text));
                    break;

                case "National No":
                    ctrlPersonCard1.LoadPersonInfo(txtFilterValue.Text);
                    break;

                default:
                    break;
            }

            //we still have condition 
            if (OnPersonSelected != null && FilterEnabled)
                // To give the user the PersonID that called event OnPersonSelected and notify them
                OnPersonSelected(ctrlPersonCard1.PersonID);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void ctrlPersonCard1_Load(object sender, EventArgs e)
        {
        }

        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            // Validate input fields before executing search
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FindNow();
        }

        private void txtFilterValue_Validating(object sender, CancelEventArgs e)
        {
            // Ensure the search text box is not empty
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        private void btnAddPerson_Click_1(object sender, EventArgs e)
        {
            // Open Add New Person form and subscribe to DataBack event
            FrmAddUpdatePerson frm = new FrmAddUpdatePerson();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }

        // Handle data returned from the Add Person form
        public void DataBackEvent(object sender, int PersonID)
        {
           
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);

            if (OnPersonSelected != null)
            {
                PersonSelected(PersonID);
            }
        }

        // Focus on the filter text box programmatically
        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Trigger find on Enter key press
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnFind.PerformClick();
            }

            // Restrict input to digits only if filtering by Person ID
            if (cbFilterBy.Text == "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}