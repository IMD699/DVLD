using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLDDataLayer;

namespace PeopleBusinessLayer
{
        public class clsLocalDrivingLicenseApplication
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int LocalDrivingLicenseApplicationID { set; get; }
            public int ApplicationID { set; get; }
            public int LicenseClassID { set; get; }


            public clsLocalDrivingLicenseApplication()
            {
                this.LocalDrivingLicenseApplicationID = -1;
                this.ApplicationID = -1;
                this.LicenseClassID = -1;
                Mode = enMode.AddNew;
            }

            public clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID)
            {
                this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
                this.ApplicationID = ApplicationID;
                this.LicenseClassID = LicenseClassID;
                Mode = enMode.Update;
            }

            public static string LicenseClassTitle(int ID)
        {
            return clsLocalDrivingLicenseApplicationDataAccess.GetLicenseClassTitle(ID);
        }
            private bool _AddNewLocalDrivingLicenseApplication()
            {
                this.LocalDrivingLicenseApplicationID = clsLocalDrivingLicenseApplicationDataAccess.AddNewLocalDrivingLicenseApplication(this.ApplicationID, this.LicenseClassID);
                return (this.LocalDrivingLicenseApplicationID != -1);
            }


            private bool _UpdateLocalDrivingLicenseApplication()
            {
                return clsLocalDrivingLicenseApplicationDataAccess.UpdateLocalDrivingLicenseApplication(this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
            }
            public static clsLocalDrivingLicenseApplication Find(int LocalDrivingLicenseApplicationID)
            {

                int ApplicationID = -1; int LicenseClassID = -1;
                if (clsLocalDrivingLicenseApplicationDataAccess.GetLocalDrivingLicenseApplicationInfoByID(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID))
                    return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
                else
                    return null;
            }

            public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewLocalDrivingLicenseApplication())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateLocalDrivingLicenseApplication();

                }




                return false;
            }
            public static DataTable GetAllLocalDrivingLicenseApplications()
            {
                return clsLocalDrivingLicenseApplicationDataAccess.GetAllLocalDrivingLicenseApplications();

            }
            public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
            {
                return clsLocalDrivingLicenseApplicationDataAccess.DeleteLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);
            }
            public static bool isLocalDrivingLicenseApplicationExist(int ID)
            {
                return clsLocalDrivingLicenseApplicationDataAccess.IsLocalDrivingLicenseApplicationExist(ID);
            }
        }
    }
