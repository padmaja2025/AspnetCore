using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ticketingsystem.Domain.Common;

namespace Ticketingsystem.Domain.Entities
{
    public class Event : AuditableEntity
    {
        public Guid EventId { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } 
        public DateTime Date { get; set; }
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; } = default!;

        public string? Artist { get; set; }

        public string? ImageUrl { get; set; }

        public int Price { get; set; }

    }
}
