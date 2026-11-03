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
        [SerializeField] private TMP_Text drawPileText;
        [SerializeField] private TMP_Text discardPileText;
        private CombatDeck deck;
        private string drawLabel;
        private string discardLabel;

        public override void Bind(CombatController controller)
        {
            this.Unbind();
            this.deck = controller.CombatDeck;
            this.drawLabel = TextTable.Get(DrawLabelKey);
            this.discardLabel = TextTable.Get(DiscardLabelKey);
            this.deck.PilesChanged += this.Refresh;
            this.Refresh();
        }

        public override void Unbind()
        {
            if (this.deck == null)
            {
                return;
            }
            this.deck.PilesChanged -= this.Refresh;
            this.deck = null;
        }

        private void Refresh()
        {
            this.drawPileText.text = $"{this.drawLabel}: {this.deck.DrawPile.Count}";
            this.discardPileText.text = $"{this.discardLabel}: {this.deck.DiscardPile.Count}";
        }
    }
}
