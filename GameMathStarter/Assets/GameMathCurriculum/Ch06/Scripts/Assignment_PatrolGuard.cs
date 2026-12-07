// =============================================================================
// Assignment_PatrolGuard.cs
// -----------------------------------------------------------------------------
// 심화 과제: 경비병이 웨이포인트를 순서대로 순찰 — 쿼터니언 API 3가지 활용
// 할 일: Start()의 TODO 1, Update()의 TODO 2~3을 채운다. 나머지 코드(전진, 도착 판정,
//       UI, Gizmos)는 완성되어 있다.
// 확인: Play하면 경비병이 startYAngle 방향으로 출발해, 초록 화살표(정면)가 빨간 화살표
//       (목표)를 향해 일정한 속도로 돌며 노란 웨이포인트를 차례로 순환하면 성공.
//       (TODO 2~3을 비워 두면 경비병은 앞으로만 계속 걸어간다)
// 씬: Ch06_Quaternion
// =============================================================================

using TMPro;
using UnityEngine;

public class Assignment_PatrolGuard : MonoBehaviour
{
    [Header("=== 웨이포인트 ===")]
    [Tooltip("순찰 경로를 이루는 웨이포인트 배열")]
    [SerializeField]
    private Transform[] waypoints;

    [Tooltip("이동 속도 (m/s)")]
    [SerializeField]
    [Range(1f, 10f)]
    private float moveSpeed = 3f;

    [Tooltip("회전 속도 (도/초)")]
    [SerializeField]
    [Range(30f, 360f)]
    private float turnSpeed = 120f;

    [Header("=== 초기 설정 ===")]
    [Tooltip("시작 시 Y축 회전 각도 (도)")]
    [SerializeField]
    [Range(0f, 360f)]
    private float startYAngle = 0f;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private int currentWaypointIndex;

    [SerializeField]
    private float distanceToNext;

    [SerializeField]
    private float angleToTarget;

    private Quaternion targetRotation;
    private float arrivalThreshold = 0.5f;

    private void Start()
    {
        // TODO 1: Inspector의 startYAngle로 시작 방향을 정한다.
        transform.rotation = Quaternion.Euler(0f, startYAngle, 0f);
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentWaypointIndex];
        Vector3 dirToNext = target.position - transform.position;
        dirToNext.y = 0f;
        dirToNext.Normalize();
        distanceToNext = Vector3.Distance(transform.position, target.position);

        // TODO 2: 지금 바라보는 방향에서 다음 웨이포인트 방향으로 도는 회전을 구해 targetRotation에 넣는다.
        Quaternion turnRotation = Quaternion.FromToRotation(transform.forward, dirToNext);
        targetRotation = turnRotation * transform.rotation;
        // TODO 3: targetRotation을 향해 매 프레임 일정한 각도만큼만 돈다.
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        // 이동 (제공됨 — 수정 불필요)
        transform.position += transform.forward * moveSpeed * Time.deltaTime;

        // 도착 판정
        if (distanceToNext < arrivalThreshold)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }

        angleToTarget = Quaternion.Angle(transform.rotation, targetRotation);

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        string waypointInfo =
            waypoints != null && waypoints.Length > 0 ? $"{currentWaypointIndex + 1}/{waypoints.Length}" : "없음";

        uiInfoText.text =
            $"[과제] 순찰 가드\n"
            + $"웨이포인트: {waypointInfo}\n"
            + $"거리: {distanceToNext:F1}m\n"
            + $"각도 차이: {angleToTarget:F1}°\n"
            + $"\n<color=yellow>경비병이 웨이포인트를 순찰합니다</color>";
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (waypoints == null || waypoints.Length == 0)
            return;

        // 웨이포인트 연결선
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null)
                continue;

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(waypoints[i].position, 0.3f);

            int next = (i + 1) % waypoints.Length;
            if (waypoints[next] != null)
            {
                Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
                Gizmos.DrawLine(waypoints[i].position, waypoints[next].position);
            }
        }

        if (!Application.isPlaying)
            return;

        // 현재 forward 방향 (초록)
        VectorGizmoHelper.DrawArrow(
            transform.position,
            transform.position + transform.forward * 1.5f,
            Color.green,
            0.15f,
            20f
        );

        // 목표 방향 (빨강)
        if (waypoints[currentWaypointIndex] != null)
        {
            Vector3 dirToTarget = (waypoints[currentWaypointIndex].position - transform.position).normalized;
            VectorGizmoHelper.DrawArrow(
                transform.position,
                transform.position + dirToTarget * 1.5f,
                Color.red,
                0.15f,
                20f
            );
        }
    }
#endif
}
