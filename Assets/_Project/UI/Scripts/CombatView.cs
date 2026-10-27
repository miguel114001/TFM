using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.UI
{
    public abstract class CombatView : MonoBehaviour
    {
        public abstract void Bind(CombatController controller);
        public abstract void Unbind();
        protected virtual void OnDisable()
        { 
            Unbind();
        }
    }
}
