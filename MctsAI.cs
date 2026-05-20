using System;
using System.Collections.Generic;
using DeepChessMCTS.satrancmotoru;

namespace DeepChessMCTS.yapayzeka
{
    public class MctsAI
    {
        private Random _random = new Random();
        
        public int AIPlayerColor { get; private set; }

        public MctsAI(int aiPlayerColor)
        {
            AIPlayerColor = aiPlayerColor;
        }

        public AIMove FindBestMove(IGameState initialState, int maxIterations = 20000)
        {
            MctsNode rootNode = new MctsNode(initialState, null, null);

            for (int i = 0; i < maxIterations; i++)
            {
                MctsNode nodeToExplore = SelectNode(rootNode);

                if (!nodeToExplore.State.IsTerminal())
                {
                    nodeToExplore = nodeToExplore.Expand();
                }

                double result = Simulate(nodeToExplore.State);

                Backpropagate(nodeToExplore, result);
            }

            return GetBestMoveFromRoot(rootNode);
        }

        private MctsNode SelectNode(MctsNode root)
        {
            MctsNode node = root;
            while (node.IsFullyExpanded && !node.State.IsTerminal())
            {
                node = node.GetBestChildToExplore();
            }
            return node;
        }

        private double Simulate(IGameState state)
        {
            IGameState currentState = state;
            int depth = 0;
            
            // İŞTE ZEKANIN SIRRI: Simülasyon derinliğini sınırlıyoruz.
            // Oyunun sonuna kadar rastgele gitmek yerine, sadece 10 yarım-hamle (5 tam hamle) ileri bakıyoruz.
            int maxDepth = 10; 

            while (!currentState.IsTerminal() && depth < maxDepth)
            {
                List<AIMove> legalMoves = currentState.GetLegalMoves();
                AIMove randomMove = legalMoves[_random.Next(legalMoves.Count)];
                currentState = currentState.CloneAndApplyMove(randomMove);
                depth++;
            }

            // Simülasyon bitti (ya oyun bitti ya da maxDepth sınırına takıldık)
            double finalScore;

            if (currentState.IsTerminal())
            {
                // Oyun gerçekten bittiyse (Şah yendiyse vb.) kesin sonucu al
                double rawResult = currentState.GetResult(AIPlayerColor);
                if (rawResult == 1.0) finalScore = 1.0;       // Kesin Kazanç
                else if (rawResult == -1.0) finalScore = 0.0; // Kesin Kayıp
                else finalScore = 0.5;                        // Beraberlik
            }
            else
            {
                // Oyun bitmedi, ufuk çizgimize ulaştık. 
                // Şimdi tahtayı FastGameState'e çevirip TAŞ PUANLARINI (Heuristic) sayıyoruz!
                if (currentState is FastGameState fastState)
                {
                    // Heuristic metodumuz bize -1.0 (Kötü) ile +1.0 (İyi) arası bir değer döner
                    double heuristic = fastState.GetHeuristicResult(AIPlayerColor);
                    
                    // MCTS skoru matematigi gereği [0, 1] aralığında çalışır. 
                    // Bu yüzden [-1, 1] aralığını [0, 1] aralığına sıkıştırıyoruz.
                    finalScore = (heuristic + 1.0) / 2.0; 
                }
                else 
                {
                    finalScore = 0.5; // Güvenlik kalkanı
                }
            }

            return finalScore;
        }

        private void Backpropagate(MctsNode node, double result)
        {
            MctsNode currentNode = node;
            
            while (currentNode != null)
            {
                currentNode.VisitCount++;
                currentNode.WinScore += result;
                currentNode = currentNode.Parent;
            }
        }

        private AIMove GetBestMoveFromRoot(MctsNode root)
        {
            MctsNode bestChild = null;
            int maxVisits = -1;

            foreach (var child in root.Children)
            {
                if (child.VisitCount > maxVisits)
                {
                    maxVisits = child.VisitCount;
                    bestChild = child;
                }
            }

            return bestChild.CausingMove.Value;
        }
    }
}