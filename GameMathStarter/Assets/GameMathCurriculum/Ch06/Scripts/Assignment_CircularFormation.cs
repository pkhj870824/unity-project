// =============================================================================
// Assignment_CircularFormation.cs
// -----------------------------------------------------------------------------
// 기본 과제: 리더 주위에 유닛을 원형으로 배치하고, 리더를 따라 이동·회전하는 진형
// 할 일: Update()의 for문 안 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: 유닛들이 초록 원 위에 같은 간격으로 놓이고 하늘색 화살표가 모두 바깥을 향하며,
//       Scene 뷰에서 리더를 옮기거나 Y축으로 돌리면 진형 전체가 함께 따라오면 성공.
//       ([ExecuteAlways]라 Play하지 않아도 에디터에서 바로 보인다)
// 씬: Ch06_Quaternion
// =============================================================================

using TMPro;
using UnityEngine;

[ExecuteAlways]
public class Assignment_CircularFormation : MonoBehaviour
{
    [Header("=== 진형 설정 ===")]
    [Tooltip("진형의 중심이 될 리더 오브젝트")]
    [SerializeField]
    private Transform leader;

    [Tooltip("원형으로 배치할 유닛들의 Transform 배열")]
    [SerializeField]
    private Transform[] units;

    [Tooltip("리더로부터 유닛까지의 거리 (원의 반지름)")]
    [SerializeField]
    [Range(1f, 10f)]
    private float formationRadius = 3f;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private int currentUnitCount;

    [SerializeField]
    private Vector3 leaderRotationEuler;

    private void Update()
    {
        if (leader == null || units == null || units.Length == 0)
        {
            UpdateUI();
            return;
        }

        currentUnitCount = units.Length;
        leaderRotationEuler = leader.rotation.eulerAngles;

        for (int i = 0; i < units.Length; i++)
        {
            if (units[i] == null)
                continue;

            // TODO 1: i번째 유닛의 배치 각도를 구하고, 리더의 위쪽 축 기준 회전 쿼터니언을 만든다.
            float angle = 360f / units.Length * i;
            Quaternion slotRotation = Quaternion.AngleAxis(angle, leader.up);

            // TODO 2: 리더의 앞 방향을 그 쿼터니언으로 돌려 오프셋을 구하고, 유닛 위치를 정한다.
            Vector3 offset = slotRotation * leader.forward * formationRadius;
            units[i].position = leader.position + offset;

            // TODO 3: 배치 회전과 리더 회전을 합성해 유닛이 원의 바깥쪽을 바라보게 한다.
            units[i].rotation = slotRotation * leader.rotation;

        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        string leaderInfo = leader != null ? leader.name : "없음";

        uiInfoText.text =
            $"[과제] 원형 진형 배치\n"
            + $"리더: {leaderInfo}\n"
            + $"유닛 수: {currentUnitCount}\n"
            + $"반지름: {formationRadius:F1}m\n"
            + $"리더 회전: ({leaderRotationEuler.x:F0}, {leaderRotationEuler.y:F0}, {leaderRotationEuler.z:F0})\n"
            + $"\n<color=yellow>리더를 이동/회전하여 진형 변화를 확인하세요!</color>";
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (leader == null || units == null)
            return;

        // 원형 궤도 표시 (리더 로컬 XZ 평면)
        Gizmos.color = new Color(0.3f, 1f, 0.3f, 0.3f);
        int segments = 32;
        for (int seg = 0; seg < segments; seg++)
        {
            float a1 = 360f / segments * seg;
            float a2 = 360f / segments * (seg + 1);
            Vector3 p1 = leader.position + Quaternion.AngleAxis(a1, leader.up) * leader.forward * formationRadius;
            Vector3 p2 = leader.position + Quaternion.AngleAxis(a2, leader.up) * leader.forward * formationRadius;
            Gizmos.DrawLine(p1, p2);
        }

        for (int i = 0; i < units.Length; i++)
        {
            if (units[i] == null)
                continue;

            // 리더 → 유닛 연결선
            Gizmos.color = new Color(0.3f, 1f, 0.3f, 0.5f);
            Gizmos.DrawLine(leader.position, units[i].position);

            // 유닛 위치 구
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(units[i].position, 0.15f);

            // 유닛 forward 방향
            VectorGizmoHelper.DrawArrow(
                units[i].position,
                units[i].position + units[i].forward * 0.8f,
                Color.cyan,
                0.1f,
                15f
            );
        }

        // 리더 위치 표시
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(leader.position, 0.25f);
    }
#endif
}
