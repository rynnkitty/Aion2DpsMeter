using System;

namespace Aion2DpsMeter.Models
{
    [Flags]
    public enum SpecialDamage
    {
        None        = 0,
        Back        = 1,
        Unknown     = 2,
        Parry       = 4,
        Perfect     = 8,
        Double      = 16,
        Endure      = 32,
        Unknown4    = 64,
        PowerShard  = 128
    }
}
