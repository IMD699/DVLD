using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLDDataLayer;
namespace PeopleBusinessLayer
{
  

        public class clsInternationalLicense
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int InternationalLicenseID { set; get; }
            public int ApplicationID { set; get; }
            public int DriverID { set; get; }
            public int IssuedUsingLocalLicenseID { set; get; }
            public DateTime IssueDate { set; get; }
            public DateTime ExpirationDate { set; get; }
            public bool IsActive { set; get; }
            public int CreatedByUserID { set; get; }


            public clsInternationalLicense()
            {
                this.InternationalLicenseID = -1;
                this.ApplicationID = -1;
                this.DriverID = -1;
                this.IssuedUsingLocalLicenseID = -1;
                this.IssueDate = DateTime.Today;
                this.ExpirationDate = DateTime.Today;
                this.IsActive = false;
                this.CreatedByUserID = -1;
                Mode = enMode.AddNew;
            }

            public clsInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
            {
                this.InternationalLicenseID = InternationalLicenseID;
                this.ApplicationID = ApplicationID;
                this.DriverID = DriverID;
                this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
                this.IssueDate = IssueDate;
                this.ExpirationDate = ExpirationDate;
                this.IsActive = IsActive;
                this.CreatedByUserID = CreatedByUserID;
                Mode = enMode.Update;
            }


            private bool _AddNewInternationalLicense()
            {
                this.InternationalLicenseID = clsInternationalLicenseDataAccess.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
                return (this.InternationalLicenseID != -1);
            }


            private bool _UpdateInternationalLicense()
            {
                return clsInternationalLicenseDataAccess.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            }
            public static clsInternationalLicense Find(int InternationalLicenseID)
            {

                int ApplicationID = -1; int DriverID = -1; int IssuedUsingLocalLicenseID = -1; DateTime IssueDate = DateTime.Today; DateTime ExpirationDate = DateTime.Today; bool IsActive = false; int CreatedByUserID = -1;
                if (clsInternationalLicenseDataAccess.GetInternationalLicenseInfoByID(InternationalLicenseID, ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
                    return new clsInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
                else
                    return null;
            }
        public static clsInternationalLicense FindByApplicationID(int ApplicationID)
        {

            int InternationalLicenseID = -1; int DriverID = -1; int IssuedUsingLocalLicenseID = -1; DateTime IssueDate = DateTime.Today; DateTime ExpirationDate = DateTime.Today; bool IsActive = false; int CreatedByUserID = -1;
            if (clsInternationalLicenseDataAccess.GetInternationalLicenseInfoByApplicationID(ref InternationalLicenseID,  ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID, ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
                return new clsInternationalLicense(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
            else
                return null;
        }

        public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewInternationalLicense())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateInternationalLicense();

                }




                return false;
            }
            public static DataTable GetAllInternationalLicenses()
            {
                return clsInternationalLicenseDataAccess.GetAllInternationalLicenses();

            }
            public static bool DeleteInternationalLicense(int InternationalLicenseID)
            {
                return clsInternationalLicenseDataAccess.DeleteInternationalLicense(InternationalLicenseID);
            }
            public static bool isInternationalLicenseExist(int ID)
            {
                return clsInternationalLicenseDataAccess.IsInternationalLicenseExist(ID);
            }
        }
    }
