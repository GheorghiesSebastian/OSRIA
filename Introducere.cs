using System;
using System.Drawing;
using System.Windows.Forms;

namespace OSRIA
{
    public partial class Introducere : Form
    {
        private PictureBox backgroundGif;

        private System.Windows.Forms.Timer hoverTimer;
        private List<ButtonHelper> activeAnimations = new List<ButtonHelper>();

        private int animationDuration = 300;
        private int animationSteps = 30;
        private Color initialColor = SystemColors.ActiveCaption;
        private Color hoverColor = Color.FromArgb(200, 170, 255);

        public Introducere()
        {
            InitializeComponent();
            SetAnimatedBackground();

            hoverTimer = new System.Windows.Forms.Timer();
            hoverTimer.Interval = animationDuration / animationSteps;
            hoverTimer.Tick += HoverTimer_Tick;

            RegisterAnimatedButton(button1);
            RegisterAnimatedButton(button2);
        }

        private void Introducere_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            MakeRoundedButtonWithBorder(button1, 20, Color.Black, 3);
            MakeRoundedButtonWithBorder(button2, 20, Color.Black, 3);

        }

        private void SetAnimatedBackground()
        {
            string s = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "bggif2.gif");
            backgroundGif = new PictureBox();
            backgroundGif.Dock = DockStyle.Fill;
            backgroundGif.Image = Image.FromFile(s);
            backgroundGif.SizeMode = PictureBoxSizeMode.StretchImage;

            backgroundGif.SendToBack();

            this.Controls.Add(backgroundGif);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Inregistru f = new Inregistru();
            f.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Autentificare f = new Autentificare();
            f.Show();
            this.Hide();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            StartAnimation(button1, button1.BackColor, hoverColor);
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            StartAnimation(button1, button1.BackColor, SystemColors.ActiveCaption);
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            StartAnimation(button2, button2.BackColor, hoverColor);
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            StartAnimation(button2, button2.BackColor, SystemColors.ActiveCaption);
        }

        private void RegisterAnimatedButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.BackColor = initialColor;

            btn.MouseEnter += (s, e) =>
            {
                StartAnimation(btn, btn.BackColor, hoverColor);
            };

            btn.MouseLeave += (s, e) =>
            {
                StartAnimation(btn, btn.BackColor, SystemColors.ActiveCaption);
            };
        }

        private void StartAnimation(Button b, Color from, Color to)
        {
            activeAnimations.RemoveAll(a => a.Button == b);

            activeAnimations.Add(new ButtonHelper
            {
                Button = b,
                StartColor = from,
                TargetColor = to,
                CurrentStep = 0
            });

            hoverTimer.Start();
        }

        private void MakeRoundedButtonWithBorder(Button btn, int radius = 20, Color borderColor = default, int borderWidth = 3)
        {
            if (borderColor == default)
                borderColor = Color.Purple;

            System.Drawing.Drawing2D.GraphicsPath regionPath = new System.Drawing.Drawing2D.GraphicsPath();
            int arcSize = (int)(radius * 2.2);
            regionPath.StartFigure();
            regionPath.AddArc(0, 0, arcSize, arcSize, 180, 90);
            regionPath.AddArc(btn.Width - arcSize, 0, arcSize, arcSize, 270, 90);
            regionPath.AddArc(btn.Width - arcSize, btn.Height - arcSize, arcSize, arcSize, 0, 90);
            regionPath.AddArc(0, btn.Height - arcSize, arcSize, arcSize, 90, 90);
            regionPath.CloseFigure();
            btn.Region = new Region(regionPath);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;

            btn.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(borderColor, borderWidth))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    // 4️⃣ Inflate rectangle to keep pen inside
                    Rectangle rect = new Rectangle(
                        borderWidth / 2,
                        borderWidth / 2,
                        btn.Width - borderWidth,
                        btn.Height - borderWidth
                    );

                    System.Drawing.Drawing2D.GraphicsPath borderPath = new System.Drawing.Drawing2D.GraphicsPath();
                    int borderArc = radius * 2;
                    borderPath.StartFigure();
                    borderPath.AddArc(rect.Left, rect.Top, borderArc, borderArc, 180, 90);
                    borderPath.AddArc(rect.Right - borderArc, rect.Top, borderArc, borderArc, 270, 90);
                    borderPath.AddArc(rect.Right - borderArc, rect.Bottom - borderArc, borderArc, borderArc, 0, 90);
                    borderPath.AddArc(rect.Left, rect.Bottom - borderArc, borderArc, borderArc, 90, 90);
                    borderPath.CloseFigure();

                    e.Graphics.DrawPath(pen, borderPath);
                }
            };
        }

        private void HoverTimer_Tick(object sender, EventArgs e)
        {
            if (activeAnimations.Count == 0)
            {
                hoverTimer.Stop();
                return;
            }

            for (int i = activeAnimations.Count - 1; i >= 0; i--)
            {
                var anim = activeAnimations[i];
                anim.CurrentStep++;

                float progress = (float)anim.CurrentStep / animationSteps;

                int r = (int)(anim.StartColor.R + (anim.TargetColor.R - anim.StartColor.R) * progress);
                int g = (int)(anim.StartColor.G + (anim.TargetColor.G - anim.StartColor.G) * progress);
                int b = (int)(anim.StartColor.B + (anim.TargetColor.B - anim.StartColor.B) * progress);

                anim.Button.BackColor = Color.FromArgb(r, g, b);

                if (anim.CurrentStep >= animationSteps)
                {
                    anim.Button.BackColor = anim.TargetColor;
                    activeAnimations.RemoveAt(i);
                }
            }
        }
    }
}