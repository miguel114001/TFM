using System;
using System.Collections.Generic;
using AnadaEterna.Combat;
using UnityEngine;

namespace AnadaEterna.UI
{
    public class CombatScreen : MonoBehaviour
    {
        private CombatController comabtController;
        private List<CombatView> boundViews = new List<CombatView>();


        public void Begin(CombatController controller)
        {
            if(controller == null)
            {
                throw new ArgumentNullException(nameof(controller));
            }
            End();
            this.comabtController = controller;
            GetComponentsInChildren<CombatView>(true, this.boundViews);
            foreach(CombatView cView in this.boundViews)
            {
                cView.Bind(this.comabtController);
            }
            this.comabtController.StartCombat();
        }

        public void End()
        {
            foreach(CombatView cView in this.boundViews)
            {
                if(cView != null)
                {
                    cView.Unbind();
                }
            }
            this.boundViews.Clear();
            this.comabtController = null;
        }

        private void OnDisable()
        {
            End();
        }
    }
}
