using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Taskbar;

namespace OSRIA
{
    public partial class Actiune : Form
    {
        Dictionary<Control, Point> controls1 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls2 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls3 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls4 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls5 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls6 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls7 = new Dictionary<Control, Point>();
        Dictionary<Control, Point> controls8 = new Dictionary<Control, Point>();

        private Dictionary<int, string> backgroundMap = new Dictionary<int, string>();
        List<Button> listBtns = new List<Button>();
        List<Dictionary<Control, Point>> listLists = new List<Dictionary<Control, Point>>();

        int currentindex;

        private ImageProcessor processor;
        private Process currentProcess;

        LogsManager logsManager;
        StatisticsManager statisticsManager;

        private List<string> imagePaths = new List<string>();
        private PictureBox backgroundGif;

        private string settingsPath = Path.Combine(Application.StartupPath, "Settings", "settings.txt");
        string[] texts = { "Poze/Detectie faciala", "Motor de cautare", "Detectie text", "Sinteza", "Statistici", "Inregistrari/Logs", "Setari", "Contacte" };
        public Actiune()
        {
            InitializeComponent();
        }

        private void Actiune_Load(object sender, EventArgs e)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeControlDictionaries();

            processor = new ImageProcessor("https://osriahelp.cognitiveservices.azure.com/", "ga2dWcL5cCVvYZfwBnXxLqQMekrf4EzoRRJTl1Y6mcfXevX9SMXDJQQJ99CBACPV0roXJ3w3AAAFACOGkiol");
            statisticsManager = new StatisticsManager(label13);
            logsManager = new LogsManager(listView2, statisticsManager);
            GenereazaLocalKey.Enabled = CurrentData.localkey;

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 60000;
            timer.Tick += (s, e) => statisticsManager.IncrementMinute();
            timer.Start();

            backgroundMap.Clear();
            backgroundMap.Add(0, "bggif1.gif"); // Poze 
            backgroundMap.Add(1, "bggif2.gif"); // cautare
            backgroundMap.Add(2, "bggif3.gif"); // Detectie text
            backgroundMap.Add(3, "bggif4.gif"); // raport
            backgroundMap.Add(4, "bggif5.gif"); // Statistici
            backgroundMap.Add(5, "bggif6.gif"); //  Gestionare Spatiu
            backgroundMap.Add(6, "white.jpg"); // Setari
            backgroundMap.Add(7, "white.jpg"); // Contacte

            takeCare();
            LoadSettings();

            currentindex = 0;
            foreach (var kvp in controls1)
            {
                kvp.Key.Visible = true;
            }

            DpiScaler scaler = new DpiScaler(this);

            foreach (var page in listLists)
            {
                foreach (var kvp in page)
                {
                    if (kvp.Key is Label lbl)
                    {
                        scaler.ScaleLabelFont(lbl);
                    }
                }
            }

            for (int i = 0; i < 8; ++i)
            {
                Button b = new Button();
                b.Text = texts[i];
                b.BackColor = Color.White;
                b.Font = new Font("Black", 13);
                b.Size = new Size(133, 57);
                b.Location = new Point(i * 156 + 12, 12);
                pictureBox1.Controls.Add(b);
                b.BackColor = Color.LightGray;
                b.Parent = pictureBox1;
                listBtns.Add(b);
                b.Click += clicked;
                scaler.ScaleButtonText(b);

                b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(0, 120, 215);
                b.MouseLeave += (s, e) => b.BackColor = Color.LightGray;
            }

            clicked(listBtns[0], EventArgs.Empty);
            this.FormClosed += Actiune_FormClosed;
        }

        private void Actiune_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                cts?.Cancel();
                cts?.Dispose();

                if (currentProcess != null && !currentProcess.HasExited)
                {
                    try
                    {
                        currentProcess.Kill();
                        currentProcess.WaitForExit(1000);
                    }
                    catch { }
                    finally
                    {
                        currentProcess?.Dispose();
                        currentProcess = null;
                    }
                }

                foreach (var process in Process.GetProcessesByName("search_username"))
                {
                    try
                    {
                        if (!process.HasExited)
                        {
                            process.Kill();
                            process.WaitForExit(1000);
                        }
                    }
                    catch { }
                    finally
                    {
                        process.Dispose();
                    }
                }
            }
            catch { }
        }

        public void clicked(object sender, EventArgs e)
        {
            PerformBackup();
            Button? b = sender as Button;
            if (b == null) return;

            int newIndex = listBtns.IndexOf(b);
            if (newIndex == -1) return;

            if (currentindex >= 0 && currentindex < listLists.Count)
            {
                foreach (Control c in listLists[currentindex].Keys)
                {
                    c.Visible = false;
                }
            }

            if (newIndex >= 0 && newIndex < listLists.Count)
            {
                foreach (Control c in listLists[newIndex].Keys)
                {
                    c.Visible = true;
                }
                ChangeBackgroundForButton(newIndex);
            }

            currentindex = newIndex;
        }

        private void ChangeBackgroundForButton(int index)
        {
            if (backgroundMap.ContainsKey(index))
            {
                string gifName = backgroundMap[index];
                string gifPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", gifName);

                if (File.Exists(gifPath))
                {
                    if (backgroundGif.Image != null)
                    {
                        Image oldImage = backgroundGif.Image;
                        backgroundGif.Image = null;
                        oldImage.Dispose();
                    }

                    backgroundGif.Image = Image.FromFile(gifPath);
                }
            }
        }

        private void FlowLayoutPanel1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void FlowLayoutPanel1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            foreach (string file in files)
            {
                string ext = Path.GetExtension(file).ToLower();
                if (ext != ".jpg" && ext != ".png")
                {
                    MessageBox.Show("Doar fisierele JPG si PNG sunt permise!");
                    continue;
                }
                AddPictureToFlowLayout(file);
                statisticsManager.IncrementPoze();
            }
        }

        private void AddPictureToFlowLayout(string imagePath)
        {
            if (!File.Exists(imagePath)) return;

            PictureBox pb = new PictureBox();
            pb.Image = Image.FromFile(imagePath);
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.Width = (flowLayoutPanel1.Width - 40) / 3;
            pb.Height = pb.Width;
            pb.Margin = new Padding(5);
            pb.Tag = imagePath;

            if (!imagePaths.Contains(imagePath))
                imagePaths.Add(imagePath);

            pb.Click += (s, ev) =>
            {
                DialogResult dr = MessageBox.Show("Vrei sa stergi imaginea?", "Sterge imagine", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    flowLayoutPanel1.Controls.Remove(pb);
                    pb.Dispose();
                    imagePaths.Remove(imagePath);
                    statisticsManager.IncrementSterse();
                }
            };

            flowLayoutPanel1.Controls.Add(pb);
            statisticsManager.IncrementPoze();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Multiselect = true;
            openFileDialog1.Filter = "Photos|*.png;*.jpg";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in openFileDialog1.FileNames)
                {
                    string ext = Path.GetExtension(file).ToLower();
                    if (ext != ".jpg" && ext != ".png")
                    {
                        MessageBox.Show("Doar fisierele JPG si PNG sunt permise!");
                        continue;
                    }

                    AddPictureToFlowLayout(file);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("Nu există text de salvat în richTextBox1!");
                return;
            }

            SynthesisData.RezumatPoze = richTextBox1.Text;

            MessageBox.Show("Rezumatul pozelor a fost salvat pentru raport!",
                "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void button2_Click_1(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            listView1.Items.Clear();

            Dictionary<string, int> tagCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            var facePP = new FacePlusPlusProcessor("cmoDF3YO6-29NOsSiat1pLH9kN8jLhxA", "4kmlrX9XPciy9GnoyQh50FGpQpXS40fl");

            foreach (PictureBox pb in flowLayoutPanel1.Controls)
            {
                string imagePath = pb.Tag.ToString();
                var analysis = await processor.AnalyzeImageAsync(imagePath);
                var faces = await facePP.DetectFacesAsync(imagePath);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("-----Computer Vision Caption-----");
                sb.AppendLine(analysis.Caption ?? "No caption detected");
                sb.AppendLine("-----Face++ Data-----");
                sb.AppendLine("Estimated Faces: " + (faces.Count > 0 ? faces.Count.ToString() : "0"));

                for (int i = 0; i < faces.Count; i++)
                {
                    var f = faces[i];
                    sb.AppendLine($"  Face {i + 1} -> Age: {(f.Age.HasValue ? f.Age.ToString() : "N/A")}, Gender: {f.Gender ?? "N/A"}");

                    if (f.BoundingBox.HasValue)
                    {
                        var rect = f.BoundingBox.Value;
                        sb.AppendLine($"    Bounding Box: Left={rect.Left}, Top={rect.Top}, Width={rect.Width}, Height={rect.Height}");
                    }
                }

                sb.AppendLine(new string('_', 60));
                richTextBox1.AppendText(sb.ToString());

                foreach (var tag in analysis.Tags)
                {
                    if (tagCounts.ContainsKey(tag))
                        tagCounts[tag]++;
                    else
                        tagCounts[tag] = 1;
                }
            }

            listView1.View = View.Details;
            listView1.Columns.Clear();
            listView1.HeaderStyle = ColumnHeaderStyle.None;
            listView1.Columns.Add("Tag", listView1.ClientSize.Width - 4);

            foreach (var kvp in tagCounts.OrderByDescending(kvp => kvp.Value))
            {
                listView1.Items.Add(new ListViewItem($"[{kvp.Value}] {kvp.Key}"));
            }

            if (listView1.Columns.Count > 0)
                listView1.Columns[0].Width = listView1.ClientSize.Width - 4;

            StringBuilder tagBuilder = new StringBuilder();
            foreach (ListViewItem item in listView1.Items)
            {
                tagBuilder.AppendLine(item.Text);
            }
            SynthesisData.taguri = tagBuilder.ToString();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.WindowState == FormWindowState.Normal || this.WindowState == FormWindowState.Maximized)
            {
                RepositionControls();
            }
        }

        public void takeCare()
        {

            RepositionControls();

            var allControls = controls1
.Union(controls2)
.Union(controls3)
.Union(controls4)
.Union(controls5)
.Union(controls6)
.Union(controls7)
.Union(controls8);

            string s = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "bggif6.gif");
            backgroundGif = new PictureBox();
            backgroundGif.Dock = DockStyle.Fill;
            backgroundGif.Image = Image.FromFile(s);
            backgroundGif.SizeMode = PictureBoxSizeMode.StretchImage;
            backgroundGif.SendToBack();
            this.Controls.Add(backgroundGif);

            listLists.Clear();
            listLists.Add(controls1);
            listLists.Add(controls2);
            listLists.Add(controls3);
            listLists.Add(controls4);
            listLists.Add(controls5);
            listLists.Add(controls6);
            listLists.Add(controls7);
            listLists.Add(controls8);

            currentindex = -1;
            foreach (var kvp in allControls)
            {
                kvp.Key.Visible = false;
            }

            flowLayoutPanel1.DragEnter += FlowLayoutPanel1_DragEnter;
            flowLayoutPanel1.DragDrop += FlowLayoutPanel1_DragDrop;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ReparentAllControlsToForm()
        {
            HashSet<Control> allControls = new HashSet<Control>();

            foreach (var kvp in controls1) allControls.Add(kvp.Key);
            foreach (var kvp in controls2) allControls.Add(kvp.Key);
            foreach (var kvp in controls3) allControls.Add(kvp.Key);
            foreach (var kvp in controls4) allControls.Add(kvp.Key);
            foreach (var kvp in controls5) allControls.Add(kvp.Key);
            foreach (var kvp in controls6) allControls.Add(kvp.Key);
            foreach (var kvp in controls7) allControls.Add(kvp.Key);
            foreach (var kvp in controls8) allControls.Add(kvp.Key);

            foreach (Control ctrl in allControls)
            {
                if (ctrl == null) continue;

                if (ctrl.Parent == this) continue;

                Point screenPoint = ctrl.Parent.PointToScreen(ctrl.Location);
                Point newLocation = this.PointToClient(screenPoint);

                ctrl.Parent?.Controls.Remove(ctrl);

                ctrl.Parent = this;

                ctrl.Location = newLocation;

                ctrl.BringToFront();
            }
        }

        private void InitializeControlDictionaries()
        {
            // Page 1
            controls1.Clear();
            controls1.Add(pictureBox2, Point.Empty);
            controls1.Add(pictureBox3, Point.Empty);
            controls1.Add(richTextBox1, Point.Empty);
            controls1.Add(flowLayoutPanel1, Point.Empty);
            controls1.Add(label1, Point.Empty);
            controls1.Add(button1, Point.Empty);
            controls1.Add(SalveazaRezumatPoze, Point.Empty);
            controls1.Add(button3, Point.Empty);
            controls1.Add(button2, Point.Empty);
            controls1.Add(listView1, Point.Empty);

            // Page 2
            controls2.Clear();
            controls2.Add(pictureBox4, Point.Empty);
            controls2.Add(label2, Point.Empty);
            controls2.Add(textBox1, Point.Empty);
            controls2.Add(flowLayoutPanel2, Point.Empty);
            controls2.Add(button5, Point.Empty);
            controls2.Add(label3, Point.Empty);
            controls2.Add(button6, Point.Empty);
            controls2.Add(trackBar1, Point.Empty);
            controls2.Add(button7, Point.Empty);

            // Page 3
            controls3.Clear();
            controls3.Add(richTextBox3, Point.Empty);
            controls3.Add(pictureBox12, Point.Empty);
            controls3.Add(listView3, Point.Empty);
            controls3.Add(label15, Point.Empty);
            controls3.Add(button9, Point.Empty);
            controls3.Add(button10, Point.Empty);

            // Page 4
            controls4.Clear();
            controls4.Add(pictureBox11, Point.Empty);
            controls4.Add(label14, Point.Empty);
            controls4.Add(button8, Point.Empty);
            controls4.Add(richTextBox2, Point.Empty);

            // Page 5
            controls5.Clear();
            controls5.Add(pictureBox10, Point.Empty);
            controls5.Add(label13, Point.Empty);
            controls5.Add(ResetBtn, Point.Empty);

            // Page 6
            controls6.Clear();
            controls6.Add(label11, Point.Empty);
            controls6.Add(label12, Point.Empty);
            controls6.Add(listView2, Point.Empty);

            // Page 7
            controls7.Clear();
            controls7.Add(SalvareStatistici, Point.Empty);
            controls7.Add(LocalKeyButton, Point.Empty);
            controls7.Add(Backup, Point.Empty);
            controls7.Add(GenereazaLocalKey, Point.Empty);
            controls7.Add(label6, Point.Empty);
            controls7.Add(label7, Point.Empty);
            controls7.Add(label8, Point.Empty);
            controls7.Add(label9, Point.Empty);
            controls7.Add(label10, Point.Empty);

            // Page 8
            controls8.Clear();
            controls8.Add(label4, Point.Empty);
            controls8.Add(label5, Point.Empty);
            controls8.Add(pictureBox5, Point.Empty);
            controls8.Add(pictureBox6, Point.Empty);
            controls8.Add(pictureBox7, Point.Empty);
            controls8.Add(pictureBox8, Point.Empty);
            controls8.Add(pictureBox9, Point.Empty);
        }

        private void RepositionControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Size = new Size(w, 80);

            for (int i = 0; i < listBtns.Count; i++)
            {
                listBtns[i].Location = new Point((int)(w * (0.01 + i * 0.123)), 12);
                listBtns[i].Size = new Size((int)(w * 0.105), 57);
            }

            var allControls = controls1.Keys
                .Union(controls2.Keys)
                .Union(controls3.Keys)
                .Union(controls4.Keys)
                .Union(controls5.Keys)
                .Union(controls6.Keys)
                .Union(controls7.Keys)
                .Union(controls8.Keys);

            ReparentAllControlsToForm();

            float baseW = 1261f;
            float baseH = 730f;

            float scaleX = w / baseW;
            float scaleY = h / baseH;
            float scale = (scaleX + scaleY) / 2f;


            // Page 1
            pictureBox2.Location = new Point((int)(w * 0.617), (int)(h * 0.169));
            pictureBox3.Location = new Point((int)(w * 0.034), (int)(h * 0.169));
            richTextBox1.Location = new Point((int)(w * 0.174), (int)(h * 0.293));
            flowLayoutPanel1.Location = new Point((int)(w * 0.632), (int)(h * 0.193));
            flowLayoutPanel1.Size = new Size((int)(w * 0.311), (int)(h * 0.535));
            label1.Location = new Point((int)(w * 0.632), (int)(h * 0.736));
            button1.Location = new Point((int)(w * 0.825), (int)(h * 0.734));
            SalveazaRezumatPoze.Location = new Point((int)(w * 0.174), (int)(h * 0.213));
            button3.Location = new Point((int)(w * 0.309), (int)(h * 0.213));
            button2.Location = new Point((int)(w * 0.046), (int)(h * 0.213));
            listView1.Location = new Point((int)(w * 0.046), (int)(h * 0.293));

            // Page 2
            pictureBox4.Location = new Point((int)(w * 0.020), (int)(h * 0.141));
            label2.Location = new Point((int)(w * 0.025), (int)(h * 0.148));
            textBox1.Location = new Point((int)(w * 0.096), (int)(h * 0.151));
            flowLayoutPanel2.Location = new Point((int)(w * 0.293), (int)(h * 0.141));
            flowLayoutPanel2.Size = new Size((int)(w * 0.402), (int)(h * 0.769));
            button5.Location = new Point((int)(w * 0.030), (int)(h * 0.213));
            label3.Location = new Point((int)(w * 0.030), (int)(h * 0.366));
            button6.Location = new Point((int)(w * 0.129), (int)(h * 0.361));
            trackBar1.Location = new Point((int)(w * 0.030), (int)(h * 0.289));
            button7.Location = new Point((int)(w * 0.030), (int)(h * 0.431));

            // Page 3
            richTextBox3.Location = new Point((int)(w * 0.044), (int)(h * 0.151));
            pictureBox12.Location = new Point((int)(w * 0.375), (int)(h * 0.151));
            listView3.Location = new Point((int)(w * 0.376), (int)(h * 0.411));
            button9.Location = new Point((int)(w * 0.385), (int)(h * 0.275));
            button10.Location = new Point((int)(w * 0.616), (int)(h * 0.275));
            label15.Location = new Point((int)(w * 0.385), (int)(h * 0.170));

            // Page 4
            pictureBox11.Location = new Point((int)(w * 0.056), (int)(h * 0.165));
            label14.Location = new Point((int)(w * 0.073), (int)(h * 0.184));
            button8.Location = new Point((int)(w * 0.082), (int)(h * 0.438));
            richTextBox2.Location = new Point((int)(w * 0.408), (int)(h * 0.165));
            richTextBox2.Size = new Size((int)(w * 0.350), (int)(h * 0.550));

            // Page 5
            pictureBox10.Location = new Point((int)(w * 0.239), (int)(h * 0.186));
            label13.Location = new Point((int)(w * 0.249), (int)(h * 0.206));
            ResetBtn.Location = new Point((int)(w * 0.408), (int)(h * 0.552));

            // Page 6
            label11.Location = new Point((int)(w * 0.120), (int)(h * 0.158));
            label12.Location = new Point((int)(w * 0.256), (int)(h * 0.755));
            listView2.Location = new Point((int)(w * 0.135), (int)(h * 0.215));
            listView2.Size = new Size((int)(w * 0.700), (int)(h * 0.500));

            // Page 7
            SalvareStatistici.Location = new Point((int)(w * 0.130), (int)(h * 0.249));
            LocalKeyButton.Location = new Point((int)(w * 0.130), (int)(h * 0.335));
            Backup.Location = new Point((int)(w * 0.130), (int)(h * 0.421));
            GenereazaLocalKey.Location = new Point((int)(w * 0.130), (int)(h * 0.676));
            label6.Location = new Point((int)(w * 0.429), (int)(h * 0.183));
            label7.Location = new Point((int)(w * 0.266), (int)(h * 0.268));
            label8.Location = new Point((int)(w * 0.266), (int)(h * 0.344));
            label9.Location = new Point((int)(w * 0.266), (int)(h * 0.441));
            label10.Location = new Point((int)(w * 0.331), (int)(h * 0.689));

            // Page 8
            label4.Location = new Point((int)(w * 0.022), (int)(h * 0.135));
            label5.Location = new Point((int)(w * 0.022), (int)(h * 0.631));
            pictureBox5.Location = new Point((int)(w * 0.692), (int)(h * 0.135));
            pictureBox6.Location = new Point((int)(w * 0.786), (int)(h * 0.631));
            pictureBox7.Location = new Point((int)(w * 0.022), (int)(h * 0.408));
            pictureBox8.Location = new Point((int)(w * 0.165), (int)(h * 0.408));
            pictureBox9.Location = new Point((int)(w * 0.308), (int)(h * 0.408));


            pictureBox1.Visible = true;

            foreach (var kvp in controls1) kvp.Key.Visible = false;
            foreach (var kvp in controls2) kvp.Key.Visible = false;
            foreach (var kvp in controls3) kvp.Key.Visible = false;
            foreach (var kvp in controls4) kvp.Key.Visible = false;
            foreach (var kvp in controls5) kvp.Key.Visible = false;
            foreach (var kvp in controls6) kvp.Key.Visible = false;
            foreach (var kvp in controls7) kvp.Key.Visible = false;
            foreach (var kvp in controls8) kvp.Key.Visible = false;

            if (currentindex >= 0 && currentindex < listLists.Count)
            {
                foreach (var kvp in listLists[currentindex])
                {
                    kvp.Key.Visible = true;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files|*.txt|All Files|*.*";
                saveFileDialog.Title = "Save Text File";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;
                saveFileDialog.FileName = "analysis_results.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder content = new StringBuilder();

                        content.AppendLine("Rezultat analiza");
                        content.AppendLine(new string('=', 50));
                        content.AppendLine(richTextBox1.Text);
                        content.AppendLine();

                        content.AppendLine("Tag-uri detectate");
                        content.AppendLine(new string('=', 50));

                        if (listView1.Items.Count > 0)
                        {
                            foreach (ListViewItem item in listView1.Items)
                            {
                                content.AppendLine(item.Text);
                            }
                        }
                        else
                        {
                            content.AppendLine("Nici un tag detectat!");
                        }

                        content.AppendLine();
                        content.AppendLine($"Raport generat pe : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                        File.WriteAllText(saveFileDialog.FileName, content.ToString(), Encoding.UTF8);

                        MessageBox.Show($"Fisier salvat!\nLocatia: {saveFileDialog.FileName}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        logsManager.AddLog(saveFileDialog.FileName, "Poze/Detectie faciala");
                        statisticsManager.IncrementFisiere();

                        string rezultatPoze = content.ToString();
                        SynthesisData.RezumatPoze = rezultatPoze;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare : {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void button5_Click(object sender, EventArgs e)
        {
            statisticsManager.IncrementNume();
            string username = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Introdu un nume!");
                return;
            }

            if (currentProcess != null && !currentProcess.HasExited)
            {
                try
                {
                    currentProcess.Kill();
                    currentProcess.WaitForExit(1000);
                }
                catch { }
                finally
                {
                    currentProcess?.Dispose();
                    currentProcess = null;
                }
            }

            cts?.Cancel();
            cts?.Dispose();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            button5.Enabled = false;
            button6.Enabled = true;
            flowLayoutPanel2.Controls.Clear();

            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.WrapContents = false;
            flowLayoutPanel2.AutoScroll = true;

            Label statusLabel = new Label();
            statusLabel.Text = "Cautam... 0 rezultate deocamdata";
            statusLabel.Location = new Point(10, 10);
            statusLabel.AutoSize = true;
            flowLayoutPanel2.Controls.Add(statusLabel);

            Dictionary<string, Panel> resultPanels = new Dictionary<string, Panel>();
            int resultCount = 0;

            try
            {
                int variationCount = trackBar1.Value;
                string exePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dist", "search_username.exe");

                if (!File.Exists(exePath))
                {
                    MessageBox.Show($"Fișierul {exePath} nu există!");
                    return;
                }

                ProcessStartInfo start = new ProcessStartInfo();
                start.FileName = exePath;
                start.Arguments = $"\"{username}\" {variationCount} --json";
                start.UseShellExecute = false;
                start.RedirectStandardOutput = true;
                start.RedirectStandardError = true;
                start.CreateNoWindow = true;

                currentProcess = new Process();
                currentProcess.StartInfo = start;
                currentProcess.EnableRaisingEvents = true;

                currentProcess.Exited += (s, e) =>
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (!token.IsCancellationRequested)
                        {
                            statusLabel.Text = "Căutare finalizată";
                        }
                        button5.Enabled = true;
                        button6.Enabled = false;
                    });
                };

                currentProcess.OutputDataReceived += (s, e) =>
                {
                    if (e.Data != null && !token.IsCancellationRequested)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            try
                            {
                                var result = JsonConvert.DeserializeObject<PythonResult>(e.Data);

                                if (result != null && !string.IsNullOrEmpty(result.site))
                                {
                                    resultCount++;
                                    UpdateResultsPanel(result, resultPanels, resultCount);
                                    statusLabel.Text = $"Cautam... {resultCount} rezultate gasite";
                                }
                                else
                                {
                                    var complete = JsonConvert.DeserializeObject<Dictionary<string, object>>(e.Data);
                                    if (complete != null && complete.ContainsKey("complete"))
                                    {
                                        statusLabel.Text = $"Cautare completa! {resultCount} rezultate";
                                    }
                                }
                            }
                            catch { }
                        });
                    }
                };

                currentProcess.Start();
                currentProcess.BeginOutputReadLine();

                await Task.Run(() =>
                {
                    try
                    {
                        currentProcess.WaitForExit();
                    }
                    catch { }
                }, token);
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "Cautare terminata";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
            finally
            {
                if (currentProcess != null)
                {
                    if (!currentProcess.HasExited)
                    {
                        try
                        {
                            currentProcess.Kill();
                            currentProcess.WaitForExit(1000);
                        }
                        catch { }
                    }
                    currentProcess.Dispose();
                    currentProcess = null;
                }
                button5.Enabled = true;
                button6.Enabled = false;
            }
        }

        private void PerformBackup()
        {
            if (!CurrentData.backup) return;

            try
            {
                string backupDir = Path.Combine(Application.StartupPath, "Settings", "Backup");
                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                string backupFile = Path.Combine(backupDir, "backup.txt");
                StringBuilder sb = new StringBuilder();

                sb.AppendLine($"=== BACKUP GENERAT LA: {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
                sb.AppendLine();

                sb.AppendLine("=== RICHTEXTBOX1 ===");
                sb.AppendLine(string.IsNullOrEmpty(richTextBox1.Text) ? "(gol)" : richTextBox1.Text);
                sb.AppendLine();

                sb.AppendLine("=== RICHTEXTBOX2 ===");
                sb.AppendLine(string.IsNullOrEmpty(richTextBox2.Text) ? "(gol)" : richTextBox2.Text);
                sb.AppendLine();

                sb.AppendLine("=== RICHTEXTBOX3 ===");
                sb.AppendLine(string.IsNullOrEmpty(richTextBox3.Text) ? "(gol)" : richTextBox3.Text);
                sb.AppendLine();

                sb.AppendLine("=== LINK-URI CAUTARE ===");
                if (flowLayoutPanel2.Controls.Count > 0)
                {
                    int linkCount = 0;
                    foreach (Control control in flowLayoutPanel2.Controls)
                    {
                        if (control is Panel panel)
                        {
                            foreach (Control c in panel.Controls)
                            {
                                if (c is LinkLabel link)
                                {
                                    linkCount++;
                                    sb.AppendLine($"{linkCount}. {link.Text}");
                                }
                            }
                        }
                    }
                    if (linkCount == 0) sb.AppendLine("(niciun link)");
                }
                else
                {
                    sb.AppendLine("(niciun link)");
                }
                sb.AppendLine();

                sb.AppendLine("=== LISTVIEW1 (TAG-URI) ===");
                AppendListViewToBackup(listView1, sb);

                sb.AppendLine("=== LISTVIEW2 (LOG-URI) ===");
                AppendListViewToBackup(listView2, sb);

                sb.AppendLine("=== LISTVIEW3 (EMOȚII) ===");
                AppendListViewToBackup(listView3, sb);

                sb.AppendLine("=== SYNTHESIS DATA ===");
                sb.AppendLine($"RezumatPoze: {SynthesisData.RezumatPoze ?? "(null)"}");
                sb.AppendLine($"RezumatEmotii: {SynthesisData.RezumatEmotii ?? "(null)"}");
                sb.AppendLine($"Taguri: {SynthesisData.taguri ?? "(null)"}");
                sb.AppendLine($"Spuse: {SynthesisData.spuse ?? "(null)"}");
                sb.AppendLine();

                sb.AppendLine("=== CURRENT DATA ===");
                sb.AppendLine($"ID: {CurrentData.ID}");
                sb.AppendLine($"Username: {CurrentData.username ?? "(null)"}");
                sb.AppendLine($"Password: {(string.IsNullOrEmpty(CurrentData.password) ? "(null)" : "******")}");
                sb.AppendLine($"Email: {CurrentData.email ?? "(null)"}");
                sb.AppendLine($"OptionalKey: {CurrentData.optionalKey ?? "(null)"}");
                sb.AppendLine($"Backup: {CurrentData.backup}");
                sb.AppendLine($"Statistics: {CurrentData.statistics}");
                sb.AppendLine($"LocalKey: {CurrentData.localkey}");
                sb.AppendLine();

                sb.AppendLine("=== SFÂRȘIT BACKUP ===");

                File.WriteAllText(backupFile, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la backup: {ex.Message}");
            }
        }

        private void AppendListViewToBackup(ListView listView, StringBuilder sb)
        {
            if (listView.Items.Count == 0)
            {
                sb.AppendLine("(gol)");
            }
            else
            {
                foreach (ListViewItem item in listView.Items)
                {
                    string line = item.Text;
                    for (int i = 1; i < item.SubItems.Count; i++)
                    {
                        line += " | " + item.SubItems[i].Text;
                    }
                    sb.AppendLine(line);
                }
            }
            sb.AppendLine();
        }

        private void SaveListViewToFile(ListView listView, string filePath)
        {
            if (listView.Items.Count == 0) return;

            StringBuilder sb = new StringBuilder();
            foreach (ListViewItem item in listView.Items)
            {
                string line = item.Text;
                for (int i = 1; i < item.SubItems.Count; i++)
                {
                    line += " | " + item.SubItems[i].Text;
                }
                sb.AppendLine(line);
            }
            File.WriteAllText(filePath, sb.ToString());
        }

        private void UpdateResultsPanel(PythonResult result, Dictionary<string, Panel> resultPanels, int totalCount)
        {
            int panelWidth = flowLayoutPanel2.ClientSize.Width - 30;

            if (resultPanels.ContainsKey(result.site))
            {
                Panel existingPanel = resultPanels[result.site];
                existingPanel.Width = panelWidth;
                foreach (Control c in existingPanel.Controls)
                {
                    if (c is Label && c.Name == "confidenceLabel")
                    {
                        c.Text = $"Posibilitate: {result.confidence}%";
                    }
                    if (c is Label && c.Name == "duplicateLabel")
                    {
                        c.Visible = true;
                    }
                }
            }
            else
            {
                Panel panel = new Panel();
                panel.Width = panelWidth;
                panel.Height = 70;
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.Margin = new Padding(3, 3, 3, 3);
                panel.BackColor = GetConfidenceColor(result.confidence);

                Label rankLabel = new Label();
                rankLabel.Name = "rankLabel";
                rankLabel.Text = $"#{resultPanels.Count + 1}";
                rankLabel.Location = new Point(5, 5);
                rankLabel.Font = new Font("Arial", 8, FontStyle.Bold);
                rankLabel.AutoSize = true;

                LinkLabel link = new LinkLabel();
                link.Text = result.site;
                link.Location = new Point(50, 5);
                link.MaximumSize = new Size(panelWidth - 200, 0);
                link.AutoSize = true;
                link.Font = new Font("Arial", 9, FontStyle.Bold);
                link.LinkClicked += (s, args) =>
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = result.url,
                        UseShellExecute = true
                    });

                Label usernameLabel = new Label();
                usernameLabel.Text = $"@{result.username}";
                usernameLabel.Location = new Point(50, 25);
                usernameLabel.AutoSize = true;
                usernameLabel.Font = new Font("Arial", 8);
                usernameLabel.ForeColor = Color.DarkBlue;

                Label confidenceLabel = new Label();
                confidenceLabel.Name = "confidenceLabel";
                confidenceLabel.Text = $"Posibilitate: {result.confidence}%";
                confidenceLabel.Location = new Point(50, 45);
                confidenceLabel.AutoSize = true;
                confidenceLabel.Font = new Font("Arial", 8, FontStyle.Bold);
                confidenceLabel.ForeColor = GetConfidenceTextColor(result.confidence);

                Label urlLabel = new Label();
                urlLabel.Text = result.url;
                urlLabel.Location = new Point(200, 25);
                urlLabel.MaximumSize = new Size(panelWidth - 250, 40);
                urlLabel.AutoSize = true;
                urlLabel.Font = new Font("Arial", 7);
                urlLabel.ForeColor = Color.Gray;

                Label duplicateLabel = new Label();
                duplicateLabel.Name = "duplicateLabel";
                duplicateLabel.Text = "(DUPLICAT)";
                duplicateLabel.Location = new Point(panelWidth - 100, 5);
                duplicateLabel.AutoSize = true;
                duplicateLabel.Font = new Font("Arial", 7, FontStyle.Bold);
                duplicateLabel.ForeColor = Color.Red;
                duplicateLabel.Visible = false;

                panel.Controls.Add(rankLabel);
                panel.Controls.Add(link);
                panel.Controls.Add(usernameLabel);
                panel.Controls.Add(confidenceLabel);
                panel.Controls.Add(urlLabel);
                panel.Controls.Add(duplicateLabel);

                flowLayoutPanel2.Controls.Add(panel);
                resultPanels[result.site] = panel;

                SortResultsByConfidence();
            }
        }

        private void SortResultsByConfidence()
        {
            var panels = flowLayoutPanel2.Controls.Cast<Control>()
                .Where(c => c is Panel && c != flowLayoutPanel2.Controls[0])
                .OrderByDescending(p =>
                {
                    foreach (Control c in p.Controls)
                    {
                        if (c is Label && c.Name == "confidenceLabel")
                        {
                            string text = c.Text.Replace("Confidence: ", "").Replace("%", "");
                            if (int.TryParse(text, out int conf))
                                return conf;
                        }
                    }
                    return 0;
                })
                .ToList();

            HashSet<string> seenSites = new HashSet<string>();
            int panelIndex = 1;

            foreach (var panel in panels)
            {
                flowLayoutPanel2.Controls.SetChildIndex(panel, panelIndex);
                panel.Width = flowLayoutPanel2.ClientSize.Width - 30;

                string siteName = "";
                foreach (Control c in panel.Controls)
                {
                    if (c is LinkLabel link)
                    {
                        siteName = link.Text;
                        break;
                    }
                }

                foreach (Control c in panel.Controls)
                {
                    if (c is Label && c.Name == "rankLabel")
                    {
                        c.Text = $"#{panelIndex}";
                    }
                    if (c is Label && c.Name == "duplicateLabel")
                    {
                        if (seenSites.Contains(siteName))
                        {
                            c.Visible = true;
                        }
                        else
                        {
                            c.Visible = false;
                            seenSites.Add(siteName);
                        }
                    }
                }
                panelIndex++;
            }
        }

        private Color GetConfidenceColor(int confidence)
        {
            if (confidence >= 80) return Color.FromArgb(220, 255, 220);
            if (confidence >= 60) return Color.FromArgb(255, 255, 200);
            if (confidence >= 40) return Color.FromArgb(230, 240, 255);
            return Color.WhiteSmoke;
        }

        private Color GetConfidenceTextColor(int confidence)
        {
            if (confidence >= 80) return Color.DarkGreen;
            if (confidence >= 60) return Color.Olive;
            if (confidence >= 40) return Color.Navy;
            return Color.Gray;
        }

        private CancellationTokenSource cts;

        private void button6_Click(object sender, EventArgs e)
        {
            cts?.Cancel();

            if (currentProcess != null && !currentProcess.HasExited)
            {
                currentProcess.Kill();
                currentProcess.Dispose();
                currentProcess = null;
            }

            button6.Enabled = false;
            flowLayoutPanel2.Controls[0].Text = "Search cancelled";
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            label3.Text = $"Valoare: {trackBar1.Value}";
        }

        public class PythonResult
        {
            public string site { get; set; }
            public string url { get; set; }
            public string username { get; set; }
            public int confidence { get; set; }
            public string match_type { get; set; }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files|*.txt|JSON Files|*.json|All Files|*.*";
                saveFileDialog.Title = "Save Search Results";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;
                saveFileDialog.FileName = "search_results.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("SEARCH RESULTS");
                        sb.AppendLine("=" + new string('=', 50));
                        sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        sb.AppendLine();

                        int resultCount = 0;

                        foreach (Control control in flowLayoutPanel2.Controls)
                        {
                            if (control is Label && control.Text.StartsWith("Searching"))
                                continue;

                            if (control is Panel panel)
                            {
                                resultCount++;

                                string rank = "", site = "", username = "", confidence = "", url = "";

                                foreach (Control c in panel.Controls)
                                {
                                    if (c is Label label)
                                    {
                                        if (label.Name == "rankLabel")
                                            rank = label.Text;
                                        else if (label.Name == "confidenceLabel")
                                            confidence = label.Text;
                                        else if (label.Text.StartsWith("@"))
                                            username = label.Text;
                                        else if (label.ForeColor == Color.Gray)
                                            url = label.Text;
                                    }
                                    else if (c is LinkLabel link)
                                    {
                                        site = link.Text;
                                    }
                                }

                                sb.AppendLine($"[{resultCount}] {rank} - {site}");
                                sb.AppendLine($"    Username: {username}");
                                sb.AppendLine($"    {confidence}");
                                sb.AppendLine($"    URL: {url}");
                                sb.AppendLine();
                            }
                        }

                        sb.AppendLine("=" + new string('=', 50));
                        sb.AppendLine($"Total results: {resultCount}");

                        string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();

                        if (extension == ".json")
                        {
                            var jsonResults = new List<object>();
                            foreach (Control control in flowLayoutPanel2.Controls)
                            {
                                if (control is Panel panel)
                                {
                                    var result = new Dictionary<string, string>();
                                    foreach (Control c in panel.Controls)
                                    {
                                        if (c is Label label)
                                        {
                                            if (label.Name == "rankLabel")
                                                result["Rank"] = label.Text;
                                            else if (label.Name == "confidenceLabel")
                                                result["Confidence"] = label.Text;
                                            else if (label.Text.StartsWith("@"))
                                                result["Username"] = label.Text;
                                            else if (label.ForeColor == Color.Gray)
                                                result["URL"] = label.Text;
                                        }
                                        else if (c is LinkLabel link)
                                        {
                                            result["Site"] = link.Text;
                                        }
                                    }
                                    jsonResults.Add(result);
                                }
                            }
                            File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(jsonResults, Formatting.Indented), Encoding.UTF8);
                        }
                        else
                        {
                            File.WriteAllText(saveFileDialog.FileName, sb.ToString(), Encoding.UTF8);
                        }
                        logsManager.AddLog(saveFileDialog.FileName, "Motor de cautare");
                        statisticsManager.IncrementFisiere();
                        MessageBox.Show($"Saved successfully!\nLocation: {saveFileDialog.FileName}\nTotal results: {resultCount}",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ToggleSetting(ref bool setting, Button btn)
        {
            setting = !setting;

            if (setting)
                btn.BackColor = Color.LightGreen;
            else
                btn.BackColor = Color.LightCoral;

            UpdateLocalKeyButtonState();
            SaveSettings();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ToggleSetting(ref CurrentData.statistics, SalvareStatistici);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ToggleSetting(ref CurrentData.localkey, LocalKeyButton);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            ToggleSetting(ref CurrentData.backup, Backup);
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(settingsPath))
                {
                    string[] lines = File.ReadAllLines(settingsPath);

                    if (lines.Length > 0)
                    {
                        string value = lines[0].Replace("Backup pornit :", "").Trim();
                        CurrentData.backup = value == "DA";
                        Backup.BackColor = CurrentData.backup ? Color.LightGreen : Color.LightCoral;
                    }

                    if (lines.Length > 1)
                    {
                        string value = lines[1].Replace("Statistici pornite :", "").Trim();
                        CurrentData.statistics = value == "DA";
                        SalvareStatistici.BackColor = CurrentData.statistics ? Color.LightGreen : Color.LightCoral;
                    }
                    if (lines.Length > 2)
                    {
                        string value = lines[2].Replace("Cheie :", "").Trim();
                        CurrentData.localkey = value == "DA";
                        LocalKeyButton.BackColor = CurrentData.localkey ? Color.LightGreen : Color.LightCoral;
                    }
                }
                else
                {
                    CurrentData.backup = false;
                    CurrentData.statistics = false;
                    Backup.BackColor = Color.LightCoral;
                    SalvareStatistici.BackColor = Color.LightCoral;
                    SaveSettings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la citirea setărilor: {ex.Message}");
            }
        }

        private void SaveSettings()
        {
            try
            {
                string settingsDir = Path.GetDirectoryName(settingsPath);

                if (!Directory.Exists(settingsDir))
                {
                    Directory.CreateDirectory(settingsDir);
                }

                string[] lines = new string[]
                {
                   $"Backup pornit : {(CurrentData.backup ? "DA" : "NU")}",
                   $"Statistici pornite : {(CurrentData.statistics ? "DA" : "NU")}",
                   $"Cheie : {(CurrentData.localkey ? "DA" : "NU")}",
                };

                File.WriteAllLines(settingsPath, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la salvarea setărilor: {ex.Message}");
            }
        }

        private async void button11_Click(object sender, EventArgs e)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            string randomString = new string(Enumerable.Repeat(chars, 16)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            CurrentData.optionalKey = randomString;

            try
            {
                string settingsDir = Path.Combine(Application.StartupPath, "Settings");
                if (!Directory.Exists(settingsDir))
                    Directory.CreateDirectory(settingsDir);

                string keyPath = Path.Combine(settingsDir, "key.txt");
                File.WriteAllText(keyPath, randomString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la salvarea cheii locale: {ex.Message}");
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files|*.txt|All Files|*.*";
                saveFileDialog.Title = "Save Random String";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.FileName = "OSRIAOfflineKey.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveFileDialog.FileName, randomString, Encoding.UTF8);

                        string firebaseApiKey = "AIzaSyCA-V70X67rEZlut7pUPdUnl-qArkZl8MM";
                        string databaseUrl = "https://osria-6c6b5-default-rtdb.europe-west1.firebasedatabase.app";

                        var firebase = new FirebaseService(firebaseApiKey, databaseUrl);
                        bool saved = await firebase.SaveLocalKey(randomString);

                        if (saved)
                        {
                            MessageBox.Show($"Random string saved successfully and synced to cloud!\nLocation: {saveFileDialog.FileName}",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"Saved locally but cloud sync failed!\nLocation: {saveFileDialog.FileName}",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        logsManager.AddLog(saveFileDialog.FileName, "Generare cheie");
                        statisticsManager.IncrementFisiere();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateLocalKeyButtonState()
        {
            GenereazaLocalKey.Enabled = CurrentData.localkey;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ești sigur că vrei să resetezi toate statisticile?\nAceastă acțiune nu poate fi anulată.",
                "Resetare statistici",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                statisticsManager.ResetStats();
                MessageBox.Show("Statisticile au fost resetate!", "Succes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void button8_Click_1(object sender, EventArgs e)
        {
            button8.Enabled = false;
            richTextBox2.Clear();

            try
            {
                StringBuilder inputText = new StringBuilder();

                if (!string.IsNullOrEmpty(SynthesisData.spuse))
                {
                    inputText.AppendLine("SPUSELE PERSOANEI:");
                    inputText.AppendLine(SynthesisData.spuse);
                    inputText.AppendLine();
                }

                if (!string.IsNullOrEmpty(SynthesisData.RezumatPoze))
                {
                    inputText.AppendLine("ANALIZĂ POZE:");
                    inputText.AppendLine(SynthesisData.RezumatPoze);
                    inputText.AppendLine();
                }

                if (!string.IsNullOrEmpty(SynthesisData.RezumatEmotii))
                {
                    inputText.AppendLine("ANALIZĂ EMOȚII:");
                    inputText.AppendLine(SynthesisData.RezumatEmotii);
                    inputText.AppendLine();
                }

                if (!string.IsNullOrEmpty(SynthesisData.taguri))
                {
                    inputText.AppendLine("TAG-URI:");
                    inputText.AppendLine(SynthesisData.taguri);
                    inputText.AppendLine();
                }

                if (inputText.Length == 0)
                {
                    MessageBox.Show("Nu există date de sinteză! Rulează mai întâi analizele.");
                    return;
                }

                string apiKey = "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";
                var analyzer = new GroqAnalyzer(apiKey);

                string prompt = $@"Pe baza acestor date, descrie personalitatea persoanei în maxim 5 propoziții:
                
                                {inputText.ToString()}

                                Răspunde doar cu textul analizei, fără alte explicații.";

                string rezultat = await analyzer.AnalyzePersonality(prompt);

                if (rezultat == "Nu s-a putut genera analiza")
                {
                    richTextBox2.Text = "AI-ul nu a putut genera o analiză. Verifică datele introduse.";
                }
                else
                {
                    richTextBox2.Text = rezultat;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }
            finally
            {
                button8.Enabled = true;
            }
        }

        private async void button9_Click_1(object sender, EventArgs e)
        {
            string text = richTextBox3.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Introdu text pentru analiza!");
                return;
            }

            button9.Enabled = false;
            listView3.Items.Clear();

            listView3.View = View.Details;
            listView3.Columns.Clear();
            listView3.Columns.Add("Emoție", 120);
            listView3.Columns.Add("Scor %", 80);
            listView3.FullRowSelect = true;
            listView3.GridLines = true;

            string apiKey = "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";
            var analyzer = new GroqAnalyzer(apiKey);

            try
            {
                var emotions = await analyzer.AnalyzeEmotions(text);
                var sortedEmotions = emotions.OrderByDescending(e => e.Score).ToList();

                foreach (var emotion in sortedEmotions)
                {
                    int percentage = (int)(emotion.Score * 100);

                    ListViewItem item = new ListViewItem(emotion.Emotion);
                    item.SubItems.Add(percentage.ToString() + "%");

                    if (percentage >= 70)
                        item.BackColor = Color.LightGreen;
                    else if (percentage >= 40)
                        item.BackColor = Color.LightYellow;
                    else
                        item.BackColor = Color.White;

                    listView3.Items.Add(item);
                }

                StringBuilder spuseBuilder = new StringBuilder();
                spuseBuilder.AppendLine("ANALIZA TEXT");
                spuseBuilder.AppendLine("=" + new string('=', 50));
                spuseBuilder.AppendLine($"Text analizat: {text}");
                spuseBuilder.AppendLine();
                spuseBuilder.AppendLine("Rezultate emoții:");
                spuseBuilder.AppendLine("-" + new string('-', 30));

                foreach (ListViewItem item in listView3.Items)
                {
                    string emotie = item.SubItems[0].Text;
                    string scor = item.SubItems[1].Text;
                    spuseBuilder.AppendLine($"{emotie}: {scor}");
                }

                SynthesisData.spuse = spuseBuilder.ToString();
                SynthesisData.RezumatEmotii = spuseBuilder.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }
            finally
            {
                analyzer.Dispose();
                button9.Enabled = true;
            }
        }

        private void KillAllSearchProcesses()
        {
            try
            {
                foreach (var process in Process.GetProcessesByName("search_username"))
                {
                    try
                    {
                        if (!process.HasExited)
                        {
                            process.Kill();
                            process.WaitForExit(1000);
                        }
                    }
                    catch { }
                    finally
                    {
                        process.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Eroare la oprirea proceselor: {ex.Message}");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                cts?.Cancel();
                cts?.Dispose();

                if (currentProcess != null)
                {
                    try
                    {
                        if (!currentProcess.HasExited)
                        {
                            if (!currentProcess.CloseMainWindow())
                            {
                                currentProcess.Kill();
                            }

                            if (!currentProcess.WaitForExit(3000))
                            {
                                currentProcess.Kill();
                                currentProcess.WaitForExit(1000);
                            }
                        }
                    }
                    catch (InvalidOperationException)
                    {
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Eroare la închiderea procesului: {ex.Message}");
                    }
                    finally
                    {
                        currentProcess?.Dispose();
                        currentProcess = null;
                    }
                }

                KillAllSearchProcesses();

                SaveSettings();

                Application.Exit();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Eroare în OnFormClosing: {ex.Message}");
            }
            finally
            {
                base.OnFormClosing(e);
            }
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            if (listView3.Items.Count == 0)
            {
                MessageBox.Show("Nu există emoții de salvat! Rulează mai întâi o analiză.");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files|*.txt|All Files|*.*";
                saveFileDialog.Title = "Salvează analiza emoțiilor";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.FileName = "analiza_emoții.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("ANALIZA EMOȚII");
                        sb.AppendLine("=" + new string('=', 50));
                        sb.AppendLine($"Data: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        sb.AppendLine();
                        sb.AppendLine("Emoții detectate:");
                        sb.AppendLine("-" + new string('-', 30));

                        foreach (ListViewItem item in listView3.Items)
                        {
                            string emotie = item.SubItems[0].Text;
                            string scor = item.SubItems[1].Text;
                            sb.AppendLine($"{emotie}: {scor}");
                        }

                        sb.AppendLine("=" + new string('=', 50));

                        string rezultat = sb.ToString();

                        File.WriteAllText(saveFileDialog.FileName, rezultat, Encoding.UTF8);

                        SynthesisData.RezumatEmotii = rezultat;

                        MessageBox.Show($"Analiza salvată cu succes!\nLocatie: {saveFileDialog.FileName}",
                            "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        logsManager.AddLog(saveFileDialog.FileName, "Analiză emoții");
                        statisticsManager.IncrementFisiere();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare la salvare: {ex.Message}",
                            "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
