namespace DeepChessMCTS.satrancmotoru
{
    public static class SlidingAttacks
    {
        // KALE HAMLELERİ (Düz Işınlar: Kuzey, Güney, Doğu, Batı)
        public static ulong GetRookAttacks(int square, ulong blockers)
        {
            ulong attacks = 0;
            int r = square / 8; // Satır
            int f = square % 8; // Sütun

            // Kuzey (+8)
            for (int i = r + 1; i < 8; i++) { ulong bit = 1UL << (i * 8 + f); attacks |= bit; if ((blockers & bit) != 0) break; }
            // Güney (-8)
            for (int i = r - 1; i >= 0; i--) { ulong bit = 1UL << (i * 8 + f); attacks |= bit; if ((blockers & bit) != 0) break; }
            // Doğu (+1)
            for (int i = f + 1; i < 8; i++) { ulong bit = 1UL << (r * 8 + i); attacks |= bit; if ((blockers & bit) != 0) break; }
            // Batı (-1)
            for (int i = f - 1; i >= 0; i--) { ulong bit = 1UL << (r * 8 + i); attacks |= bit; if ((blockers & bit) != 0) break; }

            return attacks;
        }

        // FİL HAMLELERİ (Çapraz Işınlar)
        public static ulong GetBishopAttacks(int square, ulong blockers)
        {
            ulong attacks = 0;
            int r = square / 8;
            int f = square % 8;

            // Kuzey-Doğu (+9)
            for (int i = r + 1, j = f + 1; i < 8 && j < 8; i++, j++) { ulong bit = 1UL << (i * 8 + j); attacks |= bit; if ((blockers & bit) != 0) break; }
            // Kuzey-Batı (+7)
            for (int i = r + 1, j = f - 1; i < 8 && j >= 0; i++, j--) { ulong bit = 1UL << (i * 8 + j); attacks |= bit; if ((blockers & bit) != 0) break; }
            // Güney-Doğu (-7)
            for (int i = r - 1, j = f + 1; i >= 0 && j < 8; i--, j++) { ulong bit = 1UL << (i * 8 + j); attacks |= bit; if ((blockers & bit) != 0) break; }
            // Güney-Batı (-9)
            for (int i = r - 1, j = f - 1; i >= 0 && j >= 0; i--, j--) { ulong bit = 1UL << (i * 8 + j); attacks |= bit; if ((blockers & bit) != 0) break; }

            return attacks;
        }

        // VEZİR HAMLELERİ (Kale + Fil birleşimi)
        public static ulong GetQueenAttacks(int square, ulong blockers)
        {
            return GetRookAttacks(square, blockers) | GetBishopAttacks(square, blockers);
        }
    }
}