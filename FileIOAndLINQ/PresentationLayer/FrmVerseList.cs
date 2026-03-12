/*
 * Moses Muamba-Nzambi
 * CST - 250
 * Activity 6
 * File I/O and LINQ
 * March 11, 2026
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FileIOAndLINQ.Models;
using FileIOAndLINQ.Services.BusinessLogicLayer;

namespace FileIOAndLINQ.PresentationLayer
{
    public partial class FrmVerseList : Form
    {

        // Declare class level variables
        private List<Label> _errorLabels;

        // Flags for user input
        bool isValidBook = false, isValidChapter = false, isValidVerse = false;
        bool isValidText = false, isValidMeaning = false, isValidImportance = false;

        // Business Logic variable
        private VerseLogic _verseLogic;

        // Binding source for the data grid view
        private BindingSource _versesBindingSource;

        // Filters for file dialogs
        string filter = "All Files (*.*)|*.*|" +
                        "Text File (*.txt)|*.txt|" +
                        "CSV File (*.csv)|*.csv|" +
                        "JSON File (*.json)|*.json|" +
                        "XML File (*.xml)|*.xml";

        // Trackbar value
        private int _numToShow;

        /// <summary>
        /// Default constructor
        /// </summary>
        public FrmVerseList()
        {
            InitializeComponent();

            InitializeErrors();
            InitializeBooks();

            _verseLogic = new VerseLogic();
            _versesBindingSource = new BindingSource();

            dgvVerseDisplay.DataSource = _versesBindingSource;

            trbNumberToShow.Maximum = 0;

            // initialize trackbar value
            _numToShow = trbNumberToShow.Value;
        }

        /// <summary>
        /// Initialize error labels
        /// </summary>
        private void InitializeErrors()
        {
            _errorLabels = new List<Label>
            {
                lblBookError,
                lblChapterError,
                lblVerseError,
                lblTextError,
                lblMeaningError,
                lblImportanceError
            };

            foreach (Label label in _errorLabels)
            {
                label.Visible = false;
            }
        }

        /// <summary>
        /// Populate Bible books
        /// </summary>
        private void InitializeBooks()
        {
            List<string> books = new List<string>
            {
                "Genesis","Exodus","Leviticus","Numbers","Deuteronomy",
                "Joshua","Judges","Ruth","1 Samuel","2 Samuel",
                "1 Kings","2 Kings","1 Chronicles","2 Chronicles","Ezra",
                "Nehemiah","Esther","Job","Psalms","Proverbs",
                "Ecclesiastes","Song of Solomon","Isaiah","Jeremiah","Lamentations",
                "Ezekiel","Daniel","Hosea","Joel","Amos",
                "Obadiah","Jonah","Micah","Nahum","Habakkuk",
                "Zephaniah","Haggai","Zechariah","Malachi",
                "Matthew","Mark","Luke","John","Acts",
                "Romans","1 Corinthians","2 Corinthians","Galatians","Ephesians",
                "Philippians","Colossians","1 Thessalonians","2 Thessalonians","1 Timothy",
                "2 Timothy","Titus","Philemon","Hebrews","James",
                "1 Peter","2 Peter","1 John","2 John","3 John",
                "Jude","Revelation"
            };

            cmbVerseBook.DataSource = books;
            cmbVerseBook.SelectedIndex = -1;
        }

        /// <summary>
        /// Refresh the data grid view
        /// </summary>
        /// <summary>
        /// Refresh the data grid view
        /// </summary>
        public void RefreshVersesDgv()
        {
            List<VerseDisplayModel> verses = _verseLogic.GetAllVerses();

            _versesBindingSource.DataSource = verses;

            FormatVersesDgv();

            trbNumberToShow.Maximum = verses.Count;

            // Ensure the trackbar and _numToShow have a usable value
            if (verses.Count > 0)
            {
                if (trbNumberToShow.Value == 0)
                {
                    trbNumberToShow.Value = 1;
                }

                _numToShow = trbNumberToShow.Value;
            }

            UpdateVerseCountDisplay();
        }

        /// <summary>
        /// Click event handler to send data to various types of files
        /// </summary>
        private void TsmSaveClickEH(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = filter;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string result = _verseLogic.WriteVersesToFile(sfd.FileName);
                    MessageBox.Show(result);
                }
            }
        }

        // Load file
        private void TsmLoadClickEH(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = filter;
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _verseLogic.ReadVersesFromFile(ofd.FileName);
                    RefreshVersesDgv();
                }
            }
        }

        /// <summary>
        /// Format the grid
        /// </summary>
        private void FormatVersesDgv()
        {
            if (dgvVerseDisplay.Columns.Count == 0)
                return;

            int width =
                (dgvVerseDisplay.Width -
                 dgvVerseDisplay.Columns[0].Width -
                 dgvVerseDisplay.Columns[3].Width) / 2;

            dgvVerseDisplay.Columns[1].Width = width;
            dgvVerseDisplay.Columns[2].Width = width;

            dgvVerseDisplay.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dgvVerseDisplay.AutoResizeRows();
        }

        /// <summary>
        /// Trackbar scroll
        /// </summary>
        private void TrbNumberToShowScrollEH(object sender, EventArgs e)
        {
            _numToShow = trbNumberToShow.Value;

            rdoShowLeastValuable.Text = $"Show {_numToShow} Least Important";
            rdoShowMostValuable.Text = $"Show {_numToShow} Most Important";

            if (rdoShowLeastValuable.Checked)
            {
                List<VerseDisplayModel> verses =
                    _verseLogic.GetLeastImportantVerses(_numToShow);

                _versesBindingSource.DataSource = verses;
                FormatVersesDgv();
            }

            if (rdoShowMostValuable.Checked)
            {
                List<VerseDisplayModel> verses =
                    _verseLogic.GetMostImportantVerses(_numToShow);

                _versesBindingSource.DataSource = verses;
                FormatVersesDgv();
            }
        }

        /// <summary>
        /// Show least important
        /// </summary>
        private void RdoShowLeastImportantCheckChangedEH(object sender, EventArgs e)
        {
            if (rdoShowLeastValuable.Checked)
            {
                if (_numToShow == 0)
                    _numToShow = 1;

                List<VerseDisplayModel> verses =
                    _verseLogic.GetLeastImportantVerses(_numToShow);

                _versesBindingSource.DataSource = verses;

                FormatVersesDgv();
            }
        }

        /// <summary>
        /// Show most important
        /// </summary>
        private void RdoShowMostImportantCheckedChangedEH(object sender, EventArgs e)
        {
            if (rdoShowMostValuable.Checked)
            {
                if (_numToShow == 0)
                    _numToShow = 1;

                List<VerseDisplayModel> verses =
                    _verseLogic.GetMostImportantVerses(_numToShow);

                _versesBindingSource.DataSource = verses;

                FormatVersesDgv();
            }
        }

        /// <summary>
        /// Show all verses
        /// </summary>
        private void RdoShowAllCheckedChangedEH(object sender, EventArgs e)
        {
            if (rdoShowAll.Checked)
            {
                RefreshVersesDgv();
            }
        }

        /// <summary>
        /// Add verse button
        /// </summary>
        private void BtnAddVerseClickEH(object sender, EventArgs e)
        {
            int chapter = 0;

            if (isValidBook && isValidChapter && isValidVerse &&
                isValidText && isValidMeaning && isValidImportance)
            {
                int.TryParse(txtVerseChapter.Text, out chapter);

                VerseRequestModel verse = new VerseRequestModel(
                    cmbVerseBook.Text,
                    chapter,
                    txtVerseVerse.Text,
                    txtVerseText.Text,
                    txtVerseMeaning.Text,
                    (int)nudVerseImportance.Value);

                _verseLogic.AddVerse(verse);

                ClearInputFields();

                RefreshVersesDgv();
            }
        }

        /// <summary>
        /// Clear inputs
        /// </summary>
        private void ClearInputFields()
        {
            cmbVerseBook.SelectedIndex = -1;

            foreach (TextBox box in grpAddVerse.Controls.OfType<TextBox>())
                box.Clear();

            nudVerseImportance.Value = 0;
        }

        private void CmbVerseBookLeaveEH(object sender, EventArgs e)
        {
            isValidBook = !string.IsNullOrWhiteSpace(cmbVerseBook.Text);
            lblBookError.Visible = !isValidBook;
        }

        private void TxtVerseChapterLeaveEH(object sender, EventArgs e)
        {
            isValidChapter = int.TryParse(txtVerseChapter.Text, out _);
            lblChapterError.Visible = !isValidChapter;
        }

        private void TxtVerseVerseLeaveEH(object sender, EventArgs e)
        {
            isValidVerse = !string.IsNullOrWhiteSpace(txtVerseVerse.Text);
            lblVerseError.Visible = !isValidVerse;
        }

        private void TxtVerseTextLeaveEH(object sender, EventArgs e)
        {
            isValidText = !string.IsNullOrWhiteSpace(txtVerseText.Text);
            lblTextError.Visible = !isValidText;
        }

        private void TxtVerseMeaningLeaveEH(object sender, EventArgs e)
        {
            isValidMeaning = !string.IsNullOrWhiteSpace(txtVerseMeaning.Text);
            lblMeaningError.Visible = !isValidMeaning;
        }

        private void NudVerseImportanceLeaveEH(object sender, EventArgs e)
        {
            isValidImportance = nudVerseImportance.Value > 0;
            lblImportanceError.Visible = !isValidImportance;
        }

        /// <summary>
        // Search for verses
        public void SearchVerses(string keyword)
        {
            var results = _verseLogic.SearchVerses(keyword);
            _versesBindingSource.DataSource = results;
            FormatVersesDgv();
            UpdateVerseCountDisplay();
        }

        // Update verse count
        private void UpdateVerseCountDisplay()
        {
            lblTotalVerses.Text = $"Total Verses: {_verseLogic.GetTotalVersesCount()}";
        }

        private void TxtSearchTextChangedEH(object sender, EventArgs e)
        {
            SearchVerses(txtSearch.Text);
        }

        // Export to Excel
        private void BtnExportExcelClickEH(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel|*.xlsx";
                sfd.DefaultExt = "xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _verseLogic.ExportToExcel(sfd.FileName);
                    MessageBox.Show("Excel exported!");
                }
            }
        }

    }
}