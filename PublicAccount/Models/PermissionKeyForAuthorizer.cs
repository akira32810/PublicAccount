using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class PermissionKeyForAuthorizer
    {
        [Key]
        public int PermKeyID { get; set; }


        public string PermLongName { get; set; }

        public string PermShortName { get; set; }


        public bool isChecked {get; set;}


        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }
    }
}