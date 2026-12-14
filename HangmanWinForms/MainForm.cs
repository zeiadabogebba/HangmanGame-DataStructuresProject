using System;
using System.Drawing;
using System.Windows.Forms;

namespace HangmanWinForms
{
    public class MainForm : Form
    {
        private Button btnStart;
        private Button btnExit;
        private Label lblTitle;
        private Button btnHistory;
        private Button btnReset;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(800, 700); // Increased height for more buttons
            this.Text = "Hangman Game - Main Menu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(43, 45, 66); // Dark theme base

            lblTitle = new Label();
            lblTitle.Text = "HANGMAN 💀";
            lblTitle.Font = new Font("Segoe UI", 48, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.PreferredWidth) / 2, 50);

            // Subtitle
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Guess the word letter by letter before the hangman is complete! 📝";
            lblSubtitle.Font = new Font("Segoe UI", 12, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.LightGray;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point((this.ClientSize.Width - lblSubtitle.PreferredWidth) / 2, 140);
            this.Controls.Add(lblSubtitle);

            btnStart = new Button();
            btnStart.Text = "START GAME 🎮";
            btnStart.Size = new Size(220, 60);
            btnStart.Location = new Point((this.ClientSize.Width - btnStart.Width) / 2, 200);
            btnStart.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.BackColor = Color.FromArgb(239, 35, 60);
            btnStart.ForeColor = Color.White;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += BtnStart_Click;

            // New History Buttons
            btnHistory = new Button();
            btnHistory.Text = "HISTORY 📜";
            btnHistory.Size = new Size(220, 60);
            btnHistory.Location = new Point((this.ClientSize.Width - btnHistory.Width) / 2, 280); 
            btnHistory.Font = new Font("Segoe UI", 16, FontStyle.Bold); 
            btnHistory.FlatStyle = FlatStyle.Flat; 
            btnHistory.BackColor = Color.Teal;
            btnHistory.ForeColor = Color.White;
            btnHistory.Cursor = Cursors.Hand; 
            btnHistory.Click += BtnHistory_Click;
            
            btnReset = new Button();
            btnReset.Text = "RESET 🗑️";
            btnReset.Size = new Size(220, 60);
            btnReset.Location = new Point((this.ClientSize.Width - btnReset.Width) / 2, 360); 
            btnReset.Font = new Font("Segoe UI", 16, FontStyle.Bold); 
            btnReset.FlatStyle = FlatStyle.Flat; 
            btnReset.BackColor = Color.DarkRed;
            btnReset.ForeColor = Color.White;
            btnReset.Cursor = Cursors.Hand; 
            btnReset.Click += BtnReset_Click;

            btnExit = new Button();
            btnExit.Text = "EXIT ❌";
            btnExit.Size = new Size(220, 60);
            btnExit.Location = new Point((this.ClientSize.Width - btnExit.Width) / 2, 440);
            btnExit.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.BackColor = Color.Gray;
            btnExit.ForeColor = Color.White;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += (s, e) => Application.Exit();

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnHistory);
            this.Controls.Add(btnReset);
            this.Controls.Add(btnExit);

            // Credits
            Label lblCredits = new Label();
            lblCredits.Text = "Data Structures Project using Linked List!\nPrepared By: Zeiad, Ali, Farah, Farah, Farah.";
            lblCredits.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblCredits.ForeColor = Color.LightGray;
            lblCredits.AutoSize = true;
            lblCredits.TextAlign = ContentAlignment.MiddleCenter; 
            lblCredits.Location = new Point((this.ClientSize.Width - lblCredits.PreferredWidth) / 2, 530); 
            this.Controls.Add(lblCredits);
            
            this.Resize += (s, e) => {
                lblTitle.Location = new Point((this.ClientSize.Width - lblTitle.PreferredWidth) / 2, 50);
                lblSubtitle.Location = new Point((this.ClientSize.Width - lblSubtitle.PreferredWidth) / 2, 140);
                btnStart.Location = new Point((this.ClientSize.Width - btnStart.Width) / 2, 200);
                btnHistory.Location = new Point((this.ClientSize.Width - btnHistory.Width) / 2, 280);
                btnReset.Location = new Point((this.ClientSize.Width - btnReset.Width) / 2, 360);
                btnExit.Location = new Point((this.ClientSize.Width - btnExit.Width) / 2, 440);
                lblCredits.Location = new Point((this.ClientSize.Width - lblCredits.PreferredWidth) / 2, 530);
            };
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            SelectionForm selectionForm = new SelectionForm();
            this.Hide();
            selectionForm.ShowDialog();
            this.Show();
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            var history = HangmanGame.WordHistory.GetHistoryDisplayList();
            if (history.Count == 0)
            {
                MessageBox.Show("No games played yet!", "Word History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            string display = string.Join("\n", history);
            MessageBox.Show(display, "Word History (Last 10)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear the word history?", 
                "Reset History", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Warning);
                
            if (result == DialogResult.Yes)
            {
                HangmanGame.WordHistory.Clear();
                MessageBox.Show("History cleared!", "Reset History", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
