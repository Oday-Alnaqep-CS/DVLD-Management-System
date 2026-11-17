using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsApplicationType
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ID { set; get; }
        public string Title { set; get; }
        public decimal Fees { set; get; }

        public clsApplicationType()
        {
            this.ID = -1;
            this.Title = "";
            this.Fees = 0;
            Mode = enMode.AddNew;
        }

        public clsApplicationType(int ID , string Title,decimal Fees)
        {
            this.ID = ID;
            this.Title = Title;
            this.Fees = Fees;
            Mode = enMode.Update;
        }

        private bool _AddNewApplicationType()
        {
            this.ID = clsApplicationTypeData.AddNewApplicationType(this.Title, this.Fees);
            return (this.ID != -1);
        }

        private bool _UpdateApplicationType()
        {
            return clsApplicationTypeData.UpdateApplicationType(this.ID, this.Title, this.Fees);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewApplicationType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateApplicationType();

                default:
                    return false;

            }
        }

        public static clsApplicationType Find(int ID)
        {
            string ApplicationTypeTitle = "";
            decimal ApplicationTypeFees = 0;
            bool IsFound = clsApplicationTypeData.GetApplicationTypeInfoByID(ID, ref ApplicationTypeTitle, ref ApplicationTypeFees);
            if (IsFound)
                return new clsApplicationType(ID, ApplicationTypeTitle, ApplicationTypeFees);
            else
                return null;

        }

        public static DataTable GetAllAplicationType()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }
    }
}
