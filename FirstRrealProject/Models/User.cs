using System.ComponentModel.DataAnnotations;

namespace FirstRrealProject.Models
{
    public class User
    {
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage = "الاسم مطلوب")]
        [MaxLength(50)] public string Name { get; set; }    
        public Gender _Gender { get; set; }
        [Required (ErrorMessage ="Passward Not Vaild Enter It Correct يا عم")]
        public string Password { get; set; }    

    }
   public enum Gender
    {
        Famle,
        Male   
    }

}
