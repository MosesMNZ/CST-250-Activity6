using System.Collections.Generic;
using FileIOAndLINQ.Models;
using FileIOAndLINQ.Services.DataAccessLayer;

namespace FileIOAndLINQ.Services.BusinessLogicLayer
{
    class VerseLogic
    {
        private VerseDAO _verseDAO;

        /// <summary>
        /// Default constructor
        /// </summary>
        public VerseLogic()
        {
            _verseDAO = new VerseDAO();
        }

        /// <summary>
        /// Add verse
        /// </summary>
        public int AddVerse(VerseRequestModel verse)
        {
            return _verseDAO.AddVerse(verse);
        }

        /// <summary>
        /// Get all verses
        /// </summary>
        public List<VerseDisplayModel> GetAllVerses()
        {
            List<VerseDataModel> dataVerses =
                _verseDAO.GetAllVerses();

            return ConvertVerseDataToDisplay(dataVerses);
        }

        /// <summary>
        /// Get least important verses
        /// </summary>
        public List<VerseDisplayModel> GetLeastImportantVerses(int numToFind)
        {
            List<VerseDataModel> dataVerses =
                _verseDAO.GetLeastImportantVerses(numToFind);

            return ConvertVerseDataToDisplay(dataVerses);
        }

        /// <summary>
        /// Get most important verses
        /// </summary>
        public List<VerseDisplayModel> GetMostImportantVerses(int numToFind)
        {
            List<VerseDataModel> dataVerses =
                _verseDAO.GetMostImportantVerses(numToFind);

            return ConvertVerseDataToDisplay(dataVerses);
        }

        /// <summary>
        /// Convert data models to display models
        /// </summary>
        public List<VerseDisplayModel> ConvertVerseDataToDisplay(List<VerseDataModel> dataVerses)
        {
            List<VerseDisplayModel> displayVerses =
                new List<VerseDisplayModel>();

            foreach (VerseDataModel verse in dataVerses)
            {
                string reference =
                    $"{verse.Book} {verse.Chapter}:{verse.Verse}";

                VerseDisplayModel displayVerse =
                    new VerseDisplayModel(reference,
                    verse.Text, verse.Meaning, verse.Importance);

                displayVerses.Add(displayVerse);
            }

            return displayVerses;
        }

        public string WriteVersesToFile(string fileName)
        {
            // Just check extension and call appropriate method
            if (fileName.EndsWith(".csv"))
                return _verseDAO.WriteVersesToCSVFile(fileName);
            else if (fileName.EndsWith(".json"))
                return _verseDAO.WriteVersesToJSONFile(fileName);
            else if (fileName.EndsWith(".xml"))
                return _verseDAO.WriteVersesToXMLFile(fileName);
            return _verseDAO.WriteVersesToFile(fileName);
        }

        public string ReadVersesFromFile(string fileName)
        {
            if (fileName.EndsWith(".csv"))
                return _verseDAO.ReadVersesFromCSVFile(fileName);
            else if (fileName.EndsWith(".json"))
                return _verseDAO.ReadVersesFromJSONFile(fileName);
            else if (fileName.EndsWith(".xml"))
                return _verseDAO.ReadVersesFromXMLFile(fileName);
            return _verseDAO.ReadVersesFromFile(fileName);
        }

        // Search by keyword
        public List<VerseDisplayModel> SearchVerses(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllVerses();
            
            var all = _verseDAO.GetAllVerses();
            var results = new List<VerseDisplayModel>();
            
            foreach (var v in all)
            {
                string ref_str = $"{v.Book} {v.Chapter}:{v.Verse}".ToLower();
                if (ref_str.Contains(keyword.ToLower()) || v.Text.ToLower().Contains(keyword.ToLower()))
                    results.Add(ConvertVerseDataToDisplay(new List<VerseDataModel> { v })[0]);
            }
            return results;
        }

        public int GetTotalVersesCount()
        {
            return _verseDAO.CalculateTotalVerses();
        }

        public string ExportToExcel(string fileName)
        {
            return _verseDAO.ExportVersesToExcel(fileName);
        }
    }
}