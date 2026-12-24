using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class Departments
    {
        [Key]
        public int DEid { get; set; }

        
        [Required(ErrorMessage = "Department is required")]
        public string DeptName { get; set; }

        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }

        public int DivID { get; set; }

        [ForeignKey("DivID")]

        public virtual Divisions Divisions { get; set; }


    }
}