// =============================================================================
// RandomPointsInCircle.cs
// -----------------------------------------------------------------------------
// 목적: 원 안에 랜덤 점을 뿌리는 두 방법 비교 — "균등"하게 뽑는다는 것의 의미
//       왼쪽: Random.insideUnitCircle (넓이 기준 균등)
//       오른쪽: 각도·반지름을 각각 Random으로 뽑기 (가운데에 몰림, 흔한 실수)
//       sqrtFix를 켜면 오른쪽 반지름을 √(Random.value)로 뽑아 균등하게 고친다.
// 사용법: 빈 GameObject에 부착, infoText(TMP_Text) 연결. 위에서 내려다보는 카메라 권장.
//         키: Space 새 시드로 다시 뿌리기. Inspector 값을 바꾸면 바로 다시 그린다.
// 씬: Ch05_RandomPoints
// 수업 단계: 이론① — Random API (insideUnitCircle) 시연 (10~15분, 생략 가능)
// =============================================================================

using TMPro;
using UnityEngine;

public class RandomPointsInCircle : MonoBehaviour
{
    [Header("=== 점 생성 설정 ===")]
    [Tooltip("같은 시드 = 같은 점 배치")]
    [SerializeField]
    private int seed = 2024;

    [Tooltip("원마다 뿌릴 점 개수")]
    [Range(100, 3000)]
    [SerializeField]
    private int pointCount = 800;

    [Tooltip("원의 반지름")]
    [Range(1f, 5f)]
    [SerializeField]
    private float radius = 4f;

    [Tooltip("두 원 중심 사이 거리")]
    [Range(4f, 15f)]
    [SerializeField]
    private float spacing = 10f;

    [Tooltip("켜면 오른쪽 방법의 반지름을 √(Random.value)로 뽑아 균등하게 고친다")]
    [SerializeField]
    private bool sqrtFix;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text infoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [Tooltip("왼쪽: 반지름 절반 안쪽에 들어간 점 비율 (이론 25%)")]
    [SerializeField]
    private float leftInnerPercent;

    [Tooltip("오른쪽: 반지름 절반 안쪽에 들어간 점 비율 (그냥 뽑으면 50%, √ 보정하면 25%)")]
    [SerializeField]
    private float rightInnerPercent;

    private Vector2[] leftPoints;
    private Vector2[] rightPoints;

    private void Start()
    {
        Generate();
    }

    private void OnValidate()
    {
        Generate();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            seed++;
            Generate();
        }
    }

    /// <summary>
    /// 왼쪽 (균등): p = Random.insideUnitCircle × r
    /// 오른쪽 (몰림): 각도 θ = Random.Range(0, 2π), 거리 d = Random.value × r → p = (cos θ, sin θ) × d
    ///   거리를 0~r에서 고르게 뽑으면, 바깥쪽 고리는 둘레가 길어 같은 개수의 점이 더 넓게 퍼지고
    ///   안쪽은 좁은 곳에 몰린다. 반지름 절반 안쪽의 넓이는 전체의 (1/2)² = 25%인데 점은 50%가 들어간다.
    /// 보정: d = √(Random.value) × r → 안쪽 비율이 넓이 비율(25%)과 같아진다.
    /// </summary>
    private void Generate()
    {
        Random.InitState(seed);

        leftPoints = new Vector2[pointCount];
        rightPoints = new Vector2[pointCount];
        int leftInner = 0;
        int rightInner = 0;
        float half = radius * 0.5f;

        for (int i = 0; i < pointCount; i++)
        {
            leftPoints[i] = Random.insideUnitCircle * radius;

            float angle = Random.Range(0f, 2f * Mathf.PI);
            float distance = (sqrtFix ? Mathf.Sqrt(Random.value) : Random.value) * radius;
            rightPoints[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            if (leftPoints[i].magnitude < half)
                leftInner++;
            if (rightPoints[i].magnitude < half)
                rightInner++;
        }

        leftInnerPercent = leftInner * 100f / pointCount;
        rightInnerPercent = rightInner * 100f / pointCount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (infoText == null)
            return;

        string rightName = sqrtFix ? "각도 + √반지름" : "각도 + 반지름";
        string rightColor = Mathf.Abs(rightInnerPercent - 25f) < 5f ? "green" : "red";

        infoText.text =
            $"<b>[RandomPointsInCircle] 원 안의 랜덤 점</b>\n"
            + $"시드 <color=yellow>{seed}</color> · 점 {pointCount}개씩\n"
            + $"반지름 절반 안쪽 비율 (넓이 기준 이론 25%)\n"
            + $"  왼쪽 insideUnitCircle: <color=green>{leftInnerPercent:F1}%</color>\n"
            + $"  오른쪽 {rightName}: <color={rightColor}>{rightInnerPercent:F1}%</color>\n"
            + $"<size=80%><color=#AAAAAA>Space 새 시드 · Inspector sqrtFix로 보정 비교</color></size>";
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled || leftPoints == null || rightPoints == null)
            return;

        Vector3 leftCenter = transform.position - Vector3.right * spacing * 0.5f;
        Vector3 rightCenter = transform.position + Vector3.right * spacing * 0.5f;

        DrawPointSet(leftCenter, leftPoints, new Color(0.3f, 0.9f, 0.4f));
        DrawPointSet(rightCenter, rightPoints, sqrtFix ? new Color(0.3f, 0.9f, 0.4f) : new Color(1f, 0.45f, 0.3f));

        VectorGizmoHelper.DrawLabel(
            leftCenter + Vector3.back * (radius + 0.6f),
            $"insideUnitCircle  안쪽 {leftInnerPercent:F0}%",
            Color.white
        );
        VectorGizmoHelper.DrawLabel(
            rightCenter + Vector3.back * (radius + 0.6f),
            $"{(sqrtFix ? "각도 + √반지름" : "각도 + 반지름")}  안쪽 {rightInnerPercent:F0}%",
            Color.white
        );
    }

    private void DrawPointSet(Vector3 center, Vector2[] points, Color color)
    {
        VectorGizmoHelper.DrawCircleXZ(center, radius, Color.white, 64);
        VectorGizmoHelper.DrawCircleXZ(center, radius * 0.5f, Color.yellow, 48);

        Gizmos.color = color;
        Vector3 size = Vector3.one * 0.06f;
        for (int i = 0; i < points.Length; i++)
            Gizmos.DrawCube(center + new Vector3(points[i].x, 0f, points[i].y), size);
    }
#endif
}
