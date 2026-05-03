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
    public partial class Inregistru : Form
    {
        private PictureBox backgroundGif;
        private FirebaseService firebase;

        public Inregistru()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string confirmPassword = textBox3.Text.Trim();
            string username = textBox4.Text.Trim();

            // Validări
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(username) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Completează toate câmpurile!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Parolele nu coincid!");
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Parola trebuie să aibă cel puțin 6 caractere!");
                return;
            }

            button1.Enabled = false;
            try
            {
                string firebaseApiKey = "AIzaSyCA-V70X67rEZlut7pUPdUnl-qArkZl8MM";
                string databaseUrl = "https://osria-6c6b5-default-rtdb.europe-west1.firebasedatabase.app";

                firebase = new FirebaseService(firebaseApiKey, databaseUrl);

                // Înregistrare în Firebase
                var user = await firebase.RegisterWithEmail(email, password);

                // Salvează username-ul în CurrentData
                CurrentData.username = username;

                MessageBox.Show("Cont creat cu succes!\nTe poți autentifica acum.");

                Introducere f = new Introducere();
                f.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare înregistrare: {ex.Message}");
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
            string s = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "bggif3.gif");
            backgroundGif = new PictureBox();
            backgroundGif.Dock = DockStyle.Fill;
            backgroundGif.Image = Image.FromFile(s);
            backgroundGif.SizeMode = PictureBoxSizeMode.StretchImage;
            backgroundGif.SendToBack();
            this.Controls.Add(backgroundGif);

            label1.Parent = backgroundGif;
            label2.Parent = backgroundGif;
            label3.Parent = backgroundGif;
            label4.Parent = backgroundGif;
        }
    }
}