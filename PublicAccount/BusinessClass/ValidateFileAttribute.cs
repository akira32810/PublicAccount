using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Web;

namespace PublicAccount.BusinessClass
{
    public class ValidateFileAttribute
    {
        public bool IsValidFile(object value)
        {
            var file = value as HttpPostedFileBase;


                var allowedExtensions = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
                var extension = Path.GetExtension(file.FileName).ToLower();
                if (file == null)
                {
                    return false;
                }

                //if (file.ContentLength > 1 * 1024 * 1024)
                //{
                //    return false;
                //}

                else if (!allowedExtensions.Contains(extension))
                {
                    return false;
                }

                else
                    return true;




        }
    }
}