using System;

namespace AnadaEterna.Core
{
    public readonly struct RunSeed
    {
        private readonly int value;

        public RunSeed(int value)
        {
            this.value = value;
        }

        public int Value => value;


        //Creates a stream derived from this seed,context and index.
        //The same arguments always return a stream that starts the same sequence, so the caller
        //must keep the stream and not create it again for every draw
        public RandomStream CreateStream(string context, int index = 0)
        {
            if (string.IsNullOrEmpty(context))
            {
                throw new ArgumentException("context must not be null or empty.", nameof(context));
            }

            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "index must not be negative.");
            }

            unchecked
            {
                //Stable hash of the context (FNV-1a, 64-bit).
                ulong hash = 14695981039346656037UL;
                for (int i = 0; i < context.Length; i++)
                {
                    hash ^= context[i];
                    hash *= 1099511628211UL;
                }

                //Combine seed, context hash and index. The seed goes through uint first
                //so a negative seed is not sign-extended; the index is spread by an odd constant.
                ulong combined = hash ^ (ulong)(uint)value;
                combined += (ulong)index * 0x9E3779B97F4A7C15UL;

                //Mix so that consecutive seeds or indices give unrelated states.
                return new RandomStream(Mix(combined));
            }
        }

        //Final bit mixing (SplitMix64 finalizer), so consecutive seeds or indices give unrelated states.
        private static ulong Mix(ulong z)
        {
            unchecked
            {
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}
