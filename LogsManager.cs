using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OSRIA
{
    internal class LogsManager
    {
        private static string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Settings", "logs.txt");
        private ListView listView;

        private StatisticsManager statisticsManager;

        public LogsManager(ListView listView, StatisticsManager statsManager)
        {
            this.listView = listView;
            this.statisticsManager = statsManager;
            ConfigureListView();
            LoadLogs();
            this.listView.MouseClick += ListView_MouseClick;
        }

        private void ConfigureListView()
        {
            if (listView != null)
            {
                listView.Clear();
                listView.View = View.Details;
                listView.FullRowSelect = true;
                listView.GridLines = true;

                listView.Columns.Add("Cale fișier", 400);
                listView.Columns.Add("Tip analiză", 200);

                listView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.None);
                listView.Resize += (s, e) => AdjustColumns();

            }
        }

        private void ListView_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem item = listView.GetItemAt(e.X, e.Y);
            if (item != null)
            {
                DialogResult result = MessageBox.Show(
                    $"Ștergi acest log?\n\n{item.SubItems[0].Text}\nTip: {item.SubItems[1].Text}",
                    "Confirmare ștergere",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DeleteLog(item);
                }
            }
        }

        private void DeleteLog(ListViewItem item)
        {
            try
            {
                listView.Items.Remove(item);

                List<string> lines = new List<string>();
                foreach (ListViewItem listItem in listView.Items)
                {
                    lines.Add($"{listItem.SubItems[0].Text}|{listItem.SubItems[1].Text}");
                }

                File.WriteAllLines(logPath, lines);
                statisticsManager.IncrementSterse();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la ștergerea logului: {ex.Message}");
            }
        }

        private void AdjustColumns()
        {
            if (listView == null || listView.Columns.Count < 2) return;

            int totalWidth = listView.ClientSize.Width;
            listView.Columns[0].Width = (int)(totalWidth * 0.7);
            listView.Columns[1].Width = (int)(totalWidth * 0.3);
        }

        public void LoadLogs()
        {
            if (listView == null) return;

            listView.Items.Clear();

            if (File.Exists(logPath))
            {
                string[] lines = File.ReadAllLines(logPath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2)
                    {
                        ListViewItem item = new ListViewItem(parts[0]);
                        item.SubItems.Add(parts[1]);
                        listView.Items.Add(item);
                    }
                }
            }
        }

        public void AddLog(string filePath, string analysisType)
        {
            try
            {
                string settingsDir = Path.GetDirectoryName(logPath);
                if (!Directory.Exists(settingsDir))
                {
                    Directory.CreateDirectory(settingsDir);
                }

                using (StreamWriter sw = File.AppendText(logPath))
                {
                    sw.WriteLine($"{filePath}|{analysisType}");
                }

                if (listView != null)
                {
                    ListViewItem item = new ListViewItem(filePath);
                    item.SubItems.Add(analysisType);
                    listView.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la salvarea logului: {ex.Message}");
            }
        }

        public void ClearLogs()
        {
            try
            {
                if (File.Exists(logPath))
                {
                    File.Delete(logPath);
                }
                listView?.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la ștergerea logurilor: {ex.Message}");
            }
        }

        public List<string[]> GetAllLogs()
        {
            List<string[]> logs = new List<string[]>();

            if (File.Exists(logPath))
            {
                string[] lines = File.ReadAllLines(logPath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2)
                    {
                        logs.Add(parts);
                    }
                }
            }

            return logs;
        }
    }
}