using System;
using System.Collections.Generic;
using System.Data;
using dataaccess;

namespace Contacts_Solution__class_library_
{
    public class ClsCountries
    {

        public int countryId { get; set; }
        public string countryName { get; set; }
        enmode mode { get; set; }
        public string code { get; set; }
        public string PhoneCode { get; set; }


        enum enmode {Addnew =0,update =1}
        public ClsCountries() {
            countryId = -1;
            countryName = "";
            mode = enmode.Addnew;
        }
        public ClsCountries(int countryId, string countryName,string code,string Phonecode)
        {
            this.countryId = countryId;
            this.countryName = countryName;
            this.code = code;
            this.PhoneCode = Phonecode;
            mode = enmode.update;
        }
        public static ClsCountries FindCountryByID(int id)
        {
            string CountryName = "",code="",PhoneCode="";

            if (CountriesDbAcess.FindCountryByID(ref id, ref CountryName,ref code,ref PhoneCode))
            {
                return new ClsCountries(id, CountryName, code, PhoneCode);

            }
            return null;
        }
           public static ClsCountries FindCountryByName(string name)
         {
             int id = -1;
            string code = "", Phonecode = "";
             if (CountriesDbAcess.FindCountryByName(ref id, ref name, ref  code ,ref  Phonecode))
             {
                 return new ClsCountries(id, name,code,Phonecode);

             }
             return null;
         }
       
        public bool AddCountry()
        {
            this.countryId = CountriesDbAcess.AddCountry(this.countryName,this.code,this.PhoneCode);
            return (this.countryId != -1);
        }
        public bool Update()
        {
          return  CountriesDbAcess.Update(this.countryId, this.countryName, this.code,this.PhoneCode);
        }
        public static bool Delete(int id)
        {
            return CountriesDbAcess.Delete(id);
        }
        public static DataTable ListCountries()
        {
            return CountriesDbAcess.ListCountries();
        }
        public static bool Isexist(int id)
        {
           return CountriesDbAcess.Doesexist(id);
        }
        public static bool IsexistByName(string name)
        {
            return CountriesDbAcess.DoesexistByName(name);
        }
        public bool Save()
        {
            switch (mode)
            {
                case enmode.Addnew:
                     if (AddCountry())
                    {
                        this.mode = enmode.update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enmode.update:
                    return Update();
                    

                default: return false;


            }
        }

    }
}
