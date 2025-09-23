using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.DTos
{
    public class Register
    {
        [Required(ErrorMessage = "UserName Is Required")]
        [StringLength(50, MinimumLength = 3)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password Is Required")]
        //[RegularExpression("")]
        [DataType(DataType.Password)]
        public string Password { get; set; } // hashed password
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string PasswordConfirm { get; set; } // hashed password
    }
}
