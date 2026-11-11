using UnityEngine;
using AnadaEterna.Combat;

namespace AnadaEterna.EnemyAI
{
    [CreateAssetMenu(fileName = "Consideration_New", menuName = "AnadaEterna/EnemyAI/Consideration")]
    public class ConsiderationData : ScriptableObject
    {
        [SerializeField] private ConsiderationInput input;
        [SerializeField] private ResponseCurve curve = new ResponseCurve();
        public ConsiderationInput Input => input;
        public ResponseCurve Curve => curve;

        public float GetInputValue(EnemyActionContext context)
        {
            return ConsiderationInputs.Compute(this.input, context);
        }
        public float Evaluate(EnemyActionContext context)
        {
            float inputValue = GetInputValue(context);
            return this.curve.Evaluate(inputValue);
        }
        private void OnValidate()
        {
            if(this.curve != null)
            {
                this.curve.RefreshPreviewCurve();
            }
        }
    }
}
