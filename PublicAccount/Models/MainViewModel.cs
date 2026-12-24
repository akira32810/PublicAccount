using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PublicAccount.BusinessClass;

namespace PublicAccount.Models
{


    public class MainViewModel
    {
        public Divisions Division { get; set; }

        public Authorizers Authorizer { get; set; }

     

        public PermissionKeyForAuthorizer PermissionKeyForAuthorizer { get; set; }
        public List<PermissionKeyForAuthorizer> PermissionKeyForAuthorizerList { get; set; }

        public List<Departments> Department { get; set; }

        //dropdownlist Division
        public IEnumerable<SelectListItem> DropDownDivision { get; set; }

       

        //dropdownlist Department
        public IEnumerable<SelectListItem> DropDownDepartment_DivisionBased { get; set; }

        //dropdownlist for SystemUserAdminPermission

        public IEnumerable<SelectListItem> DropDownSystemUserPerm { get; set; }

      
        public List<AuthDivDeptInfo> AuthDivDeptInfo { get; set; }

        public PermDDInfo PermDDInfo { get; set; }
        public List<PermDDInfo> PermDDInfos { get; set; }

        public List<SignatureFilesInfo> SignatureFilesInfo { get; set; }

        public List<HttpPostedFileBase> Files { get; set; }



        public SystemUserAdmin SystemUsers { get; set; }

        public List<SystemUserAdmin> SystemUsersList { get; set; }

        //dropdownlist SystemUserList
        public IEnumerable<SelectListItem> DropDownSystemUsers { get; set; }

        //dropdownlist DepartmentFlat

        public IEnumerable<SelectListItem> DropDownDepartmentFlags { get; set; }



        public MainViewModel()
        {
            PublicAccount.Controllers.HomeController thisController = new PublicAccount.Controllers.HomeController();
            DropDownDivision = thisController.getDivisionList();

            DropDownDepartment_DivisionBased = new List<SelectListItem>();
            DropDownSystemUsers = new List<SelectListItem>();

            DropDownDepartmentFlags = new List<SelectListItem>();

            DropDownSystemUserPerm = new List<SelectListItem>()
            {
               new SelectListItem() {Text="View", Value="V" },
               new SelectListItem() {Text="Modify", Value="M"},
               new SelectListItem() {Text="Super", Value="S" }
            };


            
        }


      

    }
}