using BackendApi.Enums;
using BackendApi.Models;
using System;
using System.Collections.Generic;

namespace BackendApi.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.OPEN;
        public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }

      public int? AssignedToId { get; set; }
        public User AssignedTo { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<TicketComment> Comments { get; set; }
        public ICollection<TicketStatusLog> StatusLogs { get; set; }
    }
}