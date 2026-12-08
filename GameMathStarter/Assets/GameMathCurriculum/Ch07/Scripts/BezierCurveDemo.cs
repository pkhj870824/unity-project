// =============================================================================
// BezierCurveDemo.cs
// -----------------------------------------------------------------------------
// 목적: 베지어 곡선(Bézier Curve)의 선형, 이차, 삼차 곡선 시각화 및 객체 이동 데모 (수업용 따라하기)
// 할 일: LinearBezier()의 TODO 1, QuadraticBezier()의 TODO 2, CubicBezier()의 TODO 3, EvaluateBezier()의 TODO 4,
//        Update()의 TODO 5를 채운다. 나머지 코드는 완성되어 있다.
// 확인: Scene 뷰에 곡선이 그려지고 오브젝트가 곡선을 따라 움직이며, curveType을 바꾸면 곡선 모양이 바뀌면 성공.
// 씬: Ch07_CurvesSplines
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// 베지어 곡선을 이용하여 곡선 경로를 시각화하고, 객체가 곡선을 따라 이동하는 데모.
/// 선형/이차/삼차 베지어 곡선 중 선택 가능하며, Gizmos로 곡선과 제어점을 표시합니다.
/// </summary>
public class BezierCurveDemo : MonoBehaviour
{
    // =========================================================================
    // 열거형 정의
    // =========================================================================

    public enum BezierType
    {
        Linear,
        Quadratic,
        Cubic,
    }

    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 곡선 설정 ===")]
    [Tooltip("베지어 곡선 종류 (선형/이차/삼차)")]
    [SerializeField]
    private BezierType curveType = BezierType.Cubic;

    [Tooltip("제어점 0 (곡선 시작)")]
    [SerializeField]
    private Vector3 p0 = new Vector3(-3f, 0f, 0f);

    [Tooltip("제어점 1")]
    [SerializeField]
    private Vector3 p1 = new Vector3(-1f, 3f, 0f);

    [Tooltip("제어점 2")]
    [SerializeField]
    private Vector3 p2 = new Vector3(1f, 3f, 0f);

    [Tooltip("제어점 3 (곡선 끝)")]
    [SerializeField]
    private Vector3 p3 = new Vector3(3f, 0f, 0f);

    [Header("=== 이동 설정 ===")]
    [Range(0.1f, 2f)]
    [Tooltip("곡선을 따라 이동하는 속도")]
    [SerializeField]
    private float speed = 0.5f;

    [Tooltip("t값 수동 조작 활성화")]
    [SerializeField]
    private bool useManualT = false;

    [Tooltip("수동 t값 (0~1)")]
    [Range(0f, 1f)]
    [SerializeField]
    private float manualT = 0f;

    [Tooltip("곡선을 반복할 때, 루프(Loop) 또는 핑퐁(Ping-Pong) 방식")]
    [SerializeField]
    private bool usePingPong = false;

    [Header("=== 시각화 설정 ===")]
    [SerializeField]
    private Color colorCurve = Color.cyan;

    [SerializeField]
    private Color colorControlPoints = Color.yellow;

    [SerializeField]
    private Color colorMovingPoint = Color.green;

    [SerializeField]
    private Color colorControlLines = Color.gray;

    [Header("=== UI 연결 ===")]
    [Tooltip("정보 표시용 TMP_Text")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private float currentT;

    [SerializeField]
    private Vector3 currentPosition;

    [SerializeField]
    private float elapsedTime;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        elapsedTime = 0f;
        currentT = 0f;
    }

    // =========================================================================
    // 매 프레임 업데이트
    // =========================================================================

    private void Update()
    {
        // t값 계산: 수동 조작이 우선, 없으면 시간 기반 자동 진행
        // TODO 5: 시간에 따라 t를 진행시키고, 곡선 위 위치를 계산하여 오브젝트를 이동시키세요
        if (useManualT)
        {
            currentT = manualT;
        }
        else
        {
            elapsedTime += Time.deltaTime * speed;
            if (usePingPong)
            {
                currentT = Mathf.PingPong(elapsedTime, 1f);
            }
            else
            {
                currentT = Mathf.Repeat(elapsedTime, 1f);
            }
        }

        currentPosition = EvaluateBezier(currentT);
        transform.position = currentPosition;

        UpdateUI();
    }

    // =========================================================================
    // 베지어 곡선 계산
    // =========================================================================

    /// <summary>
    /// 선택된 곡선 타입에 따라 베지어 곡선을 평가합니다.
    /// </summary>
    private Vector3 EvaluateBezier(float t)
    {
        // TODO 4: 선택된 곡선 타입에 따라 적절한 베지어 함수를 호출하세요
        return curveType switch
        {
            BezierType.Linear => LinearBezier(p0, p3, t),
            BezierType.Quadratic => QuadraticBezier(p0, p1, p2, t),
            BezierType.Cubic => CubicBezier(p0, p1, p2, p3, t),
            _ => p0,
        };
    }

    /// <summary>
    /// 선형 베지어 곡선 (1차)
    /// B(t) = (1-t) * P0 + t * P1
    /// </summary>
    private Vector3 LinearBezier(Vector3 p0, Vector3 p1, float t)
    {
        // TODO 1: 선형 베지어 곡선을 구현하세요: B(t) = (1-t)*P0 + t*P1
        float u = 1f - t;
        return u * p0 + t * p1;

    }

    /// <summary>
    /// 이차 베지어 곡선 (2차) — de Casteljau 알고리즘
    /// B(t) = (1-t)² * P0 + 2(1-t)t * P1 + t² * P2
    /// </summary>
    private Vector3 QuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
    {
        // TODO 2: 이차 베지어 곡선을 구현하세요: B(t) = (1-t)^2*P0 + 2(1-t)t*P1 + t^2*P2
        float u = 1f - t;
        float u2 = u * u;
        float t2 = t * t;
        float ut2 = 2 * u * t;
        return u2 * p0 + ut2 * p1 + t2 * p2;
    }

    /// <summary>
    /// 삼차 베지어 곡선 (3차) — de Casteljau 알고리즘
    /// B(t) = (1-t)³ * P0 + 3(1-t)²t * P1 + 3(1-t)t² * P2 + t³ * P3
    /// </summary>
    public static Vector3 CubicBezier(
        Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        float u3 = u * u * u;
        float u2t = u * u * t;
        float ut2 = u * t * t;
        float t3 = t * t * t;

        return u3 * p0 + 3f * u2t * p1
                       + 3f * ut2 * p2 + t3 * p3;
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        // 제어점 + 제어 선분 시각화 (모드별 분기)
        float cpSize = 0.15f;
        Vector3 labelOffset = Vector3.up * 0.3f;

        Gizmos.color = colorControlPoints;
        Gizmos.DrawSphere(p0, cpSize);

        switch (curveType)
        {
            case BezierType.Linear:
                Gizmos.DrawSphere(p3, cpSize);
                break;

            case BezierType.Quadratic:
                Gizmos.DrawSphere(p1, cpSize);
                Gizmos.DrawSphere(p2, cpSize);
                // 제어 다각형: P0→P1→P2
                Gizmos.color = colorControlLines;
                Gizmos.DrawLine(p0, p1);
                Gizmos.DrawLine(p1, p2);
                break;

            case BezierType.Cubic:
                Gizmos.DrawSphere(p1, cpSize);
                Gizmos.DrawSphere(p2, cpSize);
                Gizmos.DrawSphere(p3, cpSize);
                // 제어 다각형: P0→P1→P2→P3
                Gizmos.color = colorControlLines;
                Gizmos.DrawLine(p0, p1);
                Gizmos.DrawLine(p1, p2);
                Gizmos.DrawLine(p2, p3);
                break;
        }

#if UNITY_EDITOR
        // 제어점 라벨 (모드별로 사용하는 점만 표시)
        VectorGizmoHelper.DrawLabel(p0 + labelOffset, "P0", colorControlPoints);
        switch (curveType)
        {
            case BezierType.Linear:
                VectorGizmoHelper.DrawLabel(p3 + labelOffset, "P3", colorControlPoints);
                break;
            case BezierType.Quadratic:
                VectorGizmoHelper.DrawLabel(p1 + labelOffset, "P1", colorControlPoints);
                VectorGizmoHelper.DrawLabel(p2 + labelOffset, "P2", colorControlPoints);
                break;
            case BezierType.Cubic:
                VectorGizmoHelper.DrawLabel(p1 + labelOffset, "P1", colorControlPoints);
                VectorGizmoHelper.DrawLabel(p2 + labelOffset, "P2", colorControlPoints);
                VectorGizmoHelper.DrawLabel(p3 + labelOffset, "P3", colorControlPoints);
                break;
        }
#endif

        // 곡선 그리기 (작은 세그먼트들로 근사)
        int segments = 50;
        Vector3 prevPoint = EvaluateBezier(0f);
        Gizmos.color = colorCurve;

        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 nextPoint = EvaluateBezier(t);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }

        // 현재 위치의 점 강조
        Gizmos.color = colorMovingPoint;
        Gizmos.DrawSphere(currentPosition, cpSize * 1.2f);

#if UNITY_EDITOR
        // 디버그 라벨
        Vector3 labelPos = currentPosition + Vector3.up * 0.5f;
        string info = $"t: {currentT:F3}\nCurve: {curveType}";
        VectorGizmoHelper.DrawLabel(labelPos, info, colorMovingPoint);
#endif
    }

    // =========================================================================
    // UI 표시 (UGUI)
    // =========================================================================

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        uiInfoText.text =
            $"[BezierCurveDemo] 베지어 곡선\n"
            + $"곡선 타입: <color=#00FFFF>{curveType}</color>\n"
            + $"t 값: {currentT:F3}\n"
            + $"현재 위치: ({currentPosition.x:F2}, {currentPosition.y:F2}, {currentPosition.z:F2})\n"
            + $"모드: {(usePingPong ? "핑퐁" : "루프")}";
    }
}
