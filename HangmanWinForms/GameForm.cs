using System;
using System.Drawing;
using System.Windows.Forms;

namespace HangmanWinForms
{
    public class GameForm : Form
    {
        private HangmanGame game;
        private FlowLayoutPanel pnlWord;
        private PictureBox pbHangman;
        private Label lblTimer;
        private Label lblHints;
        private Label lblAttempts;
        private FlowLayoutPanel pnlKeyboard;
        private Button btnHint;
        private Button btnExit;
        private System.Windows.Forms.Timer gameTimer;
        private int timeLeft;

        public GameForm(int category, int difficulty)
        {
            game = new HangmanGame();
            game.SetCategory(category);
            game.SetDifficulty(difficulty);
            
            InitializeComponent();
            StartNewGame();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1000, 850); 
            this.Text = "Hangman Game";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(43, 45, 66);
            this.ForeColor = Color.White;
            
            this.KeyPreview = true;
            this.KeyDown += GameForm_KeyDown;

            // Timer & Status Bar
            lblTimer = new Label();
            lblTimer.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTimer.Location = new Point(800, 20);
            lblTimer.AutoSize = true;
            lblTimer.Text = "Time: 00:00 ⏱️";

            lblHints = new Label();
            lblHints.Font = new Font("Segoe UI", 14);
            lblHints.Location = new Point(20, 20);
            lblHints.AutoSize = true;
            lblHints.Text = "Hints: 0 💡";

            lblAttempts = new Label();
            lblAttempts.Font = new Font("Segoe UI", 14);
            lblAttempts.Location = new Point(20, 100); 
            lblAttempts.AutoSize = true;
            lblAttempts.Text = "Attempts: 6/6";

            Label lblInfo = new Label();
            lblInfo.Font = new Font("Segoe UI", 12);
            lblInfo.ForeColor = Color.LightGray;
            lblInfo.Location = new Point(20, 60);
            lblInfo.AutoSize = true;
            lblInfo.Size = new Size(400, 30);
            lblInfo.Text = $"Category: {GetCategoryName(game.CurrentCategory)} | Difficulty: {GetDifficultyName(game.CurrentDifficulty)}";
            
            // Hangman Display (Centered, Top)
            pbHangman = new PictureBox();
            pbHangman.Size = new Size(300, 300);
            pbHangman.Location = new Point((this.ClientSize.Width - 300) / 2, 80); 
            pbHangman.BorderStyle = BorderStyle.FixedSingle;
            pbHangman.BackColor = Color.FromArgb(60, 60, 80);
            pbHangman.Paint += PbHangman_Paint;

            // Word Display (Centered, Middle)
            pnlWord = new FlowLayoutPanel();
            pnlWord.AutoSize = true;
            pnlWord.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlWord.BackColor = Color.Transparent;
            pnlWord.Location = new Point(0, 400); // Y position fixed, X updated dynamically
            pnlWord.Margin = new Padding(0);

            // Keyboard (Centered, manual rows)
            pnlKeyboard = new FlowLayoutPanel();
            pnlKeyboard.Size = new Size(1000, 260); // Full width to manage own centering
            pnlKeyboard.Location = new Point(0, 500);
            pnlKeyboard.BackColor = Color.Transparent;
            pnlKeyboard.FlowDirection = FlowDirection.TopDown;
            pnlKeyboard.WrapContents = false;
            
            // Add rows
            pnlKeyboard.Controls.Add(CreateKeyboardRow("QWERTYUIOP"));
            pnlKeyboard.Controls.Add(CreateKeyboardRow("ASDFGHJKL"));
            pnlKeyboard.Controls.Add(CreateKeyboardRow("ZXCVBNM"));

            // Hint Button
            btnHint = new Button();
            btnHint.Text = "USE HINT 🔍";
            btnHint.Size = new Size(150, 50);
            btnHint.Location = new Point(20, 150); // Under Attempts (which is at 100)
            btnHint.BackColor = Color.Orange;
            btnHint.ForeColor = Color.Black;
            btnHint.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnHint.Click += BtnHint_Click;

            // Exit Button
            btnExit = new Button();
            btnExit.Text = "GIVE UP ❌";
            btnExit.Size = new Size(150, 50);
            btnExit.Location = new Point(20, 220); // Under Hint
            btnExit.BackColor = Color.Red;
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnExit.Click += BtnExit_Click;

            this.Controls.Add(lblTimer);
            this.Controls.Add(lblHints);
            this.Controls.Add(lblAttempts);
            this.Controls.Add(lblInfo);
            this.Controls.Add(btnHint);
            this.Controls.Add(btnExit);
            this.Controls.Add(pbHangman);
            this.Controls.Add(pnlWord);
            this.Controls.Add(pnlKeyboard);

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
        }

        private FlowLayoutPanel CreateKeyboardRow(string keys)
        {
            FlowLayoutPanel row = new FlowLayoutPanel();
            row.AutoSize = true;
            row.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            row.Anchor = AnchorStyles.None;
            row.BackColor = Color.Transparent;
            row.Margin = new Padding(0, 0, 0, 5); // Spacing between rows

            foreach (char c in keys)
            {
                Button btnKey = new Button();
                btnKey.Text = c.ToString();
                btnKey.Size = new Size(50, 50);
                btnKey.Margin = new Padding(3); // Small gap between keys
                btnKey.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btnKey.BackColor = Color.White;
                btnKey.ForeColor = Color.Black;
                btnKey.Click += BtnKey_Click;
                row.Controls.Add(btnKey);
            }
            
            // Calculate padding to center the row manually
            // 1000px form width.
            // Each key is 50px + 6px margin (3 left + 3 right) = 56px total width per key
            int totalWidth = keys.Length * 56;
            int paddingLeft = (1000 - totalWidth) / 2;
            if (paddingLeft < 0) paddingLeft = 0;
            
            row.Padding = new Padding(paddingLeft, 0, 0, 0);
            
            return row;
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (game.GameOver || game.GameWon) return;

            // Check if A-Z
            if (e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z)
            {
                char letter = (char)e.KeyCode;
                HandleGuess(letter);
            }
        }

        private void BtnKey_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            HandleGuess(btn.Text[0]);
        }

        private void HandleGuess(char letter)
        {
            // Find the button (Need to search recursively now!)
            Button btnTarget = null;
            foreach (Control row in pnlKeyboard.Controls)
            {
                foreach (Control c in row.Controls)
                {
                    if (c.Text[0] == char.ToUpper(letter))
                    {
                        btnTarget = c as Button;
                        break;
                    }
                }
                if (btnTarget != null) break;
            }

            if (btnTarget == null || !btnTarget.Enabled) return; 

            string result = game.ProcessGuess(letter);
            
            btnTarget.Enabled = false;
            
            if (result == "Correct" || result == "Win")
            {
                btnTarget.BackColor = Color.Green;
            }
            else
            {
                btnTarget.BackColor = Color.Red;
            }
            
            UpdateUI();
            CheckGameOver();
        }

        private string GetCategoryName(int id)
        {
            switch(id)
            {
                case 1: return "Countries 🌍";
                case 2: return "Animals 🦁";
                case 3: return "Data Structures 💻";
                case 4: return "Sports ⚽";
                case 5: return "General 🎲";
                default: return "Unknown ❓";
            }
        }

        private string GetDifficultyName(int id)
        {
            switch(id)
            {
                case 1: return "Easy 😊";
                case 2: return "Intermediate 😐";
                case 3: return "Extreme 😈";
                default: return "Unknown ❓";
            }
        }

        private void StartNewGame()
        {
            game.StartGame();
            timeLeft = game.TimeLimitSeconds;
            UpdateUI();
            
            // Reset Keyboard
            foreach (Control row in pnlKeyboard.Controls)
            {
                foreach (Control c in row.Controls)
                {
                    c.Enabled = true;
                    c.BackColor = Color.White;
                }
            }
            
            gameTimer.Start();
        }

        private void UpdateUI()
        {
            // Update Text Info
            lblHints.Text = $"Hints: {game.HintsRemaining} 💡";
            lblAttempts.Text = $"Attempts: {game.RemainingAttempts}/{game.MaxAttempts}";
            
            // Timer
            int minutes = timeLeft / 60;
            int seconds = timeLeft % 60;
            lblTimer.Text = $"Time: {minutes:00}:{seconds:00} ⏱️";
            if (timeLeft <= 10) lblTimer.ForeColor = Color.Red;
            else lblTimer.ForeColor = Color.White;
            
            // Hangman
            pbHangman.Invalidate(); 

            // Word Display
            pnlWord.Controls.Clear();
            for (int i = 0; i < game.GetWordLength(); i++)
            {
                Label lblChar = new Label();
                lblChar.AutoSize = true;
                lblChar.Font = new Font("Consolas", 24, FontStyle.Bold);
                lblChar.Margin = new Padding(5);
                
                HangmanGame.LetterStatus status = game.GetLetterStatus(i);
                
                switch(status)
                {
                    case HangmanGame.LetterStatus.Hidden:
                        lblChar.Text = "_";
                        lblChar.ForeColor = Color.White;
                        break;
                    case HangmanGame.LetterStatus.Space:
                        lblChar.Text = " ";
                        lblChar.Padding = new Padding(10); 
                        break;
                    case HangmanGame.LetterStatus.Guessed:
                        lblChar.Text = game.GetLetterAt(i).ToString();
                        lblChar.ForeColor = Color.White;
                        break;
                    case HangmanGame.LetterStatus.Revealed:
                        lblChar.Text = game.GetLetterAt(i).ToString();
                        lblChar.ForeColor = Color.Orange; 
                        break;
                }
                
                pnlWord.Controls.Add(lblChar);
            }
            
            // Recenter Word Panel
            // Force measurement by using PreferredSize which calculates size based on added contents
            int newWidth = pnlWord.PreferredSize.Width; 
            pnlWord.Location = new Point((this.ClientSize.Width - newWidth) / 2, 400);
        }

        private void BtnHint_Click(object sender, EventArgs e)
        {
            char revealed = game.UseHint();
            if (revealed != '\0')
            {
                // Disable key for revealed letter
                foreach (Control row in pnlKeyboard.Controls)
                {
                    foreach (Control c in row.Controls)
                    {
                        if (c.Text[0] == char.ToUpper(revealed))
                        {
                            c.Enabled = false;
                            c.BackColor = Color.Green;
                            break;
                        }
                    }
                }
                UpdateUI();
                CheckGameOver();
            }
            else
            {
                MessageBox.Show("No hints remaining or available!", "Hints", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            UpdateUI(); 

            if (timeLeft <= 0)
            {
                gameTimer.Stop();
                Application.DoEvents(); 
                MessageBox.Show($"Time's Up! The word was: {game.GetSecretWordString()}", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            // Stop the timer while showing the dialog
            gameTimer.Stop();
            
            // Custom Dialog with 3 options
            Form prompt = new Form()
            {
                Width = 450,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Pause Menu 💭",
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            Label textLabel = new Label() 
            { 
                Left = 50, 
                Top = 20, 
                Width = 350, 
                Text = "What would you like to do?", 
                Font = new Font("Segoe UI", 12, FontStyle.Bold), 
                AutoSize = true 
            };
            
            // Three buttons side by side
            Button continueBtn = new Button() 
            { 
                Text = "Continue ▶️", 
                Left = 30, 
                Width = 120, 
                Top = 80, 
                DialogResult = DialogResult.Continue, 
                BackColor = Color.LightBlue,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            
            Button retry = new Button() 
            { 
                Text = "Retry 🔄", 
                Left = 165, 
                Width = 120, 
                Top = 80, 
                DialogResult = DialogResult.Retry, 
                BackColor = Color.LightGreen,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            
            Button giveUp = new Button() 
            { 
                Text = "Give Up! 😭", 
                Left = 300, 
                Width = 120, 
                Top = 80, 
                DialogResult = DialogResult.Cancel, 
                BackColor = Color.LightCoral,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            continueBtn.Click += (sender, e) => { prompt.Close(); };
            retry.Click += (sender, e) => { prompt.Close(); };
            giveUp.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(continueBtn);
            prompt.Controls.Add(retry);
            prompt.Controls.Add(giveUp);
            prompt.AcceptButton = continueBtn; // Enter key defaults to Continue

            DialogResult result = prompt.ShowDialog();

            if (result == DialogResult.Continue)
            {
                // Resume the game - just restart the timer
                gameTimer.Start();
            }
            else if (result == DialogResult.Retry)
            {
                // Start a new game with a new word
                StartNewGame(); // This will restart the timer
            }
            else // Cancel (Give Up)
            {
                // Close the game form and return to selection menu
                this.Close();
            }
        }

        private void CheckGameOver()
        {
            if (game.GameWon)
            {
                gameTimer.Stop();
                game.RegisterGameFinished(); // Add to history
                MessageBox.Show("Congratulations! You Won!", "Victory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else if (game.GameOver)
            {
                gameTimer.Stop();
                game.RegisterGameFinished(); // Add to history
                MessageBox.Show($"Game Over! The word was: {game.GetSecretWordString()}", "Defeat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void PbHangman_Paint(object sender, PaintEventArgs e)
        {
            // Simple GDI+ drawing for Hangman based on remaining attempts
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.White, 4);

            // Base
            g.DrawLine(pen, 50, 250, 250, 250);
            g.DrawLine(pen, 150, 250, 150, 50);
            g.DrawLine(pen, 150, 50, 200, 50);
            g.DrawLine(pen, 200, 50, 200, 80);

            int stage = game.MaxAttempts - game.RemainingAttempts;
            
            if (stage >= 1) g.DrawEllipse(pen, 180, 80, 40, 40); // Head
            if (stage >= 2) g.DrawLine(pen, 200, 120, 200, 200); // Body
            if (stage >= 3) g.DrawLine(pen, 200, 140, 170, 170); // Left Arm
            if (stage >= 4) g.DrawLine(pen, 200, 140, 230, 170); // Right Arm
            if (stage >= 5) g.DrawLine(pen, 200, 200, 170, 240); // Left Leg
            if (stage >= 6) g.DrawLine(pen, 200, 200, 230, 240); // Right Leg
        }
    }
}
