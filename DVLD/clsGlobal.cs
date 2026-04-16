using PeopleBusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD
{
    public static class clsGlobal
    {
        
        public static string UserName;
        public static string Password;
        public static clsUser CurrentUser = clsUser.Find(UserName , Password);
    }
}
