using AnadaEterna.Core;

namespace AnadaEterna.Combat
{
    public readonly struct IntentPreviewEntry
    {
        public IntentCategory Category { get; }
        public int Amount { get; }
        public StatusType Status { get; }

        public IntentPreviewEntry(IntentCategory category, int amount, StatusType status = StatusType.None)
        {
            this.Category = category;
            this.Amount = amount;
            this.Status = status;
        }
    }
}
