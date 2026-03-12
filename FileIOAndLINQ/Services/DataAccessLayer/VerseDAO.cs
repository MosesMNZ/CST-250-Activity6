/*
 * Moses Muamba-Nzambi
 * CST - 250
 * Activity 6
 * File I/O and LINQ
 * March 11, 2026
 */

using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using Newtonsoft.Json;
using OfficeOpenXml;
using FileIOAndLINQ.Models;

namespace FileIOAndLINQ.Services.DataAccessLayer
{
    class VerseDAO
    {
        // Declare class level variables
        List<VerseDataModel> _verses;

        /// <summary>
        /// Default constructor for VerseDAO
        /// </summary>
        public VerseDAO()
        {
            _verses = new List<VerseDataModel>();
        }

        /// <summary>
        /// Add a new verse to the inventory
        /// </summary>
        public int AddVerse(VerseRequestModel verse)
        {
            int id = _verses.Count + 1;

            VerseDataModel newVerse =
                new VerseDataModel(id, verse.Book, verse.Chapter,
                verse.Verse, verse.Text, verse.Meaning, verse.Importance);

            _verses.Add(newVerse);

            return id;
        }

        /// <summary>
        /// Get the list of verses
        /// </summary>
        public List<VerseDataModel> GetAllVerses()
        {
            return _verses;
        }

        /// <summary>
        /// Get a list of the least important verses
        /// </summary>
        public List<VerseDataModel> GetLeastImportantVerses(int numToFind)
        {
            List<VerseDataModel> leastImportantVerses =
                (from verse in _verses
                 orderby verse.Importance
                 select verse)
                 .Take(numToFind)
                 .ToList();

            return leastImportantVerses;
        }

        /// <summary>
        /// Get a list of the most important verses
        /// </summary>
        public List<VerseDataModel> GetMostImportantVerses(int numToFind)
        {
            List<VerseDataModel> mostImportantVerses =
                _verses.OrderByDescending(v => v.Importance)
                       .Take(numToFind)
                       .ToList();

            return mostImportantVerses;
        }

        /// <summary>
        /// Write the verses list to the given file
        /// </summary>
        public string WriteVersesToFile(string fileName)
        {
            string serialized = "";

            foreach (VerseDataModel verse in _verses)
            {
                serialized += verse.ToString() + "\n";
            }

            try
            {
                File.WriteAllText(fileName, serialized);
            }
            catch (System.Exception ex)
            {
                return ex.Message;
            }

            return "The verses have been saved to your file";
        }

        /// <summary>
        /// Read verses from the given file
        /// </summary>
        public string ReadVersesFromFile(string fileName)
        {
            string data = "";

            try
            {
                data = File.ReadAllText(fileName);
            }
            catch (System.Exception ex)
            {
                return ex.Message;
            }

            string[] lines = data.Split('\n');

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    VerseDataModel verse =
                        ConvertTxtToVerseDataModel(line);

                    verse.Id = _verses.Count + 1;

                    _verses.Add(verse);
                }
            }

            return "The verses have been read from your file and added to the list";
        }

        /// <summary>
        /// Convert text line to VerseDataModel
        /// </summary>
        public VerseDataModel ConvertTxtToVerseDataModel(string line)
        {
            string[] values = line.Split("* ");

            int chapter = 0;
            int importance = 0;

            int.TryParse(values[1], out chapter);
            int.TryParse(values[5], out importance);

            VerseDataModel verse =
                new VerseDataModel(0, values[0], chapter,
                values[2], values[3], values[4], importance);

            return verse;
        }

        // Save verses to CSV
        public string WriteVersesToCSVFile(string fileName)
        {
            try
            {
                string output = "Book,Chapter,Verse,Text\n";
                foreach (var v in _verses)
                    output += $"{v.Book},{v.Chapter},{v.Verse},\"{v.Text}\"\n";
                File.WriteAllText(fileName, output);
                return "CSV saved";
            }
            catch { return "Error saving CSV"; }
        }

        // Load CSV
        public string ReadVersesFromCSVFile(string fileName)
        {
            try
            {
                var lines = File.ReadAllLines(fileName);
                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].Length > 0)
                    {
                        var p = lines[i].Split(',');
                        var v = new VerseDataModel(0, p[0], int.Parse(p[1]), p[2], p[3], "", 0);
                        v.Id = _verses.Count + 1;
                        _verses.Add(v);
                    }
                }
                return "CSV loaded";
            }
            catch { return "Error loading CSV"; }
        }

        // JSON save/load
        public string WriteVersesToJSONFile(string fileName)
        {
            try
            {
                var json = JsonConvert.SerializeObject(_verses);
                File.WriteAllText(fileName, json);
                return "JSON saved";
            }
            catch { return "Error"; }
        }

        public string ReadVersesFromJSONFile(string fileName)
        {
            try
            {
                var json = File.ReadAllText(fileName);
                var verses = JsonConvert.DeserializeObject<List<VerseDataModel>>(json);
                foreach (var v in verses) { v.Id = _verses.Count + 1; _verses.Add(v); }
                return "JSON loaded";
            }
            catch { return "Error"; }
        }

        // XML save/load
        public string WriteVersesToXMLFile(string fileName)
        {
            try
            {
                var doc = new XDocument(
                    new XElement("Verses",
                        _verses.Select(v => new XElement("Verse",
                            new XElement("Book", v.Book),
                            new XElement("Chapter", v.Chapter),
                            new XElement("Text", v.Text)
                        ))
                    )
                );
                doc.Save(fileName);
                return "XML saved";
            }
            catch { return "Error"; }
        }

        public string ReadVersesFromXMLFile(string fileName)
        {
            try
            {
                var doc = XDocument.Load(fileName);
                foreach (var e in doc.Descendants("Verse"))
                {
                    var v = new VerseDataModel(0, e.Element("Book")?.Value ?? "",
                        int.Parse(e.Element("Chapter")?.Value ?? "0"),
                        e.Element("Text")?.Value ?? "", "", "", 0);
                    v.Id = _verses.Count + 1;
                    _verses.Add(v);
                }
                return "XML loaded";
            }
            catch { return "Error"; }
        }

        // Count verses
        public int CalculateTotalVerses()
        {
            int total = 0;
            foreach (var v in _verses)
            {
                if (v.Verse.Contains("-"))
                {
                    var p = v.Verse.Split('-');
                    total += (int.Parse(p[1]) - int.Parse(p[0]) + 1);
                }
                else total++;
            }
            return total;
        }

        // Export to Excel
        public string ExportVersesToExcel(string fileName)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using (var pkg = new ExcelPackage())
                {
                    var ws = pkg.Workbook.Worksheets.Add("Verses");
                    ws.Cells[1, 1].Value = "Book";
                    ws.Cells[1, 2].Value = "Chapter";
                    ws.Cells[1, 3].Value = "Text";
                    int row = 2;
                    foreach (var v in _verses)
                    {
                        ws.Cells[row, 1].Value = v.Book;
                        ws.Cells[row, 2].Value = v.Chapter;
                        ws.Cells[row, 3].Value = v.Text;
                        row++;
                    }
                    pkg.SaveAs(new FileInfo(fileName));
                    return "Exported";
                }
            }
            catch { return "Error"; }
        }
    }
}