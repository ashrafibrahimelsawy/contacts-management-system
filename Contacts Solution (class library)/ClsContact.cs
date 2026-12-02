using dataaccess;
using System;
using System.Data;
using System.Diagnostics.Tracing;
using System.Net;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Policy;

namespace BuisniesLayer
{

    enum enmode {Addnew=1,Update=2};
    public class ClsContact
    {
       public ClsContact() {

            this.id = -1;
            FirstName = "";
            Lastname = "";
            Email = "";
            Phone = "";
            Address = "";
            countryid = -1;
            DateOfBirth = DateTime.Now;
            imagepath = "";
            mode= enmode.Addnew;
        }
       private ClsContact(int ID,string firstname,string lastname,string email,string phone, string imagePath,int countryid,DateTime dateOfbirth, string address){
           
            this.id = ID;
            this.FirstName = firstname;
            this.Lastname = lastname;
            this.Email=email;
            this.Phone = phone;
            this.Address = address;
            this.countryid = countryid;
            this.DateOfBirth = dateOfbirth;
            this.imagepath = imagePath;
            mode = enmode.Update;

        }
       public int id {  get; set; }
       public string FirstName { get; set; }
       public bool save { get; set; }
       public string Lastname { get; set; }
       public string Email { get; set; }
       public string Phone { get; set; }
       public string Address { get; set; }
       public string imagepath { get; set; }
       public int countryid { get; set; }
       public DateTime DateOfBirth { get; set; }
        enmode mode;
       public static ClsContact FindContactById(int id)
        {
            string firstname = "", Lastname = "", Email = "", Address = "", Phone = "", imagepath = ""; int countryid =-1;
            DateTime dateOfBirth = DateTime.Now;
            if (ClsContactDataAccess.GetContactinfoByid(id, ref firstname, ref Lastname, ref Email, ref Phone, ref Address, ref dateOfBirth, ref countryid, ref imagepath))
            {
                return new ClsContact(id,firstname, Lastname, Email, Phone, imagepath, countryid, dateOfBirth, Address);

            }
            else
            {
                return null;
            }


        }
       
        private bool AddNew()
        {
           this.id = ClsContactDataAccess.Insert(this.FirstName, this.Lastname, this.Email, this.Phone, this.Address, this.DateOfBirth, this.countryid, this.imagepath);
            return (id != -1);
        }
        private bool update()
        {

            return ClsContactDataAccess.Update(this.id,this.FirstName,this.Lastname,this.Email,this.Phone,this.Address,this.DateOfBirth,this.countryid,this.imagepath);
        }
       public bool Save()
        {
            switch (this.mode) 
            {    
                case enmode.Addnew:
                    if (AddNew())
                    {
                        this.mode = enmode.Update;
                        return true;
                    }
                    else
                    { return false; }    
                case enmode.Update:
                    return update();

                default:
                    return false;       
            }
            
        }
        public static bool Delete(int id)
        {

         return ClsContactDataAccess.DeleteById(id);

             
        }
        public static DataTable listContacts()
        {
           return ClsContactDataAccess.listContacts();
        }
        public static bool IsContactExist(int id)
        {
            return ClsContactDataAccess.IsContactExist(id);
        }
    }
}
