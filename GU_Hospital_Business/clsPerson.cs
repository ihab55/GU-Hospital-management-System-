using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using GU_HospitalDataAccessLayer;

namespace GU_Hospital_Business
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string NationalID { get; set; }
        public int CountryID {  get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate {  get; set; }
        public bool Gender {  get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string ImagePath { get; set; }
        public string FullName { get{ return $"{FirstName} {SecondName} {(ThirdName == null ? string.Empty : ThirdName + " ")}{LastName}"; } }
        public clsCountry CountryInfo;
        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalID = null;
            this.CountryID = -1;
            this.FirstName = null;
            this.LastName = null;
            this.ThirdName = null;
            this.LastName = null;
            this.BirthDate = DateTime.MinValue;
            this.Gender = true;
            this.Email = null;
            this.Address = null;
            this.Phone = null;
            this.ImagePath = null;

            this.Mode = enMode.AddNew;
        }
        private clsPerson(int PersonID, string NationalID, int CountryID, string FirstName, string SecondName,
             string ThirdName, string LastName, DateTime BirthDate, bool Gender, string Email, string Address,
             string Phone , string ImagePath) { 
            this.PersonID = PersonID;
            this.NationalID = NationalID;
            this.CountryID = CountryID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.BirthDate = BirthDate;
            this.Gender = Gender;
            this.Email = Email;
            this.Address = Address;
            this.Phone = Phone;
            this.ImagePath = ImagePath;

            this.Mode = enMode.Update;
        }
        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(NationalID,CountryID,FirstName,SecondName,ThirdName,LastName,
                BirthDate,Gender,Email,Address,Phone,ImagePath);
            return (this.PersonID != -1);
        }
        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.NationalID, this.CountryID, this.FirstName, this.SecondName,
            this.ThirdName, this.LastName, this.BirthDate, this.Gender, this.Email, this.Address, this.Phone, this.ImagePath);
        }
        public static clsPerson Find (int PersonID)
        {
            string NationalID="", FirstName="", SecondName="", ThirdName="", LastName="" , Email="" , 
                Address ="", Phone = "", ImagePath ="";
            int CountryID=-1;
            bool Gender = true;
            DateTime BirthDate =DateTime.MinValue;
            if (clsPersonData.GetPersonInfoByID(PersonID,ref NationalID,ref CountryID,ref FirstName,ref SecondName,
                ref ThirdName,ref LastName, ref BirthDate, ref Gender, ref Email, ref Address, ref Phone, ref ImagePath))
            {
                return new clsPerson(PersonID,NationalID,CountryID,FirstName,SecondName,ThirdName,LastName,BirthDate,
                    Gender,Email,Address,Phone,ImagePath);
            }
            return null;
        }
        public static clsPerson Find(string NationalID)
        {
            string  FirstName = "", SecondName = "", ThirdName = "", LastName = "", Email = "",
                Address = "", Phone = "", ImagePath = "";
            int CountryID = -1 , PersonID =-1;
            bool Gender = true;
            DateTime BirthDate = DateTime.MinValue;
            if (clsPersonData.GetPersonInfoByNationalNo( NationalID, ref PersonID,ref CountryID, ref FirstName, ref SecondName,
                ref ThirdName, ref LastName, ref BirthDate, ref Gender, ref Email, ref Address, ref Phone, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalID, CountryID, FirstName, SecondName, ThirdName, LastName, BirthDate,
                    Gender, Email, Address, Phone, ImagePath);
            }
            return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;
                 case enMode.Update:
                    return _UpdatePerson();
            }
            return false;
        }
        public static DataTable GetAllPeople() { return clsPersonData.GetAllPeople(); }
        public static bool DeletePerson(int PersonID) { return clsPersonData.DeletePerson(PersonID); }
        public static bool IsExist(int PersonID) {return clsPersonData.IsPersonExist(PersonID);}
        public static bool IsExist(string NationalID) { return clsPersonData.IsPersonExist(NationalID); }

    }
}
