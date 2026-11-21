using UnityEngine;

namespace AnadaEterna.EnemyAI
{
    [System.Serializable]
    public class ResponseCurve
    {
        [SerializeField] private CurveType curveType = CurveType.Linear;
        [SerializeField] private float slope = 1f;
        [SerializeField] private float xOffset = 0f;
        [SerializeField] private float yOffset = 0f;
        [SerializeField, Min(0)] private float power = 1f;
        //Generated from the parameters to show the shape. Read only
        [SerializeField] private AnimationCurve previewCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        public CurveType CurveType => this.curveType;
        public float Slope => this.slope;
        public float XOffset => this.xOffset;
        public float YOffset => this.yOffset;
        public float Power => this.power;
        public AnimationCurve PreviewCurve => this.previewCurve;

        public float Evaluate(float x)
        {
            x = Mathf.Clamp01(x);
            float y = 0f;
            switch (this.curveType)
            {
                case CurveType.Linear:
                    y = this.slope * (x - this.xOffset) + this.yOffset;
                    break;
                case CurveType.Power:
                    y = this.slope * Mathf.Pow(Mathf.Max(0f, x - this.xOffset), this.power) + this.yOffset;
                    break;
                case CurveType.Logistic:
                    y = 1f / (1f + Mathf.Exp(-this.slope * (x - this.xOffset))) + this.yOffset;
                    break;
            }
            if (float.IsNaN(y))
            {
                return 0f;
            }
            return Mathf.Clamp01(y);
        }
        public void RefreshPreviewCurve()
        {
            this.previewCurve = new AnimationCurve();
            for (int i = 0; i <= 10; i++)
            {
                float x = i / 10f;
                float y = Evaluate(x);
                this.previewCurve.AddKey(x, y);
            }
        }
    }
}
