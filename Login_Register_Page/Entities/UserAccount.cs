using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Login_Register_Page.Entities
{
    [Index(nameof(Email),IsUnique =true)]// Aynı e mail ile kayıt oluşturmayı engellemek için
    [Index(nameof(Username),IsUnique =true)]
    public class UserAccount
    {
        [Key]//For primary key
        public int Id { get; set; }

        [Required(ErrorMessage ="First name is required")]//Zorunlu alan belirtimi
        //[MaxLength(30)] => Maksimum uzunluk için kullanılabilir şuanlık gerek yok 
        public string FirstName { get; set; }


        [Required(ErrorMessage ="Last name is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage ="E mail address is required")]
        //[DataType(DataType.EmailAddress)] => UI DA KULLANILABİLİR
        public string Email { get; set; }


        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }


        [Required(ErrorMessage = "Password is required")]
        //[DataType(DataType.Password)] => UI DA KULLANILABİLİR 
        public string Password { get; set; }
       


    }
}
