using UnityEngine;

namespace GraphicsStudy.Runtime
{
    [AddComponentMenu("Graphics Study/Dissolve Driver")]
    public class DissolveDriver : MonoBehaviour
    {
        [Tooltip("값을 쓸 대상 Renderer. 비워 두면 같은 오브젝트의 Renderer를 자동으로 찾는다.")]
        [SerializeField]
        private Renderer targetRenderer;

        [Tooltip("셰이더 프로퍼티 Reference 이름. Blackboard의 Reference와 정확히 일치해야 한다.")]
        [SerializeField]
        private string propertyName = "_DissolveAmount";

        [Tooltip("0→1(또는 0↔1 왕복) 한 번에 걸리는 시간(초).")]
        [SerializeField]
        private float duration = 1.5f;

        [Tooltip("켜면 0↔1을 무한 왕복(PingPong), 끄면 0→1로 한 번만 진행한다.")]
        [SerializeField]
        private bool pingPong = true;

        [Tooltip("켜면 MaterialPropertyBlock으로 값을 써서 공유 머티리얼 에셋을 오염시키지 않는다(인스턴스별 분리).")]
        [SerializeField]
        private bool useMaterialPropertyBlock = true;

        private int propertyId;
        private MaterialPropertyBlock block;
        private float elapsed;

        private void Awake()
        {
            if (targetRenderer == null)
                targetRenderer = GetComponent<Renderer>();

            propertyId = Shader.PropertyToID(propertyName);
            block = new MaterialPropertyBlock();
        }

        private void Update()
        {
            float safeDuration = Mathf.Max(duration, 0.0001f);
            elapsed += Time.deltaTime;

            float amount = pingPong
                ? Mathf.PingPong(elapsed / safeDuration, 1f)
                : Mathf.Clamp01(elapsed / safeDuration);

            Apply(amount);
        }

        private void Apply(float amount)
        {
            if (targetRenderer == null)
                return;

            if (useMaterialPropertyBlock)
            {
                targetRenderer.GetPropertyBlock(block);
                block.SetFloat(propertyId, amount);
                targetRenderer.SetPropertyBlock(block);
            }
            else
            {
                targetRenderer.material.SetFloat(propertyId, amount);
            }
        }
    }
}
