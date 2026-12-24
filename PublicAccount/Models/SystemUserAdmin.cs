using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class SystemUserAdmin
    {
        [Key]
        public int UserID { get; set; }

        [Required(ErrorMessage ="Choose user from dropdown")]
        public string WindowsUserAccount { get; set; }

        [Required(ErrorMessage ="Select permission type")]
        public string PermName { get; set; }

        [Required]
        public string PermShortName { get; set;}

        [Required]

        public int DepartmentFlag { get; set; }

        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }
    }
}