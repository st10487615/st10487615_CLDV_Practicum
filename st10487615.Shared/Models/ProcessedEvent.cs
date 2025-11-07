using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace st10487615.Shared.Models
{
    public class ProcessedEvent
    {
        public int Id { get; set; }                    // SQL PK
        public string EventId { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string Payload { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
        public double ProcessingLatencyMs { get; set; }
    }
}
