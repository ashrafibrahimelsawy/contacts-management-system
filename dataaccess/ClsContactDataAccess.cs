using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace dataaccess
{
    
    public class ClsContactDataAccess
    {
        public static int Insert(string firstname, string lastname, string email, string phone, string address, DateTime dateofbirth, int countryid, string imagepath)
        {
            int contactid = -1;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"
            INSERT INTO Contacts
            (FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryId, ImagePath)
            VALUES
            (@firstname,@lastname,@email,@phone,@address,@dateofbirth,@countryid,@imagepath);
            SELECT SCOPE_IDENTITY();";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@firstname", firstname);
            cmd.Parameters.AddWithValue("@lastname", lastname);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@dateofbirth", dateofbirth);
            cmd.Parameters.AddWithValue("@countryid", countryid);
            if (imagepath != "") { 
                cmd.Parameters.AddWithValue("@imagepath", imagepath);
            }
            else { 
                cmd.Parameters.AddWithValue("@imagepath", DBNull.Value);
            }

            try
            {
                Myconnection.Open();
                object result = cmd.ExecuteScalar();
                
                if (result != null && int.TryParse(result.ToString(), out int insertedid)) {

                    contactid = insertedid;
                
                }
            }
            catch (Exception ex)
            {
                
            }
            finally
            {
                Myconnection.Close();
            }
            return contactid;


        }
        public static bool Update(int id, string firstname, string lastname, string email, string phone, string address, DateTime dateofbirth, int countryid, string imagepath) 
        {
            bool IsUpdated = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"
           UPDATE Contacts
            SET
                FirstName   = @FirstName,
                LastName    = @LastName,
                Email       = @Email,
                Phone       = @Phone,
                Address     = @Address,
                DateOfBirth = @DateOfBirth,
                CountryID   = @CountryID,
                ImagePath   = @ImagePath
            WHERE ContactID = @ContactID;
            ;";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@ContactID", id);
            cmd.Parameters.AddWithValue("@FirstName", firstname);
            cmd.Parameters.AddWithValue("@LastName", lastname);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@DateOfBirth", dateofbirth);
            cmd.Parameters.AddWithValue("@CountryID", countryid);
            if (imagepath != "")
            {
                cmd.Parameters.AddWithValue("@ImagePath", imagepath);
            }
            else
            {
                cmd.Parameters.AddWithValue("@imagepath", DBNull.Value);
            }

            try
            {
                Myconnection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    IsUpdated = true;
                }
                
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Myconnection.Close();
            }
            return IsUpdated;

        }
        public static bool DeleteById(int id)
        {
            bool isDeleted = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"
           Delete from Contacts
            WHERE ContactID = @ContactID;
            ;";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@ContactID", id);

            try
            {
            Myconnection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0) {
                    isDeleted = true;
                }
            }
            catch (Exception ex)
            {
            }
            finally {  Myconnection.Close(); }
            return isDeleted;
        }
        public static bool GetContactinfoByid(int id, ref string firstname,ref string lastname, ref string email, ref string phone,ref string adress,  ref DateTime dateofbirth,ref int countryid, ref string imagepath)
        {
            bool isFound = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = "Select * From contacts where contactId= @id";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@id", id);

            Myconnection.Open();
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    firstname = (string)reader["FirstName"];
                    lastname = (string)reader["LastName"];
                    email = (string)reader["Email"];
                    phone = (string)reader["Phone"];
                    adress = (string)reader["Address"];
                    dateofbirth = (DateTime)reader["DateOfBirth"];
                    countryid = (int)reader["CountryID"];
                   imagepath = reader["ImagePath"] as string ?? "no image path";
                   //  imagepath = reader["ImagePath"] != DBNull.Value ? reader["ImagePath"].ToString() : "null"; 
                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                isFound = false;
            }
            finally
            {
                Myconnection.Close();
            }
            return isFound;
        }
        public static DataTable listContacts() {
            DataTable dt = new DataTable();
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"select * from contacts";
            SqlCommand cmd = new SqlCommand(query, Myconnection);

            try
            {
                Myconnection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex)
            {
            }
            finally
            {

                Myconnection.Close();
            }
            return dt;
        }
        public static bool IsContactExist(int id)
        {
            bool exists = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"select A=1 from contacts where contactid = @id";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                Myconnection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    exists = true;
                }

            }
            catch (Exception ex)
            {
            }
            finally { Myconnection.Close(); }




            return exists;
        }
    }
}
