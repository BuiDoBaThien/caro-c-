using System;
using System.Collections.Generic;
using System.Linq;

namespace CaroGame
{
    public class AIPlayer
    {
        private int boardSize;
        private int maxDepth = 5; // Độ sâu tìm kiếm
        private int searchTimeout = 5000; // 5 giây timeout
        private DateTime searchStartTime;

        public AIPlayer(int size)
        {
            boardSize = size;
        }

        public (int row, int col) FindBestMove(int[,] board, int player)
        {
            searchStartTime = DateTime.Now;
            int bestScore = int.MinValue;
            (int row, int col) bestMove = (-1, -1);

            // Lấy danh sách nước đi tiềm năng
            List<(int, int)> possibleMoves = GetCandidateMoves(board);

            int alpha = int.MinValue;
            int beta = int.MaxValue;

            foreach (var move in possibleMoves)
            {
                if ((DateTime.Now - searchStartTime).TotalMilliseconds > searchTimeout)
                    break; // Timeout bảo vệ

                board[move.Item1, move.Item2] = player;
                int score = Minimax(board, maxDepth - 1, alpha, beta, false, player);
                board[move.Item1, move.Item2] = 0;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = (move.Item1, move.Item2);
                    alpha = Math.Max(alpha, bestScore);
                }

                if (beta <= alpha)
                    break; // Alpha cutoff
            }

            // Nếu không tìm được nước tốt, chọn nước đầu tiên trong danh sách
            if (bestMove.row == -1 && possibleMoves.Count > 0)
                bestMove = possibleMoves[0];

            return bestMove;
        }

        private int Minimax(int[,] board, int depth, int alpha, int beta, bool isMaximizing, int player)
        {
            // Kiểm tra timeout
            if ((DateTime.Now - searchStartTime).TotalMilliseconds > searchTimeout)
                return isMaximizing ? int.MinValue : int.MaxValue;

            int opponent = player == 1 ? 2 : 1;

            // Kiểm tra terminal states
            int winner = GetWinner(board);
            if (winner == player) return 10000 - depth;
            if (winner == opponent) return -10000 + depth;
            if (IsBoardFull(board) || depth == 0)
            {
                return EvaluateBoard(board, player);
            }

            if (isMaximizing)
            {
                int maxEval = int.MinValue;
                var possibleMoves = GetCandidateMoves(board);

                foreach (var move in possibleMoves)
                {
                    board[move.Item1, move.Item2] = player;
                    int eval = Minimax(board, depth - 1, alpha, beta, false, player);
                    board[move.Item1, move.Item2] = 0;

                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);

                    if (beta <= alpha)
                        break; // Beta cutoff
                }
                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;
                var possibleMoves = GetCandidateMoves(board);

                foreach (var move in possibleMoves)
                {
                    board[move.Item1, move.Item2] = opponent;
                    int eval = Minimax(board, depth - 1, alpha, beta, true, player);
                    board[move.Item1, move.Item2] = 0;

                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);

                    if (beta <= alpha)
                        break; // Alpha cutoff
                }
                return minEval;
            }
        }

        private List<(int, int)> GetCandidateMoves(int[,] board)
        {
            HashSet<(int, int)> moves = new HashSet<(int, int)>();

            // Tìm tất cả các ô trống gần quân đã đánh
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    if (board[i, j] != 0)
                    {
                        // Thêm các ô xung quanh quân đã đánh
                        for (int di = -2; di <= 2; di++)
                        {
                            for (int dj = -2; dj <= 2; dj++)
                            {
                                int ni = i + di;
                                int nj = j + dj;

                                if (ni >= 0 && ni < boardSize && nj >= 0 && nj < boardSize &&
                                    board[ni, nj] == 0)
                                {
                                    moves.Add((ni, nj));
                                }
                            }
                        }
                    }
                }
            }

            // Nếu không có nước ưu tiên, chọn tất cả các ô trống
            if (moves.Count == 0)
            {
                for (int i = 0; i < boardSize; i++)
                {
                    for (int j = 0; j < boardSize; j++)
                    {
                        if (board[i, j] == 0)
                        {
                            moves.Add((i, j));
                        }
                    }
                }
            }

            return moves.ToList();
        }

        private int EvaluateBoard(int[,] board, int player)
        {
            int score = 0;
            int opponent = player == 1 ? 2 : 1;

            // Đánh giá tất cả các ô trên bàn cờ
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    if (board[i, j] == player)
                    {
                        score += EvaluateMove(board, i, j, player);
                    }
                    else if (board[i, j] == opponent)
                    {
                        score -= (int)(EvaluateMove(board, i, j, opponent) * 0.9); // Ưu tiên phòng thủ
                    }
                }
            }

            return score;
        }

        private int EvaluateMove(int[,] board, int row, int col, int player)
        {
            int score = 0;
            int[,] directions = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } };

            for (int d = 0; d < directions.GetLength(0); d++)
            {
                int dx = directions[d, 0];
                int dy = directions[d, 1];

                int count = 1;
                int blocks = 0;

                // Kiểm tra một hướng
                for (int step = 1; step < 5; step++)
                {
                    int newRow = row + dx * step;
                    int newCol = col + dy * step;

                    if (newRow < 0 || newRow >= boardSize || newCol < 0 || newCol >= boardSize)
                    {
                        blocks++;
                        break;
                    }

                    if (board[newRow, newCol] == player)
                    {
                        count++;
                    }
                    else if (board[newRow, newCol] != 0)
                    {
                        blocks++;
                        break;
                    }
                    else
                    {
                        break;
                    }
                }

                // Kiểm tra hướng ngược lại
                for (int step = 1; step < 5; step++)
                {
                    int newRow = row - dx * step;
                    int newCol = col - dy * step;

                    if (newRow < 0 || newRow >= boardSize || newCol < 0 || newCol >= boardSize)
                    {
                        blocks++;
                        break;
                    }

                    if (board[newRow, newCol] == player)
                    {
                        count++;
                    }
                    else if (board[newRow, newCol] != 0)
                    {
                        blocks++;
                        break;
                    }
                    else
                    {
                        break;
                    }
                }

                // Tính điểm dựa trên số quân liên tiếp và số đầu bị chặn
                if (count >= 5)
                {
                    score += 10000;
                }
                else if (count == 4)
                {
                    if (blocks == 0) score += 1000;   // 4 mở hai đầu
                    else if (blocks == 1) score += 200; // 4 mở một đầu
                    else score += 50;                  // 4 bị chặn
                }
                else if (count == 3)
                {
                    if (blocks == 0) score += 100;    // 3 mở hai đầu
                    else if (blocks == 1) score += 30; // 3 mở một đầu
                    else score += 10;                 // 3 bị chặn
                }
                else if (count == 2)
                {
                    if (blocks == 0) score += 10;     // 2 mở hai đầu
                    else if (blocks == 1) score += 5;  // 2 mở một đầu
                    else score += 2;                  // 2 bị chặn
                }
                else if (count == 1)
                {
                    score += 1;                       // 1 quân
                }
            }

            return score;
        }

        private int GetWinner(int[,] board)
        {
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    if (board[i, j] != 0 && CheckWinCustom(board, i, j, board[i, j]))
                    {
                        return board[i, j];
                    }
                }
            }
            return 0; // 0 = không có người thắng
        }

        private bool CheckWinCustom(int[,] board, int row, int col, int player)
        {
            int[,] directions = { { 0, 1 }, { 1, 0 }, { 1, 1 }, { 1, -1 } };

            for (int d = 0; d < directions.GetLength(0); d++)
            {
                int dx = directions[d, 0];
                int dy = directions[d, 1];

                int count = 1;

                // Kiểm tra một hướng
                for (int step = 1; step < 5; step++)
                {
                    int newRow = row + dx * step;
                    int newCol = col + dy * step;

                    if (newRow < 0 || newRow >= boardSize || newCol < 0 || newCol >= boardSize ||
                        board[newRow, newCol] != player)
                    {
                        break;
                    }
                    count++;
                }

                // Kiểm tra hướng ngược lại
                for (int step = 1; step < 5; step++)
                {
                    int newRow = row - dx * step;
                    int newCol = col - dy * step;

                    if (newRow < 0 || newRow >= boardSize || newCol < 0 || newCol >= boardSize ||
                        board[newRow, newCol] != player)
                    {
                        break;
                    }
                    count++;
                }

                if (count >= 5)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsBoardFull(int[,] board)
        {
            for (int i = 0; i < boardSize; i++)
            {
                for (int j = 0; j < boardSize; j++)
                {
                    if (board[i, j] == 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}