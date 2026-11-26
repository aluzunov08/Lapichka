using Lapichka.Data.Constants;
namespace Lapichka.Data.Entities
{
    public class PetProcedure
    {
        public string Id { get; set; }
        public string AnimalId { get; set; }
        public ProcedureType ProcedureType { get; set; }
        public DateTime ExecutedAt { get; set; }
        public string VetName { get; set; }
        public string Note { get; set; }

        public Animal Animal { get; set; } 
        public PetProcedure()
        {
            Id = Guid.NewGuid().ToString();
        }

    }
}
