using Lapichka.Data.Constants;
namespace Lapichka.Data.Entities
{
    public class Application
    {
        public string Id {  get; set; }
        public string UserId { get; set; }
        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }
        public bool Sunday { get; set; } 
        public string Message { get; set; }
        public DateTime RequestedAt { get; set; }
        public ApplicationStatus Status { get; set; }
        public ApplicationActivity Activity { get; set; }

        public ApplicationUser ApplicationUser { get; set; }
        public Application()
        {
            Id = Guid.NewGuid().ToString();
        }
    }
}
