using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.DirectoryServices;

namespace PublicAccount.BusinessClass
{
    public class ADSearch
    {




        public List<SelectListItem> SearchUsersAD(string User, string absolutePath)
        {

            var userFound = new List<SelectListItem>();

            using (DirectoryEntry entry = new DirectoryEntry("LDAP://DC=example,DC=com"))
            {
              
               
                    using (DirectorySearcher search = new DirectorySearcher(entry))
                    {
                
                    if (absolutePath.ToString().ToLower().Contains("systemuseradmins"))
                    {
                        //find just public user with objectclass
                        search.Filter = "(&(objectClass=user)(anr=" + User + "*))";
                        ////find all users
                        //search.Filter = "(&(anr=" + User + "*))";
                        search.PropertiesToLoad.Add("givenName");   // first name
                        search.PropertiesToLoad.Add("sn");          // last name
                        search.PropertiesToLoad.Add("mail");        // smtp mail address
                        search.PropertiesToLoad.Add("SAMAccountName");
                        search.PropertiesToLoad.Add("Name");
                        search.PropertiesToLoad.Add("department");

                        // perform the search

                        foreach (SearchResult result in search.FindAll())
                        {

                            string Email = string.Empty;

                            string Login = string.Empty;

                            string Name = string.Empty;

                            string department = string.Empty;


                            if ((result.Properties["mail"] != null && result.Properties["mail"].Count > 0) && (result.Properties["SAMAccountName"] != null && result.Properties["SAMAccountName"].Count > 0) && (result.Properties["Name"] != null && result.Properties["Name"].Count > 0) && (result.Properties["department"] != null && result.Properties["department"].Count > 0))
                            {


                                Email = result.Properties["mail"][0].ToString();
                                Login = result.Properties["SAMAccountName"][0].ToString();
                                Name = result.Properties["Name"][0].ToString();
                                department = result.Properties["department"][0].ToString();
                            }
                            if (result.Properties["mail"] != null && result.Properties["mail"].Count > 0)
                            {
                                userFound.Add(new SelectListItem()
                                {
                                    Text = Name + " | " + Email + " | " + Login,
                                    Value = Login

                                });
                            }
                        }

                    }

                    else
                    {
                        ////find all users
                 
                        search.Filter = "(&(anr=" + User + "*))";

                        foreach (SearchResult result in search.FindAll())
                        {
                            string firstName = string.Empty;
                            string lastName = string.Empty;
                            string Email = string.Empty;
                          
                            //string title = string.Empty;
                                                   
                            string title = string.Empty;

                            //loop through all properties and select title
                            //foreach (string propName in result.Properties.PropertyNames)
                            //{
                            //    ResultPropertyValueCollection valueCollection =
                            //    result.Properties[propName];
                            //    foreach (Object propertyValue in valueCollection)
                            //    {
                            //        if (propName.ToLower() == "title")
                            //        {
                            //            test += "" + propName + ": " + propertyValue.ToString() + " || <br/>";
                            //        }
                            //    }
                            //}
                            /*---------------------*/

                            //get title with new value collection
                            ResultPropertyValueCollection valueCollection = result.Properties["title"];

        

                            if ((result.Properties["mail"] != null && result.Properties["mail"].Count > 0) )
                            {


                                lastName = result.Properties["sn"][0].ToString();
                                firstName = result.Properties["givenName"][0].ToString();

                                Email = result.Properties["mail"][0].ToString();

                                //retrieve title
                                foreach (var propertyValue in valueCollection)
                                {

                                    title = propertyValue.ToString();

                                }


                                userFound.Add(new SelectListItem()
                                {
                                   
                                    Text = lastName + ", " + firstName + " | " + Email + " | " + title,// + test ,
                                    Value = lastName + "||" + firstName + "||" + Email + "||" + title

                                });

                            }
                          
                        }
                       

                    }
                }
            }

            return userFound;


        }

        



        public string NameofUser(string creatorlogin)
        {
            string NameofUser = string.Empty;

            using (DirectoryEntry entry = new DirectoryEntry("LDAP://DC=example,DC=com"))
            {
                using (DirectorySearcher search = new DirectorySearcher())
                {
                    search.Filter = "(&(objectClass=user)(anr=" + creatorlogin + "*))";
                    search.PropertiesToLoad.Add("givenName");   // first name
                    search.PropertiesToLoad.Add("sn");          // last name
                    search.PropertiesToLoad.Add("mail");        // smtp mail address
                    search.PropertiesToLoad.Add("SAMAccountName");
                    search.PropertiesToLoad.Add("Name");
                    search.PropertiesToLoad.Add("department");

                    // perform the search
                    SearchResult result = search.FindOne();




                    if (result != null)
                    {
                        if ((result.Properties["mail"] != null && result.Properties["mail"].Count > 0) && (result.Properties["SAMAccountName"] != null && result.Properties["SAMAccountName"].Count > 0) && (result.Properties["Name"] != null && result.Properties["Name"].Count > 0) && (result.Properties["department"] != null && result.Properties["department"].Count > 0))
                        {

                            NameofUser = result.Properties["sn"][0].ToString() + ", " + result.Properties["givenName"][0].ToString();
                        }
                    }

                }

                return NameofUser;

            }
        }



        public string getEmployeeID(string creatorlogin)
        {
            string NameofUser = string.Empty;
            string employeeID = string.Empty;

            using (DirectoryEntry entry = new DirectoryEntry("LDAP://DC=example,DC=com"))
            {
                using (DirectorySearcher search = new DirectorySearcher())
                {
                    search.Filter = "(&(objectClass=user)(anr=" + creatorlogin + "*))";
                    search.PropertiesToLoad.Add("givenName");   // first name
                    search.PropertiesToLoad.Add("sn");          // last name
                    search.PropertiesToLoad.Add("mail");        // smtp mail address
                    search.PropertiesToLoad.Add("SAMAccountName");
                    search.PropertiesToLoad.Add("Name");
                    search.PropertiesToLoad.Add("department");
                    search.PropertiesToLoad.Add("employeeID");


                    // perform the search
                    SearchResult result = search.FindOne();


                    if (result != null)
                    {
                        if ((result.Properties["mail"] != null && result.Properties["mail"].Count > 0) && (result.Properties["SAMAccountName"] != null && result.Properties["SAMAccountName"].Count > 0) && (result.Properties["Name"] != null && result.Properties["Name"].Count > 0) && (result.Properties["department"] != null && result.Properties["department"].Count > 0))
                        {

                            NameofUser = result.Properties["employeeID"][0].ToString();
                        }
                    }

                }

                return NameofUser;

            }
        }


    }
}