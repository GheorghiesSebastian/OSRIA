using System;
using System.IO;
using System.Windows.Forms;

namespace OSRIA
{
    internal class StatisticsManager
    {
        private string statsPath;
        private Label mainLabel;
        private int minute, fisiere, nume, sterse, poze;

        public StatisticsManager(Label label)
        {
            statsPath = Path.Combine(Application.StartupPath, "Settings", "statistici.txt");
            mainLabel = label;
            LoadStats();
            UpdateLabel();
        }

        private void LoadStats()
        {
            try
            {
                if (File.Exists(statsPath))
                {
                    string[] lines = File.ReadAllLines(statsPath);
                    if (lines.Length > 0) int.TryParse(lines[0], out minute);
                    if (lines.Length > 1) int.TryParse(lines[1], out fisiere);
                    if (lines.Length > 2) int.TryParse(lines[2], out nume);
                    if (lines.Length > 3) int.TryParse(lines[3], out sterse);
                    if (lines.Length > 4) int.TryParse(lines[4], out poze);
                }
            }
            catch { }
        }

        private void SaveStats()
        {
            try
            {
                string dir = Path.GetDirectoryName(statsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllLines(statsPath, new[] {
                    minute.ToString(),
                    fisiere.ToString(),
                    nume.ToString(),
                    sterse.ToString(),
                    poze.ToString()
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare salvare statistici: {ex.Message}");
            }
        }

        private void UpdateLabel()
        {
            mainLabel.Text = $"Acestea sunt datele dumneavoastra pentru utilizarea OSRIA\n\n" +
                            $"{minute} minute petrecute!\n" +
                            $"{fisiere} fisiere generate!\n" +
                            $"{nume} nume cautate!\n" +
                            $"{sterse} log-uri sterse!\n" +
                            $"{poze} poze analizate!";
        }

        public void IncrementMinute() { minute++; SaveStats(); UpdateLabel(); }
        public void IncrementFisiere() { fisiere++; SaveStats(); UpdateLabel(); }
        public void IncrementNume() { nume++; SaveStats(); UpdateLabel(); }
        public void IncrementSterse() { sterse++; SaveStats(); UpdateLabel(); }
        public void IncrementPoze() { poze++; SaveStats(); UpdateLabel(); }
        public void ResetStats()
        {
            minute = fisiere = nume = sterse = poze = 0;
            SaveStats();
            UpdateLabel();
        }
    }
}