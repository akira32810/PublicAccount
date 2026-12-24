using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace PublicAccount.Models
{
    public class SignatureFilesInfo
    {
        [Key]
        public int FileID { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string Path { get; set; }

        [Required]

        public string Combine_Path_and_File { get; set; }

        [Required]
        public string FileType { get; set; }

        [Required, DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateEntry { get; set; }


        public int AuthID { get; set; }

        [ForeignKey("AuthID")]

        public virtual Authorizers Authorizers { get; set; }

    }
}