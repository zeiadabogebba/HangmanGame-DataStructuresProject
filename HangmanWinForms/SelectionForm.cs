using System;
using System.Drawing;
using System.Windows.Forms;

namespace HangmanWinForms
{
    public class SelectionForm : Form
    {
        private Button btnPlay;
        private Button btnBack;
        private GroupBox grpCategory;
        private GroupBox grpDifficulty;
        private RadioButton[] rbCategories;
        private RadioButton[] rbDifficulties;

        public SelectionForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 600);
            this.Text = "Hangman - New Game";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(43, 45, 66);
            this.ForeColor = Color.White;

            // Category Selection
            grpCategory = new GroupBox();
            grpCategory.Text = "Select Category 📂";
            grpCategory.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            grpCategory.ForeColor = Color.White;
            grpCategory.Size = new Size(300, 300);
            grpCategory.Location = new Point(50, 50);

            string[] categories = { "Countries 🌍", "Animals 🦁", "Data Structures 💻", "Sports ⚽", "General (Mixed) 🎲" };
            rbCategories = new RadioButton[categories.Length];
            for (int i = 0; i < categories.Length; i++)
            {
                rbCategories[i] = new RadioButton();
                rbCategories[i].Text = categories[i];
                rbCategories[i].Font = new Font("Segoe UI", 12);
                rbCategories[i].Location = new Point(20, 40 + (i * 40));
                rbCategories[i].AutoSize = true;
                if (i == 4) rbCategories[i].Checked = true; // Default
                grpCategory.Controls.Add(rbCategories[i]);
            }

            // Difficulty Selection
            grpDifficulty = new GroupBox();
            grpDifficulty.Text = "Select Difficulty ⚙️";
            grpDifficulty.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            grpDifficulty.ForeColor = Color.White;
            grpDifficulty.Size = new Size(300, 300);
            grpDifficulty.Location = new Point(400, 50);

            string[] difficulties = { 
                "Easy (3 hints, 3 mins) 😊", 
                "Intermediate (2 hints, 2 mins) 😐", 
                "Extreme (1 hint, 1 min) 😈" 
            };
            rbDifficulties = new RadioButton[difficulties.Length];
            for (int i = 0; i < difficulties.Length; i++)
            {
                rbDifficulties[i] = new RadioButton();
                rbDifficulties[i].Text = difficulties[i];
                rbDifficulties[i].Font = new Font("Segoe UI", 12);
                rbDifficulties[i].Location = new Point(20, 40 + (i * 60)); // More spacing
                rbDifficulties[i].AutoSize = true;
                rbDifficulties[i].Size = new Size(250, 50); // Ensure wrapping/width
                if (i == 1) rbDifficulties[i].Checked = true; // Default
                grpDifficulty.Controls.Add(rbDifficulties[i]);
            }

            btnPlay = new Button();
            btnPlay.Text = "PLAY ▶️";
            btnPlay.Size = new Size(200, 60);
            btnPlay.Location = new Point((this.ClientSize.Width - btnPlay.Width) / 2, 400);
            btnPlay.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.BackColor = Color.FromArgb(239, 35, 60);
            btnPlay.ForeColor = Color.White;
            btnPlay.Cursor = Cursors.Hand;
            btnPlay.Click += BtnPlay_Click;

            btnBack = new Button();
            btnBack.Text = "BACK 🔙";
            btnBack.Size = new Size(200, 60);
            btnBack.Location = new Point((this.ClientSize.Width - btnBack.Width) / 2, 480);
            btnBack.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.BackColor = Color.Gray;
            btnBack.ForeColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) => this.Close();

            this.Controls.Add(grpCategory);
            this.Controls.Add(grpDifficulty);
            this.Controls.Add(btnPlay);
            this.Controls.Add(btnBack);
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            int selectedCategory = 5;
            for (int i = 0; i < rbCategories.Length; i++)
            {
                if (rbCategories[i].Checked)
                {
                    selectedCategory = i + 1;
                    break;
                }
            }

            int selectedDifficulty = 2;
            for (int i = 0; i < rbDifficulties.Length; i++)
            {
                if (rbDifficulties[i].Checked)
                {
                    selectedDifficulty = i + 1;
                    break;
                }
            }

            GameForm gameForm = new GameForm(selectedCategory, selectedDifficulty);
            this.Hide();
            gameForm.ShowDialog();
            this.Show();
        }
    }
}
