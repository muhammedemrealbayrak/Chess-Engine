using System.Collections.Generic;

namespace DeepChessMCTS.satrancmotoru
{
    public struct AIMove
    {
        public string Notation; 

        public AIMove(string notation)
        {
            Notation = notation;
        }
    }

    public interface IGameState
    {
        int CurrentPlayerTurn { get; }
        
        string GetFen(); // <-- DERLEYİCİNİN ARADIĞI SATIR BURASI
        
        List<AIMove> GetLegalMoves();

        IGameState CloneAndApplyMove(AIMove move);

        bool IsTerminal();

        double GetResult(int aiPlayerColor);
    }
}