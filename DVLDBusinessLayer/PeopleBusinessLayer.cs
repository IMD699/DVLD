using System;
using System.Data;

namespace DVLD.People
{
    public class clsPeople
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int PersonID { set; get; }
        public string NationalNo { set; get; }
        public string FirstName { set; get; }
        public string SecondName { set; get; }
        public string ThirdName { set; get; }
        public string LastName { set; get; }
        public DateTime DateOfBirth { set; get; }
        public int Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalityCountryID { set; get; }
        public string ImagePath { set; get; }


        public clsPeople()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Today;
            this.Gendor = -1;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            Mode = enMode.AddNew;
        }

        public clsPeople(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, DateTime DateOfBirth, int Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            Mode = enMode.Update;
        }


        private bool _AddNewPeople()
        {
            this.PersonID = clsPeopleDataAccess.AddNewPeople(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return (this.PersonID != -1);
        }


        private bool _UpdatePeople()
        {
            return clsPeopleDataAccess.UpdatePeople(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }
        public static clsPeople Find(int PersonID)
        {

            string NationalNo = ""; string FirstName = ""; string SecondName = ""; string ThirdName = ""; 
            string LastName = ""; DateTime DateOfBirth = DateTime.Today; int Gendor = -1; string Address = ""; 
            string Phone = ""; string Email = ""; int NationalityCountryID = -1; string ImagePath = "";

            if (clsPeopleDataAccess.GetPeopleInfoByID(PersonID, ref NationalNo, ref FirstName, 
                ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address,
                ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPeople(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }


        public static clsPeople Find(string NationalNo)
        {

            int PersonID = -1; string FirstName = ""; string SecondName = ""; string ThirdName = "";
            string LastName = ""; DateTime DateOfBirth = DateTime.Today; int Gendor = -1; string Address = "";
            string Phone = ""; string Email = ""; int NationalityCountryID = -1; string ImagePath = "";

            if (clsPeopleDataAccess.GetPeopleInfoByNationalNo(ref PersonID,  NationalNo, ref FirstName,
                ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor, ref Address,
                ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPeople(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else
                return null;
        }

        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPeople())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdatePeople();

            }




            return false;
        }
        public static DataTable GetAllPeoples()
        {
            return clsPeopleDataAccess.GetAllPeople();

        }
        public static bool DeletePeople(int PersonID)
        {
            return clsPeopleDataAccess.DeletePeople(PersonID);
        }
        public static bool isPeopleExist(int ID)
        {
            return clsPeopleDataAccess.IsPeopleExist(ID);
        }
    }
}