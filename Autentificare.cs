using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OSRIA
{
    public partial class Autentificare : Form
    {
        private PictureBox backgroundGif;
        private FirebaseService firebase;

        public Autentificare()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Introdu email și parolă!");
                return;
            }

            button1.Enabled = false;
            try
            {
                string firebaseApiKey = "AIzaSyCA-V70X67rEZlut7pUPdUnl-qArkZl8MM";
                string databaseUrl = "https://osria-6c6b5-default-rtdb.europe-west1.firebasedatabase.app";

                firebase = new FirebaseService(firebaseApiKey, databaseUrl);

                var user = await firebase.LoginWithEmail(email, password);

                string localKey = await firebase.LoadLocalKey();

                MessageBox.Show($"Autentificare reușită!\nBine ai venit, {user.Email}");

                Actiune f = new Actiune();
                f.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare autentificare: {ex.Message}");
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Introducere f = new Introducere();
            f.Show();
            this.Hide();
        }

        private void Autentificare_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            string s = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "bggif5.gif");
            backgroundGif = new PictureBox();
            backgroundGif.Dock = DockStyle.Fill;
            backgroundGif.Image = Image.FromFile(s);
            backgroundGif.SizeMode = PictureBoxSizeMode.StretchImage;
            backgroundGif.SendToBack();
            this.Controls.Add(backgroundGif);

            label1.Parent = backgroundGif;
            label2.Parent = backgroundGif;
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text Files|*.txt|All Files|*.*";
                openFileDialog.Title = "Selectează fișierul cu cheia locală";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string keyFromFile = File.ReadAllText(openFileDialog.FileName).Trim();

                        if (string.IsNullOrEmpty(keyFromFile))
                        {
                            MessageBox.Show("Fișierul este gol!");
                            return;
                        }

                        string localKeyPath = Path.Combine(Application.StartupPath, "Settings", "key.txt");

                        if (!File.Exists(localKeyPath))
                        {
                            MessageBox.Show("Nu există cheie locală salvată în Settings/key.txt!");
                            return;
                        }

                        string localKey = File.ReadAllText(localKeyPath).Trim();

                        if (keyFromFile == localKey)
                        {
                            MessageBox.Show("Cheia este validă! Autentificare reușită.",
                                "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CurrentData.optionalKey = keyFromFile;

                            Actiune f = new Actiune();
                            f.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("❌ Cheia din fișier NU corespunde cu cheia locală!",
                                "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare la verificarea cheii: {ex.Message}");
                    }
                }
            }
        }
    }
}