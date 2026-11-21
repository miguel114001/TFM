using System;
using System.Collections.Generic;

namespace AnadaEterna.Core
{
    public class RandomStream
    {
        private ulong state;

        public RandomStream(ulong seed)
        {
            this.state = seed;
        }

        //Advances the state and returns the next 64-bit value.
        private ulong NextUInt64()
        {
            unchecked
            {
                this.state += 0x9E3779B97F4A7C15UL;
                ulong z = this.state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        //Returns an integer in the range [minInclusive, maxExclusive), without modulo bias.
        public int Next(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "maxExclusive must be greater than minInclusive.");
            }

            // Computed in long so the subtraction cannot overflow int.
            ulong range = (ulong)((long)maxExclusive - minInclusive);

            // Values below the threshold would make the remainders uneven, so they are discarded.
            ulong threshold = (ulong.MaxValue - range + 1UL) % range;

            ulong value;
            do
            {
                value = NextUInt64();
            }
            while (value < threshold);

            return (int)(minInclusive + (long)(value % range));
        }

        
        // Shuffles the list in place (Fisher-Yates). The same stream state gives the same order.
        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Next(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
        //Returns a double in [0, 1) from the 53 high bits
        public double NextDouble()
        {
            return (NextUInt64() >> 11) * (1.0 / (1UL << 53));
        }
    }
}
