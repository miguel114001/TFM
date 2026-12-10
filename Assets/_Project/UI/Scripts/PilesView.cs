using AnadaEterna.Combat;
using AnadaEterna.Core;
using TMPro;
using UnityEngine;

namespace AnadaEterna.UI
{
    //Shows how many cards are left in the draw pile and the discard pile.
    public class PilesView : CombatView
    {
        private const string DrawLabelKey = "ui.pile.draw.label";
        private const string DiscardLabelKey = "ui.pile.discard.label";
        [SerializeField] private TMP_Text drawCountText;
        [SerializeField] private TMP_Text drawLabelText;
        [SerializeField] private TMP_Text discardCountText;
        [SerializeField] private TMP_Text discardLabelText;
        private CombatDeck deck;
        private string drawLabel;
        private string discardLabel;

        public override void Bind(CombatController controller)
        {
            Unbind();
            this.deck = controller.CombatDeck;
            this.drawLabelText.text = TextTable.Get(DrawLabelKey);
            this.discardLabelText.text = TextTable.Get(DiscardLabelKey);
            this.deck.PilesChanged += Refresh;
            Refresh();
        }

        public override void Unbind()
        {
            if (this.deck == null)
            {
                return;
            }
            this.deck.PilesChanged -= Refresh;
            this.deck = null;
        }

        private void Refresh()
        {
            this.drawCountText.text = this.deck.DrawPile.Count.ToString();
            this.discardCountText.text = this.deck.DiscardPile.Count.ToString();
        }
    }
}
