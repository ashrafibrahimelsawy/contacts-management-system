using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace dataaccess
{
    public class CountriesDbAcess
    {
        public static bool FindCountryByID(ref int id, ref string countryname,ref string code,ref string Phonecode)
        {
            bool isFound = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = "Select * From Countries where CountryID= @id";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@id", id);

            Myconnection.Open();
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    id = (int)reader["CountryID"];
                    countryname = (string)reader["CountryName"];
                    code = (string)reader["code"];
                    Phonecode = (string)reader["phonecode"];

                }
                else
                {
                    isFound = false;
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                //  Console.WriteLine(ex);
                isFound = false;
            }
            finally
            {
                Myconnection.Close();
            }
            return isFound;
        }
        public static bool FindCountryByName(ref int id, ref string name,ref string code,ref string phonecode)
        {
            bool isFound = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = "Select * From Countries where CountryName= @name";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@name", name);

            Myconnection.Open();
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    id = (int)reader["CountryID"];
                    name = (string)reader["CountryName"];
                    code = (string)reader["code"];
                    phonecode = (string)reader["phonecode"];

                }
                
                reader.Close();
            }
            catch (Exception ex)
            {
                //  Console.WriteLine(ex);
            }
            finally
            {
                Myconnection.Close();
            }
            return isFound;
        }
        public static int AddCountry(string CountryName,string code,string phonecode)
        {
            int countryid = -1;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"Insert into Countries(CountryName,Code,PhoneCode)  values (@CountryName,@code,@Phonecode);
                             SELECT SCOPE_IDENTITY();
                ";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@CountryName", CountryName);
            cmd.Parameters.AddWithValue("@code", code);
            cmd.Parameters.AddWithValue("@Phonecode", phonecode);

            try
            {
                Myconnection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int Id))
                {
                    countryid = Id;
                }
            }
            catch (SqlException ex)
            {

            }
            finally { Myconnection.Close(); }
            return countryid;
        }
        public static bool Update(int id, string countryName, string code,string Phonecode)
        {
            bool isupdated = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"update Countries set CountryName = @countryname ,code = @code ,Phonecode = @Phonecode
              where CountryID = @id  ";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@CountryName", countryName);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@code", code);
            cmd.Parameters.AddWithValue("@Phonecode", Phonecode);

            try
            {
                Myconnection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {

                    isupdated = true;
                }
            }
            catch (SqlException ex) { }
            finally { Myconnection.Close(); }
            return isupdated;

        }
        public static bool Delete(int id)
        {
            bool isDeleted=false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"Delete From Countries Where CountryID = @id";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@id", id);

            try
            {
                Myconnection.Open();
                int rowsAffected = cmd.ExecuteNonQuery(); 
                if (rowsAffected > 0) 
                {
                    isDeleted = true;
                }
            }
            catch (Exception ex){ }
            finally {Myconnection.Close();}
            return isDeleted;
        }
        public static DataTable ListCountries()
        {
          DataTable dt = new DataTable();
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"select * from Countries";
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
            catch(Exception ex){ }
            finally {Myconnection.Close();}
            return dt;

        }
        public static bool Doesexist(int id)
        {
            bool doesexist = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"select a=1 from Countries where CountryID = @id";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue ("id", id);

            try
            {
                Myconnection.Open();    
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    doesexist = true;
                }
            }
            catch (Exception ex)
            {

                
            }
            finally {Myconnection.Close();}
            return doesexist;
        }
        public static bool DoesexistByName(string name)
        {
            bool doesexist = false;
            SqlConnection Myconnection = new SqlConnection(DataAccessSettings.connectionString);
            string query = @"select a=1 from Countries where CountryName = @name";
            SqlCommand cmd = new SqlCommand(query, Myconnection);
            cmd.Parameters.AddWithValue("@name", name);

            try
            {
                Myconnection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    doesexist = true;
                }
            }
            catch (Exception ex)
            {


            }
            finally { Myconnection.Close(); }
            return doesexist;
        }
    }
}
