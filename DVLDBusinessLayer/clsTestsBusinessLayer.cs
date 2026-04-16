using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLDDataLayer;
using System.Data;
using System.Security.Cryptography;
namespace PeopleBusinessLayer
{
        public class clsTest
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int TestID { set; get; }
            public int TestAppointmentID { set; get; }
            public string Notes { set; get; }
            public bool TestResult { set; get; }
            public int CreatedByUserID { set; get; }


            public clsTest()
            {
                this.TestID = -1;
                this.TestAppointmentID = -1;
                this.Notes = "";
                this.TestResult = false;
                this.CreatedByUserID = -1;
                Mode = enMode.AddNew;
            }

            public clsTest(int TestID, int TestAppointmentID, string Notes, bool TestResult, int CreatedByUserID)
            {
                this.TestID = TestID;
                this.TestAppointmentID = TestAppointmentID;
                this.Notes = Notes;
                this.TestResult = TestResult;
                this.CreatedByUserID = CreatedByUserID;
                Mode = enMode.Update;
            }


            private bool _AddNewTest()
            {
                this.TestID = clsTestDataAccess.AddNewTest(this.TestAppointmentID, this.Notes, this.TestResult, this.CreatedByUserID);
                return (this.TestID != -1);
            }


            private bool _UpdateTest()
            {
                return clsTestDataAccess.UpdateTest(this.TestID, this.TestAppointmentID, this.Notes, this.TestResult, this.CreatedByUserID);
            }
            public static clsTest Find(int TestID)
            {

                int TestAppointmentID = -1; string Notes = ""; bool TestResult = false; int CreatedByUserID = -1;
                if (clsTestDataAccess.GetTestInfoByID(TestID, ref TestAppointmentID, ref Notes, ref TestResult, ref CreatedByUserID))
                    return new clsTest(TestID, TestAppointmentID, Notes, TestResult, CreatedByUserID);
                else
                    return null;
            }

            public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewTest())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateTest();

                }




                return false;
            }
            public static DataTable GetAllTests()
            {
                return clsTestDataAccess.GetAllTests();

            }
            public static bool DeleteTest(int TestID)
            {
                return clsTestDataAccess.DeleteTest(TestID);
            }
            public static bool isTestExist(int ID)
            {
                return clsTestDataAccess.IsTestExist(ID);
            }
        public static bool isTestExist(int LocalDrivingLicenseApplicationID , int TestTypeID, int LicenseClassID)
        {
            return clsTestDataAccess.IsTestExist(LocalDrivingLicenseApplicationID , TestTypeID , LicenseClassID);
        }
        public static int TestsTrials(int LocalDrivingLicenseApplicationID , int TestTypeID)
        {
            return clsTestDataAccess.TestsTrials(LocalDrivingLicenseApplicationID, TestTypeID);
        }
    }
    }
