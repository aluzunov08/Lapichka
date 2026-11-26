using Lapichka.Data.Constants;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;

namespace Lapichka.Data.Entities
{
    public class Adoption
    {
       
        public string Id { get; set;  }
        public string AdopterId { get; set; }
        public string AnimalId { get; set; } 
        public string EmployeeId { get; set; }
        public string Message { get; set; }
        public AdoptionStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public ApplicationUser Adopter { get; set; }
        public Animal Animal { get; set; }
        public ApplicationUser Employee { get; set; }

        public Adoption()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
