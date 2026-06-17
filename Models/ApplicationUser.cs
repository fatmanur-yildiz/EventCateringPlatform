using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Catering.Mvc.Models
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        public CatererProfile? CatererProfile { get; set; }
    }
}