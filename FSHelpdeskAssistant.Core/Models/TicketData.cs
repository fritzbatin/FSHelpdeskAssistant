using System;
using System.Collections.Generic;
using System.Text;

namespace FSHelpdeskAssistant.Core.Models
{
    public class TicketData
    {
        public string Application { get; set; }
        public string Category { get; set; }
        public string Subcategory { get; set; }
        public string SuggestedError { get; set; }
        public string SME_L3 { get; set; }
        public string SME_BA { get; set; }
    }
}
