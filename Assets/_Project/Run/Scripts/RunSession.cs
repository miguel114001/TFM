using System;
using UnityEngine;

namespace AnadaEterna.Run
{
    public static class RunSession
    {
        private static RunState current;

        public static RunState Current => current;
        public static bool HasRun => current != null;
        public static void Begin(RunState state)
        {
            if(state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }
            if(HasRun)
            {
                Debug.LogWarning("RunSession: replacing the current run.");
            }
            current = state;
        }
        public static void End()
        {
            current = null;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            current = null;
        }

    }
}
