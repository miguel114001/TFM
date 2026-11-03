namespace AnadaEterna.Combat
{
    public interface ICombatRewardSource
    {
        //Called once, when the player wins the combat. Returning null means there is no reward.
        CombatReward GetReward(CombatController controller);
    }
}
