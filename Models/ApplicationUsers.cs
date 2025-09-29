using Microsoft.AspNetCore.Identity;

namespace VuePorjectApi.Models
{
    public class ApplicationUsers : IdentityUser
    {
        public string Name { get; set; }=string.Empty;
    }
}
