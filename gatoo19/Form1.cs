using System;
using System.Linq;
using System.Windows.Forms;

namespace gatoo19
{
    public partial class Form1 : Form
    {
        // tablero: 0..8
        private char[] board = new char[9]; // 'X','O' o ' '
        private char currentPlayer = 'X'; // siempre empieza X
        private bool gameOver = false;
        private bool vsAI = false; // modo por defecto: 2 jugadores
        private Label[] cells; // referencia a las 9 labels del diseñador

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicializar arreglo de celdas a partir de los campos creados por el diseñador
            this.cells = new Label[] { cell0, cell1, cell2, cell3, cell4, cell5, cell6, cell7, cell8 };

            // inicializar combobox a la primera opción si no seleccionado
            if (comboBoxMode.SelectedIndex < 0) comboBoxMode.SelectedIndex = 0;
            RestartGame();
        }

        private void RestartGame()
        {
            for (int i = 0; i < 9; i++)
            {
                board[i] = ' ';
                cells[i].Text = "";
                cells[i].Enabled = true;
                cells[i].BackColor = System.Drawing.Color.White;
                // Restaurar estilo de fuente a normal (por si quedó en negrita)
                cells[i].Font = new System.Drawing.Font(cells[i].Font, System.Drawing.FontStyle.Regular);
                cells[i].ForeColor = System.Drawing.Color.Black;
            }
            currentPlayer = 'X';
            gameOver = false;
            labelStatus.Text = "Turno: " + currentPlayer;
            vsAI = comboBoxMode.SelectedIndex == 1;
            if (vsAI && currentPlayer == 'O')
            {
                DoAIMove();
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void labelCell_Click(object sender, EventArgs e)
        {
            if (gameOver) return;
            var lbl = sender as Label;
            if (lbl == null) return;
            int idx = (int)lbl.Tag;
            if (board[idx] != ' ') return;

            MakeMove(idx, currentPlayer);
            UpdateAfterMove();

            if (vsAI && !gameOver)
            {
                DoAIMove();
            }
        }

        private void MakeMove(int idx, char player)
        {
            board[idx] = player;
            cells[idx].Text = player == 'X' ? "X" : "O";
            cells[idx].Enabled = false;
        }

        private void UpdateAfterMove()
        {
            var winner = CheckWinner();
            if (winner == 'X' || winner == 'O')
            {
                gameOver = true;
                labelStatus.Text = "Ha ganado: " + winner;
                HighlightWinningLine(winner);
                DisableAllCells();
                return;
            }
            else if (IsBoardFull())
            {
                gameOver = true;
                labelStatus.Text = "Empate";
                return;
            }

            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
            labelStatus.Text = "Turno: " + currentPlayer;
        }

        private void DisableAllCells()
        {
            for (int i = 0; i < 9; i++) cells[i].Enabled = false;
        }

        private bool IsBoardFull()
        {
            return board.All(c => c != ' ');
        }

        private char CheckWinner()
        {
            int[][] lines = new int[][]
            {
                new int[]{0,1,2},
                new int[]{3,4,5},
                new int[]{6,7,8},
                new int[]{0,3,6},
                new int[]{1,4,7},
                new int[]{2,5,8},
                new int[]{0,4,8},
                new int[]{2,4,6},
            };

            foreach (var line in lines)
            {
                char a = board[line[0]];
                if (a != ' ' && a == board[line[1]] && a == board[line[2]])
                {
                    return a;
                }
            }
            return ' ';
        }

        private void HighlightWinningLine(char winner)
        {
            int[][] lines = new int[][]
            {
                new int[]{0,1,2},
                new int[]{3,4,5},
                new int[]{6,7,8},
                new int[]{0,3,6},
                new int[]{1,4,7},
                new int[]{2,5,8},
                new int[]{0,4,8},
                new int[]{2,4,6},
            };

            // Primero restaurar colores por seguridad
            for (int i = 0; i < 9; i++)
            {
                cells[i].BackColor = System.Drawing.Color.White;
                cells[i].Font = new System.Drawing.Font(cells[i].Font, System.Drawing.FontStyle.Regular);
            }

            foreach (var line in lines)
            {
                char a = board[line[0]];
                if (a != ' ' && a == board[line[1]] && a == board[line[2]])
                {
                    // Resaltar solo las 3 celdas del ganador
                    foreach (var idx in line)
                    {
                        cells[idx].BackColor = System.Drawing.Color.LightGreen;
                        cells[idx].Font = new System.Drawing.Font(cells[idx].Font, System.Drawing.FontStyle.Bold);
                        cells[idx].ForeColor = System.Drawing.Color.Black;
                    }
                    break;
                }
            }
        }

        private void DoAIMove()
        {
            Application.DoEvents();
            int best = FindBestMove();
            if (best >= 0)
            {
                MakeMove(best, 'O');
                UpdateAfterMove();
            }
        }

        private int FindBestMove()
        {
            int bestVal = int.MinValue;
            int bestMove = -1;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == ' ')
                {
                    board[i] = 'O';
                    int moveVal = Minimax(board, 0, false);
                    board[i] = ' ';
                    if (moveVal > bestVal)
                    {
                        bestVal = moveVal;
                        bestMove = i;
                    }
                }
            }
            return bestMove;
        }

        private int Minimax(char[] b, int depth, bool isMax)
        {
            char winner = EvaluateBoard(b);
            if (winner == 'O') return 10 - depth;
            if (winner == 'X') return depth - 10;
            if (!b.Any(c => c == ' ')) return 0;

            if (isMax)
            {
                int best = int.MinValue;
                for (int i = 0; i < 9; i++)
                {
                    if (b[i] == ' ')
                    {
                        b[i] = 'O';
                        int val = Minimax(b, depth + 1, false);
                        b[i] = ' ';
                        best = Math.Max(best, val);
                    }
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int i = 0; i < 9; i++)
                {
                    if (b[i] == ' ')
                    {
                        b[i] = 'X';
                        int val = Minimax(b, depth + 1, true);
                        b[i] = ' ';
                        best = Math.Min(best, val);
                    }
                }
                return best;
            }
        }

        private char EvaluateBoard(char[] b)
        {
            int[][] lines = new int[][]
            {
                new int[]{0,1,2},
                new int[]{3,4,5},
                new int[]{6,7,8},
                new int[]{0,3,6},
                new int[]{1,4,7},
                new int[]{2,5,8},
                new int[]{0,4,8},
                new int[]{2,4,6},
            };

            foreach (var line in lines)
            {
                char a = b[line[0]];
                if (a != ' ' && a == b[line[1]] && a == b[line[2]])
                {
                    return a;
                }
            }
            return ' ';
        }
    }
}
