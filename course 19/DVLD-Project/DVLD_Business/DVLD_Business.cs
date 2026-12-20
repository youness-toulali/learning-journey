using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Business
{
    public struct stPerson_Business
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
    public struct stUser_Business
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }
    }

    public class clsDVLD_Business
    {
        public stUser_Business CurrentUserInfo = new stUser_Business();
        public stPerson_Business CurrentPersonInfo = new stPerson_Business();
        
        public clsDVLD_Business()
        {

        }
        private clsDVLD_Business(stUser_Data UserInfo) 
        {
            CurrentUserInfo.UserID = UserInfo.UserID;
            CurrentUserInfo.PersonID = UserInfo.PersonID;
            CurrentUserInfo.UserName = UserInfo.UserName;
            CurrentUserInfo.Password = UserInfo.Password;
            CurrentUserInfo.IsActive = UserInfo.IsActive;
        }
        private clsDVLD_Business(stPerson_Data PersonInfo) 
        {
            CurrentPersonInfo.PersonID = PersonInfo.PersonID;
            CurrentPersonInfo.NationalNo = PersonInfo.NationalNo;
            CurrentPersonInfo.FirtsName = PersonInfo.FirtsName;
            CurrentPersonInfo.SecondName = PersonInfo.SecondName;
            CurrentPersonInfo.ThirdName = PersonInfo.ThirdName;
            CurrentPersonInfo.LastName = PersonInfo.LastName;
            CurrentPersonInfo.Gendor = PersonInfo.Gendor;
            CurrentPersonInfo.DateOfBirth = PersonInfo.DateOfBirth;
            CurrentPersonInfo.Phone = PersonInfo.Phone;
            CurrentPersonInfo.Address = PersonInfo.Address;
            CurrentPersonInfo.Email = PersonInfo.Email;
            CurrentPersonInfo.NationalityCountryID = PersonInfo.NationalityCountryID;
            CurrentPersonInfo.ImagePath = PersonInfo.ImagePath; 
        }
        static private stUser_Data _FillStUser_Data(stUser_Business UserInfo)
        {
            stUser_Data UserInfo_Data = new stUser_Data();
            UserInfo_Data.UserName = UserInfo.UserName;
            UserInfo_Data.Password = UserInfo.Password;
            UserInfo_Data.IsActive = UserInfo.IsActive;
            return UserInfo_Data;
        }
        static public bool isUserExist(string Username, string Password)
        {
            return clsDVLD_DataAccess.isUserExist(Username, Password);
        }
        static public clsDVLD_Business FindPerson(int ID)
        {
            stPerson_Data PersonInfo = new stPerson_Data();
            if (clsDVLD_DataAccess.FindPerson(ID, ref PersonInfo))
            {
                return new clsDVLD_Business(PersonInfo);
            }
            return null;
        }
        static public clsDVLD_Business FindUser(int UserID)
        {
            stUser_Data UserInfo = new stUser_Data();
            if (clsDVLD_DataAccess.FindUser(UserID, ref UserInfo))
            {
                return new clsDVLD_Business(UserInfo);
            }
            return null;
        }
        static public clsDVLD_Business FindUser(string Username, string Password)
        {
            stUser_Data UserInfo = new stUser_Data();
            if (clsDVLD_DataAccess.FindUser(Username, Password, ref UserInfo))
            {
                return new clsDVLD_Business(UserInfo);
            }
            return null;
        }
        static public DataTable GetAllUsers()
        {
            return clsDVLD_DataAccess.GetAllUsers();
        }
        static public DataTable GetAllPeople()
        {
            return clsDVLD_DataAccess.GetAllPeople();
        }
        static public bool AddUser(stUser_Business UserInfo)
        {
            //stPerson_Data person_Data = new stPerson_Data();

            stUser_Data  UserInfo_Data = _FillStUser_Data(UserInfo);

            return clsDVLD_DataAccess.AddUser(UserInfo_Data);
        }
        static public bool isNationalNumberExist(string NationalNumber)
        {
            return clsDVLD_DataAccess.isNationalNoExist(NationalNumber);
        }
    }
}
