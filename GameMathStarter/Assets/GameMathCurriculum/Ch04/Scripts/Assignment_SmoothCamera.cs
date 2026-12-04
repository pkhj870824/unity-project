// =============================================================================
// Assignment_SmoothCamera.cs
// -----------------------------------------------------------------------------
// 심화 과제: SmoothDamp로 부드러운 3인칭 카메라 팔로우 + 줌 인/아웃 구현
// 할 일: LateUpdate()의 TODO 1~5를 채운다. 나머지 코드는 완성되어 있다.
// 확인: Play하고 플레이어를 움직이면 카메라가 살짝 늦게 부드럽게 따라오고,
//       마우스 휠을 굴리면 UI의 '줌 거리'가 최소~최대 사이에서 부드럽게 바뀌면 성공.
// 씬: Ch04_Interpolation
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// [심화 과제] SmoothDamp 카메라 팔로우 시스템
/// </summary>
public class Assignment_SmoothCamera : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 추적 대상 ===")]
    [Tooltip("카메라가 따라갈 플레이어(타겟)")]
    [SerializeField]
    private Transform target;

    [Tooltip("타겟으로부터 카메라의 오프셋(상대 위치)")]
    [SerializeField]
    private Vector3 offset = new Vector3(0f, 5f, -8f);

    [Header("=== SmoothDamp 설정 ===")]
    [Tooltip("위치 보간 부드러움 정도 (초, 작을수록 빠름)")]
    [Range(0.01f, 1f)]
    [SerializeField]
    private float positionSmoothTime = 0.3f;

    [Tooltip("줌 거리 보간 부드러움 정도")]
    [Range(0.01f, 1f)]
    [SerializeField]
    private float zoomSmoothTime = 0.2f;

    [Tooltip("회전 보간 속도 (높을수록 빠르게 회전)")]
    [Range(1f, 20f)]
    [SerializeField]
    private float rotationSmoothSpeed = 5f;

    [Header("=== 줌 설정 ===")]
    [Tooltip("최소 줌 거리")]
    [Range(2f, 10f)]
    [SerializeField]
    private float minZoomDistance = 3f;

    [Tooltip("최대 줌 거리")]
    [Range(10f, 30f)]
    [SerializeField]
    private float maxZoomDistance = 15f;

    [Tooltip("마우스 휠 줌 속도")]
    [Range(1f, 10f)]
    [SerializeField]
    private float zoomSpeed = 3f;

    [Header("=== UI 연결 ===")]
    [Tooltip("정보 표시용 TMP_Text")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [Tooltip("현재 줌 거리")]
    [SerializeField]
    private float currentZoomDistance = 10f;

    [Tooltip("SmoothDamp 내부 위치 속도 (읽기 전용)")]
    [SerializeField]
    private Vector3 currentSmoothVelocity = Vector3.zero;

    [Tooltip("SmoothDamp 내부 줌 속도 (읽기 전용)")]
    [SerializeField]
    private float zoomVelocity = 0f;

    // =========================================================================
    // Private 필드
    // =========================================================================

    private Vector3 positionVelocity = Vector3.zero; // SmoothDamp용 위치 속도
    private float targetZoomDistance; // 목표 줌 거리

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError("[Assignment_SmoothCamera] Target이 지정되지 않았습니다!");
            return;
        }

        targetZoomDistance = currentZoomDistance;
    }

    // =========================================================================
    // 매 프레임 카메라 업데이트 (LateUpdate)
    // =========================================================================

    private void LateUpdate()
    {
        if (target == null)
            return;

        // TODO 1: 마우스 휠 입력으로 목표 줌 거리(targetZoomDistance)를 바꾸고 최소~최대로 제한한다.
        //   힌트: 휠 입력 = Input.GetAxis("Mouse ScrollWheel")  (위로 굴리면 +, 아래로 굴리면 -)
        //   힌트: targetZoomDistance += 휠 입력 * zoomSpeed
        //   힌트: Mathf.Clamp(값, minZoomDistance, maxZoomDistance)
        float wheelInput = Input.GetAxis("Mouse ScrollWheel");
        targetZoomDistance += wheelInput * zoomSpeed;
        targetZoomDistance = Mathf.Clamp(targetZoomDistance, minZoomDistance, maxZoomDistance);

        // TODO 2: 현재 줌 거리(currentZoomDistance)를 목표 줌 거리로 부드럽게 바꾼다.
        //   힌트: Mathf.SmoothDamp(현재값, 목표값, ref zoomVelocity, zoomSmoothTime)
        currentZoomDistance = Mathf.SmoothDamp(currentZoomDistance, targetZoomDistance, ref zoomVelocity, zoomSmoothTime);

        // TODO 3: 카메라가 가야 할 목표 위치를 구한다.
        //   힌트: 목표 위치 = target.position + offset.normalized * currentZoomDistance + Vector3.up * offset.y
        Vector3 targetPosition = target.position + offset.normalized * currentZoomDistance + Vector3.up * offset.y;

        // TODO 4: 카메라 위치를 목표 위치로 부드럽게 옮긴다.
        //   힌트: Vector3.SmoothDamp(transform.position, 목표 위치, ref positionVelocity, positionSmoothTime)
        Vector3 movedPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref positionVelocity, positionSmoothTime);
        transform.position = movedPosition;

        // TODO 5: 카메라가 타겟을 바라보도록 부드럽게 회전한다.
        //   힌트: 바라볼 방향 = (target.position - transform.position).normalized
        //   힌트: 목표 회전 = Quaternion.LookRotation(바라볼 방향)
        //   힌트: Quaternion.Slerp(transform.rotation, 목표 회전, rotationSmoothSpeed * Time.deltaTime)
        Vector3 lookDirection = (target.position - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        Quaternion smoothedRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
        transform.rotation = smoothedRotation;

        // 디버그 정보 업데이트
        currentSmoothVelocity = positionVelocity;
        UpdateUI();
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (target == null)
            return;

        Vector3 camPos = transform.position;
        Vector3 desiredPos = target.position + offset.normalized * currentZoomDistance + Vector3.up * offset.y;

        // 카메라 → 타겟 연결선 (파란색)
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(camPos, target.position);

        // 목표 위치 표시 (빨간색 구)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(desiredPos, 0.5f);

        // 오프셋 기준 줌 거리 원 표시 (노란색)
        Gizmos.color = Color.yellow;
        DrawCircleXZ(target.position + Vector3.up * offset.y, currentZoomDistance, 24);
    }

    /// <summary>
    /// XZ 평면 위의 원을 그립니다. (Gizmos용)
    /// </summary>
    private void DrawCircleXZ(Vector3 center, float radius, int segments = 32)
    {
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(radius, 0, 0);

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 newPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prevPoint, newPoint);
            prevPoint = newPoint;
        }
    }

    // =========================================================================
    // UI 표시
    // =========================================================================

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        uiInfoText.text =
            $"[과제] SmoothDamp 카메라\n"
            + $"줌 거리: {currentZoomDistance:F2} m\n"
            + $"위치 속도: {positionVelocity.magnitude:F3}\n"
            + $"마우스 휠: 줌 인/아웃\n"
            + $"회전 속도: {rotationSmoothSpeed:F1}\n"
            + $"SmoothTime: {positionSmoothTime:F2}s";
    }
}
