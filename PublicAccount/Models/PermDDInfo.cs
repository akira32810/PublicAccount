using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class PermDDInfo
    {
        [Key]
        public int PermID { get; set; }

        public int PermValue { get; set; }

        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }

        public int DeptDivInfoID { get; set; }

        [ForeignKey("DeptDivInfoID")]

        //many to one relationship with AuthDivDeptInfo table
        public virtual AuthDivDeptInfo AuthDivDeptInfos { get; set; }

   

    }
}