using System;
using DataAccessLayer;
using System.Data;

namespace BussinseLayer
{
    public class clsLicenseClass
    {

        public enum enMode { AddMode, UpdateMode }
        public enMode Mode { get; private set; }


        public int LicenseClassID { set; get; }
        public string ClassName { set; get; }
        public string ClassDescription { set; get; }
        public int MinimiumAllowedAge { set; get; }
        public int DefaultValidityLength { set; get; }
        public decimal ClassFees { set; get; }
    
        public clsLicenseClass()
        {
            this.LicenseClassID = -1;
            this.ClassName = string.Empty;
            this.ClassDescription = string.Empty;
            this.MinimiumAllowedAge = -1;
            this.DefaultValidityLength = -1;
            this.ClassFees = 0;
            Mode = enMode.AddMode;
        }

        private clsLicenseClass(int LicenseClassID, string ClassName, string ClassDescription,
            short MinimiumAllowedAge, short DefaultValidityLength, decimal ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimiumAllowedAge = MinimiumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
            Mode = enMode.UpdateMode;
        }

        private bool _AddNewLicenseClass()
        {
            LicenseClassID = clsLicenseClassData.AddNewLicenseClass(ClassName, ClassDescription, Convert.ToInt16(MinimiumAllowedAge),
                Convert.ToInt16(DefaultValidityLength), ClassFees);

            return LicenseClassID != -1;
        }

        private bool _UpdateLicenseClass()
        {
            return clsLicenseClassData.UpdateLicenseClass(LicenseClassID, ClassName, ClassDescription,
                Convert.ToInt16(MinimiumAllowedAge), Convert.ToInt16(DefaultValidityLength), ClassFees);
        }

        public bool Save()
        {
            if (Mode == enMode.AddMode)
            {
                if (!_AddNewLicenseClass())
                    return false;

                Mode = enMode.UpdateMode;
                return true;
            }

            return _UpdateLicenseClass();
        }

        public bool Delete()
        {
            return LicenseClassID != -1 && clsLicenseClassData.DeleteLicenseClass(LicenseClassID);
        }

        static public DataTable GetAllLicenseClass()
        {
            return clsLicenseClassData.GetAllLicenseClass();
        }

        static public clsLicenseClass Find(int LicenseClassID)
        {
            string ClassName = string.Empty, ClassDescription = string.Empty;
            short MinimiumAllowedAge = -1, DefaultValidityLength = -1;
            decimal ClassFees = 0;

            bool IsFound = clsLicenseClassData.GetLicenseClassInfoByID(LicenseClassID, ref ClassName, ref ClassDescription, ref MinimiumAllowedAge, ref DefaultValidityLength, ref ClassFees);

            if (IsFound)
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription,MinimiumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;
        }

        static public clsLicenseClass Find(string  ClassName)
        {
            int LicenseClassID = -1; string ClassDescription = string.Empty;
            short MinimiumAllowedAge = -1, DefaultValidityLength = -1;
            decimal ClassFees = 0;

            bool IsFound = clsLicenseClassData.GetLicenseClassInfoByClassName(ClassName, ref LicenseClassID, ref ClassDescription, ref MinimiumAllowedAge, ref DefaultValidityLength, ref ClassFees);

            if (IsFound)
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription,MinimiumAllowedAge, DefaultValidityLength, ClassFees);
            else
                return null;
        }

    }
}


