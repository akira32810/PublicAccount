using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PublicAccount.Models;
using PublicAccount.Context;
using System.Net;
using System.IO;
using System.Configuration;
using PublicAccount.BusinessClass;
using Rotativa;
using PagedList;



namespace PublicAccount.Controllers
{
    public class HomeController : Controller
    {

        PublicAccountContext db = new PublicAccountContext();


        public static int mainDivisionID = 0;

        private string FilePath = ConfigurationManager.AppSettings["SigFilesPath"];

        public static string errorMSG = "Save failed, please contact administrator";


        public static string absPath = string.Empty;


        private string ServiceUsername = ConfigurationManager.AppSettings["ServiceAccountUser"];
        private string ServicePass = ConfigurationManager.AppSettings["ServiceAccountPass"];




        #region grab divisions and departments for dropdown, get checkbox list items
        //Divisons & Departments, checkbox list Info

        //[HttpGet]

        ////public  List<SelectListItem> getDivDropDown()
        //public List<SelectListItem> getDivDropDown()
        //{

        //    List<SelectListItem> divlist = new List<SelectListItem>();

        //    var list = db.Division.OrderBy(x => x.DivisionName).ToList();

        //    foreach (var temp in list)
        //    {
        //        divlist.Add(new SelectListItem() { Text = temp.DivisionName, Value = temp.DivID.ToString() });
        //    }

        //    return divlist;

        // //  ViewBag.divitems = divlist;


        //}

        [HttpGet]
        public IEnumerable<SelectListItem> getDivisionList()
        {
        
            var data = db.Division.OrderBy(x => x.DivisionName).ToList();

            var list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "", Text = "---Select Division----", Selected = true });
            foreach (var temp in data)
            {

                 list.Add(new SelectListItem() { Value = temp.DivID.ToString(), Text = temp.DivisionName });

            }

            return list;

        }

        public IEnumerable<SelectListItem> DepartmentsDD()
        {

            var list = new List<SelectListItem>();

                list.Add(new SelectListItem() { });

            return list;


        }


        public IEnumerable<SelectListItem> getDepartmentSystemUser()
        {
            var DeptList = new List<SelectListItem>();

            var dbAdminUser = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount.ToLower().Equals(User.Identity.Name.ToLower())).SingleOrDefault();

            if (dbAdminUser != null)
            {
                if (dbAdminUser.DepartmentFlag.Equals(1))
                {

                    DeptList.Add(new SelectListItem() {Text="Finance", Value="1" });
                }
                
                else if (dbAdminUser.DepartmentFlag.Equals(2))
                {
                    DeptList.Add(new SelectListItem() { Text = "Payroll", Value = "2" });
                }
            }
           



            return DeptList;
        }


        [HttpGet]
        public ActionResult GetDeparmentByDivisionID(int divID)
        {
            try
            {
                var deptlist = db.Department.Where(x => x.DivID.Equals(divID)).ToList();

                var list = new List<SelectListItem>();

                if (deptlist != null)
                {
                    foreach (var temp in deptlist)
                    {
                        list.Add(new SelectListItem() { Value = temp.DEid.ToString(), Text = temp.DeptName });
                    }

                }

                return Json(list, JsonRequestBehavior.AllowGet);


            }

            catch
            {
                return Content("There is an error");
            }

          
        }


        [HttpGet]

        public ActionResult getSearchADUser(string User)
        {
           
            try
            {
               
                ADSearch searchUser = new ADSearch();

                return Json(searchUser.SearchUsersAD(User, absPath), JsonRequestBehavior.AllowGet);
                
            }

            catch
            {
                return Json(errorMSG, JsonRequestBehavior.AllowGet);
            }
        }





      
        public List<PermissionKeyForAuthorizer> getCheckbox()
        {
         
            List<PermissionKeyForAuthorizer> checkboxList = new List<PermissionKeyForAuthorizer>();

            var list = db.PermissionKeyForAuthorizer.OrderBy(x => x.PermLongName).ToList();

            foreach(var temp in list)
            {
                checkboxList.Add(new PermissionKeyForAuthorizer() {  PermKeyID = temp.PermKeyID, PermLongName = temp.PermLongName });
            }


            return checkboxList;


  
          
        }

        //not in  use
        //public List<SelectList> CheckboxPermissionList()
        //{
        
        //    var list = db.PermissionKeyForAuthorizer.OrderBy(x => x.PermLongName).ToList();

        //    var checkboxList = new List<SelectList>();
        //    foreach (var temp in list)
        //    {
        //        checkboxList.Add(new SelectList(temp.PermLongName));
        //    }

        //    return checkboxList;

        //}


        public ActionResult getCheckboxListActive(int divID)
        {
            var listcheckString = new List<int>();
            try
            {
                var checkmarkIDs = db.PermDDInfo.Where(x => x.DeptDivInfoID.Equals(divID)).ToList();


                if (checkmarkIDs != null)
                {
                    foreach (var mark in checkmarkIDs)
                    {
                        listcheckString.Add(mark.PermValue);
                        //listcheckString += mark.PermValue + ",";
                    }

                }

                return Json(listcheckString, JsonRequestBehavior.AllowGet);

            }

            catch
            {
                return Json(listcheckString, JsonRequestBehavior.AllowGet);

            }

        }

        #endregion


        //[HttpGet]
        //public ActionResult Index()
        //{
        //    var listIndex = db.Authorizer.ToList();
        //    return View(listIndex);
        //}


        
        public ActionResult Index(string sortOrder, string currentFilter, string searchString, int? page, string active, string DepartmentChoice)
        {
            /*A ViewBag property provides the view with 
            the current sort order, because this must be included in the paging links in order
            to keep the sort order the same while paging:
            */        
            ViewBag.CurrentSort = sortOrder;

            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.IDSortParm = sortOrder == "AuthID_Asc" ? "AuthID_Desc" : "AuthID_Asc";

            //ViewBag.DateSortParm = sortOrder == "Date" ? "date_desc" : "Date";

            if (searchString != null)
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            if (!string.IsNullOrEmpty(Request.QueryString["DepartmentChoice"]))
            {

                DepartmentChoice = Request.QueryString["DepartmentChoice"].ToString();
            }
            else
            {
                DepartmentChoice = null;
            }

            ViewBag.DepartmentChoice = DepartmentChoice;

            ViewBag.CurrentFilter = searchString;

            ViewBag.Active = active;




            //default get active user only
            //var authorizer = from s in db.Authorizer
            //                 where s.isActive.Equals(true)
            //               select s;
            var getDepartmentFlag = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount.Equals(User.Identity.Name)).Select(y => y.DepartmentFlag).SingleOrDefault();

            var authorizer = from Auth in db.Authorizer
                             where Auth.isActive.Equals(true) && Auth.DepartmentFlag.Equals(getDepartmentFlag)
                             select Auth;

            if (string.IsNullOrEmpty(currentFilter))
            {

                //if (active == "true" && (DepartmentChoice == null || DepartmentChoice == "0"))
                //{
                //    authorizer = from s in db.Authorizer
                //                 select s;

                //}


                if (active == "true")
                {
                    authorizer = from Auth in db.Authorizer
                                 where Auth.DepartmentFlag.Equals(getDepartmentFlag)
                                 select Auth;

                }


                //else if (DepartmentChoice == "1" && active == "false")
                //{
                //    authorizer = from s in db.Authorizer
                //                 where s.DepartmentFlag == 1 && s.isActive == true
                //                 select s;
                //}

                //else if (DepartmentChoice == "1" && active == "true")
                //{
                //    authorizer = from s in db.Authorizer
                //                 where s.DepartmentFlag == 1
                //                 select s;
                //}

                //else if (DepartmentChoice == "2" && active == "false")
                //{
                //    authorizer = from s in db.Authorizer
                //                 where s.DepartmentFlag == 2 && s.isActive == true
                //                 select s;
                //}

                //else if (DepartmentChoice == "2" && active == "true")
                //{
                //    authorizer = from s in db.Authorizer
                //                 where s.DepartmentFlag == 2
                //                 select s;
                //}

            }

            else if (!string.IsNullOrEmpty(currentFilter))
            {
                bool isInActive = false;

                if (!string.IsNullOrEmpty(active))
                {
                    isInActive = Convert.ToBoolean(active);
                    if (isInActive == true)
                    {
                        authorizer = (from Auth in db.Authorizer
                                      join ADI in db.AuthDivDeptInfo on Auth.FrmID equals ADI.AuthID
                                      join Div in db.Division on ADI.DivisionPick equals Div.DivID
                                      join Dept in db.Department on ADI.DepartmentPick equals Dept.DEid
                                      where (Auth.LastName.Contains(currentFilter) || Auth.FirstName.Contains(currentFilter) ||
                                      Auth.AuthID.ToString().Contains(currentFilter) ||
                                      Dept.DeptName.Contains(currentFilter) || Div.DivisionName.Contains(currentFilter)) &&
                                      Auth.DepartmentFlag.Equals(getDepartmentFlag)
                                      select Auth).Distinct();
                    }

                    else if (isInActive == false)
                    {
                        authorizer = (from Auth in db.Authorizer
                                      join ADI in db.AuthDivDeptInfo on Auth.FrmID equals ADI.AuthID
                                      join Div in db.Division on ADI.DivisionPick equals Div.DivID
                                      join Dept in db.Department on ADI.DepartmentPick equals Dept.DEid
                                      where (Auth.LastName.Contains(currentFilter) || Auth.FirstName.Contains(currentFilter) ||
                                      Auth.AuthID.ToString().Contains(currentFilter) ||
                                      Dept.DeptName.Contains(currentFilter) || Div.DivisionName.Contains(currentFilter)) &&
                                      (Auth.DepartmentFlag.Equals(getDepartmentFlag) && Auth.isActive.Equals(true))
                                      select Auth).Distinct();
                    }

                }

            }



            #region commented out for department flag view
            //else if(!string.IsNullOrEmpty(currentFilter))
            //{
            //    int department_choice = 0;
            //    bool isInActive = false;


            //    if (DepartmentChoice != "0" && !string.IsNullOrEmpty(DepartmentChoice) && !string.IsNullOrEmpty(active))
            //    {

            //        department_choice = Convert.ToInt32(DepartmentChoice);
            //        isInActive = Convert.ToBoolean(active);


            //        //   authorizer = authorizer.Where(x => x.LastName.Contains(searchString) || x.FirstName.Contains(searchString) || x.AuthID.ToString().Contains(searchString) || );
            //        if (isInActive == true)
            //        {
            //            authorizer = (from Auth in db.Authorizer
            //                         join ADI in db.AuthDivDeptInfo on Auth.FrmID equals ADI.AuthID
            //                         join Div in db.Division on ADI.DivisionPick equals Div.DivID
            //                         join Dept in db.Department on ADI.DepartmentPick equals Dept.DEid
            //                         where (Auth.LastName.Contains(currentFilter) || Auth.FirstName.Contains(currentFilter) ||
            //                         Auth.AuthID.ToString().Contains(currentFilter) ||
            //                         Dept.DeptName.Contains(currentFilter) || Div.DivisionName.Contains(currentFilter)) &&
            //                         Auth.DepartmentFlag.Equals(department_choice)
            //                         select Auth).Distinct();
            //        }
            //        else
            //        {
            //            if (isInActive == false)
            //            {
            //                authorizer = (from Auth in db.Authorizer
            //                             join ADI in db.AuthDivDeptInfo on Auth.FrmID equals ADI.AuthID
            //                             join Div in db.Division on ADI.DivisionPick equals Div.DivID
            //                             join Dept in db.Department on ADI.DepartmentPick equals Dept.DEid
            //                             where (Auth.LastName.Contains(currentFilter) || Auth.FirstName.Contains(currentFilter) ||
            //                             Auth.AuthID.ToString().Contains(currentFilter) ||
            //                             Dept.DeptName.Contains(currentFilter) || Div.DivisionName.Contains(currentFilter)) &&
            //                             (Auth.DepartmentFlag.Equals(department_choice) && Auth.isActive.Equals(true))
            //                             select Auth).Distinct();
            //            }
            //        }

            //    }
            //    else if (DepartmentChoice == "0" && !string.IsNullOrEmpty(DepartmentChoice) && !string.IsNullOrEmpty(active))
            //    {

            //        isInActive = Convert.ToBoolean(active);

            //        if (isInActive == true)
            //        {
            //            authorizer = (from Auth in db.Authorizer
            //                          join ADI in db.AuthDivDeptInfo on Auth.FrmID equals ADI.AuthID
            //                          join Div in db.Division on ADI.DivisionPick equals Div.DivID
            //                          join Dept in db.Department on ADI.DepartmentPick equals Dept.DEid
            //                          where (Auth.LastName.Contains(currentFilter) || Auth.FirstName.Contains(currentFilter) ||
            //                          Auth.AuthID.ToString().Contains(currentFilter) ||
            //                          Dept.DeptName.Contains(currentFilter) || Div.DivisionName.Contains(currentFilter))
            //                          select Auth).Distinct();
            //        }
            //        else
            //        {
            //            if (isInActive == false)
            //            {
            //                authorizer = (from Auth in db.Authorizer
            //                            join ADI in db.AuthDivDeptInfo on Auth.FrmID equals ADI.AuthID
            //                             join Div in db.Division on ADI.DivisionPick equals Div.DivID
            //                             join Dept in db.Department on ADI.DepartmentPick equals Dept.DEid
            //                             where (Auth.LastName.Contains(currentFilter) || Auth.FirstName.Contains(currentFilter) ||
            //                             Auth.AuthID.ToString().Contains(currentFilter) ||
            //                             Dept.DeptName.Contains(currentFilter) || Div.DivisionName.Contains(currentFilter)) &&
            //                             (Auth.isActive.Equals(true))
            //                             select Auth).Distinct();
            //            }
            //        }
            //    }
            //}

            #endregion
            switch (sortOrder)
            {
                case "name_desc":
                    authorizer = authorizer.OrderByDescending(s => s.LastName);
                    break;

                case "AuthID_Asc":
                    authorizer = authorizer.OrderBy(s => s.FrmID);
                    break;

                case "AuthID_Desc":
                    authorizer = authorizer.OrderByDescending(s => s.FrmID);
                    break;
                //case "Date":
                //    authorizer = authorizer.OrderBy(s => s.EnrollmentDate);
                //    break;
                //case "date_desc":
                //    authorizer = authorizer.OrderByDescending(s => s.EnrollmentDate);
                //    break;
                default:
                    authorizer = authorizer.OrderBy(s => s.LastName);
                    break;
            }

            int pageSize = 5;
            int pageNumber = (page ?? 1);
            return View(authorizer.ToPagedList(pageNumber, pageSize));

            //return View(authorizer.ToList());
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        #region create/edit authorizer

        [HttpGet]
        public ActionResult CreateAuth()
        {

            MainViewModel mymodel = new MainViewModel();



            //get abspath variable
            absPath = Request.Url.AbsolutePath.ToString();

            PermissionView auth = new PermissionView();

            if (!auth.SuperUserValidate() && !auth.ModUserValidate())
            {
                return RedirectToAction("Index");
            }


          //  getCheckbox();

            //adding blank list of division/department user belong to
            var AuthDivDeptInfo = new List<AuthDivDeptInfo>
            {
                new AuthDivDeptInfo { }
            };

            mymodel.AuthDivDeptInfo = AuthDivDeptInfo;

            //adding blank list of files user will upload 
            var SignatureFilesInfo = new List<SignatureFilesInfo>
            {
                new SignatureFilesInfo { }
            };

            mymodel.SignatureFilesInfo = SignatureFilesInfo;

            mymodel.DropDownDivision = getDivisionList();

            //department dropdown based on division
            mymodel.DropDownDepartment_DivisionBased = DepartmentsDD();

            //get checkboxlist for all permission
            mymodel.PermissionKeyForAuthorizerList = getCheckbox();

            return View(mymodel);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //use this as ajax function later if needed
        public ActionResult CreateAuth(MainViewModel mymodel, FormCollection form)
        {
            try
            {

                var errorstr = string.Empty;
                int x = 0;
                var permcount = 0;

              
                if (ModelState.IsValid)
                {
                    //got to open connection before set identity_insert to on
                    //db.Database.Connection.Open();

                    //db.Database.ExecuteSqlCommand("SET IDENTITY_INSERT dbo.authorizers ON");

                    //get departmentflag

                    var SystemAdminExist = db.SystemUsersAdmin.Where(z => z.WindowsUserAccount.ToLower().Equals(User.Identity.Name.ToLower())).FirstOrDefault();

                    if (SystemAdminExist != null)
                    {
                       
                        mymodel.Authorizer.DepartmentFlag = SystemAdminExist.DepartmentFlag;
                    }



                    db.Authorizer.Add(mymodel.Authorizer);
                    
                    foreach (var i in mymodel.AuthDivDeptInfo)
                    {
                        if (!string.IsNullOrEmpty(form["AuthDivDeptInfo[" + x + "].DivisionPick"].ToString()) && !string.IsNullOrEmpty(form["Permvalues[" + x + "]"].ToString()))
                        {
                            //permission list to be added
                            List<string> permlist = form["Permvalues[" + x + "]"].ToString().Split(',').ToList();
                            //need for primary key temp generation so it doesn't error out. Value must be 0 or less
                            //minus 1 every time after finishing the loop to get negative value
                            i.DeptDivInfoID = x - 1;

                            //add foreign key from AuthID model
                            i.AuthID = mymodel.Authorizer.FrmID;
                        //    i.AuthID = mymodel.Authorizer.AuthID;


                            db.AuthDivDeptInfo.Add(i);

                            //loop through the string and add to database for permissions
                            foreach (var perm in permlist)
                            {
                                var PermDD = new PermDDInfo();
                                //temp primary id to store, value must be 0 or less
                                PermDD.PermID = permcount;
                                //get foreign key from the main id of the first loop
                                PermDD.DeptDivInfoID = i.DeptDivInfoID;
                                PermDD.PermValue = Convert.ToInt32(perm);

                                db.PermDDInfo.Add(PermDD);
                                //minus 1 every time after finishing the loop to get negative value
                                permcount--;
                            }

                            x++;
                        }
                    }

                    //files upload

           
                        foreach (var file in mymodel.Files)
                        {
                        if (file != null)
                        {
                            var newGuid = Guid.NewGuid();

                            var sigFilesUpload = new SignatureFilesInfo();
                           
                            sigFilesUpload.FileName = newGuid+"_"+Path.GetFileName(file.FileName);
                            sigFilesUpload.FileType = file.ContentType;
                            sigFilesUpload.Path = FilePath;
                            //add foreign key for file
                            sigFilesUpload.AuthID = mymodel.Authorizer.FrmID;
                      
                            var filename = string.Empty;
                            var pathCombine = string.Empty;
                            if (file != null && file.ContentLength > 0)
                            {

                                filename = Path.GetFileName(file.FileName);
                                pathCombine = Path.Combine(FilePath, newGuid+"_"+filename);
                                file.SaveAs(pathCombine);
                            }

                            sigFilesUpload.Combine_Path_and_File = pathCombine;

                            //add entry

                            db.SignatureFilesInfo.Add(sigFilesUpload);
                        }
                        }
                    
                    
                    //save all to database in one go

                    db.SaveChanges();

                    //logging user Create

                    LogCreate(mymodel.Authorizer.AuthCreator, mymodel.Authorizer.AuthID, mymodel.Authorizer.LastName, mymodel.Authorizer.FirstName);
                    

        
                }
          
                    return Json(new { url = Url.Action("Index", "Home") });
                //else
                //{
                //    //display why model is invalid by saving error into a string
                //    var errors =  ModelState.Values.SelectMany(v => v.Errors);
                    
                //    foreach(var e in errors)
                //    {
                     
                //        errorstr += e.ErrorMessage.ToString() + "<br/>";
                //    }

                //    if (string.IsNullOrEmpty(errorstr))
                //    {
                //        errorstr = "Success!";
                //    }
                //}

                // return RedirectToAction("Index"); 
                //redirect back to home
            

            }

            catch (Exception e)
            {

                return Json(errorMSG, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public ActionResult EditAuth(int? id)
        {

            //get abspath variable
            absPath = Request.Url.AbsolutePath.ToString();

            //getDivDropDown();

            ViewBag.CurrentID = id;

            MainViewModel mymodel = new MainViewModel();

            mymodel.Authorizer = db.Authorizer.Find(id);

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //get existing files
            var SigFiles = db.SignatureFilesInfo.Where(x => x.AuthID == id).ToList();

            mymodel.SignatureFilesInfo = SigFiles;



            //get default value list
            mymodel.DropDownDivision = getDivisionList();

            //department dropdown based on division
            mymodel.DropDownDepartment_DivisionBased = DepartmentsDD();

            var AuthDivDeptInfo = db.AuthDivDeptInfo.Where(x => x.AuthID == id).ToList();
            if (AuthDivDeptInfo.Count == 0)
            {
                AuthDivDeptInfo = new List<AuthDivDeptInfo>()
                {
                     new AuthDivDeptInfo { }
                };
                mymodel.AuthDivDeptInfo = AuthDivDeptInfo;
            }

            else {
                mymodel.AuthDivDeptInfo = AuthDivDeptInfo;
            }


            var checkboxlist = getCheckbox();

            mymodel.PermissionKeyForAuthorizerList = checkboxlist;


            return View(mymodel);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAuth(MainViewModel mymodel,FormCollection form)
        {
        
            try
            {
               
                int x_in = 0;
                int permcount = 0;
                int deptdivID = 0;


                if (ModelState.IsValid)
                {

                    //got to open connection before set identity_insert to on

                    var SystemAdminExist = db.SystemUsersAdmin.Where(z => z.WindowsUserAccount.ToLower().Equals(User.Identity.Name.ToLower())).FirstOrDefault();

                    if (SystemAdminExist != null)
                    {

                        mymodel.Authorizer.DepartmentFlag = SystemAdminExist.DepartmentFlag;
                    }


                    db.Entry(mymodel.Authorizer).State = System.Data.Entity.EntityState.Modified;

                    foreach (var ADDI in mymodel.AuthDivDeptInfo)
                    {
                        if (!string.IsNullOrEmpty(form["AuthDivDeptInfo[" + x_in + "].DivisionPick"].ToString()) && !string.IsNullOrEmpty(form["Permvalues[" + x_in + "]"].ToString()))
                        {
                            //permission list to be added
                            List<string> permlist = form["Permvalues[" + x_in + "]"].ToString().Split(',').ToList();

                            var b = db.AuthDivDeptInfo.Where(x => x.DeptDivInfoID.Equals(ADDI.DeptDivInfoID)).FirstOrDefault();

                            if (b != null)
                            {
                                b.DivisionPick = ADDI.DivisionPick;
                                b.DepartmentPick = ADDI.DepartmentPick;
                            }

                            else
                            {
                                ADDI.DeptDivInfoID = deptdivID;
                                ADDI.AuthID = mymodel.Authorizer.FrmID;
                                db.AuthDivDeptInfo.Add(ADDI);
                                //decrease autdevdivid to add new ones
                                deptdivID--;

                            }

                            var checkList = db.PermDDInfo.Where(x => x.DeptDivInfoID.Equals(ADDI.DeptDivInfoID)).ToList();
                            if (checkList != null)
                            {
                                db.PermDDInfo.RemoveRange(checkList);
                            }
                            foreach (var perm in permlist)
                            {
                                var PermDD = new PermDDInfo();
                                //temp primary id to store, value must be 0 or less
                                PermDD.PermID = permcount;
                                //get foreign key from the main id of the first loop
                                PermDD.DeptDivInfoID = ADDI.DeptDivInfoID;
                                PermDD.PermValue = Convert.ToInt32(perm);

                                db.PermDDInfo.Add(PermDD);
                                //minus 1 every time after finishing the loop to get negative value
                                permcount--;
                            }
                            //increase permvalues
                            x_in++;

                        }
                    
                    }

                    foreach (var file in mymodel.Files)
                    {

                        if (file != null)
                        {
                            var newGuid = Guid.NewGuid();

                            var sigFilesUpload = new SignatureFilesInfo();

                            sigFilesUpload.FileName = newGuid + "_" + Path.GetFileName(file.FileName);
                            sigFilesUpload.FileType = file.ContentType;
                            sigFilesUpload.Path = FilePath;
                            //need authID
                            sigFilesUpload.AuthID = mymodel.Authorizer.FrmID;
                               

                            var filename = string.Empty;
                            var pathCombine = string.Empty;
                            if (file != null && file.ContentLength > 0)
                            {

                                filename = Path.GetFileName(file.FileName);
                                pathCombine = Path.Combine(FilePath, newGuid + "_" + filename);
                                file.SaveAs(pathCombine);
                            }

                            sigFilesUpload.Combine_Path_and_File = pathCombine;

                            //add entry

                            db.SignatureFilesInfo.Add(sigFilesUpload);
                        }

                
                    }

                    //get files saved.

                    db.SaveChanges();
                    db.Database.Connection.Close();
                    return Json(new { url = Url.Action("Index", "Home") });
                }
    //            var errors = ModelState
    //.Where(x => x.Value.Errors.Count > 0)
    //.Select(x => new { x.Key, x.Value.Errors })
    //.ToArray();

                // //return Json(new { url = Url.Action("Index", "Home") });

                return Json(errorMSG, JsonRequestBehavior.AllowGet);

            }


            catch
            {
                return Json(errorMSG, JsonRequestBehavior.AllowGet);
              //  Response.Write(e);
                //return View(mymodel);
                //return Content("Something went wrong. Cannot save Data");
            }
        }


        #endregion

        #region DivDept add/edit


        [HttpGet]
        public ActionResult DivDeptAdmin()
        {

            PermissionView auth = new PermissionView();

            if (!auth.SuperUserValidate())
            {
                return RedirectToAction("Index");
            }


            MainViewModel mymodel = new MainViewModel();

            var deplist = new List<Departments>()
            {
                new Departments {  }
            };

            mymodel.Department = deplist;

            return View(mymodel);
        }
        


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DivDeptAdmin(MainViewModel mymodel)
        {
  

            try
            {
                if (ModelState.IsValid)
                {
                    db.Division.Add(mymodel.Division);

                    foreach(var i in mymodel.Department)
                    {
                        db.Department.Add(i);
                    }

                    db.SaveChanges();

                }
                return RedirectToAction("DivDeptAdmin");

            }

            catch (Exception e)
            {
                Response.Write("There is an error, try again later");
                //Response.Write(e);
                return View(mymodel);

            }


        }

        [HttpGet]

        public ActionResult GetDeptsfromDivision(int divID)
        {
            MainViewModel mymodel = new MainViewModel();


            if (divID.ToString() != "NaN")
            {
                //get division id for global usage (ex. edit)
                mainDivisionID = divID;

                var findDepartments = db.Department.Where(x => x.DivID == divID).ToList();


                mymodel.Department = findDepartments;
            }

            return PartialView("_EditDepartments", mymodel);
       
        }

        [HttpGet]
        public ActionResult EditDivDeptAdmin()
        {
            //get division dropdown
            //getDivDropDown();

            PermissionView auth = new PermissionView();

            if (!auth.SuperUserValidate())
            {
                return RedirectToAction("Index");
            }


            MainViewModel mymodel = new MainViewModel();

            var deplist = new List<Departments>()
            {
                new Departments {  }
            };

            mymodel.Department = deplist;

            return View(mymodel);
        }

        [HttpPost]

        public ActionResult EditDivDeptAdmin(MainViewModel mymodel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    db.Entry(mymodel.Division).State = System.Data.Entity.EntityState.Modified;

                    foreach (var i in mymodel.Department)
                    {
                        var b = db.Department.Where(x => x.DEid.Equals(i.DEid)).FirstOrDefault();
                        
                        if (b != null)
                        {
                            if (!string.IsNullOrEmpty(i.DeptName))
                            {
                                b.DeptName = i.DeptName;
                            }
                        }

                        else
                        {
                            if (!string.IsNullOrEmpty(i.DeptName))
                            {
                                //Id came from static variable after adding
                                i.DivID = Convert.ToInt32(mainDivisionID);
                                db.Department.Add(i);
                            }
                        }

                    }
                    db.SaveChanges();

                    //   return Content("<div style='font-weight: bold; color: green;'>Your results have been saved</div>", "text/html");

                    var refreshdepartments = db.Department.Where(x => x.DivID == mainDivisionID).ToList();

                    mymodel.Department = refreshdepartments;

                    return PartialView("_EditDepartments", mymodel);

                }


            }


            catch (Exception e)
            {
                // return Content("<div style='font-weight: bold; color: red;'>Saving failed, try again later.</div>", "text/html");
                return Content(e.ToString());
            }


            //   return Content("<div style='font-weight: bold; color: red;'>Saving failed, try again later.</div>", "text/html");
            return View(mymodel);

        }

        //Add & edit SystemUsers Admin

        [HttpGet]
        public ActionResult SystemUserAdmins()
        {
            //get abspath variable
            absPath = Request.Url.AbsolutePath.ToString();
            PermissionView auth = new PermissionView();

            if (!auth.SuperUserValidate())
            {
                return RedirectToAction("Index");
            }

         
            MainViewModel mymodel = new MainViewModel();
            
           
            
            var userList = db.SystemUsersAdmin.OrderBy(x=>x.DepartmentFlag).ToList();

            //var selecteditem = db.SystemUsersAdmin.Where(x => x.UserID.Equals(mymodel.SystemUsers.UserID)).SingleOrDefault();

            //mymodel.SystemUsers.PermShortName = selecteditem.PermShortName;

            mymodel.DropDownDepartmentFlags = getDepartmentSystemUser();


            mymodel.SystemUsersList = userList;

            return View(mymodel);

        }


        [HttpPost]

        public ActionResult SystemUserAdmins(MainViewModel mymodel)
        {

            try
            {

                if (ModelState.IsValid)
                {
                    var checkifUserExist = db.SystemUsersAdmin.Where(x => x.WindowsUserAccount == mymodel.SystemUsers.WindowsUserAccount).SingleOrDefault();

                    if (checkifUserExist == null)
                    {
                        db.SystemUsersAdmin.Add(mymodel.SystemUsers);
                        db.SaveChanges();
                        return RedirectToAction("SystemUserAdmins");
                    }


                }
               //get model for listing authorize users below
                var userList = db.SystemUsersAdmin.ToList();

                mymodel.SystemUsersList = userList;

                ModelState.AddModelError("", "User already exists below, please modify that record.");
                return View(mymodel);
            }

            catch
            {
                return Content("There is an error, please contact administrator");
            }
                
        }

        [HttpPost]

        public ActionResult ModifySystemUserPerm(int UserID, string PermnName, string PermShortName)
        {

            try {
                var systemUser = db.SystemUsersAdmin.Where(x => x.UserID.Equals(UserID)).SingleOrDefault();


                if (systemUser != null)
                {
                    systemUser.PermName = PermnName;
                    systemUser.PermShortName = PermShortName;

                    db.SaveChanges();

                    return Json("Permission saved", JsonRequestBehavior.AllowGet);
                }

                return Json("No record available", JsonRequestBehavior.AllowGet);

            }

            catch
            {
                return Json(errorMSG, JsonRequestBehavior.AllowGet);
            }
            

        }

        [HttpPost]
        public void DeleteDepartment(int deptID)
        {

            PermissionView auth = new PermissionView();

            if (auth.SuperUserValidate())
            {

                var myquery = db.Department.Where(x => x.DEid.Equals(deptID)).SingleOrDefault();


                if (myquery != null)
                {
                    db.Department.Remove(myquery);
                    db.SaveChanges();

                }
            }
        }

        [HttpPost] 
        public void DeleteDivisionDepartment(int deptID, int authID)
        {

            PermissionView auth = new PermissionView();

            if (auth.SuperUserValidate() || auth.ModUserValidate())
            {

                var myquery = db.AuthDivDeptInfo.Find(deptID);

                //   var errorStr = "Cannot delete entry, contact Administrator";

                //var authID = Convert.ToInt32(Url.RequestContext.RouteData.Values["id"]);

                if (myquery != null)
                {
                    db.AuthDivDeptInfo.Remove(myquery);
                    db.SaveChanges();

                }

            }


        }

        [HttpPost]

        public void DeleteSignatureFiles(int fileID)
        {
            PermissionView auth = new PermissionView();

            if (auth.SuperUserValidate() || auth.ModUserValidate())
            {

                var myquery = db.SignatureFilesInfo.Find(fileID);

                if (myquery != null)
                {
                    //delete file off drive

                    if (System.IO.File.Exists(@"" + myquery.Combine_Path_and_File + ""))
                    {
                        System.IO.File.Delete(@"" + myquery.Combine_Path_and_File + "");
                    }

                    db.SignatureFilesInfo.Remove(myquery);
                    db.SaveChanges();
                }
            }
        }


        //use actionlink without post to delete admin users
        public ActionResult DeleteSystemUser(int UserID)
        {
            try
            {
                var findSystemUser = db.SystemUsersAdmin.Find(UserID);

                if (findSystemUser != null)
                {

                    db.SystemUsersAdmin.Remove(findSystemUser);
                    db.SaveChanges();
                }

                return RedirectToAction("SystemUserAdmins");

            }



            catch {
                return Content("error removing user, try again later");
            }


        }


        #endregion


        #region check to see if empID exist

        [HttpGet]
        public ActionResult isEmpIDExist(int id)
        {
            try
            {
                //get department flag from user creator
                var dFlag = db.SystemUsersAdmin.Where(y => y.WindowsUserAccount.ToLower().Equals(User.Identity.Name.ToLower())).Select(z => z.DepartmentFlag).FirstOrDefault();

                //make sure that the department flag with the employee ID doesn't exist already
                var dbFind = db.Authorizer.Where(x => x.AuthID.Equals(id) && x.DepartmentFlag.Equals(dFlag)).SingleOrDefault();

                if (dbFind != null)
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }

            catch (Exception c)
            {
                Response.Write(c.ToString());
            }

            return Json(false,JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region logging Create and Edit User Mode / View Logs

        //log create
        public void LogCreate(string Creator, int EmpID, string EmpLastName, string EmpFirstName)
        {
            try {
                //creating object
                LogSystem LogCreateUser = new LogSystem
                {
                    Creator_Editor = Creator,
                    UserCreate_Edit = EmpID,
                    Description = "Create user:" + EmpID + "(" + EmpLastName + ", " + EmpFirstName + ")"

                };

                //add object
                db.LoggingSystem.Add(LogCreateUser);
                db.SaveChanges();
            }

            catch
            {
                Response.Write("Error Logging Create, try again later");
            }
            


        }

       [HttpPost]
        public void LogEdit(string Creator, int EmpID, string Desc)
        {
            LogSystem LogEditUser = new LogSystem
            {
                Creator_Editor = Creator,
                UserCreate_Edit = EmpID,
                Description = Desc

            };

            //add object
            db.LoggingSystem.Add(LogEditUser);
            db.SaveChanges();

        }

        [HttpGet]

        public ActionResult SALogs()
        {
      

            var logs = db.LoggingSystem.OrderByDescending(x => x.DateEntry);
            return View(logs);
        }

        public ActionResult SearchLogs(string Query)
        {
            var searchlog = db.LoggingSystem.Where(x => x.Description.Contains(Query) || x.UserCreate_Edit.ToString().Contains(Query) || x.Creator_Editor.Contains(Query));

            if (string.IsNullOrEmpty(Query))
            {
                searchlog = db.LoggingSystem.OrderByDescending(x => x.DateEntry);
            }

            return PartialView("_SALogs",searchlog);
        }

        //print pdf

        [HttpGet]
        public ActionResult PrintPDFLog(string Query)
        {
            //return PDF based on string above
            return new ActionAsPdf("SearchLogs", new { Query = Query }) {FileName="log.pdf",CustomSwitches = "--username " + ServiceUsername + " --password " + ServicePass };

        }

        #endregion

        #region return login in json
        //implent in jsonpresult class
        [HttpGet]
       
        public ActionResult CallLogin()
        {
           var user= System.Web.HttpContext.Current.User.Identity.Name;
            var user_short = user.ToLower().Replace("public\\", "");
            ADSearch getuserdata = new ADSearch();
            return new JsonpResult
            {
                Data = new { login = user, empID = getuserdata.getEmployeeID(user_short) },
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };

        }


        #endregion


    }
}