using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class AuthDivDeptInfo
    {
        [Key]
        public int DeptDivInfoID { get; set; }

        public int DivisionPick { get; set; }
        public int DepartmentPick { get; set; }

        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }

        public int AuthID { get; set; }

        [ForeignKey("AuthID")]

        //many to one relationship with authorizer table
        public virtual Authorizers Authorizers { get; set; }

        //tie with permission DD info
        public ICollection<PermDDInfo> PermDDInfos { get; set; }


    }
}