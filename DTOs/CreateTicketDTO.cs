using BackendApi.Enums;

namespace BackendApi.DTOs
{
    public class CreateTicketDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TicketPriority Priority { get; set; }
    }
}