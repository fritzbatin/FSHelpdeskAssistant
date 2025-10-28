using ClosedXML.Excel;
using FSHelpdeskAssistant.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace FSHelpdeskAssistant.Core.Services
{
    public class ExcelService
    {

        private static readonly HashSet<string> CategoriesRequiringAppFilter = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Application",
            "Data",
            "Connectivity",
            "Database Error",
            "Server Error",
            "Inquiry/Clarification",
            "Reports",
            "Security Incident",
            "Enhancement Request",
            "Batch Error"
        };

        public List<TicketData> LoadSuggestedErrors(string filePath)
        {
            var ticketList = new List<TicketData>();

            if (!File.Exists(filePath))
                return ticketList;


            // Load SME data first
            var smeMap = LoadSMEData(filePath);


            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet("Suggested Errors");

                foreach (var row in worksheet.RowsUsed().Skip(1)) // Skip header
                {
                    var application = row.Cell(1).GetString();
                    var category = row.Cell(2).GetString();
                    var subcategory = row.Cell(3).GetString();
                    var errorTitle = row.Cell(4).GetString();


                    // Safely get SME info if available
                    string l3 = null;
                    string ba = null;


                    if (smeMap.TryGetValue(errorTitle, out var smeInfo))
                    {
                        l3 = smeInfo.L3;
                        ba = smeInfo.BA;
                    }


                    ticketList.Add(new TicketData
                    {
                        Application = application,
                        Category = category,
                        Subcategory = subcategory,
                        SuggestedError = errorTitle,
                        SME_L3 = smeMap.ContainsKey(application) ? smeMap[application].L3 : null,
                        SME_BA = smeMap.ContainsKey(application) ? smeMap[application].BA : null


                    });
                }
            }

            return ticketList;
        }


        public List<TicketData> FilterTickets(List<TicketData> tickets, string applicationFilter, string categoryFilter, string subcategoryFilter)
        {
            return tickets.Where(ticket =>
                (string.IsNullOrEmpty(categoryFilter) || ticket.Category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(subcategoryFilter) || ticket.Subcategory.Equals(subcategoryFilter, StringComparison.OrdinalIgnoreCase)) &&
                (!CategoriesRequiringAppFilter.Contains(ticket.Category) || string.IsNullOrEmpty(applicationFilter) || ticket.Application.Equals(applicationFilter, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }


        public Dictionary<string, (string L3, string BA)> LoadSMEData(string filePath)
        {
            var smeMap = new Dictionary<string, (string L3, string BA)>(StringComparer.OrdinalIgnoreCase);

            if (!File.Exists(filePath))
                return smeMap;

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet("SME");

                foreach (var row in worksheet.RowsUsed().Skip(1)) // Skip header
                {
                    var application = row.Cell(1).GetString().Trim();
                    var l3 = row.Cell(4).GetString().Trim();
                    var ba = row.Cell(3).GetString().Trim();

                    if (!string.IsNullOrEmpty(application))
                    {
                        smeMap[application] = (l3, ba);
                    }
                }
            }

            return smeMap;
        }

    }
}
