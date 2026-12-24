using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class Authorizers
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FrmID { get; set; }


        //[Key]
        [Required, DatabaseGenerated(DatabaseGeneratedOption.None)]
        //[Required(ErrorMessage = "6 digits EmployeeID is required")]
        [RegularExpression("^[0-9]{6}$", ErrorMessage = "This must be a 6 digits number")]
        public int AuthID { get; set; }


        [Required]
        public string AuthCreator { get; set; }
        
        [Required]
        public string LastName { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string Title { get; set; }

        //authorizer can have either finance or payroll flag, 1 is for finance and 2 is for payroll
        //within the admin screen, you can add them as either finance or payroll and then when they create new entries, it will only go toward that department

        [Required]

        public int DepartmentFlag { get; set; }

        public bool isActive { get; set; }

        public bool isSignatureActive { get; set; }
 
        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }

        //one to many relationship with AuthDivDevtinfo table
        public ICollection<AuthDivDeptInfo> AuthDivDeptInfos { get; set; }

        public Authorizers()
        {
            isSignatureActive = true;
        }

    }
}