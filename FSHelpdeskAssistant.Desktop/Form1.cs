using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FSHelpdeskAssistant.Core.Services;
using FSHelpdeskAssistant.Core.Models;
using FSHelpdeskAssistant.Core.Helpers;
using System.IO;

namespace FSHelpdeskAssistant.Desktop
{

    public partial class Form1 : Form
    {

        private ExcelService _excelService;
        private List<TicketData> _ticketData;
        private DropdownHelper _dropdownHelper;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _excelService = new Core.Services.ExcelService();
            _dropdownHelper = new DropdownHelper();

            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "FS_Helpdesk_Ticket_Template_Enhanced.xlsx");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Excel file not found at: " + filePath);
                return;
            }

            _ticketData = _excelService.LoadSuggestedErrors(filePath);

            //// Populate Category dropdown
            //var categories = _ticketData
            //    .Select(t => t.Category)
            //    .Distinct()
            //    .OrderBy(c => c)
            //    .ToList();

            //ComboBoxCategory.DataSource = categories;

            // Populate dropdowns
            ComboBoxApplication.DataSource = _dropdownHelper.GetApplications(_ticketData);
            ComboBoxCategory.DataSource = _dropdownHelper.GetCategories(_ticketData);


        }

        private void ComboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedCategory = ComboBoxCategory.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedCategory)) return;

            var subcategories = _ticketData
                .Where(t => t.Category == selectedCategory)
                .Select(t => t.Subcategory)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            ComboBoxSubcategory.DataSource = subcategories;

        }    

 

        private void listBoxSuggestions_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedError = listBoxSuggestions.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedError)) return;

            var selectedTicket = _ticketData.FirstOrDefault(t => t.SuggestedError == selectedError);
            
            TextBoxSMEL3.Text = selectedTicket.SME_L3 ?? "N/A";
            TextBoxSMEBA.Text = selectedTicket.SME_BA ?? "N/A";


        }

        private void ComboBoxSubcategory_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedCategory = ComboBoxCategory.SelectedItem?.ToString();
            string selectedSubcategory = ComboBoxSubcategory.SelectedItem?.ToString();
            string selectedApplication = ComboBoxApplication.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedCategory) || string.IsNullOrEmpty(selectedSubcategory)) return;

            var filteredTickets = _excelService.FilterTickets(_ticketData, selectedApplication, selectedCategory, selectedSubcategory);

            var suggestions = filteredTickets
                .Select(t => t.SuggestedError)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            listBoxSuggestions.DataSource = suggestions;

        }

        private void btnSearchKeyword_Click(object sender, EventArgs e)
        {

            string keyword = textBoxKeywordSearch.Text.Trim();
            string selectedApplication = ComboBoxApplication.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(keyword))
            {
                //MessageBox.Show("Please enter a keyword to search.");
                return;
            }

            var filteredTickets = _ticketData
                .Where(t =>
                    (string.IsNullOrEmpty(selectedApplication) || t.Application.Equals(selectedApplication, StringComparison.OrdinalIgnoreCase)) &&
                    t.SuggestedError.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (filteredTickets.Count == 0)
            {
               // MessageBox.Show("No matching error titles found.");
                listBoxSuggestions.DataSource = null;
                TextBoxSMEL3.Text = "N/A";
                TextBoxSMEBA.Text = "N/A";
                return;
            }

            listBoxSuggestions.DataSource = filteredTickets.Select(t => t.SuggestedError).Distinct().OrderBy(err => err).ToList();

        }
    }
}
