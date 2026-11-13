using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsCountry
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string FlagPath { get; set; }
        
        public clsCountry()
        {
            CountryID = -1;
            CountryName = "";
            CountryCode = "";
            FlagPath = "";
        }

        public clsCountry(int CountryID, string CountryName, string CountryCode, string FlagPath)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
            this.CountryCode = CountryCode;
            this.FlagPath = FlagPath;
        }

        public static clsCountry Find(int CountryID)
        {

           string CountryName = "", CountryCode = "", FlagPath = "";
           if(clsCountryData.GetCountryInfoByID(CountryID, ref CountryName, ref CountryCode, ref FlagPath))
            {
                return new clsCountry(CountryID, CountryName, CountryCode, FlagPath);
            }
            else
            {
                return null;
            }
        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1;
            string CountryCode = "", FlagPath = "";
            if (clsCountryData.GetCountryInfoByName(CountryName, ref CountryID, ref CountryCode, ref FlagPath))
            {
                return new clsCountry(CountryID, CountryName, CountryCode, FlagPath);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }
    }
}
