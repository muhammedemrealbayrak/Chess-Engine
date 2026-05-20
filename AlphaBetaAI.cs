using System;
using System.Collections.Generic;
using DeepChessMCTS.satrancmotoru;

namespace DeepChessMCTS.yapayzeka
{
    public class AlphaBetaAI
    {
        public int AIPlayerColor { get; private set; }

        public AlphaBetaAI(int aiPlayerColor)
        {
            AIPlayerColor = aiPlayerColor;
        }

        public AIMove FindBestMove(IGameState state, int depth = 4)
        {
            AIMove bestMove = new AIMove();
            double bestScore = AIPlayerColor == 1 ? double.NegativeInfinity : double.PositiveInfinity;

            List<AIMove> legalMoves = state.GetLegalMoves();

            foreach (var move in legalMoves)
            {
                IGameState nextState = state.CloneAndApplyMove(move);
                double score = Minimax(nextState, depth - 1, double.NegativeInfinity, double.PositiveInfinity, AIPlayerColor != 1);

                if (AIPlayerColor == 1)
                {
                    if (score > bestScore) { bestScore = score; bestMove = move; }
                }
                else
                {
                    if (score < bestScore) { bestScore = score; bestMove = move; }
                }
            }
            return bestMove;
        }

        private double Minimax(IGameState state, int depth, double alpha, double beta, bool isMaximizingPlayer)
        {
            if (state.IsTerminal()) return state.GetResult(1); 
            
            // Derinlik bittiyse direkt puanı verme! Ortalık sakinleşene kadar Quiescence (Yeme) aramasına gir.
            if (depth == 0) return QuiescenceSearch(state, alpha, beta, isMaximizingPlayer);

            List<AIMove> legalMoves = state.GetLegalMoves();

            if (isMaximizingPlayer)
            {
                double maxEval = double.NegativeInfinity;
                foreach (var move in legalMoves)
                {
                    double eval = Minimax(state.CloneAndApplyMove(move), depth - 1, alpha, beta, false);
                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);
                    if (beta <= alpha) break; 
                }
                return maxEval;
            }
            else
            {
                double minEval = double.PositiveInfinity;
                foreach (var move in legalMoves)
                {
                    double eval = Minimax(state.CloneAndApplyMove(move), depth - 1, alpha, beta, true);
                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);
                    if (beta <= alpha) break; 
                }
                return minEval;
            }
        }

        // --- YENİ: SÜKUNET ARAMASI (QUIESCENCE SEARCH) ---
        // Ufuk Çizgisi Etkisini (Horizon Effect) engeller. Ortalık sakinleşene kadar sadece yeme hamlelerine bakar.
        private double QuiescenceSearch(IGameState state, double alpha, double beta, bool isMaximizingPlayer)
        {
            // Önce şu anki "Sakin" durumu değerlendir. (Eğer yeme hamlesi yapmazsak ne olur?)
            double standPat = 0;
            if (state is FastGameState fastState)
                standPat = fastState.GetHeuristicResult(1);
            else
                standPat = state.GetResult(1);

            // Eğer şu anki durum zaten aradığımızdan çok çok iyiyse, derinlere inmeye gerek yok (Budama)
            if (isMaximizingPlayer)
            {
                if (standPat >= beta) return beta;
                if (alpha < standPat) alpha = standPat;
            }
            else
            {
                if (standPat <= alpha) return alpha;
                if (beta > standPat) beta = standPat;
            }

            // SADECE yeme (capture) hamlelerini listele!
            // FastGameState'de yazdığımız "GetLegalMoves" metodu, yeme hamlelerini listenin en başına (100 puan vererek) koyuyordu.
            // Bu yüzden "eğer hedef kare boş değilse" diyerek sadece listenin başındaki yeme hamlelerini alıyoruz.
            List<AIMove> allMoves = state.GetLegalMoves();
            List<AIMove> captureMoves = new List<AIMove>();
            
            if (state is FastGameState fs)
            {
                foreach (var move in allMoves)
                {
                    int toIndex = (move.Notation[2] - 'a') + (move.Notation[3] - '1') * 8;
                    ulong toBit = 1UL << toIndex;
                    ulong opponentPieces = fs.Board.IsWhiteTurn ? fs.Board.AllBlackPieces : fs.Board.AllWhitePieces;
                    
                    if ((opponentPieces & toBit) != 0) // Bu bir yeme hamlesiyse
                    {
                        captureMoves.Add(move);
                    }
                }
            }

            // Yeme hamlelerini simüle etmeye devam et (Derinlik sınırı yok, sadece yeme bitene kadar!)
            if (isMaximizingPlayer)
            {
                foreach (var move in captureMoves)
                {
                    double eval = QuiescenceSearch(state.CloneAndApplyMove(move), alpha, beta, false);
                    if (eval > standPat) standPat = eval;
                    if (standPat >= beta) return beta;
                    if (alpha < standPat) alpha = standPat;
                }
            }
            else
            {
                foreach (var move in captureMoves)
                {
                    double eval = QuiescenceSearch(state.CloneAndApplyMove(move), alpha, beta, true);
                    if (eval < standPat) standPat = eval;
                    if (standPat <= alpha) return alpha;
                    if (beta > standPat) beta = standPat;
                }
            }

            return standPat;
        }
    }
}