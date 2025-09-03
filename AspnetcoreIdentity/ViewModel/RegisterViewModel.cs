using System.ComponentModel.DataAnnotations;
using AspnetcoreIdentity.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace AspnetcoreIdentity.ViewModel
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        [Remote(action: "IsEmailInUse", controller: "Account")]
        [ValidEmailDomainAttributes(allowedDomains: "yahoo.com" , ErrorMessage = "Enter Valid Domain email address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }

        public string City { get; set; }

        public string State { get; set; }

    }
}
