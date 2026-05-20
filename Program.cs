using System;
using System.Diagnostics;
using System.Linq;
using DeepChessMCTS.satrancmotoru;
using DeepChessMCTS.yapayzeka;

namespace DeepChessMCTS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DEEPCHESS V8 + MINIMAX MOTORU ===");
            Console.WriteLine("Oyun Başlıyor! Hamleleri 'e2e4' formatında girin.\n");

            // Yeni ışık hızındaki motorumuz
            IGameState gameState = new FastGameState(); 
            
            // Siyah olarak oynayacak YENİ Minimax (AlphaBeta) zekamız
            AlphaBetaAI ai = new AlphaBetaAI(-1); 
            
            // Derinlik 4: Yapay zeka rakibinin tüm cevaplarını 4 adım ileriye kadar KESİN hesaplar
            int searchDepth = 4; 

            while (!gameState.IsTerminal())
            {
                TahtayiCiz(gameState.GetFen());

                if (gameState.CurrentPlayerTurn == 1)
                {
                    Console.Write("Hamleniz (Örn: e2e4): ");
                    string userMoveInput = Console.ReadLine()?.Trim();

                    var legalMoves = gameState.GetLegalMoves();
                    var selectedMove = legalMoves.FirstOrDefault(m => m.Notation.Equals(userMoveInput, StringComparison.OrdinalIgnoreCase));

                    if (selectedMove.Notation == null)
                    {
                        Console.WriteLine("\n[X] Geçersiz hamle! Lütfen tekrar deneyin.");
                        Console.WriteLine($"İpucu: Geçerli hamlelerden bazıları: {string.Join(", ", legalMoves.Take(5).Select(m => m.Notation))}...\n");
                        continue; 
                    }

                    gameState = gameState.CloneAndApplyMove(selectedMove);
                }
                else
                {
                    Console.WriteLine($"\nYapay zeka {searchDepth} hamle derinliğinde tüm ihtimalleri hesaplıyor...");
                    Stopwatch sw = Stopwatch.StartNew();
                    
                    // Artık MCTS iterasyonu değil, Minimax derinliği ile çağırıyoruz
                    AIMove aiMove = ai.FindBestMove(gameState, searchDepth);
                    sw.Stop();
                    
                    Console.WriteLine($"\n[!] AI Hamlesi: {aiMove.Notation} ({sw.ElapsedMilliseconds} ms)\n");
                    gameState = gameState.CloneAndApplyMove(aiMove);
                }
            }

            TahtayiCiz(gameState.GetFen());
            Console.WriteLine("\n=============================");
            double aiResult = gameState.GetResult(-1);
            if (aiResult == 1.0) Console.WriteLine("Yapay Zeka Kazandı!");
            else if (aiResult == -1.0) Console.WriteLine("Tebrikler, Siz Kazandınız!");
            else Console.WriteLine("Oyun Berabere Bitti!");
            Console.WriteLine("=============================\n");
        }

        static void TahtayiCiz(string fen)
        {
            string tahtaKismi = fen.Split(' ')[0];
            string[] satirlar = tahtaKismi.Split('/');
            
            Console.WriteLine("   A B C D E F G H");
            Console.WriteLine("   ---------------");
            
            for (int i = 0; i < 8; i++)
            {
                Console.Write((8 - i) + " |"); 
                foreach (char c in satirlar[i])
                {
                    if (char.IsDigit(c))
                    {
                        int bosluk = (int)char.GetNumericValue(c);
                        for (int j = 0; j < bosluk; j++) Console.Write(". ");
                    }
                    else
                    {
                        if (char.IsUpper(c)) Console.ForegroundColor = ConsoleColor.Cyan; 
                        else Console.ForegroundColor = ConsoleColor.Red;  

                        Console.Write(c + " ");
                        Console.ResetColor(); 
                    }
                }
                Console.WriteLine("| " + (8 - i));
            }
            Console.WriteLine("   ---------------");
            Console.WriteLine("   A B C D E F G H\n");
        }
    }
}