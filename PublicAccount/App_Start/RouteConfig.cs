using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace PublicAccount
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");


            routes.MapRoute("GetDeptsfromDivision",
            "Home/GetDeptsfromDivision",
            new { controller = "Home", action = "GetDeptsfromDivision" },
            new[] { "PublicAccount.Controllers" }
            );

            routes.MapRoute("getSearchADUser",
            "Home/getSearchADUser",
            new { controller = "Home", action = "getSearchADUser" },
            new[] { "PublicAccount.Controllers" }
            );

            routes.MapRoute("DeleteDivisionDepartment",
            "Home/DeleteDivisionDepartment",
            new { controller = "Home", action = "DeleteDivisionDepartment" },
            new[] { "PublicAccount.Controllers" }
            );

            routes.MapRoute("DeleteSignatureFiles",
            "Home/DeleteSignatureFiles",
            new { controller = "Home", action = "DeleteSignatureFiles" },
            new[] { "PublicAccount.Controllers" }
            );

            routes.MapRoute("DeleteDepartment",
            "Home/DeleteDepartment",
            new { controller = "Home", action = "DeleteDepartment" },
            new[] { "PublicAccount.Controllers" }
            );

            routes.MapRoute("GetDeparmentByDivisionID",
            "Home/GetDeparmentByDivisionID",
            new { controller = "Home", action = "GetDeparmentByDivisionID" },
            new[] { "PublicAccount.Controllers" }
            );

            routes.MapRoute("getCheckboxListActive",
              "Home/getCheckboxListActive",
              new { controller = "Home", action = "getCheckboxListActive" },
              new[] { "PublicAccount.Controllers" }
              );


            routes.MapRoute("ModifySystemUserPerm",
           "Home/ModifySystemUserPerm",
           new { controller = "Home", action = "ModifySystemUserPerm" },
           new[] { "PublicAccount.Controllers" }
           );



            routes.MapRoute("isEmpIDExist",
           "Home/isEmpIDExist",
           new { controller = "Home", action = "isEmpIDExist" },
           new[] { "PublicAccount.Controllers" }
           );


            routes.MapRoute("LogEdit",
           "Home/LogEdit",
           new { controller = "Home", action = "LogEdit" },
           new[] { "PublicAccount.Controllers" }
           );


            routes.MapRoute("SearchLogs",
           "Home/SearchLogs",
           new { controller = "Home", action = "SearchLogs" },
           new[] { "PublicAccount.Controllers" }
           );



            routes.MapRoute("PrintPDFLog",
           "Home/PrintPDFLog",
           new { controller = "Home", action = "PrintPDFLog" },
           new[] { "PublicAccount.Controllers" }
           );


            routes.MapRoute("CreateAuth",
              "Home/CreateAuth",
              new { controller = "Home", action = "CreateAuth" },
              new[] { "PublicAccount.Controllers" }
              );

            routes.MapRoute("EditAuth",
              "Home/EditAuth",
              new { controller = "Home", action = "EditAuth" },
              new[] { "PublicAccount.Controllers" }
              );






            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
