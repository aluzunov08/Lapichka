using Lapichka.Data.Constants;

namespace Lapichka.Data.Entities
{
    public class Animal
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string TypeId { get; set; }
        public string Breed { get; set;  }
        public int Age { get; set; }
        public Sex Sex { get; set; }
        public string Description {  get; set; }
        public string ImagePath { get; set; }
        public AnimalStatus Status { get; set; }

        public AnimalType AnimalType { get; set; }
        public ICollection<Adoption> AdoptionRequest { get; set; }

        public ICollection<PetProcedure> PetProcedures {  get; set; }
        public Animal()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
