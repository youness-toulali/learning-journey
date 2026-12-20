using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess
{
    public struct stPerson_Data
    {
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirtsName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }
    }
    public struct stUser_Data
    {
        public int UserID {  get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
    }
    public class clsDVLD_DataAccess
    {
        static public bool isUserExist(string Username, string Password)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select UserID from users where Username = @Username and Password = @Password;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Password", Password);
            try
            {
                connection.Open();
                object obj1 = cmd.ExecuteScalar();
                if(obj1 != null )
                {
                    UserID = Convert.ToInt32(obj1);
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return (UserID > 0);
        }
        static public bool isUserExist(string Username)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select UserID from users where Username = @Username;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Username", Username);
            try
            {
                connection.Open();
                object obj1 = cmd.ExecuteScalar();
                if(obj1 != null )
                {
                    UserID = Convert.ToInt32(obj1);
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return (UserID > 0);
        }
        static public bool isUserExist(int UserID)
        {
            bool UserFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select 2 from users where UserID = @UserID;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                object obj1 = cmd.ExecuteScalar();
                if(obj1 != null )
                {
                    UserFound = true;
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return UserFound;
        }
        static public bool isUserActive(int UserID)
        {
            bool UserActive = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select 2 from users where UserID = @UserID and isActive = 1;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                object obj1 = cmd.ExecuteScalar();
                if(obj1 != null )
                {
                    UserActive = true;
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return UserActive;
        }
        static private bool _FillUserInfo(SqlDataReader reader, ref stUser_Data UserInfo)
        {
            if (reader.Read())
            {
                UserInfo.UserID = (int)reader["UserID"];
                UserInfo.PersonID = (int)reader["PersonID"];
                UserInfo.UserName = (string)reader["UserName"];
                UserInfo.Password = (string)reader["Password"];
                UserInfo.IsActive = (bool)reader["IsActive"];
                return true;
            }
            return false;
        }
        static private bool _FillPersonInfo(SqlDataReader reader, ref stPerson_Data PersonInfo)
        {
            if (reader.Read())
            {
                PersonInfo.PersonID = (int)reader["PersonID"];
                PersonInfo.NationalNo = (string)reader["NationalNo"];
                PersonInfo.FirtsName = (string)reader["FirstName"];
                PersonInfo.SecondName = (string)reader["SecondName"];
                PersonInfo.ThirdName = (string)reader["ThirdName"];
                PersonInfo.LastName = (string)reader["LastName"];
                PersonInfo.DateOfBirth = (DateTime)reader["DateOfBirth"];
                PersonInfo.Gendor = (byte)reader["Gendor"];
                PersonInfo.Address = (string)reader["Address"];
                PersonInfo.Phone = (string)reader["Phone"];
                PersonInfo.Email = (string)reader["Email"];
                PersonInfo.NationalityCountryID = (int)reader["NationalityCountryID"];
                PersonInfo.ImagePath = (string)reader["ImagePath"];
                return true;
            }
            return false;
        }
        static public bool FindUser(int UserID, ref stUser_Data UserInfo)
        {
            bool UserFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select * from users where UserID = @UserID;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                UserFound = _FillUserInfo(reader, ref UserInfo);
                reader.Close();
            }
            catch (Exception)
            {
                UserFound = false;
            }
            finally
            {
                connection.Close();
            }
            return UserFound;
        }
        static public bool FindUser(string Username, string Password, ref stUser_Data UserInfo)
        {
            bool UserFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select * from users where Username = @Username and Password = @Password;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Username", Username);
            cmd.Parameters.AddWithValue("@Password", Password);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                UserFound = _FillUserInfo(reader, ref UserInfo);
                reader.Close();
            }
            catch (Exception)
            {
                UserFound = false;
            }
            finally
            {
                connection.Close();
            }
            return UserFound;
        }
        static public bool FindPerson(int PersonID, ref stPerson_Data PersonInfo)
        {
            bool PersonFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);

            string query = "select * from people where PersonID = @PersonID;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                PersonFound = _FillPersonInfo(reader, ref PersonInfo);
                reader.Close();
            }
            catch (Exception)
            {
                PersonFound = false;
            }
            finally
            {
                connection.Close();
            }
            return PersonFound;
        }
        static public DataTable GetAllUsers()
        {
            SqlConnection conn = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = "select * from users;";
            DataTable dtUsers = new DataTable();
            SqlCommand cmd = new SqlCommand(query, conn);
            try
            {
                conn.Open();
                
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dtUsers.Load(reader);
                }
                reader.Close();
            }
            catch (Exception)
            {

            }
            finally
            {
                conn.Close();
            }
            return dtUsers;
        }
        static public DataTable GetAllPeople()
        {
            SqlConnection conn = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = "select * from people;";
            SqlCommand cmd = new SqlCommand(query, conn);
            DataTable dtPeople = new DataTable();
            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dtPeople.Load(reader);
                }
                reader.Close();
            } catch (Exception)
            {

            }
            finally
            {
                conn.Close();
            }
            return dtPeople;
        }
        static public bool AddPerson(stPerson_Data PersonInfo)
        {
            bool PersonAdded = false;
            
            return PersonAdded;
        }
        static public bool AddUser(stUser_Data UserInfo)
        {
            bool UserAdded = false;
            
            return UserAdded;
        }
        static public bool isNationalNoExist(string NationalNo)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionString);
            string query = "select 2 from People where NationalNo = @NationalNo";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            bool nationalNoExist = false;
            try
            {
                connection.Open();
                object obj = command.ExecuteScalar();
                if (obj != null)
                {
                    nationalNoExist = true;
                }
            }
            catch (Exception)
            {
                //nationalNoExist=false;
            }
            finally
            {
                connection.Close();
            }
            return nationalNoExist;
        }
    }
}
