using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLDDataLayer;
namespace PeopleBusinessLayer
{

        public class clsLicense
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int LicenseID { set; get; }
            public int ApplicationID { set; get; }
            public int DriverID { set; get; }
            public int LicenseClass { set; get; }
            public DateTime IssueDate { set; get; }
            public DateTime ExpirationDate { set; get; }
            public string Notes { set; get; }
            public int PaidFees { set; get; }
            public bool IsActive { set; get; }
            public int IssueReason { set; get; }
            public int CreatedByUserID { set; get; }


            public clsLicense()
            {
                this.LicenseID = -1;
                this.ApplicationID = -1;
                this.DriverID = -1;
                this.LicenseClass = -1;
                this.IssueDate = DateTime.Today;
                this.ExpirationDate = DateTime.Today;
                this.Notes = "";
                this.PaidFees = -1;
                this.IsActive = false;
                this.IssueReason = -1;
                this.CreatedByUserID = -1;
                Mode = enMode.AddNew;
            }

            public clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass, DateTime IssueDate, DateTime ExpirationDate, string Notes, int PaidFees, bool IsActive, int IssueReason, int CreatedByUserID)
            {
                this.LicenseID = LicenseID;
                this.ApplicationID = ApplicationID;
                this.DriverID = DriverID;
                this.LicenseClass = LicenseClass;
                this.IssueDate = IssueDate;
                this.ExpirationDate = ExpirationDate;
                this.Notes = Notes;
                this.PaidFees = PaidFees;
                this.IsActive = IsActive;
                this.IssueReason = IssueReason;
                this.CreatedByUserID = CreatedByUserID;
                Mode = enMode.Update;
            }


            private bool _AddNewLicense()
            {
                this.LicenseID = clsLicenseDataAccess.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
                return (this.LicenseID != -1);
            }


            private bool _UpdateLicense()
            {
                return clsLicenseDataAccess.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
            }
            public static clsLicense Find(int ApplicationID)
            {

                int LicenseID = -1; int DriverID = -1; int LicenseClass = -1; DateTime IssueDate = DateTime.Today; DateTime ExpirationDate = DateTime.Today; string Notes = ""; decimal PaidFees = 0; bool IsActive = false; int IssueReason = -1; int CreatedByUserID = -1;
                if (clsLicenseDataAccess.GetLicenseInfoByID(ref LicenseID,  ApplicationID, ref DriverID, ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
                    return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, (int)PaidFees, IsActive, IssueReason, CreatedByUserID);
                else
                    return null;
            }

        public static clsLicense FindbyID(int LicenseID)
        {

            int ApplicationID = -1; int DriverID = -1; int LicenseClass = -1; DateTime IssueDate = DateTime.Today; DateTime ExpirationDate = DateTime.Today; string Notes = ""; decimal PaidFees = 0; bool IsActive = false; int IssueReason = -1; int CreatedByUserID = -1;
            if (clsLicenseDataAccess.GetLicenseInfo( LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, (int)PaidFees, IsActive, IssueReason, CreatedByUserID);
            else
                return null;
        }

        public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewLicense())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateLicense();

                }




                return false;
            }
            public static DataTable GetAllLicenses()
            {
                return clsLicenseDataAccess.GetAllLicenses();

            }
        public static DataTable GetAllLocalLicenses(int DriverID)
        {
            return clsLicenseDataAccess.GetAllLocalLicenses(DriverID);

        }
        public static DataTable GetAllInternationalLicenses(int DriverID)
        {
            return clsLicenseDataAccess.GetAllInternationalLicenses(DriverID);

        }
        public static bool DeleteLicense(int LicenseID)
            {
                return clsLicenseDataAccess.DeleteLicense(LicenseID);
            }
            public static bool isLicenseExist(int ID)
            {
                return clsLicenseDataAccess.IsLicenseExist(ID);
            }
        }
    }
