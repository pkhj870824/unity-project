// =============================================================================
// CatmullRomDemo.cs
// -----------------------------------------------------------------------------
// 목적: Catmull-Rom 스플라인을 이용하여 중간 경로점(Waypoints)을 통과하는 부드러운 곡선 데모 (수업용 따라하기)
// 할 일: CatmullRom()의 TODO 1, EvaluateSpline()의 TODO 2, GetWaypoint()의 TODO 3, EvaluateSplineTangent()의 TODO 4,
//        Update()의 TODO 5를 채운다. 나머지 코드는 완성되어 있다.
// 확인: 오브젝트가 모든 웨이포인트를 지나는 부드러운 곡선을 따라 진행 방향을 보며 움직이면 성공.
// 씬: Ch07_CurvesSplines
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// Catmull-Rom 스플라인 곡선으로 여러 지점을 부드럽게 연결하여 객체를 이동시키는 데모.
/// 각 구간은 4개의 연속 점을 이용한 Catmull-Rom 공식으로 보간됩니다.
/// </summary>
public class CatmullRomDemo : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 경로 설정 ===")]
    [Tooltip("경로의 중간 지점들 (최소 2개 필요)")]
    [SerializeField]
    private Transform[] waypoints = new Transform[0];

    [Header("=== 이동 설정 ===")]
    [Range(0.1f, 2f)]
    [Tooltip("스플라인을 따라 이동하는 속도")]
    [SerializeField]
    private float speed = 0.5f;

    [Tooltip("t값 수동 조작 활성화")]
    [SerializeField]
    private bool useManualT = false;

    [Tooltip("수동 t값 (0~1)")]
    [Range(0f, 1f)]
    [SerializeField]
    private float manualT = 0f;

    [Tooltip("경로 루핑 활성화")]
    [SerializeField]
    private bool loopPath = true;

    [Tooltip("현재 방향(접선)을 보도록 회전")]
    [SerializeField]
    private bool lookAlongCurve = true;

    [Header("=== 시각화 설정 ===")]
    [SerializeField]
    private Color colorSpline = Color.green;

    [SerializeField]
    private Color colorWaypoints = Color.yellow;

    [SerializeField]
    private Color colorMovingPoint = Color.cyan;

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
    private Vector3 currentTangent;

    [SerializeField]
    private int currentSegment;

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
        if (waypoints == null || waypoints.Length < 2)
            return;

        // t값 계산
        // TODO 5: 스플라인 위 위치를 계산하고, 접선 방향으로 오브젝트를 회전시키세요
        if (useManualT)
        {
            currentT = manualT;
        }
        else
        {
            elapsedTime += Time.deltaTime;
            currentT += speed * Time.deltaTime / (waypoints.Length - 1);
            if (loopPath)
            {
                currentT %= 1f;
            }
            else
            {
                currentT = Mathf.Clamp01(currentT); // 비루프 시 0~1 범위 유지
            }
        }
        currentPosition = EvaluateSpline(currentT);
        currentTangent = EvaluateSplineTangent(currentT);
        transform.position = currentPosition;
        
        if (lookAlongCurve && currentTangent != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(currentTangent);
        }

        UpdateUI();
    }

    // =========================================================================
    // Catmull-Rom 스플라인 계산
    // =========================================================================

    /// <summary>
    /// 4개의 연속 점 P0, P1, P2, P3에서 P1-P2 구간의 점을 보간합니다.
    /// 공식: q(t) = 0.5 * ((2*P1) + (-P0+P2)*t + (2*P0-5*P1+4*P2-P3)*t² + (-P0+3*P1-3*P2+P3)*t³)
    /// </summary>
    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        // TODO 1: Catmull-Rom 스플라인 공식을 구현하세요 — t=0이면 p1, t=1이면 p2를 통과
        float t2 = t * t;
        float t3 = t * t * t;

        Vector3 c0 = 2f * p1;
        Vector3 c1 = -p0 + p2;
        Vector3 c2 = 2f * p0 - 5f * p1 + 4f * p2 - p3;
        Vector3 c3 = -p0 + 3f * p1 - 3f * p2 + p3;

        return 0.5f * (c0 + c1 * t + c2 * t2 + c3 * t3);
    }

    /// <summary>
    /// 전체 스플라인을 t값(0~1)으로 평가합니다.
    /// </summary>
    private Vector3 EvaluateSpline(float t)
    {
        int n = waypoints.Length;
        if (n < 2)
            return transform.position;

        // t를 구간 인덱스와 로컬 t로 변환
        // TODO 2: 전체 t(0~1)를 구간 인덱스와 로컬 t로 변환한 후 CatmullRom을 호출하세요
        float globalT = t * (n - 1);
        int segmentIndex = Mathf.FloorToInt(globalT);
        float localT = globalT - segmentIndex;

        currentSegment = segmentIndex;

        if (segmentIndex >= n - 1)
        {
            segmentIndex = n - 2;
            localT = 1f;
        }
        Vector3 p0 = GetWaypoint(segmentIndex - 1);
        Vector3 p1 = GetWaypoint(segmentIndex);
        Vector3 p2 = GetWaypoint(segmentIndex + 1);
        Vector3 p3 = GetWaypoint(segmentIndex + 2);

        return CatmullRom(p0, p1, p2, p3, localT);
    }

    /// <summary>
    /// 스플라인의 접선 벡터(미분)를 계산합니다.
    /// </summary>
    private Vector3 EvaluateSplineTangent(float t)
    {
        // 수치 미분 (finite difference)
        // TODO 4: t 전후의 작은 구간 차이로 접선(진행 방향)을 구하세요
        float delta = 0.001f;
        Vector3 p1 = EvaluateSpline(Mathf.Clamp01(t - delta));
        Vector3 p2 = EvaluateSpline(Mathf.Clamp01(t + delta));
        return (p2 - p1).normalized;
    }

    /// <summary>
    /// 경로점을 안전하게 가져옵니다 (루핑 지원).
    /// </summary>
    // Catmull-Rom 경계 처리:
    // - 비루핑(loopPath=false) 시 Clamp로 인해 첫/마지막 제어점(P0, Pn-1)은
    //   스플라인이 정확히 통과하지만, 양 끝 세그먼트의 곡률이 내부와 다를 수 있음.
    //   (첫 세그먼트: P0이 P0, P1 역할을 동시에 하므로 시작점의 접선이 직선에 가까워짐)
    // - 루핑(loopPath=true) 시 모듈러 연산으로 경로가 순환하므로 경계 문제 없음.
    private Vector3 GetWaypoint(int index)
    {
        if (waypoints == null || waypoints.Length == 0)
            return Vector3.zero;

        int n = waypoints.Length;
        // TODO 3: 배열 범위를 벗어나는 인덱스를 안전하게 처리하세요 (루핑 지원)
        int wrappedIndex = loopPath ? ((index % n) + n) % n : Mathf.Clamp(index, 0, n - 1);

        return waypoints[wrappedIndex].position;
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (waypoints == null || waypoints.Length < 2)
            return;

        // 경로점 표시
        float wpSize = 0.2f;
        Gizmos.color = colorWaypoints;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;
            Gizmos.DrawSphere(waypoints[i].position, wpSize);
        }

        // 스플라인 곡선 그리기
        int segments = 100;
        Vector3 prevPoint = EvaluateSpline(0f);
        Gizmos.color = colorSpline;

        for (int i = 1; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 nextPoint = EvaluateSpline(t);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }

        // 현재 위치 강조
        Gizmos.color = colorMovingPoint;
        Gizmos.DrawSphere(currentPosition, wpSize * 1.3f);

        // 현재 접선 화살표
        if (currentTangent != Vector3.zero)
        {
            VectorGizmoHelper.DrawArrow(
                currentPosition,
                currentPosition + currentTangent * 0.5f,
                colorMovingPoint,
                0.2f
            );
        }

#if UNITY_EDITOR
        // 라벨
        Vector3 labelPos = currentPosition + Vector3.up * 0.6f;
        string info = $"t: {currentT:F3}\nSeg: {currentSegment}";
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

        int wpCount = waypoints != null ? waypoints.Length : 0;

        uiInfoText.text =
            $"[CatmullRomDemo] Catmull-Rom 스플라인\n"
            + $"경로점 개수: {wpCount}\n"
            + $"현재 t: {currentT:F3}\n"
            + $"현재 구간: {currentSegment}\n"
            + $"위치: ({currentPosition.x:F2}, {currentPosition.y:F2}, {currentPosition.z:F2})\n"
            + $"모드: {(loopPath ? "<color=green>루프</color>" : "<color=red>끝점 멈춤</color>")}";
    }
}
