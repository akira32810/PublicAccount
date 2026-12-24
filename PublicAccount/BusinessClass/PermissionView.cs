using PublicAccount.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace PublicAccount.BusinessClass
{
    public class PermissionView
    {

        PublicAccountContext db = new PublicAccountContext();
        //function use to  redirect user back to main if you are not a super user
        //in the System User table

        public bool SuperUserValidate()
        {
            var superUser = HttpContext.Current.User.Identity.Name;
            var dbMatch = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount == superUser && x.PermShortName == "S").SingleOrDefault();

            if (dbMatch != null)
                return true;

            else
                return false;


        }

        //function to check if user have modify permission
        public bool ModUserValidate()
        {
            var ModUser = HttpContext.Current.User.Identity.Name;
            var dbMatch = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount == ModUser && x.PermShortName == "M").SingleOrDefault();

            if (dbMatch != null)
                return true;

            else
                return false;


        }


        //Check to see if you have any access in admin panel, if not, don't show anything to the front page.
        public bool UserValidateInPanel()
        {
            var User = HttpContext.Current.User.Identity.Name;
            var dbMatch = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount == User).SingleOrDefault();

            if (dbMatch != null)
                return true;

            else
                return false;


        }



        //make sure you have permission to edit system user admin based on finance or payroll

        public bool IsCorrectDepartmentEditAdmin(string Identity, int departmentID)
        {
            var queryDB = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount.ToLower().Equals(Identity.ToLower())).SingleOrDefault();


            if (queryDB != null)
            {
                if (queryDB.DepartmentFlag.Equals(departmentID))
                {
                    return true;
                }
            }


            return false;

        }



    }
}