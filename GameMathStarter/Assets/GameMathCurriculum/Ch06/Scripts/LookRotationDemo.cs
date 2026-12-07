// =============================================================================
// LookRotationDemo.cs
// -----------------------------------------------------------------------------
// 목적: Quaternion.LookRotation + Slerp를 사용한 부드러운 추적 회전 데모 (수업용 따라하기)
// 할 일: Update()의 TODO 1~4를 채운다. 나머지 코드는 완성되어 있다.
// 확인: 오브젝트가 Target 쪽으로 돌아가고(Slerp 켜면 부드럽게), UI의 각도 차이가 0에 가까워지면 성공.
// 씬: Ch06_Quaternion
// =============================================================================

using TMPro;
using UnityEngine;

public class LookRotationDemo : MonoBehaviour
{
    [Header("=== 대상 설정 ===")]
    [SerializeField]
    private Transform target;

    [Header("=== 회전 설정 ===")]
    [SerializeField]
    [Range(0.5f, 20f)]
    private float turnSpeed = 5f;

    [SerializeField]
    private bool useSlerp = true;

    [Header("=== 시각화 색상 ===")]
    [SerializeField]
    private Color colorCurrentDir = Color.green;

    [SerializeField]
    private Color colorTargetDir = Color.red;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private float angleDifference = 0f;

    [SerializeField]
    private float slerpProgress = 0f;

    private Quaternion targetRotation = Quaternion.identity;

    private void Update()
    {
        // Target이 없으면 "Target" 태그로 찾기
        if (target == null)
        {
            GameObject targetObj = GameObject.FindGameObjectWithTag("Target");
            if (targetObj != null)
                target = targetObj.transform;
        }

        // TODO 1: target이 없으면 UI만 갱신하고 Update를 끝내세요
        if (target == null)
        {
            UpdateUI();
            return;
        }

        // LookRotation으로 목표 회전 계산
        // TODO 2: target을 향하는 방향 벡터로 목표 회전(targetRotation)을 만드세요
        Vector3 directionToTarget = (target.position - transform.position).normalized;
        targetRotation = Quaternion.LookRotation(directionToTarget);

        // 현재 회전과 목표 회전 사이의 각도 계산
        // TODO 3: 현재 회전과 목표 회전 사이의 각도를 구하세요
        angleDifference = Quaternion.Angle(transform.rotation, targetRotation);

        if (useSlerp)
        {
            // 지수 감쇠: 매 프레임 남은 거리의 일정 비율만큼 회전
            // TODO 4: Slerp로 목표 회전을 향해 부드럽게 돌리고, 각도 차이로 진행률을 구하세요
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            slerpProgress = angleDifference / 180f; 
        }
        else
        {
            // 즉시 회전
            transform.rotation = targetRotation;
            slerpProgress = 1f;
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        string slerpMode = useSlerp ? "<color=#00FFFF>Slerp (부드러움)</color>" : "<color=yellow>Instant (즉시)</color>";

        if (target == null)
        {
            uiInfoText.text =
                $"[LookRotationDemo]\n"
                + $"<color=red>Target이 없습니다!</color>\n"
                + $"'Target' 태그가 있는 객체를 찾아주세요.";
        }
        else
        {
            uiInfoText.text =
                $"[LookRotationDemo]\n"
                + $"각도 차이: {angleDifference:F1}°\n"
                + $"회전 모드: {slerpMode}\n"
                + $"Slerp 진행률: {slerpProgress:F2}\n"
                + $"회전속도: {turnSpeed:F2}";
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (!Application.isPlaying || target == null)
            return;

        DrawLookRotationGizmos(transform.position, transform.forward, target.position);
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || target == null)
            return;

        DrawLookRotationGizmos(transform.position, transform.forward, target.position);
    }

    private void DrawLookRotationGizmos(Vector3 fromPos, Vector3 currentDir, Vector3 targetPos)
    {
        float rayLength = 3f;

        // 현재 방향 (녹색 화살표)
        VectorGizmoHelper.DrawArrow(fromPos, fromPos + currentDir * rayLength, colorCurrentDir, 0.2f, 20f);

        // 목표 방향 (빨간색 화살표)
        Vector3 targetDir = (targetPos - fromPos).normalized;
        VectorGizmoHelper.DrawArrow(fromPos, fromPos + targetDir * rayLength, colorTargetDir, 0.2f, 20f);

        // Target 위치 표시
        Gizmos.color = colorTargetDir;
        Gizmos.DrawSphere(targetPos, 0.15f);

        // 두 방향 사이의 호 그리기 (시각화)
        float angle = Vector3.Angle(currentDir, targetDir);
        if (angle > 1f)
        {
            Vector3 axis = Vector3.Cross(currentDir, targetDir).normalized;
            int steps = Mathf.Max(4, (int)(angle / 10f));

            Gizmos.color = new Color(1f, 1f, 0f, 0.6f);
            Vector3 prevPos = fromPos + currentDir * rayLength;
            for (int i = 1; i <= steps; i++)
            {
                float t = (float)i / steps;
                Quaternion rot = Quaternion.AngleAxis(angle * t, axis);
                Vector3 pos = fromPos + rot * (currentDir * rayLength);
                Gizmos.DrawLine(prevPos, pos);
                prevPos = pos;
            }
        }
    }
#endif
}
