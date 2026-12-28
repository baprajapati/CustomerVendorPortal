using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OnboardingERPLN.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string OTP { get; set; }
    }

    public class RoleViewModel
    {
        public int? Id { get; set; }

        [Required]
        public string RoleName { get; set; }
    }
}