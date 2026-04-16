using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DVLDDataLayer;
namespace PeopleBusinessLayer
{
    namespace ApplicationTypesBusinessLayer
    {
        public class clsApplicationType
        {

            public enum enMode { AddNew = 0, Update = 1 };
            public enMode Mode = enMode.AddNew;

            public int ApplicationTypeID { set; get; }
            public string ApplicationTypeTitle { set; get; }
            public int ApplicationFees { set; get; }


            public clsApplicationType()
            {
                this.ApplicationTypeID = -1;
                this.ApplicationTypeTitle = "";
                this.ApplicationFees = -1;
                Mode = enMode.AddNew;
            }

            public clsApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, int ApplicationFees)
            {
                this.ApplicationTypeID = ApplicationTypeID;
                this.ApplicationTypeTitle = ApplicationTypeTitle;
                this.ApplicationFees = ApplicationFees;
                Mode = enMode.Update;
            }


            private bool _AddNewApplicationType()
            {
                this.ApplicationTypeID = clsApplicationTypeDataAccess.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationFees);
                return (this.ApplicationTypeID != -1);
            }


            private bool _UpdateApplicationType()
            {
                return clsApplicationTypeDataAccess.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
            }
            public static clsApplicationType Find(int ApplicationTypeID)
            {

                string ApplicationTypeTitle = ""; int ApplicationFees = -1;
                if (clsApplicationTypeDataAccess.GetApplicationTypeInfoByID(ApplicationTypeID, ref ApplicationTypeTitle, ref ApplicationFees))
                    return new clsApplicationType(ApplicationTypeID, ApplicationTypeTitle, ApplicationFees);
                else
                    return null;
            }

            public bool Save()
            {


                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddNewApplicationType())
                        {

                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    case enMode.Update:

                        return _UpdateApplicationType();

                }




                return false;
            }
            public static DataTable GetAllApplicationTypes()
            {
                return clsApplicationTypeDataAccess.GetAllApplicationTypes();

            }
            public static bool DeleteApplicationType(int ApplicationTypeID)
            {
                return clsApplicationTypeDataAccess.DeleteApplicationType(ApplicationTypeID);
            }
            public static bool isApplicationTypeExist(int ID)
            {
                return clsApplicationTypeDataAccess.IsApplicationTypeExist(ID);
            }
            public static int GetLicenseFees(int ApplicationTypeID) { 
            
            return clsApplicationTypeDataAccess.GetLicenseFees(ApplicationTypeID);
            }
        }
    }

}
