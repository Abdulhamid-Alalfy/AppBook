using System.ComponentModel.DataAnnotations;

namespace infrastructure.ViewModel
{
    public class RoleVM
    {
        [Display(Name = "Role ID")]
        public string Id { get; set; }

        [Display(Name = "Role Name")]
        public string Name { get; set; }
    }

    public class CreateRoleVM
    {
        [Required(ErrorMessage = "Role name is required")]
        [Display(Name = "Role Name")]
        public string Name { get; set; }
    }
}
