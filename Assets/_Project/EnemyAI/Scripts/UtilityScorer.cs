using UnityEngine;
using AnadaEterna.Combat;
using System.Text;

namespace AnadaEterna.EnemyAI
{
    public static class UtilityScorer
    {
        public static float ScoreProfile(IntentProfile profile, EnemyActionContext context, StringBuilder log = null)
        {
            /*
            Cada perfil puntúa como Weight × ∏ adjusted(vᵢ). El producto hace que cualquier criterio a 0 descarte el perfil, 
            y la compensación adjusted = v + (1−v)·(1−1/n)·v reduce la penalización por tener muchas consideraciones
            sin romper ese veto. sin el adjusted Un perfil con 5 condiciones bien cumplidas perdería contra uno de 1 condición mediocre, 
            solo por tener más criterios
            */

            if(profile == null)
            {
                return 0f;
            }
            if(log != null)
            {
                log.Append($"{profile.Category}: w {profile.Weight:0.00}");
            }

            var considerations = profile.Considerations;
            int count = 0;
            //count not null considerations
            for(int i = 0; i < considerations.Count; i++)
            {
                if(considerations[i] != null)
                {
                    count ++;
                }
            }
            if(count == 0)
            {
                return profile.Weight;
            }

            float modificationFactor = 1f - 1f / count;

            //multiply compensated scroes
            float product = 1f;
            for(int i = 0; i < considerations.Count; i++)
            {
                ConsiderationData considerationData = considerations[i];
                if(considerationData == null)
                {
                    continue;
                }
                float input = considerationData.GetInputValue(context);
                float value = considerationData.Curve.Evaluate(input);
                if(log != null)
                {
                    log.Append($" × {considerationData.name} (in {input:0.00} → {value:0.00})");
                }
                float adjusted = value + (1f - value) * modificationFactor * value;
                product *= adjusted;
                if(product <= 0f)
                {
                    break;
                }
            }
            return profile.Weight * product;
        }
        public static float ScoreAction(EnemyArchetypeData archetype, EnemyActionData action, EnemyActionContext context,  StringBuilder log = null)
        {
            if(archetype == null || action == null)
            {
                return 0f;
            }
            var profiles = archetype.Profiles;
            IntentCategory actionIntent = action.Intent;
            float best = 0f;
            bool anyProfileLogged = false;
            for(int i = 0; i < profiles.Count; i++)
            {
                IntentProfile profile = profiles[i];
                if(profile == null)
                {
                    continue;
                }
                if((actionIntent & profile.Category) == 0)
                {
                    continue;
                }
                if(log != null)
                {
                    if(anyProfileLogged)
                    {
                        log.Append(' ');
                    }
                    log.Append('[');
                }
                best = Mathf.Max(best, ScoreProfile(profile, context, log));
                if(log != null)
                {
                    log.Append(']');
                    anyProfileLogged = true;
                }
            }
            return best;
        }
    }
}
