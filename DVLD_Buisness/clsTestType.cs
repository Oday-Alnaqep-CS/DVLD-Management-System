using DVLD_DataAccess;
using System.Data;

namespace DVLD_Buisness
{
    public class clsTestType
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enum enTestType { Vision = 1, Written = 2, Street = 3 }
        public enMode Mode = enMode.AddNew;

        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Fees { get; set; }

        public clsTestType()
        {
            ID = -1;
            Title = "";
            Description = "";
            Fees = 0;
        }

        private clsTestType(int ID, string Title, string Description, decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
            Mode = enMode.Update;
        }

        private bool _AddNewTestType()
        {
            ID = clsTestTypesData.AddNewTestType(Title, Description, Fees);
            return ID != -1;
        }

        private bool _UpdateTestType()
        {
            return clsTestTypesData.UpdateTestType(ID, Title, Description, Fees);
        }

        public bool Save()
        {
            if (Mode == enMode.AddNew)
            {
                if (!_AddNewTestType())
                    return false;

                Mode = enMode.Update;
                return true;
            }

            return _UpdateTestType();
        }

        public static clsTestType Find(int ID)
        {
            string Title = "";
            string Description = "";
            decimal Fees = 0;

            bool IsFound = clsTestTypesData.GetTestTypeInfoByID(
                ID, ref Title, ref Description, ref Fees);

            return IsFound ? new clsTestType(ID, Title, Description, Fees) : null;
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }
    }
}
