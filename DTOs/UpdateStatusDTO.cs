using BackendApi.Enums;

namespace BackendApi.DTOs
{
    public class UpdateStatusDTO
    {
        public TicketStatus NewStatus { get; set; }
    }
}