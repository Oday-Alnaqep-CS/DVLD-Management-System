using DVLD_DataAccess;
using System;
using System.Data;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsPerson
    {
        public enum enGender { Male = 0, Female = 1 , Unknown = 2};
        public enum enMode { AddNew = 1, Update = 2, Delete = 3, View = 4 };
        public enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
                return FirstName + " " + SecondName + " " + ThirdName + " " + LastName;
            }
        }
        public string NationalID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public enGender PersonGender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
        public clsCountry CountryInfo;



        public clsPerson()
        {
            PersonID = -1;
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            NationalID = "";
            DateOfBirth = DateTime.Now;
            PersonGender = enGender.Male;
            Phone = "";
            Email = "";
            Address = "";
            NationalityCountryID = -1;
            CountryInfo = null;
            ImagePath = "";

            Mode = enMode.AddNew;
        }

        private clsPerson(int PersonID, string FirstName, string SecondName, string ThirdName, string LastName, 
            string NationalID, DateTime DateOfBirth, enGender PersonGender, string Phone, string Email, 
            string Address, int NationalityCountryID, string ImagePath)

        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalID = NationalID;
            this.DateOfBirth = DateOfBirth;
            this.PersonGender = PersonGender;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
            this.NationalityCountryID = NationalityCountryID;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            this.ImagePath = ImagePath;

            Mode = enMode.Update;
        }   

        private bool _AddNewPerson()
        {

             this.PersonID  = clsPersonData.AddNewPerson(this.FirstName, this.SecondName, this.ThirdName,
                this.LastName, this.NationalID, this.DateOfBirth, (byte)this.PersonGender,
                this.Phone, this.Email, this.Address, this.NationalityCountryID, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.SecondName, this.ThirdName,
                this.LastName, this.NationalID, this.DateOfBirth, (byte)this.PersonGender,
                this.Phone, this.Email, this.Address, this.NationalityCountryID, this.ImagePath);
        }

        public static clsPerson Find(int PersonID)
        {

            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", NationalID = "", Phone = "", Email = "", Address = "", ImagePath = "";
            int NationalityCountryID = -1;
            DateTime DateOfBirrth = DateTime.Now;
            byte Gender = 0;

            bool IsFound = clsPersonData.GetPersonByID(PersonID,ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref NationalID, ref DateOfBirrth,
                ref Gender, ref Phone, ref Email, ref Address, ref NationalityCountryID, ref ImagePath);

           
            if (IsFound)
              return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalID, DateOfBirrth,
                    (enGender)Gender, Phone, Email, Address, NationalityCountryID, ImagePath);
            else
                return null;

        }

        public static clsPerson Find(string NationalID)
        {

            string FirstName = "", SecondName = "", ThirdName = "", LastName = "", Phone = "", Email = "", Address = "", ImagePath = "";
            int NationalityCountryID = -1;
            DateTime DateOfBirrth = DateTime.Now;
            byte Gender = 0;
            int PersonID = -1;

            bool IsFound = clsPersonData.GetPersonByNationalNo(NationalID, ref PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                ref DateOfBirrth, ref Gender, ref Phone, ref Email, ref Address, ref NationalityCountryID, ref ImagePath);

            if (IsFound)
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalID, DateOfBirrth,
                    (enGender)Gender, Phone, Email, Address, NationalityCountryID, ImagePath);

            else
                return null;

        }

        public static DataTable GetAllPersons()
        {
            return clsPersonData.GetAllPersons();
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public bool Save()
        {

            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                 case enMode.Update:
                    return _UpdatePerson();

                default:
                    return false;

            }
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }

        public static bool IsPersonExist(string NationalID)
        {
            return clsPersonData.IsPersonExist(NationalID);
        }


    }
}
