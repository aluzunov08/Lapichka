using Microsoft.AspNetCore.Identity;

namespace Lapichka.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime RegistrationDate { get; set; }

        public ICollection<Adoption> ProcessedAdoptions  { get; set; }
        public ICollection<Adoption> RequestedAdoptions { get; set; }
        public ICollection<Application> Applications { get; set; }

    }
}
