using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace infrastructure.ViewModel
{
    public class PublisherVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Display(Name = "Image URL")]
        public string Image { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImagePath { get; set; }

        [Display(Name = "Number of Books")]
        public int BookCount { get; set; }
    }

    public class PublisherCreateVM
    {
        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Display(Name = "Image URL")]
        public string? Image { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImagePath { get; set; }

        [Display(Name = "Number of Books")]
        public int BookCount { get; set; }
    }
}
