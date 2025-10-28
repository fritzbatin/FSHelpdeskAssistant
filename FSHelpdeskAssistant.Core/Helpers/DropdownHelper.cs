using ClosedXML.Excel;
using FSHelpdeskAssistant.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace FSHelpdeskAssistant.Core.Helpers
{
    public class DropdownHelper
    {
        public List<TicketData> LoadSuggestedErrors(string filePath)

        {
            var ticketList = new List<TicketData>();

            if (!File.Exists(filePath))
                return ticketList;

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet("Suggested Errors");

                foreach (var row in worksheet.RowsUsed().Skip(1)) // Skip header
                {
                    var application = row.Cell(1).GetString();
                    var category = row.Cell(2).GetString();
                    var subcategory = row.Cell(3).GetString();
                    var errorTitle = row.Cell(4).GetString();

                    ticketList.Add(new TicketData
                    {
                        Application = application,
                        Category = category,
                        Subcategory = subcategory,
                        SuggestedError = errorTitle
                    });

                }
            }

            return ticketList;
        }


        public List<string> GetApplications(List<TicketData> tickets)
        {
            return tickets.Select(t => t.Application).Where(a => !string.IsNullOrWhiteSpace(a)).Distinct().OrderBy(a => a).ToList();
        }

        public List<string> GetCategories(List<TicketData> tickets)
        {
            return tickets.Select(t => t.Category).Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().OrderBy(c => c).ToList();
        }

        public List<string> GetSubcategories(List<TicketData> tickets)
        {
            return tickets.Select(t => t.Subcategory).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct().OrderBy(s => s).ToList();
        }

        public List<string> GetSuggestedErrors(List<TicketData> tickets)
        {
            return tickets.Select(t => t.SuggestedError).Where(e => !string.IsNullOrWhiteSpace(e)).Distinct().OrderBy(e => e).ToList();
        }


    }
}