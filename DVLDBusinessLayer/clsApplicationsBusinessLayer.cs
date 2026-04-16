using DVLDDataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeopleBusinessLayer
{
    public class clsApplication
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ApplicationID { set; get; }
        public int ApplicantPersonID { set; get; }
        public DateTime ApplicationDate { set; get; }
        public int ApplicationTypeID { set; get; }
        public int ApplicationStatus { set; get; }
        public DateTime LastStatusDate { set; get; }
        public int Tests {  set; get; }
        public int PaidFees { set; get; }
        public int CreatedByUserID { set; get; }
        public int PassedTests {  set; get; }

       

        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Today;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = -1;
            this.LastStatusDate = DateTime.Today;
            this.PaidFees = -1;
            this.CreatedByUserID = -1;
            Mode = enMode.AddNew;
        }

        public clsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID, int ApplicationStatus,
            DateTime LastStatusDate, int PaidFees, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            Mode = enMode.Update;
        }


        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationDataAccess.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, 1, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
            return (this.ApplicationID != -1);
        }


        private bool _UpdateApplication()
        {
            return clsApplicationDataAccess.UpdateApplication(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }
        public static clsApplication Find(int ApplicationID)
        {

            int ApplicantPersonID = -1; DateTime ApplicationDate = DateTime.Today; int ApplicationTypeID = -1; byte ApplicationStatus = 0; DateTime LastStatusDate = DateTime.Today; decimal PaidFees = -1; int CreatedByUserID = -1;
            if (clsApplicationDataAccess.GetApplicationInfoByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, (int)ApplicationStatus, LastStatusDate, (int)PaidFees, CreatedByUserID);
            else
                return null;
        }
        public static clsApplication FindApplication(int LocalDrivingLicenseApplicationID)
        {

            int ApplicantPersonID = -1;  int ApplicationID = -1; DateTime ApplicationDate = DateTime.Today; int ApplicationTypeID = -1; byte ApplicationStatus = 0; DateTime LastStatusDate = DateTime.Today; decimal PaidFees = -1; int CreatedByUserID = -1;
            if (clsApplicationDataAccess.GetApplicationInfoByID(ref ApplicationID , LocalDrivingLicenseApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID ))
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, (int)ApplicationStatus, LastStatusDate,(int)PaidFees, CreatedByUserID);
            else
                return null;
        }

        public static clsApplication FindByPersonID(int ApplicationID)
        {

            int ApplicantPersonID = -1; DateTime ApplicationDate = DateTime.Today; int ApplicationTypeID = -1; byte ApplicationStatus = 0; DateTime LastStatusDate = DateTime.Today; decimal PaidFees = -1; int CreatedByUserID = -1;
            if (clsApplicationDataAccess.GetApplicationInfoByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, (int)PaidFees, CreatedByUserID);
            else
                return null;
        }
        private bool _AddNewLocalDrivingLicenseApplication(int LicenseClassID)
        {
            int ID = clsApplicationDataAccess.AddNewLocalDrivingLicenseApplication(this.ApplicationID, LicenseClassID);
            return (ID != -1);
        }
        public bool Save(int LicenseClassID)
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication() && _AddNewLocalDrivingLicenseApplication(LicenseClassID))
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplication();

            }




            return false;
        }
        public bool Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateApplication();

            }




            return false;
        }
        public static DataTable GetAllApplications()
        {
            return clsApplicationDataAccess.GetAllApplications();

        }
        public static DataTable GetAllInternationalApplications()
        {
            return clsApplicationDataAccess.GetAllInternationalApplications();

        }
        public static DataTable GetAllDrivers()
        {
            return clsApplicationDataAccess.GetAllDrivers();

        }
        public static DataTable GetAllLicenseClasses()
        {
            return clsApplicationDataAccess.GetAllLicenseClasses();

        }
        public static bool DeleteApplication(int ApplicationID)
        {
            return clsApplicationDataAccess.DeleteApplication(ApplicationID);
        }
        public static bool isApplicationExist(int ID)
        {
            return clsApplicationDataAccess.IsApplicationExist(ID);
        }
        public static int GetApplicationID(int ApplicationID) {
        
        return clsApplicationDataAccess.GetApplicationID(ApplicationID);
        
        }
        public static bool isApplicationExist(int PersonID , int ClassID)
        {
            return clsApplicationDataAccess.IsApplicationExist(PersonID , ClassID);
        }
        public static int GetPassedTests(int LocalDrivingLicenseApplicationID)
        {
            return clsApplicationDataAccess.GetPassedTests(LocalDrivingLicenseApplicationID);
        }
        public static int GetPassedTests(int LocalDrivingLicenseApplicationID , int LicenseClassID)
        {
            return clsApplicationDataAccess.GetPassedTests(LocalDrivingLicenseApplicationID , LicenseClassID );
        }
        public static int GetLicenseLength(int LicenseClassID)
        {
            return clsApplicationDataAccess.GetLicenseLength(LicenseClassID);
        }
        public static int GetLicenseFees(int LicenseClassID)
        {
            return clsApplicationDataAccess.GetLicenseFees(LicenseClassID);
        }
        public static int GetPersonID(int LicenseID)
        {
            return clsApplicationDataAccess.GetPersonID(LicenseID);
        }
    }
}
