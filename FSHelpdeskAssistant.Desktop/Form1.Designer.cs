namespace FSHelpdeskAssistant.Desktop
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ComboBoxCategory = new System.Windows.Forms.ComboBox();
            this.listBoxSuggestions = new System.Windows.Forms.ListBox();
            this.ComboBoxApplication = new System.Windows.Forms.ComboBox();
            this.ComboBoxSubcategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxKeywordSearch = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSearchKeyword = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.TextBoxSMEL3 = new System.Windows.Forms.TextBox();
            this.TextBoxSMEBA = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ComboBoxCategory
            // 
            this.ComboBoxCategory.FormattingEnabled = true;
            this.ComboBoxCategory.Location = new System.Drawing.Point(15, 150);
            this.ComboBoxCategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ComboBoxCategory.Name = "ComboBoxCategory";
            this.ComboBoxCategory.Size = new System.Drawing.Size(181, 24);
            this.ComboBoxCategory.TabIndex = 0;
            this.ComboBoxCategory.SelectedIndexChanged += new System.EventHandler(this.ComboBoxCategory_SelectedIndexChanged);
            // 
            // listBoxSuggestions
            // 
            this.listBoxSuggestions.FormattingEnabled = true;
            this.listBoxSuggestions.ItemHeight = 16;
            this.listBoxSuggestions.Location = new System.Drawing.Point(203, 76);
            this.listBoxSuggestions.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listBoxSuggestions.Name = "listBoxSuggestions";
            this.listBoxSuggestions.Size = new System.Drawing.Size(304, 292);
            this.listBoxSuggestions.TabIndex = 1;
            this.listBoxSuggestions.SelectedIndexChanged += new System.EventHandler(this.listBoxSuggestions_SelectedIndexChanged);
            // 
            // ComboBoxApplication
            // 
            this.ComboBoxApplication.FormattingEnabled = true;
            this.ComboBoxApplication.Location = new System.Drawing.Point(15, 86);
            this.ComboBoxApplication.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ComboBoxApplication.Name = "ComboBoxApplication";
            this.ComboBoxApplication.Size = new System.Drawing.Size(181, 24);
            this.ComboBoxApplication.TabIndex = 2;
            // 
            // ComboBoxSubcategory
            // 
            this.ComboBoxSubcategory.FormattingEnabled = true;
            this.ComboBoxSubcategory.Location = new System.Drawing.Point(15, 214);
            this.ComboBoxSubcategory.Margin = new System.Windows.Forms.Padding(4);
            this.ComboBoxSubcategory.Name = "ComboBoxSubcategory";
            this.ComboBoxSubcategory.Size = new System.Drawing.Size(181, 24);
            this.ComboBoxSubcategory.TabIndex = 3;
            this.ComboBoxSubcategory.SelectedIndexChanged += new System.EventHandler(this.ComboBoxSubcategory_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 68);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Application";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 132);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 194);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "SubCategory";
            // 
            // textBoxKeywordSearch
            // 
            this.textBoxKeywordSearch.Location = new System.Drawing.Point(203, 49);
            this.textBoxKeywordSearch.Name = "textBoxKeywordSearch";
            this.textBoxKeywordSearch.Size = new System.Drawing.Size(220, 22);
            this.textBoxKeywordSearch.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(203, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Keywords";
            // 
            // btnSearchKeyword
            // 
            this.btnSearchKeyword.Location = new System.Drawing.Point(429, 48);
            this.btnSearchKeyword.Name = "btnSearchKeyword";
            this.btnSearchKeyword.Size = new System.Drawing.Size(78, 23);
            this.btnSearchKeyword.TabIndex = 9;
            this.btnSearchKeyword.Text = "Search";
            this.btnSearchKeyword.UseVisualStyleBackColor = true;
            this.btnSearchKeyword.Click += new System.EventHandler(this.btnSearchKeyword_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 259);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(21, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "L3";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 321);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(25, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "BA";
            // 
            // TextBoxSMEL3
            // 
            this.TextBoxSMEL3.Location = new System.Drawing.Point(15, 278);
            this.TextBoxSMEL3.Name = "TextBoxSMEL3";
            this.TextBoxSMEL3.Size = new System.Drawing.Size(181, 22);
            this.TextBoxSMEL3.TabIndex = 12;
            // 
            // TextBoxSMEBA
            // 
            this.TextBoxSMEBA.Location = new System.Drawing.Point(15, 340);
            this.TextBoxSMEBA.Name = "TextBoxSMEBA";
            this.TextBoxSMEBA.Size = new System.Drawing.Size(181, 22);
            this.TextBoxSMEBA.TabIndex = 13;
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(203, 409);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(717, 150);
            this.dataGridView1.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 638);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.TextBoxSMEBA);
            this.Controls.Add(this.TextBoxSMEL3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnSearchKeyword);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxKeywordSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ComboBoxSubcategory);
            this.Controls.Add(this.ComboBoxApplication);
            this.Controls.Add(this.listBoxSuggestions);
            this.Controls.Add(this.ComboBoxCategory);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Main";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ComboBoxCategory;
        private System.Windows.Forms.ListBox listBoxSuggestions;
        private System.Windows.Forms.ComboBox ComboBoxApplication;
        private System.Windows.Forms.ComboBox ComboBoxSubcategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxKeywordSearch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSearchKeyword;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TextBoxSMEL3;
        private System.Windows.Forms.TextBox TextBoxSMEBA;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}

