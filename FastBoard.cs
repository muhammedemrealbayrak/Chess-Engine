using System;
using System.Numerics;
using System.Collections.Generic;

namespace DeepChessMCTS.satrancmotoru
{
    public struct FastBoard
    {
        public ulong WPawns, WKnights, WBishops, WRooks, WQueens, WKing;
        public ulong BPawns, BKnights, BBishops, BRooks, BQueens, BKing;
        public bool IsWhiteTurn;

        private const ulong FileA = 0x0101_0101_0101_0101UL;
        private const ulong FileH = 0x8080_8080_8080_8080UL;

        public void InitializeStandardPosition()
        {
            WPawns   = 0x0000_0000_0000_FF00UL; 
            WKnights = 0x0000_0000_0000_0042UL; 
            WBishops = 0x0000_0000_0000_0024UL; 
            WRooks   = 0x0000_0000_0000_0081UL; 
            WQueens  = 0x0000_0000_0000_0008UL; 
            WKing    = 0x0000_0000_0000_0010UL; 

            BPawns   = 0x00FF_0000_0000_0000UL;
            BKnights = 0x4200_0000_0000_0000UL; 
            BBishops = 0x2400_0000_0000_0000UL; 
            BRooks   = 0x8100_0000_0000_0000UL; 
            BQueens  = 0x0800_0000_0000_0000UL; 
            BKing    = 0x1000_0000_0000_0000UL; 

            IsWhiteTurn = true;
        }

        public readonly ulong AllWhitePieces => WPawns | WKnights | WBishops | WRooks | WQueens | WKing;
        public readonly ulong AllBlackPieces => BPawns | BKnights | BBishops | BRooks | BQueens | BKing;
        public readonly ulong AllPieces      => AllWhitePieces | AllBlackPieces;
        public readonly ulong EmptySquares   => ~AllPieces;

        public ulong GetWhitePawnSinglePushes() => (WPawns << 8) & EmptySquares;
        public ulong GetWhitePawnDoublePushes() => (GetWhitePawnSinglePushes() << 8) & EmptySquares & 0x0000_0000_FF00_0000UL;
        public ulong GetWhitePawnCapturesLeft() => ((WPawns & ~FileA) << 7) & AllBlackPieces;
        public ulong GetWhitePawnCapturesRight() => ((WPawns & ~FileH) << 9) & AllBlackPieces;

        public ulong GetBlackPawnSinglePushes() => (BPawns >> 8) & EmptySquares;
        public ulong GetBlackPawnDoublePushes() => (GetBlackPawnSinglePushes() >> 8) & EmptySquares & 0x0000_00FF_0000_0000UL;
        public ulong GetBlackPawnCapturesLeft() => ((BPawns & ~FileA) >> 9) & AllWhitePieces;
        public ulong GetBlackPawnCapturesRight() => ((BPawns & ~FileH) >> 7) & AllWhitePieces;

        public static string IndeksiKareyeCevir(int index)
        {
            int sutun = index % 8;
            int satir = index / 8;
            return $"{(char)('a' + sutun)}{(char)('1' + satir)}";
        }

        public List<string> GetAllWhiteMoves()
        {
            List<string> moves = new List<string>(64); 
            EklePiyonHamleleri(GetWhitePawnSinglePushes(), 8, moves);
            EklePiyonHamleleri(GetWhitePawnDoublePushes(), 16, moves);
            EklePiyonHamleleri(GetWhitePawnCapturesLeft(), 7, moves);
            EklePiyonHamleleri(GetWhitePawnCapturesRight(), 9, moves);

            ulong knights = WKnights; while (knights != 0) { int k = BitOperations.TrailingZeroCount(knights); EkleHedefleri(k, AttackTables.KnightAttacks[k] & ~AllWhitePieces, moves); knights &= knights - 1; }
            ulong king = WKing; while (king != 0) { int k = BitOperations.TrailingZeroCount(king); EkleHedefleri(k, AttackTables.KingAttacks[k] & ~AllWhitePieces, moves); king &= king - 1; }
            ulong rooks = WRooks; while (rooks != 0) { int k = BitOperations.TrailingZeroCount(rooks); EkleHedefleri(k, SlidingAttacks.GetRookAttacks(k, AllPieces) & ~AllWhitePieces, moves); rooks &= rooks - 1; }
            ulong bishops = WBishops; while (bishops != 0) { int k = BitOperations.TrailingZeroCount(bishops); EkleHedefleri(k, SlidingAttacks.GetBishopAttacks(k, AllPieces) & ~AllWhitePieces, moves); bishops &= bishops - 1; }
            ulong queens = WQueens; while (queens != 0) { int k = BitOperations.TrailingZeroCount(queens); EkleHedefleri(k, SlidingAttacks.GetQueenAttacks(k, AllPieces) & ~AllWhitePieces, moves); queens &= queens - 1; }
            return moves;
        }

        public List<string> GetAllBlackMoves()
        {
            List<string> moves = new List<string>(64); 
            EklePiyonHamleleri(GetBlackPawnSinglePushes(), -8, moves);
            EklePiyonHamleleri(GetBlackPawnDoublePushes(), -16, moves);
            EklePiyonHamleleri(GetBlackPawnCapturesLeft(), -9, moves);
            EklePiyonHamleleri(GetBlackPawnCapturesRight(), -7, moves);

            ulong knights = BKnights; while (knights != 0) { int k = BitOperations.TrailingZeroCount(knights); EkleHedefleri(k, AttackTables.KnightAttacks[k] & ~AllBlackPieces, moves); knights &= knights - 1; }
            ulong king = BKing; while (king != 0) { int k = BitOperations.TrailingZeroCount(king); EkleHedefleri(k, AttackTables.KingAttacks[k] & ~AllBlackPieces, moves); king &= king - 1; }
            ulong rooks = BRooks; while (rooks != 0) { int k = BitOperations.TrailingZeroCount(rooks); EkleHedefleri(k, SlidingAttacks.GetRookAttacks(k, AllPieces) & ~AllBlackPieces, moves); rooks &= rooks - 1; }
            ulong bishops = BBishops; while (bishops != 0) { int k = BitOperations.TrailingZeroCount(bishops); EkleHedefleri(k, SlidingAttacks.GetBishopAttacks(k, AllPieces) & ~AllBlackPieces, moves); bishops &= bishops - 1; }
            ulong queens = BQueens; while (queens != 0) { int k = BitOperations.TrailingZeroCount(queens); EkleHedefleri(k, SlidingAttacks.GetQueenAttacks(k, AllPieces) & ~AllBlackPieces, moves); queens &= queens - 1; }
            return moves;
        }

        private void EklePiyonHamleleri(ulong maske, int kaydirma, List<string> moves)
        {
            while (maske != 0) { int hedef = BitOperations.TrailingZeroCount(maske); moves.Add(IndeksiKareyeCevir(hedef - kaydirma) + IndeksiKareyeCevir(hedef)); maske &= maske - 1; }
        }

        private void EkleHedefleri(int baslangic, ulong maske, List<string> moves)
        {
            string bas = IndeksiKareyeCevir(baslangic);
            while (maske != 0) { int hedef = BitOperations.TrailingZeroCount(maske); moves.Add(bas + IndeksiKareyeCevir(hedef)); maske &= maske - 1; }
        }

        public void MakeMove(string notation)
        {
            int from = (notation[0] - 'a') + (notation[1] - '1') * 8;
            int to = (notation[2] - 'a') + (notation[3] - '1') * 8;
            ulong fromBit = 1UL << from;
            ulong toBit = 1UL << to;

            if (IsWhiteTurn)
            {
                if ((WPawns & fromBit) != 0) { WPawns ^= fromBit; WPawns |= toBit; }
                else if ((WKnights & fromBit) != 0) { WKnights ^= fromBit; WKnights |= toBit; }
                else if ((WBishops & fromBit) != 0) { WBishops ^= fromBit; WBishops |= toBit; }
                else if ((WRooks & fromBit) != 0) { WRooks ^= fromBit; WRooks |= toBit; }
                else if ((WQueens & fromBit) != 0) { WQueens ^= fromBit; WQueens |= toBit; }
                else if ((WKing & fromBit) != 0) { WKing ^= fromBit; WKing |= toBit; }

                if ((AllBlackPieces & toBit) != 0)
                {
                    BPawns &= ~toBit; BKnights &= ~toBit; BBishops &= ~toBit; 
                    BRooks &= ~toBit; BQueens &= ~toBit; BKing &= ~toBit;
                }
            }
            else
            {
                if ((BPawns & fromBit) != 0) { BPawns ^= fromBit; BPawns |= toBit; }
                else if ((BKnights & fromBit) != 0) { BKnights ^= fromBit; BKnights |= toBit; }
                else if ((BBishops & fromBit) != 0) { BBishops ^= fromBit; BBishops |= toBit; }
                else if ((BRooks & fromBit) != 0) { BRooks ^= fromBit; BRooks |= toBit; }
                else if ((BQueens & fromBit) != 0) { BQueens ^= fromBit; BQueens |= toBit; }
                else if ((BKing & fromBit) != 0) { BKing ^= fromBit; BKing |= toBit; }

                if ((AllWhitePieces & toBit) != 0)
                {
                    WPawns &= ~toBit; WKnights &= ~toBit; WBishops &= ~toBit; 
                    WRooks &= ~toBit; WQueens &= ~toBit; WKing &= ~toBit;
                }
            }
            IsWhiteTurn = !IsWhiteTurn;
        }

        // ===============================================
        // YENİ: ŞAH GÜVENLİĞİ KONTROLLERİ
        // Şahımızın karesinden her yöne hayali taşlar gönderip rakibe çarpıyor mu diye bakıyoruz!
        // ===============================================
        public bool IsWhiteInCheck()
        {
            if (WKing == 0) return false; 
            int k = BitOperations.TrailingZeroCount(WKing);
            
            if ((GetBlackPawnCapturesLeft() & WKing) != 0) return true;
            if ((GetBlackPawnCapturesRight() & WKing) != 0) return true;
            if ((AttackTables.KnightAttacks[k] & BKnights) != 0) return true;
            if ((SlidingAttacks.GetBishopAttacks(k, AllPieces) & (BBishops | BQueens)) != 0) return true;
            if ((SlidingAttacks.GetRookAttacks(k, AllPieces) & (BRooks | BQueens)) != 0) return true;
            if ((AttackTables.KingAttacks[k] & BKing) != 0) return true;
            
            return false;
        }

        public bool IsBlackInCheck()
        {
            if (BKing == 0) return false;
            int k = BitOperations.TrailingZeroCount(BKing);
            
            if ((GetWhitePawnCapturesLeft() & BKing) != 0) return true;
            if ((GetWhitePawnCapturesRight() & BKing) != 0) return true;
            if ((AttackTables.KnightAttacks[k] & WKnights) != 0) return true;
            if ((SlidingAttacks.GetBishopAttacks(k, AllPieces) & (WBishops | WQueens)) != 0) return true;
            if ((SlidingAttacks.GetRookAttacks(k, AllPieces) & (WRooks | WQueens)) != 0) return true;
            if ((AttackTables.KingAttacks[k] & WKing) != 0) return true;
            
            return false;
        }
    }
}