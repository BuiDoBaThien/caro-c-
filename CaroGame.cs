using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CaroGame
{
    public class CaroGame : Form
    {
        private const int BOARD_SIZE = 15;
        private const int CELL_SIZE = 35;
        private const int MARGIN = 30;

        private int[,] board;
        private bool isPlayerTurn = true;
        private bool gameVsAI = true;
        private bool gameStarted = false;
        private string player1Name = "Player 1 (X)";
        private string player2Name = "AI (O)";

        private AIPlayer aiPlayer;

        // Controls
        private Panel boardPanel;
        private Panel controlPanel;
        private Panel infoPanel;
        private Button newGameButton;
        private Button vsAIButton;
        private Button vsHumanButton;
        private Button settingsButton;
        private Label statusLabel;
        private Label player1Label;
        private Label player2Label;
        private Label player1ScoreLabel;
        private Label player2ScoreLabel;
        private Label modeLabel;
        private Label turnIndicator;
        private Label titleLabel;

        private int player1Score = 0;
        private int player2Score = 0;

        // Màu sắc
        private Color primaryColor = Color.FromArgb(52, 152, 219);
        private Color secondaryColor = Color.FromArgb(241, 196, 15);
        private Color backgroundColor = Color.FromArgb(44, 62, 80);
        private Color panelColor = Color.FromArgb(52, 73, 94);
        private Color boardColor = Color.FromArgb(249, 249, 249);
        private Color gridColor = Color.FromArgb(180, 180, 180);
        private Color xColor = Color.FromArgb(231, 76, 60);
        private Color oColor = Color.FromArgb(52, 152, 219);
        private Color currentTurnColor = Color.FromArgb(46, 204, 113);

        public CaroGame()
        {
            InitializeComponents();
            InitializeBoard();
            aiPlayer = new AIPlayer(BOARD_SIZE);

            this.Text = "Caro Game X O - Professional Edition";
            this.DoubleBuffered = true;
            this.Size = new Size(900, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = backgroundColor;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void InitializeComponents()
        {
            // Title Label
            titleLabel = new Label();
            titleLabel.Text = "CARO GAME";
            titleLabel.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            titleLabel.ForeColor = secondaryColor;
            titleLabel.Size = new Size(300, 50);
            titleLabel.Location = new Point(225, 15);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Panel chứa bàn cờ
            boardPanel = new Panel();
            boardPanel.Size = new Size(BOARD_SIZE * CELL_SIZE + 2 * MARGIN,
                                      BOARD_SIZE * CELL_SIZE + 2 * MARGIN);
            boardPanel.Location = new Point(30, 120);
            boardPanel.BackColor = boardColor;
            boardPanel.Paint += BoardPanel_Paint;
            boardPanel.MouseClick += BoardPanel_MouseClick;
            boardPanel.BorderStyle = BorderStyle.FixedSingle;

            // Panel chứa controls
            controlPanel = new Panel();
            controlPanel.Size = new Size(770, 60);
            controlPanel.Location = new Point(30, 75);
            controlPanel.BackColor = panelColor;

            // Panel chứa thông tin
            infoPanel = new Panel();
            infoPanel.Size = new Size(300, 585);
            infoPanel.Location = new Point(500, 120);
            infoPanel.BackColor = panelColor;
            infoPanel.Padding = new Padding(10);

            // Nút New Game
            newGameButton = CreateStyledButton("New Game", 10, 15, 120);
            newGameButton.Click += NewGameButton_Click;

            // Nút VS AI
            vsAIButton = CreateStyledButton("VS AI", 140, 15, 100);
            vsAIButton.Click += VsAIButton_Click;

            // Nút VS Human
            vsHumanButton = CreateStyledButton("VS Người", 250, 15, 120);
            vsHumanButton.Click += VsHumanButton_Click;

            // Nút Settings
            settingsButton = CreateStyledButton("Settings", 380, 15, 100);
            settingsButton.Click += SettingsButton_Click;


            // Thêm controls vào panel
            controlPanel.Controls.Add(newGameButton);
            controlPanel.Controls.Add(vsAIButton);
            controlPanel.Controls.Add(vsHumanButton);
            controlPanel.Controls.Add(settingsButton);

            // Tạo và thêm controls vào info panel
            InitializeInfoPanel();

            // Thêm controls vào form
            this.Controls.Add(titleLabel);
            this.Controls.Add(controlPanel);
            this.Controls.Add(boardPanel);
            this.Controls.Add(infoPanel);
            this.Controls.Add(statusLabel);
        }

        private void InitializeInfoPanel()
        {
            // Label chế độ chơi - CĂN GIỮA
            modeLabel = new Label();
            modeLabel.Text = "Mode: VS AI";
            modeLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            modeLabel.ForeColor = secondaryColor;
            modeLabel.Size = new Size(200, 25);
            modeLabel.Location = new Point(100, 20);
            modeLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Label lượt hiện tại - CĂN GIỮA
            turnIndicator = new Label();
            turnIndicator.Text = "Current: Your turn (X)";
            turnIndicator.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            turnIndicator.ForeColor = currentTurnColor;
            turnIndicator.Size = new Size(200, 25);
            turnIndicator.Location = new Point(100, 60);
            turnIndicator.TextAlign = ContentAlignment.MiddleCenter;

            // Separator line
            Label separator = new Label();
            separator.BackColor = Color.FromArgb(100, 255, 255, 255);
            separator.Size = new Size(300, 5);
            separator.Location = new Point(10, 100);

            // Label Player 1 - CĂN TRÁI
            player1Label = new Label();
            player1Label.Text = player1Name;
            player1Label.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            player1Label.ForeColor = xColor;
            player1Label.Size = new Size(180, 25);
            player1Label.Location = new Point(150, 130);
            player1Label.TextAlign = ContentAlignment.MiddleLeft;

            // Label Score Player 1 - CĂN TRÁI
            player1ScoreLabel = new Label();
            player1ScoreLabel.Text = "Score: " + player1Score;
            player1ScoreLabel.Font = new Font("Segoe UI", 10);
            player1ScoreLabel.ForeColor = Color.White;
            player1ScoreLabel.Size = new Size(180, 25);
            player1ScoreLabel.Location = new Point(150, 160);
            player1ScoreLabel.TextAlign = ContentAlignment.MiddleLeft;

            // Label Player 2 - CĂN TRÁI
            player2Label = new Label();
            player2Label.Text = player2Name;
            player2Label.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            player2Label.ForeColor = oColor;
            player2Label.Size = new Size(180, 25);
            player2Label.Location = new Point(150, 200);
            player2Label.TextAlign = ContentAlignment.MiddleLeft;

            // Label Score Player 2 - CĂN TRÁI
            player2ScoreLabel = new Label();
            player2ScoreLabel.Text = "Score: " + player2Score;
            player2ScoreLabel.Font = new Font("Segoe UI", 10);
            player2ScoreLabel.ForeColor = Color.White;
            player2ScoreLabel.Size = new Size(180, 25);
            player2ScoreLabel.Location = new Point(150, 230);
            player2ScoreLabel.TextAlign = ContentAlignment.MiddleLeft;

            // Game instructions
            Label instructions = new Label();
            instructions.Font = new Font("Segoe UI", 9);
            instructions.ForeColor = Color.LightGray;
            instructions.Size = new Size(400, 450);
            instructions.Location = new Point(100, 270);
            instructions.TextAlign = ContentAlignment.TopLeft;

            // Thêm tất cả controls vào info panel
            infoPanel.Controls.Add(modeLabel);
            infoPanel.Controls.Add(turnIndicator);
            infoPanel.Controls.Add(separator);
            infoPanel.Controls.Add(player1Label);
            infoPanel.Controls.Add(player1ScoreLabel);
            infoPanel.Controls.Add(player2Label);
            infoPanel.Controls.Add(player2ScoreLabel);
            infoPanel.Controls.Add(instructions);
        }

        private Button CreateStyledButton(string text, int x, int y, int width = 100)
        {
            Button button = new Button();
            button.Location = new Point(x, y);
            button.Size = new Size(width, 35);
            button.Text = text;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.BackColor = primaryColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(32, 102, 148);
            button.Cursor = Cursors.Hand;
            button.TabStop = false;

            return button;
        }

        private void InitializeBoard()
        {
            board = new int[BOARD_SIZE, BOARD_SIZE];
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    board[i, j] = 0;
                }
            }
        }

        private void BoardPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // Vẽ bàn cờ
            DrawBoard(g);

            // Vẽ quân cờ
            DrawPieces(g);
        }

        private void DrawBoard(Graphics g)
        {
            using (Pen gridPen = new Pen(gridColor, 1.5f))
            {
                // Vẽ đường kẻ ngang
                for (int i = 0; i <= BOARD_SIZE; i++)
                {
                    g.DrawLine(gridPen, MARGIN, MARGIN + i * CELL_SIZE,
                              MARGIN + BOARD_SIZE * CELL_SIZE, MARGIN + i * CELL_SIZE);
                }

                // Vẽ đường kẻ dọc
                for (int j = 0; j <= BOARD_SIZE; j++)
                {
                    g.DrawLine(gridPen, MARGIN + j * CELL_SIZE, MARGIN,
                              MARGIN + j * CELL_SIZE, MARGIN + BOARD_SIZE * CELL_SIZE);
                }
            }

            // Vẽ điểm ở các giao điểm quan trọng
            using (Brush dotBrush = new SolidBrush(Color.FromArgb(150, 100, 100, 100)))
            {
                int[] importantPoints = { 3, 6, 9, 12 };
                foreach (int i in importantPoints)
                {
                    foreach (int j in importantPoints)
                    {
                        g.FillEllipse(dotBrush, MARGIN + i * CELL_SIZE - 3, MARGIN + j * CELL_SIZE - 3, 6, 6);
                    }
                }
            }
        }

        private void DrawPieces(Graphics g)
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == 1) // Player 1 (X)
                    {
                        DrawXPiece(g, i, j);
                    }
                    else if (board[i, j] == 2) // Player 2 (O)
                    {
                        DrawOPiece(g, i, j);
                    }
                }
            }
        }

        private void DrawXPiece(Graphics g, int row, int col)
        {
            int x = MARGIN + col * CELL_SIZE;
            int y = MARGIN + row * CELL_SIZE;
            int padding = 10;

            using (Pen xPen = new Pen(xColor, 4))
            {
                xPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                // Vẽ chữ X trong ô
                g.DrawLine(xPen, x + padding, y + padding, x + CELL_SIZE - padding, y + CELL_SIZE - padding);
                g.DrawLine(xPen, x + CELL_SIZE - padding, y + padding, x + padding, y + CELL_SIZE - padding);
            }
        }

        private void DrawOPiece(Graphics g, int row, int col)
        {
            int x = MARGIN + col * CELL_SIZE;
            int y = MARGIN + row * CELL_SIZE;
            int padding = 10;

            using (Pen oPen = new Pen(oColor, 4))
            {
                oPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                // Vẽ chữ O trong ô
                g.DrawEllipse(oPen, x + padding, y + padding, CELL_SIZE - 2 * padding, CELL_SIZE - 2 * padding);
            }
        }

        private void BoardPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (!gameStarted || !isPlayerTurn) return;

            int x = e.X - MARGIN;
            int y = e.Y - MARGIN;

            if (x < 0 || y < 0) return;

            int col = x / CELL_SIZE;
            int row = y / CELL_SIZE;

            if (row >= 0 && row < BOARD_SIZE && col >= 0 && col < BOARD_SIZE && board[row, col] == 0)
            {
                MakeMove(row, col);
            }
        }

        private void MakeMove(int row, int col)
        {
            board[row, col] = 1; // Player là X
            boardPanel.Invalidate();

            if (CheckWin(1))
            {
                player1Score++;
                player1ScoreLabel.Text = "Score: " + player1Score;
                statusLabel.Text = player1Name + " wins!";
                turnIndicator.Text = "Game Over - " + player1Name + " wins!";
                MessageBox.Show(player1Name + " wins!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gameStarted = false;
                return;
            }

            if (IsBoardFull())
            {
                statusLabel.Text = "It's a draw!";
                turnIndicator.Text = "Game Over - Draw!";
                MessageBox.Show("It's a draw!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gameStarted = false;
                return;
            }

            isPlayerTurn = false;
            statusLabel.Text = gameVsAI ? "AI is thinking..." : player2Name + "'s turn";
            turnIndicator.Text = gameVsAI ? "Current: AI's turn (O)" : "Current: " + player2Name + "'s turn (O)";

            if (gameVsAI)
            {
                // Lượt của AI
                Application.DoEvents();
                System.Threading.Thread.Sleep(300);

                var aiMove = aiPlayer.FindBestMove(board, 2);
                if (aiMove.row != -1 && aiMove.col != -1)
                {
                    board[aiMove.row, aiMove.col] = 2; // AI là O

                    if (CheckWin(2))
                    {
                        player2Score++;
                        player2ScoreLabel.Text = "Score: " + player2Score;
                        statusLabel.Text = player2Name + " wins!";
                        turnIndicator.Text = "Game Over - " + player2Name + " wins!";
                        MessageBox.Show(player2Name + " wins!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        gameStarted = false;
                        return;
                    }

                    if (IsBoardFull())
                    {
                        statusLabel.Text = "It's a draw!";
                        turnIndicator.Text = "Game Over - Draw!";
                        MessageBox.Show("It's a draw!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        gameStarted = false;
                        return;
                    }
                }

                isPlayerTurn = true;
                statusLabel.Text = player1Name + "'s turn";
                turnIndicator.Text = "Current: Your turn (X)";
            }
            else
            {
                // Chế độ PvP - chuyển lượt
                isPlayerTurn = false;
                statusLabel.Text = player2Name + "'s turn";
                turnIndicator.Text = "Current: " + player2Name + "'s turn (O)";
            }

            boardPanel.Invalidate();
        }

        private bool CheckWin(int player)
        {
            // Check horizontal
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE - 4; j++)
                {
                    if (board[i, j] == player && board[i, j + 1] == player &&
                        board[i, j + 2] == player && board[i, j + 3] == player &&
                        board[i, j + 4] == player)
                    {
                        return true;
                    }
                }
            }

            // Check vertical
            for (int i = 0; i < BOARD_SIZE - 4; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == player && board[i + 1, j] == player &&
                        board[i + 2, j] == player && board[i + 3, j] == player &&
                        board[i + 4, j] == player)
                    {
                        return true;
                    }
                }
            }

            // Check diagonal (top-left to bottom-right)
            for (int i = 0; i < BOARD_SIZE - 4; i++)
            {
                for (int j = 0; j < BOARD_SIZE - 4; j++)
                {
                    if (board[i, j] == player && board[i + 1, j + 1] == player &&
                        board[i + 2, j + 2] == player && board[i + 3, j + 3] == player &&
                        board[i + 4, j + 4] == player)
                    {
                        return true;
                    }
                }
            }

            // Check diagonal (top-right to bottom-left)
            for (int i = 0; i < BOARD_SIZE - 4; i++)
            {
                for (int j = 4; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == player && board[i + 1, j - 1] == player &&
                        board[i + 2, j - 2] == player && board[i + 3, j - 3] == player &&
                        board[i + 4, j - 4] == player)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsBoardFull()
        {
            for (int i = 0; i < BOARD_SIZE; i++)
            {
                for (int j = 0; j < BOARD_SIZE; j++)
                {
                    if (board[i, j] == 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private void NewGameButton_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void ResetGame()
        {
            InitializeBoard();
            isPlayerTurn = true;
            gameStarted = true;
            statusLabel.Text = gameVsAI ? "Your turn (X)" : player1Name + "'s turn";
            turnIndicator.Text = gameVsAI ? "Current: Your turn (X)" : "Current: " + player1Name + "'s turn (X)";
            boardPanel.Invalidate();
        }

        private void VsAIButton_Click(object sender, EventArgs e)
        {
            gameVsAI = true;
            player2Name = "AI (O)";
            player2Label.Text = player2Name;
            player2Label.ForeColor = oColor;
            modeLabel.Text = "Mode: VS AI";
            ResetGame();
        }

        private void VsHumanButton_Click(object sender, EventArgs e)
        {
            gameVsAI = false;
            player2Name = "Player 2 (O)";
            player2Label.Text = player2Name;
            player2Label.ForeColor = oColor;
            modeLabel.Text = "Mode: VS Human";
            ResetGame();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            string newName = Microsoft.VisualBasic.Interaction.InputBox("Enter Player 1 name:", "Settings", player1Name.Replace(" (X)", ""));
            if (!string.IsNullOrEmpty(newName))
            {
                player1Name = newName + " (X)";
                player1Label.Text = player1Name;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CaroGame
            // 
            this.ClientSize = new System.Drawing.Size(617, 253);
            this.Name = "CaroGame";
            this.ResumeLayout(false);

        }
    }
}