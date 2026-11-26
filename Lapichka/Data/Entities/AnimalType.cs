using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Lapichka.Data.Entities
{
    public class AnimalType
    {
        public string Id { get; set; }
        public string Name { get; set; }
        [ValidateNever]
        public ICollection<Animal> Animals { get; set; }
        public AnimalType()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
