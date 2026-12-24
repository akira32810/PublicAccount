using PublicAccount.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PublicAccount.BusinessClass;


namespace PublicAccount.BusinessClass
{
    public class IndexView
    {
        PublicAccountContext db = new PublicAccountContext();

        public string ReturnSignature(int AuthID)
        {
            var sigQuery = db.SignatureFilesInfo.Where(x => x.AuthID.Equals(AuthID)).ToList();

            if (sigQuery.Count > 0)
            {
                return "<div class='text-success'>Yes</div>";
            }

            else
                return "<div class='text-danger'>No</div>";

            
        }

        public string ReturnDivisionNames(int FrmID)
        {
            var divQuery = db.AuthDivDeptInfo.Where(x => x.AuthID.Equals(FrmID)).ToList();
            var DivList = string.Empty;

            foreach(var div in divQuery)
            {
                var divNum = Convert.ToInt32(div.DivisionPick);

                var deptNum = Convert.ToInt32(div.DepartmentPick);
                //lookup division number value to get the name
                var getDivisionNameQuery = db.Division.Where(x => x.DivID.Equals(divNum)).SingleOrDefault();

                var getDepartmentNameQuery = db.Department.Where(x => x.DEid.Equals(deptNum)).SingleOrDefault();

                DivList +="Division: <b>"+ getDivisionNameQuery.DivisionName + "</b> <br/>";
                DivList += "Department: <b>" + getDepartmentNameQuery.DeptName + "</b> <br/>";

                //get permission too
                DivList += "<div class='dvCenterAuthList'>";
                DivList += "<ul>";

                //get permNum for each division query
                var getPermNums = db.PermDDInfo.Where(x => x.DeptDivInfoID.Equals(div.DeptDivInfoID)).ToList();

                //get name for each Perm Num

                foreach (var permNum in getPermNums)
                {
                    var getShortNamePerm = db.PermissionKeyForAuthorizer.Where(x => x.PermKeyID.Equals(permNum.PermValue)).SingleOrDefault();

                    DivList += "<li>"+ getShortNamePerm.PermLongName + "</li>";
                }

                DivList += "</ul>";
                DivList += "</div>";
                DivList += "<br/>";

            }


            return DivList.TrimEnd(' ').TrimEnd(',');
        }

        //make sure to show the link or to be able to edit based on the permission between Finance and payroll
        public bool isValidAdminForEdit(string Identity, int FrmID)
        {
            PermissionView ModifyPermissions = new PermissionView();
            bool isValid = false;

            var getDeptFlagAdmin = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount.ToLower().Equals(Identity.ToLower())).SingleOrDefault();

            if (getDeptFlagAdmin != null)
            {
                var getFrmIDDepartmentFlag = db.Authorizer.Where(x => x.FrmID.Equals(FrmID)).Select(y => y.DepartmentFlag).SingleOrDefault();

                if (getDeptFlagAdmin.DepartmentFlag == getFrmIDDepartmentFlag)
                {
                    isValid = true;
                }
                
            }

            return isValid;

        }

        //public string ReturnPermission(int AuthID)
        //{
        //    var divQuery = db.AuthDivDeptInfo.Where(x => x.AuthID.Equals(AuthID)).ToList();
        //    var permList = string.Empty;
            
        //    foreach(var div in divQuery)
        //    {
                
        //        //get permNum for each division query
        //        var getPermNums = db.PermDDInfo.Where(x => x.DeptDivInfoID.Equals(div.DeptDivInfoID)).ToList();
                 
        //        //get name for each Perm Num

        //        foreach (var permNum in getPermNums)
        //        {
        //            var getShortNamePerm = db.PermissionKeyForAuthorizer.Where(x => x.PermKeyID.Equals(permNum.PermValue)).SingleOrDefault();

        //            permList += getShortNamePerm.PermShortName + ", ";
        //        }

        //    }

        //    return permList.TrimEnd(' ').TrimEnd(',');


        //}


    }
}