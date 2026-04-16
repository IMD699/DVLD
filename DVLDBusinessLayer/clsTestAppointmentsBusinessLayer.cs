using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLDDataLayer;
using System.Data.SqlClient;
using System.Diagnostics;
namespace PeopleBusinessLayer
{
        public class clsTestAppointment
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int TestAppointmentID { set; get; }
            public int TestTypeID { set; get; }
            public int LocalDrivingLicenseApplicationID { set; get; }
            public DateTime AppointmentDate { set; get; }
            public int PaidFees { set; get; }
            public int CreatedByUserID { set; get; }
            public bool IsLocked { set; get; }
            public int RetakeTestApplicationID { set; get; }


            public clsTestAppointment()
            {
                this.TestAppointmentID = -1;
                this.TestTypeID = -1;
                this.LocalDrivingLicenseApplicationID = -1;
                this.AppointmentDate = DateTime.Today;
                this.PaidFees = -1;
                this.CreatedByUserID = -1;
                this.IsLocked = false;
                this.RetakeTestApplicationID = -1;
                Mode = enMode.AddNew;
            }

            public clsTestAppointment(int TestAppointmentID, int TestTypeID, int LocalDrivingLicenseApplicationID, DateTime AppointmentDate, int PaidFees, int CreatedByUserID, bool IsLocked, int RetakeTestApplicationID)
            {
                this.TestAppointmentID = TestAppointmentID;
                this.TestTypeID = TestTypeID;
                this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
                this.AppointmentDate = AppointmentDate;
                this.PaidFees = PaidFees;
                this.CreatedByUserID = CreatedByUserID;
                this.IsLocked = IsLocked;
                this.RetakeTestApplicationID = RetakeTestApplicationID;
                Mode = enMode.Update;
            }


            private bool _AddNewTestAppointment()
            {
                this.TestAppointmentID = clsTestAppointmentDataAccess.AddNewTestAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
                return (this.TestAppointmentID != -1);
            }


            private bool _UpdateTestAppointment()
            {
                return clsTestAppointmentDataAccess.UpdateTestAppointment(this.TestAppointmentID, this.TestTypeID, this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
            }
            public static clsTestAppointment Find(int TestAppointmentID)
            {

                int TestTypeID = -1; int LocalDrivingLicenseApplicationID = -1; DateTime AppointmentDate = DateTime.Today; decimal PaidFees = -1; int CreatedByUserID = -1; bool IsLocked = false; int RetakeTestApplicationID = -1;
                if (clsTestAppointmentDataAccess.GetTestAppointmentInfoByID(TestAppointmentID, ref TestTypeID, ref LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
                    return new clsTestAppointment(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, (int)PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
                else
                    return null;
            }
        public static clsTestAppointment Find(int TestTypeID , int LocalDrivingLicenseApplicationID)
        {

            int TestAppointmentID = -1; DateTime AppointmentDate = DateTime.Today; decimal PaidFees = -1; int CreatedByUserID = -1; bool IsLocked = false; int RetakeTestApplicationID = -1;
            if (clsTestAppointmentDataAccess.GetTestAppointmentInfoByID(ref TestAppointmentID, TestTypeID,  LocalDrivingLicenseApplicationID, ref AppointmentDate, ref PaidFees, ref CreatedByUserID, ref IsLocked, ref RetakeTestApplicationID))
                return new clsTestAppointment(TestAppointmentID, TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, (int)PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID);
            else
                return null;
        }
        public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewTestAppointment())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateTestAppointment();

                }




                return false;
            }
            public static DataTable GetAllTestAppointments()
            {
                return clsTestAppointmentDataAccess.GetAllTestAppointments();

            }
            public static bool DeleteTestAppointment(int TestAppointmentID)
            {
                return clsTestAppointmentDataAccess.DeleteTestAppointment(TestAppointmentID);
            }
            public static bool isTestAppointmentExist(int ID)
            {
                return clsTestAppointmentDataAccess.IsTestAppointmentExist(ID);
            }
        public static DataTable GetTestAppointment(int LocalDrivingLicenseApplicationID, int TestsTypeID)
        {
            return clsTestAppointmentDataAccess.GetTestsAppointment(LocalDrivingLicenseApplicationID , TestsTypeID);
        }
        public static bool isTestAppointmentExist(int LocalDrivingLicenseApplicationID , int TestTypeID , int LicenseClassID)
        {
            return clsTestAppointmentDataAccess.IsTestAppointmentExist(LocalDrivingLicenseApplicationID , TestTypeID , LicenseClassID);
        }
        public static bool isTestAppointmentExist(int LocalDrivingLicenseApplicationID, int TestTypeID, int LicenseClassID , bool IsLocked)
        {
            return clsTestAppointmentDataAccess.IsTestAppointmentExist(LocalDrivingLicenseApplicationID, TestTypeID, LicenseClassID , IsLocked);
        }
    }
    }
