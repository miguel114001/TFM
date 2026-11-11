using System.Collections.Generic;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.EnemyAI
{
    [CreateAssetMenu(fileName = "Archetype_New", menuName = "AnadaEterna/EnemyAI/Archetype")]
    public class EnemyArchetypeData : EnemyBehaviourData
    {
        [SerializeField] private List<IntentProfile> profiles = new List<IntentProfile>();
        public IReadOnlyList<IntentProfile> Profiles => this.profiles;

        public IntentProfile GetProfile(IntentCategory category)
        {
            foreach(IntentProfile profile in this.profiles)
            {
                if(profile != null && profile.Category == category)
                {
                    return profile;
                }
            }
            return null;
        }

        private void OnValidate()
        {
            if(this.profiles == null || this.profiles.Count == 0)
            {
                Debug.LogWarning($"Archetype '{name}' has no profiles.", this);
                return;
            }
            HashSet<IntentCategory> seenCategories = new HashSet<IntentCategory>();
            for(int i = 0; i < this.profiles.Count; i++)
            {
                IntentProfile profile = this.profiles[i];
                if(profile == null)
                {
                    continue;
                }
                int value = (int)profile.Category;
                if(value <= 0 || (value & (value - 1)) != 0)
                {
                    Debug.LogWarning($"Archetype '{name}': profile {i} must have exactly one intent category.", this);
                }
                else if (!seenCategories.Add(profile.Category))
                {
                    Debug.LogWarning($"Archetype '{name}': profile {i} repeats the category {profile.Category}.", this);
                }

                for(int j = 0; j < profile.Considerations.Count; j++)
                {
                    if(profile.Considerations[j] == null)
                    {
                        Debug.LogWarning($"Archetype '{name}': profile {i}: consideration {j} is empty.", this);
                    }
                }
            }
        }
    }
}
