
namespace AnadaEterna.EnemyAI
{
    public enum CurveType
    {
        Linear = 0, //y = m · (x − c) + b
        Power = 1, //y = m · (máx(0, x − c))^k + b
        Logistic = 2 //y = 1 / (1 + e^(−m · (x − c))) + b
    }
}
