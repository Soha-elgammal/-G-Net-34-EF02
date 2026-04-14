using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session02.Models
{
    [Table("StudentsTable",Schema ="Education")]
    internal class Student
    {
       [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StdId { get; set; }
        //---------------------------------
        [MaxLength(190,ErrorMessage ="First Name Can not Be More Than 100 char")]
        [Column("StdFirstName")]
        [Required(ErrorMessage ="First Name Is Required")]
        public string FirstName { get; set; }
        //--------------------------------------
        [Column(TypeName ="varchar")]
        [MaxLength(100)]

        public string LastName { get; set; }
        //------------------
        [MaxLength(100)]
        [EmailAddress]
       
        public string? Email { get; set; }
        //------------------
        [Range(16,30)]
         public int Age { get; set; }
        //-------------------
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";


    }
}
