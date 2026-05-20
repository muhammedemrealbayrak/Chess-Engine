using System.Collections.Generic;
using System.Linq;
using ChessDotNet;

namespace DeepChessMCTS.satrancmotoru
{
    public class SatrancGameState : IGameState
    {
        private readonly ChessGame _game;
        
        public int CurrentPlayerTurn => _game.WhoseTurn == Player.White ? 1 : -1;

        public SatrancGameState()
        {
            _game = new ChessGame();
        }

        private SatrancGameState(string fen)
        {
            _game = new ChessGame(fen);
        }

        // Eklenen metod
        public string GetFen()
        {
            return _game.GetFen();
        }

        public List<AIMove> GetLegalMoves()
        {
            var moves = _game.GetValidMoves(_game.WhoseTurn);
            
            return moves.Select(m => {
                string promo = m.Promotion.HasValue ? m.Promotion.Value.ToString() : "";
                string moveName = m.OriginalPosition.ToString() + m.NewPosition.ToString() + promo;
                return new AIMove(moveName);
            }).ToList();
        }

        public IGameState CloneAndApplyMove(AIMove move)
        {
            var clonedGame = new ChessGame(_game.GetFen());
            
            var validMoves = clonedGame.GetValidMoves(clonedGame.WhoseTurn);
            
            var exactMove = validMoves.FirstOrDefault(m => {
                string promo = m.Promotion.HasValue ? m.Promotion.Value.ToString() : "";
                string currentNotation = m.OriginalPosition.ToString() + m.NewPosition.ToString() + promo;
                return currentNotation == move.Notation;
            });

            if (exactMove != null)
            {
                clonedGame.MakeMove(exactMove, true);
            }
            
            return new SatrancGameState(clonedGame.GetFen());
        }

        public bool IsTerminal()
        {
            return _game.IsDraw() || _game.IsWinner(Player.White) || _game.IsWinner(Player.Black);
        }

        public double GetResult(int aiPlayerColor)
        {
            if (!IsTerminal()) return 0;

            if (_game.IsWinner(Player.White)) return aiPlayerColor == 1 ? 1.0 : -1.0;
            if (_game.IsWinner(Player.Black)) return aiPlayerColor == -1 ? 1.0 : -1.0;
            
            return 0.5;
        }
    }
}