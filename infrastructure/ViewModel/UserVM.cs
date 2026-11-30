using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace infrastructure.ViewModel
{
    public  class UserVM
    {

    }

    public class RegisterUserVM 
    {

        [Required(ErrorMessage = "Username must be Entered")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Email must be Entered")]
        [EmailAddress(ErrorMessage = "Email must be entered correctly.")]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password must be Entered")]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password must match")]
        [Required(ErrorMessage = "You must re-enter the password")]
        public string ConfirmPassword { get; set; }
        public string? Image { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }
    }

    public class UserDetailsView
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string ProfilePictureURL { get; set; }
        public List<string> Roles { get; set; }

    }

    public class EditUserView 
    {

        public string UserId { get; set; }
        public string FullName { get; set; }
        [EmailAddress(ErrorMessage = "The email address must be entered correctly.")]
        public string Email { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string PhotoPath { get; set; }
    }
}
