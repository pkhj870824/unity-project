// =============================================================================
// Assignment_SplineConveyor.cs
// -----------------------------------------------------------------------------
// 과제 1: Catmull-Rom 스플라인 위를 여러 박스가 일정 간격으로 순환하는 컨베이어.
//         4장의 AnimationCurve로 구간별 속도를 조절한다.
// 할 일: Update()의 TODO 1~3을 채운다. EvaluateSpline()·CatmullRom()과 UI·Gizmos는
//       완성되어 있다.
// 확인: Play하면 박스들이 같은 간격을 유지한 채 하늘색 스플라인을 따라 계속 돌고,
//       Inspector에서 speedCurve 모양을 바꾸면 그 구간에서 박스가 빨라지거나 느려지면 성공.
// 씬: Ch07_CurvesSplines
// =============================================================================

using TMPro;
using UnityEngine;

public class Assignment_SplineConveyor : MonoBehaviour
{
    [Header("=== 스플라인 경로 ===")]
    [SerializeField]
    private Transform[] waypoints;

    [Header("=== 컨베이어 박스 ===")]
    [SerializeField]
    private Transform[] boxes;

    [Header("=== 속도 프로파일 ===")]
    [Tooltip("x축: globalT(0~1), y축: 속도 배율. 기본 Linear는 일정 속도")]
    [SerializeField]
    private AnimationCurve speedCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

    [Range(1f, 20f)]
    [SerializeField]
    private float cycleDuration = 6f;

    [Header("=== 시각화 ===")]
    [Range(10, 100)]
    [SerializeField]
    private int splineResolution = 50;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private float globalT;

    [SerializeField]
    private float currentSpeedMultiplier;

    private void Update()
    {
        if (waypoints == null || waypoints.Length < 2)
        {
            UpdateUI();
            return;
        }
        if (boxes == null || boxes.Length == 0)
        {
            UpdateUI();
            return;
        }

        // TODO 1: 현재 진행도(globalT)에서의 속도 배율을 곡선에서 읽어 currentSpeedMultiplier에 넣는다.
        currentSpeedMultiplier = speedCurve.Evaluate(globalT);
        // TODO 2: globalT를 증가시키고, 1 이상이 되면 1을 빼서 처음으로 되돌린다.
        globalT += Time.deltaTime / cycleDuration * currentSpeedMultiplier;
        if (globalT >= 1f)
        {
            globalT -= 1f;
        }
        // TODO 3: 박스마다 진행도를 조금씩 어긋나게(offset) 해서 스플라인 위에 배치한다.
        for (int i = 0; i < boxes.Length; i++)
        {
            float offset = (float)i / boxes.Length;
            float localT = (globalT + offset) % 1f;
            Vector3 boxPos = EvaluateSpline(waypoints, localT);
            boxes[i].position = boxPos;
        }
        UpdateUI();
    }

    private Vector3 EvaluateSpline(Transform[] pts, float t)
    {
        int segmentCount = pts.Length - 1;
        float scaledT = t * segmentCount;
        int segment = Mathf.Clamp((int)scaledT, 0, segmentCount - 1);
        float localT = scaledT - segment;

        Vector3 p0 = pts[Mathf.Max(0, segment - 1)].position;
        Vector3 p1 = pts[segment].position;
        Vector3 p2 = pts[Mathf.Min(pts.Length - 1, segment + 1)].position;
        Vector3 p3 = pts[Mathf.Min(pts.Length - 1, segment + 2)].position;

        return CatmullRom(p0, p1, p2, p3, localT);
    }

    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t,
            t3 = t2 * t;
        return 0.5f
            * (
                2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3
            );
    }

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        int boxCount = boxes != null ? boxes.Length : 0;
        int wpCount = waypoints != null ? waypoints.Length : 0;

        uiInfoText.text =
            $"[과제] 스플라인 컨베이어\n"
            + $"웨이포인트: {wpCount}개 / 박스: {boxCount}개\n"
            + $"globalT: {globalT:F2}\n"
            + $"속도 배율: {currentSpeedMultiplier:F2}×\n"
            + $"주기: {cycleDuration:F1}초\n"
            + $"\n<color=#80FF40>AnimationCurve로 구간별 속도 조절</color>";
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;
        if (waypoints == null || waypoints.Length < 2)
            return;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(waypoints[i].position, 0.2f);
        }

        Gizmos.color = Color.cyan;
        Vector3 prev = EvaluateSpline(waypoints, 0f);
        for (int i = 1; i <= splineResolution; i++)
        {
            float t = i / (float)splineResolution;
            Vector3 curr = EvaluateSpline(waypoints, t);
            Gizmos.DrawLine(prev, curr);
            prev = curr;
        }
    }
#endif
}
