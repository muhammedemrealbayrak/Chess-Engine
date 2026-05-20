namespace DeepChessMCTS.satrancmotoru
{
    public static class AttackTables
    {
        public static readonly ulong[] KnightAttacks = new ulong[64];
        
        // --- YENİ EKLENEN ŞAH TABLOSU ---
        public static readonly ulong[] KingAttacks = new ulong[64];

        private const ulong NotAFile  = 0xFEFE_FEFE_FEFE_FEFEUL; 
        private const ulong NotABFile = 0xFCFC_FCFC_FCFC_FCFCUL; 
        private const ulong NotHFile  = 0x7F7F_7F7F_7F7F_7F7FUL; 
        private const ulong NotGHFile = 0x3F3F_3F3F_3F3F_3F3FUL; 

        static AttackTables()
        {
            for (int square = 0; square < 64; square++)
            {
                ulong pieceBit = 1UL << square;
                
                // --- AT (KNIGHT) HESAPLAMASI ---
                ulong kAttacks = 0;
                kAttacks |= (pieceBit << 15) & NotHFile;
                kAttacks |= (pieceBit << 17) & NotAFile;
                kAttacks |= (pieceBit << 6)  & NotGHFile;
                kAttacks |= (pieceBit << 10) & NotABFile;
                kAttacks |= (pieceBit >> 15) & NotAFile;
                kAttacks |= (pieceBit >> 17) & NotHFile;
                kAttacks |= (pieceBit >> 6)  & NotABFile;
                kAttacks |= (pieceBit >> 10) & NotGHFile;
                KnightAttacks[square] = kAttacks;

                // --- ŞAH (KING) HESAPLAMASI (8 Yöne 1 Adım) ---
                ulong kingAttacks = 0;
                ulong east = (pieceBit << 1) & NotAFile;
                ulong west = (pieceBit >> 1) & NotHFile;
                ulong north = pieceBit << 8;
                ulong south = pieceBit >> 8;
                ulong northEast = (pieceBit << 9) & NotAFile;
                ulong northWest = (pieceBit << 7) & NotHFile;
                ulong southEast = (pieceBit >> 7) & NotAFile;
                ulong southWest = (pieceBit >> 9) & NotHFile;
                
                kingAttacks = east | west | north | south | northEast | northWest | southEast | southWest;
                KingAttacks[square] = kingAttacks;
            }
        }
    }
}