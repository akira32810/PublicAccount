using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class Divisions
    {
        [Key]
        public int DivID { get; set; }

        [Required]
        public string DivisionName { get; set; }

        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }


        public ICollection<Departments> Departments { get; set; }
    }
}