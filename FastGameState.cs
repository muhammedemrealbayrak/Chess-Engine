using System.Collections.Generic;
using System.Linq;
using DeepChessMCTS.yapayzeka;

namespace DeepChessMCTS.satrancmotoru
{
    public class FastGameState : IGameState
    {
        public FastBoard Board;

        public FastGameState()
        {
            Board = new FastBoard();
            Board.InitializeStandardPosition();
        }

        private FastGameState(FastBoard board)
        {
            Board = board;
        }

        public int CurrentPlayerTurn => Board.IsWhiteTurn ? 1 : -1;

        // ==============================================================
        // GÜNCELLENDİ: KESİN YASAL HAMLELER VE HAMLE SIRALAMASI
        // ==============================================================
        public List<AIMove> GetLegalMoves()
        {
            List<string> notations = Board.IsWhiteTurn ? Board.GetAllWhiteMoves() : Board.GetAllBlackMoves();
            
            // Move Ordering için hamleleri ve puanlarını tutacak geçici liste
            var scoredMoves = new List<(AIMove move, int score)>();

            foreach (var n in notations)
            {
                // Hamleyi klonlanmış bir tahtada hayali olarak oyna
                FastBoard clone = this.Board;
                clone.MakeMove(n);

                // EĞER KENDİ ŞAHIMIZI TEHLİKEYE ATIYORSAK (Veya şah altındayken kaçmıyorsak) HAMLEYİ ÇÖPE AT!
                if (Board.IsWhiteTurn && clone.IsWhiteInCheck()) continue;
                if (!Board.IsWhiteTurn && clone.IsBlackInCheck()) continue;

                // --- MOVE ORDERING (HAMLE SIRALAMASI) ---
                int moveScore = 0;
                
                int toIndex = (n[2] - 'a') + (n[3] - '1') * 8;
                ulong toBit = 1UL << toIndex;

                // Hedef karede rakibin taşı var mı? Varsa bu bir yeme (capture) hamlesidir.
                ulong opponentPieces = Board.IsWhiteTurn ? Board.AllBlackPieces : Board.AllWhitePieces;
                if ((opponentPieces & toBit) != 0)
                {
                    moveScore = 100; // Yeme hamlelerine büyük puan ver, Alpha-Beta bunları ilk incelesin!
                }

                scoredMoves.Add((new AIMove { Notation = n }, moveScore));
            }

            // Puanı yüksek olan (yeme) hamlelerini listenin en başına alıyoruz
            return scoredMoves.OrderByDescending(m => m.score).Select(m => m.move).ToList();
        }

        public IGameState CloneAndApplyMove(AIMove move)
        {
            FastBoard clonedBoard = this.Board; 
            clonedBoard.MakeMove(move.Notation);
            return new FastGameState(clonedBoard);
        }

        public bool IsTerminal()
        {
            if (Board.WKing == 0 || Board.BKing == 0) return true;
            return GetLegalMoves().Count == 0; // Mat veya Pat olduysa hamle sayısı 0 döner!
        }

        public double GetResult(int playerView)
        {
            if (Board.WKing == 0) return playerView == 1 ? -1.0 : 1.0; 
            if (Board.BKing == 0) return playerView == 1 ? 1.0 : -1.0; 
            return 0.5; 
        }

        public double GetHeuristicResult(int playerView)
        {
            int wp = System.Numerics.BitOperations.PopCount(Board.WPawns) * 100;
            int wn = System.Numerics.BitOperations.PopCount(Board.WKnights) * 320;
            int wb = System.Numerics.BitOperations.PopCount(Board.WBishops) * 330;
            int wr = System.Numerics.BitOperations.PopCount(Board.WRooks) * 500;
            int wq = System.Numerics.BitOperations.PopCount(Board.WQueens) * 900;
            
            int bp = System.Numerics.BitOperations.PopCount(Board.BPawns) * 100;
            int bn = System.Numerics.BitOperations.PopCount(Board.BKnights) * 320;
            int bb = System.Numerics.BitOperations.PopCount(Board.BBishops) * 330;
            int br = System.Numerics.BitOperations.PopCount(Board.BRooks) * 500;
            int bq = System.Numerics.BitOperations.PopCount(Board.BQueens) * 900;

            int whiteMaterial = wp + wn + wb + wr + wq;
            int blackMaterial = bp + bn + bb + br + bq;

            int whitePos = 0;
            whitePos += CalculatePositionalScore(Board.WPawns, PieceSquareTables.PawnTable, true);
            whitePos += CalculatePositionalScore(Board.WKnights, PieceSquareTables.KnightTable, true);
            whitePos += CalculatePositionalScore(Board.WBishops, PieceSquareTables.BishopTable, true);

            int blackPos = 0;
            blackPos += CalculatePositionalScore(Board.BPawns, PieceSquareTables.PawnTable, false);
            blackPos += CalculatePositionalScore(Board.BKnights, PieceSquareTables.KnightTable, false);
            blackPos += CalculatePositionalScore(Board.BBishops, PieceSquareTables.BishopTable, false);

            int totalWhite = whiteMaterial + whitePos;
            int totalBlack = blackMaterial + blackPos;

            double fark = (totalWhite - totalBlack) / 3900.0; 
            return playerView == 1 ? fark : -fark;
        }

        private int CalculatePositionalScore(ulong bitboard, int[] table, bool isWhite)
        {
            int score = 0;
            ulong b = bitboard;
            while (b != 0)
            {
                int index = System.Numerics.BitOperations.TrailingZeroCount(b);
                int tableIndex = isWhite ? index : index ^ 56;
                score += table[tableIndex];
                b &= b - 1; 
            }
            return score;
        }

        public string GetFen()
        {
            string fen = "";
            for (int r = 7; r >= 0; r--)
            {
                int emptyCount = 0;
                for (int f = 0; f < 8; f++)
                {
                    ulong bit = 1UL << (r * 8 + f);
                    char piece = '.';
                    if ((Board.WPawns & bit) != 0) piece = 'P';
                    else if ((Board.WKnights & bit) != 0) piece = 'N';
                    else if ((Board.WBishops & bit) != 0) piece = 'B';
                    else if ((Board.WRooks & bit) != 0) piece = 'R';
                    else if ((Board.WQueens & bit) != 0) piece = 'Q';
                    else if ((Board.WKing & bit) != 0) piece = 'K';
                    else if ((Board.BPawns & bit) != 0) piece = 'p';
                    else if ((Board.BKnights & bit) != 0) piece = 'n';
                    else if ((Board.BBishops & bit) != 0) piece = 'b';
                    else if ((Board.BRooks & bit) != 0) piece = 'r';
                    else if ((Board.BQueens & bit) != 0) piece = 'q';
                    else if ((Board.BKing & bit) != 0) piece = 'k';

                    if (piece == '.') emptyCount++;
                    else { if (emptyCount > 0) { fen += emptyCount; emptyCount = 0; } fen += piece; }
                }
                if (emptyCount > 0) fen += emptyCount;
                if (r > 0) fen += "/";
            }
            return fen;
        }
    }
}