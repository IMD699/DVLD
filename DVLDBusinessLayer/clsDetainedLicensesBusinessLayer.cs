using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLDDataLayer;
namespace PeopleBusinessLayer
{


    namespace DetainedLicensesBusinessLayer
    {
        public class clsDetainedLicense
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int DetainID { set; get; }
            public int LicenseID { set; get; }
            public DateTime DetainDate { set; get; }
            public int FineFees { set; get; }
            public int CreatedByUserID { set; get; }
            public bool IsReleased { set; get; }
            public DateTime? ReleaseDate { get; set; }
            public int? ReleasedByUserID { get; set; }
            public int? ReleaseApplicationID { get; set; }


            public clsDetainedLicense()
            {
                this.DetainID = -1;
                this.LicenseID = -1;
                this.DetainDate = DateTime.Today;
                this.FineFees = -1;
                this.CreatedByUserID = -1;
                this.IsReleased = false;
                this.ReleaseDate = null;
                this.ReleasedByUserID = null;
                this.ReleaseApplicationID = null;
                Mode = enMode.AddNew;
            }

            public clsDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate, int FineFees, int CreatedByUserID, bool IsReleased, DateTime? ReleaseDate, int? ReleasedByUserID, int? ReleaseApplicationID)
            {
                this.DetainID = DetainID;
                this.LicenseID = LicenseID;
                this.DetainDate = DetainDate;
                this.FineFees = FineFees;
                this.CreatedByUserID = CreatedByUserID;
                this.IsReleased = IsReleased;
                this.ReleaseDate = ReleaseDate;
                this.ReleasedByUserID = ReleasedByUserID;
                this.ReleaseApplicationID = ReleaseApplicationID;
                Mode = enMode.Update;
            }


            private bool _AddNewDetainedLicense()
            {
                this.DetainID = clsDetainedLicenseDataAccess.AddNewDetainedLicense(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
                return (this.DetainID != -1);
            }


            private bool _UpdateDetainedLicense()
            {
                return clsDetainedLicenseDataAccess.UpdateDetainedLicense(this.DetainID, this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
            }
            public static clsDetainedLicense Find(int DetainID)
            {

                int LicenseID = -1; DateTime DetainDate = DateTime.Today; int FineFees = -1; int CreatedByUserID = -1; bool IsReleased = false; DateTime? ReleaseDate =null; int? ReleasedByUserID = null; int? ReleaseApplicationID = null;
                if (clsDetainedLicenseDataAccess.GetDetainedLicenseInfoByID(DetainID, ref LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
                    return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
                else
                    return null;
            }

            public static clsDetainedLicense FindByLicenseID(int LicenseID)
            {

                int DetainID = -1; DateTime DetainDate = DateTime.Today; int FineFees = -1; int CreatedByUserID = -1; bool IsReleased = false; DateTime? ReleaseDate = null; int? ReleasedByUserID = null; int? ReleaseApplicationID = null;
                if (clsDetainedLicenseDataAccess.GetDetainedLicenseInfoByLicenseID(ref DetainID, LicenseID, ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
                    return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
                else
                    return null;
            }

            public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewDetainedLicense())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateDetainedLicense();

                }




                return false;
            }
            public static DataTable GetAllDetainedLicenses()
            {
                return clsDetainedLicenseDataAccess.GetAllDetainedLicenses();

            }
            public static bool DeleteDetainedLicense(int DetainID)
            {
                return clsDetainedLicenseDataAccess.DeleteDetainedLicense(DetainID);
            }
            public static bool isDetainedLicenseExist(int LicenseID)
            {
                return clsDetainedLicenseDataAccess.IsDetainedLicenseExist(LicenseID);
            }
        }
    }
}