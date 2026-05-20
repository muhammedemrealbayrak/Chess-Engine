using System;
using System.Collections.Generic;
using DeepChessMCTS.satrancmotoru;

namespace DeepChessMCTS.yapayzeka
{
    public class MctsNode
    {
        public IGameState State { get; private set; }
        public MctsNode Parent { get; private set; }
        public List<MctsNode> Children { get; private set; }
        
        // Bu düğüme gelmemizi sağlayan hamle (Kök düğüm için boş kalabilir)
        public AIMove? CausingMove { get; private set; }

        public int VisitCount { get; set; }
        public double WinScore { get; set; }

        // Henüz denenmemiş hamlelerin listesi
        public List<AIMove> UntriedMoves { get; private set; }

        // Bütün yasal hamleler denendiyse düğüm tam genişletilmiştir
        public bool IsFullyExpanded => UntriedMoves.Count == 0;

        public MctsNode(IGameState state, MctsNode parent, AIMove? causingMove)
        {
            State = state;
            Parent = parent;
            CausingMove = causingMove;
            Children = new List<MctsNode>();
            VisitCount = 0;
            WinScore = 0;

            // Oyun bitmediyse yasal hamleleri al ve denenmemiş listesine koy
            if (!state.IsTerminal())
            {
                UntriedMoves = state.GetLegalMoves();
            }
            else
            {
                UntriedMoves = new List<AIMove>();
            }
        }

        // 2. Aşama: Genişletme (Expansion)
        public MctsNode Expand()
        {
            // Denenmemiş hamlelerden ilkini al ve listeden çıkar
            AIMove move = UntriedMoves[0];
            UntriedMoves.RemoveAt(0);

            // Hamleyi sanal tahtada oyna ve yeni durumu elde et
            IGameState nextState = State.CloneAndApplyMove(move);
            
            // Yeni durumu ağaca çocuk olarak ekle
            MctsNode childNode = new MctsNode(nextState, this, move);
            Children.Add(childNode);
            
            return childNode;
        }

        // 1. Aşama: Seçim (Selection) - UCB1 Formülü Uygulaması
        public MctsNode GetBestChildToExplore(double explorationConstant = 1.41)
        {
            MctsNode bestChild = null;
            double bestScore = double.MinValue;

            foreach (var child in Children)
            {
                // Eğer çocuk düğüm hiç ziyaret edilmediyse, formüle sokmadan direkt onu seç
                // (Bölme işleminde 0'a bölme hatasını engeller ve keşfi zorunlu kılar)
                if (child.VisitCount == 0)
                    return child;

                // UCB1 Formülü = (w / n) + c * sqrt(ln(N) / n)
                double exploit = child.WinScore / child.VisitCount;
                double explore = explorationConstant * Math.Sqrt(Math.Log(VisitCount) / child.VisitCount);
                
                double ucb1Score = exploit + explore;

                if (ucb1Score > bestScore)
                {
                    bestScore = ucb1Score;
                    bestChild = child;
                }
            }

            return bestChild;
        }
    }
}