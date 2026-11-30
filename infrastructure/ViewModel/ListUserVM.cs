using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace infrastructure.ViewModel
{
    public class ListUserVM
    {
        public string Id { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Profile Image URL")]
        public string Image { get; set; }

        [Display(Name = "User Roles")]
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class EditUserVM
    {
        public string Id { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Selected Roles")]
        public List<string> SelectedRoles { get; set; } = new List<string>();

        [Display(Name = "Available Roles")]
        public List<string> AvailableRoles { get; set; } = new List<string>();

        [Display(Name = "Current Roles")]
        public List<string> UserRoles { get; set; } = new List<string>();

        [Display(Name = "Existing Image URL")]
        public string ImagePath { get; set; }

        [Display(Name = "Upload New Image")]
        public IFormFile? ImageFile { get; set; }
    }
}
