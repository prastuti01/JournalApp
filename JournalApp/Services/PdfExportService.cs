using JournalApp.Models;
using System.Text.RegularExpressions;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace JournalApp.Services
{
    // Service for exporting journal entries to PDF format
    public class PdfExportService
    {
        // Generate PDF document from journal entries with optional filters
        public byte[] GenerateJournalPdf(
            List<JournalEntry> entries,
            DateTime? startDate,
            DateTime? endDate,
            List<string> selectedMoods)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Create PDF document with A4 page size and margins
                Document document = new Document(PageSize.A4, 36, 36, 50, 50);
                PdfWriter.GetInstance(document, memoryStream);
                document.Open();

                // Define fonts for different text styles
                BaseFont bfArial = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                iTextSharp.text.Font fontHeader = new iTextSharp.text.Font(bfArial, 18, iTextSharp.text.Font.BOLD, new BaseColor(109, 40, 217)); // Purple
                iTextSharp.text.Font fontSubHeader = new iTextSharp.text.Font(bfArial, 12, iTextSharp.text.Font.BOLD, new BaseColor(109, 40, 217)); // Purple
                iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bfArial, 10);
                iTextSharp.text.Font fontSmall = new iTextSharp.text.Font(bfArial, 8, iTextSharp.text.Font.ITALIC, new BaseColor(128, 128, 128)); // Gray

                // Add document title
                Paragraph title = new Paragraph("My Journal Entries", fontHeader);
                title.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                document.Add(title);

                // Add export information section
                Paragraph info = new Paragraph();
                info.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                info.Font = fontSmall;
                info.Add(new Phrase($"Total Entries: {entries.Count}\n"));
                
                // Add date range if specified
                if (startDate.HasValue && endDate.HasValue)
                    info.Add(new Phrase($"Date Range: {startDate.Value:MMM dd, yyyy} - {endDate.Value:MMM dd, yyyy}\n"));
                else if (startDate.HasValue)
                    info.Add(new Phrase($"From: {startDate.Value:MMM dd, yyyy}\n"));
                else if (endDate.HasValue)
                    info.Add(new Phrase($"Until: {endDate.Value:MMM dd, yyyy}\n"));
                
                // Add filtered moods if specified
                if (selectedMoods != null && selectedMoods.Any())
                    info.Add(new Phrase($"Filtered Moods: {string.Join(", ", selectedMoods)}\n"));
                
                // Add export timestamp
                info.Add(new Phrase($"Exported: {DateTime.Now:MMM dd, yyyy hh:mm tt}"));
                document.Add(info);

                document.Add(new Paragraph("\n"));

                // Add separator line
                iTextSharp.text.pdf.draw.LineSeparator line = new iTextSharp.text.pdf.draw.LineSeparator(
                    1f, 100f, new BaseColor(128, 0, 128), iTextSharp.text.Element.ALIGN_CENTER, -1);
                document.Add(new Chunk(line));
                document.Add(new Paragraph("\n"));

                // Loop through each journal entry
                foreach (var entry in entries)
                {
                    // Create bordered box for each entry
                    PdfPTable entryTable = new PdfPTable(1);
                    entryTable.WidthPercentage = 100;
                    entryTable.SpacingBefore = 10f;
                    entryTable.SpacingAfter = 10f;

                    // Configure cell styling
                    PdfPCell cell = new PdfPCell();
                    cell.BorderColor = new BaseColor(211, 211, 211); // Light gray
                    cell.BorderWidth = 1;
                    cell.Padding = 10;
                    cell.BackgroundColor = new BaseColor(250, 250, 250);

                    // Add entry title and date
                    Paragraph entryTitle = new Paragraph();
                    Chunk titleChunk = new Chunk(entry.Title ?? "Untitled", fontSubHeader);
                    entryTitle.Add(titleChunk);
                    entryTitle.Add(new Chunk("    ", fontNormal));
                    entryTitle.Add(new Chunk(entry.CreatedAt.ToString("dddd, MMM dd, yyyy"), fontSmall));
                    cell.AddElement(entryTitle);

                    // Add entry content with HTML tags removed
                    var plainContent = StripHtmlTags(entry.Content ?? "");
                    if (!string.IsNullOrWhiteSpace(plainContent))
                    {
                        Paragraph content = new Paragraph(plainContent, fontNormal);
                        content.SpacingBefore = 5;
                        cell.AddElement(content);
                    }

                    // Add mood information
                    if (!string.IsNullOrWhiteSpace(entry.PrimaryMood) || !string.IsNullOrWhiteSpace(entry.SecondaryMoods))
                    {
                        Paragraph moods = new Paragraph();
                        moods.SpacingBefore = 5;
                        moods.Add(new Chunk("Moods: ", new iTextSharp.text.Font(bfArial, 9, iTextSharp.text.Font.BOLD)));

                        // Add primary mood with emoji
                        if (!string.IsNullOrWhiteSpace(entry.PrimaryMood))
                        {
                            var emoji = GetMoodEmoji(entry.PrimaryMood);
                            moods.Add(new Chunk($"{emoji} {entry.PrimaryMood} (Primary)  ", fontSmall));
                        }

                        // Add secondary moods with emojis
                        if (!string.IsNullOrWhiteSpace(entry.SecondaryMoods))
                        {
                            var secondaryMoods = entry.SecondaryMoods.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                            foreach (var mood in secondaryMoods)
                            {
                                var emoji = GetMoodEmoji(mood);
                                moods.Add(new Chunk($"{emoji} {mood}  ", fontSmall));
                            }
                        }

                        cell.AddElement(moods);
                    }

                    // Add tags if present
                    if (!string.IsNullOrWhiteSpace(entry.Tags))
                    {
                        Paragraph tags = new Paragraph();
                        tags.SpacingBefore = 5;
                        tags.Add(new Chunk("Tags: ", new iTextSharp.text.Font(bfArial, 9, iTextSharp.text.Font.BOLD)));

                        // Split and format tags with hashtags
                        var tagList = entry.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        foreach (var tag in tagList)
                        {
                            tags.Add(new Chunk($"#{tag}  ", fontSmall));
                        }

                        cell.AddElement(tags);
                    }

                    entryTable.AddCell(cell);
                    document.Add(entryTable);
                }

                // Add footer
                document.Add(new Paragraph("\n"));
                Paragraph footer = new Paragraph("This document was exported from Journal App", fontSmall);
                footer.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                document.Add(footer);

                document.Close();

                // Return PDF as byte array
                return memoryStream.ToArray();
            }
        }

        // Remove HTML tags from content to get plain text
        private string StripHtmlTags(string html)
        {
            if (string.IsNullOrWhiteSpace(html)) return "";
            var text = Regex.Replace(html, "<.*?>", " ");
            return Regex.Replace(text, @"\s+", " ").Trim();
        }

        // Get emoji representation for each mood
        private string GetMoodEmoji(string mood)
        {
            return mood switch
            {
                "Happy" => "😊",
                "Excited" => "🤩",
                "Relaxed" => "😌",
                "Grateful" => "🙏",
                "Confident" => "😎",
                "Calm" => "😐",
                "Thoughtful" => "🤔",
                "Curious" => "🧐",
                "Nostalgic" => "🕰️",
                "Bored" => "😑",
                "Sad" => "😢",
                "Angry" => "😡",
                "Stressed" => "😖",
                "Lonely" => "😔",
                "Anxious" => "😰",
                _ => "🙂"
            };
        }
    }
}