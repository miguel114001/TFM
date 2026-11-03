namespace AnadaEterna.Combat
{
    public interface IEnemyActionSource
    {
        EnemyActionData ChooseAction(EnemyActionContext context);
    }
}
