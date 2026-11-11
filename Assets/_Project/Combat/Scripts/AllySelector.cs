using AnadaEterna.Core;
using System.Collections.Generic;

namespace AnadaEterna.Combat
{
    public static class AllySelector
    {
        public static ICharacter FindMostInjured(ICharacter source, IReadOnlyList<ICharacter> allies)
        {
            if(allies == null)
            {
                return null;
            }
            float lowestHealthPercentage = float.MaxValue;
            ICharacter mostInjuredAlly = null;
            foreach (var ally in allies)
            {
                if(ally == null || !ally.IsAlive || ReferenceEquals(ally, source) || ally.MaxHealth <= 0)
                {
                    continue;
                }
                float healthPercentage = (float)ally.CurrentHealth / ally.MaxHealth;
                if (healthPercentage < lowestHealthPercentage)
                {
                    lowestHealthPercentage = healthPercentage;
                    mostInjuredAlly = ally;
                }
            }
            return mostInjuredAlly;
        }
    }
}
