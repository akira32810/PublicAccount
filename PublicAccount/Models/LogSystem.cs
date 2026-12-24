using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class LogSystem
    {
        [Key]
        public int ID { get; set; }


        [Required]
        public string Creator_Editor { get; set; }

        [Required]
        public int UserCreate_Edit { get; set; }

        [Required]
        public string Description { get; set; }


        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }

    }
}