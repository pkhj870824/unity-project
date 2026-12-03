// =============================================================================
// Assignment_DirectionAlert.cs
// -----------------------------------------------------------------------------
// 심화 과제: 내적·외적으로 적이 접근하는 방향(전방/후방/좌측/우측 4방향)을 판별
// 할 일: GetDirection()의 TODO 1~4를 채운다. 나머지 코드는 완성되어 있다.
// 확인: 적 위 라벨과 UI가 플레이어 기준 전방·후방·좌측·우측으로 맞게 표시되면 성공.
// =============================================================================

using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// [심화 과제] 방향 알림 시스템 — 내적·외적으로 적 접근 방향 판별 (4방향)
/// </summary>
public class Assignment_DirectionAlert : MonoBehaviour
{
    // =========================================================================
    // 방향 열거형
    // =========================================================================

    public enum Direction
    {
        None,
        Front,
        Back,
        Left,
        Right,
    }

    [System.Serializable]
    public struct EnemyInfo
    {
        public Transform transform;
        public Direction direction;
        public float distance;
    }

    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 감지 설정 ===")]
    [Tooltip("적 감지 반경")]
    [Range(1f, 30f)]
    [SerializeField]
    private float alertRange = 15f;

    [Header("=== 판별 임계값 ===")]
    [Tooltip("좌우 판별 민감도 (낮을수록 민감)")]
    [Range(0.05f, 0.5f)]
    [SerializeField]
    private float sideThreshold = 0.3f;

    [Header("=== UI 연결 ===")]
    [Tooltip("정보 표시용 TMP_Text (Canvas 하위에 배치)")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private List<EnemyInfo> nearbyEnemies = new List<EnemyInfo>();

    private GameObject[] allEnemies;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
    }

    // =========================================================================
    // 매 프레임 방향 판별
    // =========================================================================

    private void Update()
    {
        nearbyEnemies.Clear();

        foreach (GameObject enemyObj in allEnemies)
        {
            if (enemyObj == null)
                continue;

            Transform enemy = enemyObj.transform;
            float distance = Vector3.Distance(transform.position, enemy.position);

            if (distance > alertRange)
                continue;

            Direction dir = GetDirection(enemy);

            nearbyEnemies.Add(
                new EnemyInfo
                {
                    transform = enemy,
                    direction = dir,
                    distance = distance,
                }
            );
        }

        UpdateUI();
    }

    /// <summary>
    /// 외적과 내적을 조합하여 적의 상대 방향(전방/후방/좌측/우측)을 판별합니다.
    /// </summary>
    private Direction GetDirection(Transform enemy)
    {
        // TODO 1: 플레이어에서 적까지의 방향 벡터를 구하고 높이(y)는 0으로 만든다.
        //   힌트: enemy.position - transform.position, 그 뒤 dirToEnemy.y = 0f
        //   힌트: 방향 벡터가 Vector3.zero면 Direction.None을 반환
        Vector3 dirToEnemy = enemy.position - transform.position;
        dirToEnemy.y = 0f;

        if (dirToEnemy == Vector3.zero)
            return Direction.None;

        // TODO 2: 외적으로 좌우를 판별한다.
        //   힌트: Vector3.Cross(transform.forward, 방향.normalized)
        //   힌트: 결과의 y > 0 → 오른쪽, y < 0 → 왼쪽 (Unity 왼손 좌표계)
            float outRL = Vector3.Cross(transform.forward, dirToEnemy.normalized).y;
        // TODO 3: 내적으로 앞뒤를 판별한다.
        //   힌트: Vector3.Dot(transform.forward, 방향.normalized)
        //   힌트: 결과 > 0 → 앞쪽, < 0 → 뒤쪽

            float inFB = Vector3.Dot(transform.forward, dirToEnemy.normalized);
        // TODO 4: 두 값으로 4방향 중 하나를 고른다.
        //   힌트: |외적.y| > sideThreshold 이면 좌/우가 뚜렷함 → Right 또는 Left
        //   힌트: 그렇지 않으면 거의 정면/정후방 → Front 또는 Back
        //   힌트: 절댓값은 Mathf.Abs()
        if (Mathf.Abs(outRL) > sideThreshold)
        {
            return outRL > 0 ? Direction.Right : Direction.Left;
        }
        else
        {
            return inFB > 0 ? Direction.Front : Direction.Back;
        }
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        Vector3 origin = transform.position;

        VectorGizmoHelper.DrawCircleXZ(origin, alertRange, Color.yellow);
        VectorGizmoHelper.DrawArrow(origin, origin + transform.forward * 3f, Color.cyan, 0.3f);

        // 좌/우/전/후 방향 가이드 표시
        VectorGizmoHelper.DrawArrow(origin, origin + transform.right * 2f, new Color(0f, 1f, 1f, 0.3f), 0.2f);
        VectorGizmoHelper.DrawArrow(origin, origin - transform.right * 2f, new Color(1f, 0.5f, 0f, 0.3f), 0.2f);

        foreach (EnemyInfo info in nearbyEnemies)
        {
            if (info.transform == null)
                continue;

            Color dirColor = GetDirectionColor(info.direction);
            Gizmos.color = dirColor;
            Gizmos.DrawLine(origin, info.transform.position);
            Gizmos.DrawWireSphere(info.transform.position, 0.5f);

#if UNITY_EDITOR
            VectorGizmoHelper.DrawLabel(
                info.transform.position + Vector3.up * 1.5f,
                GetDirectionText(info.direction),
                dirColor
            );
#endif
        }
    }

    // =========================================================================
    // UI 표시 (UGUI)
    // =========================================================================

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine($"[과제] 방향 알림 시스템 — 범위 내 적: {nearbyEnemies.Count}");

        foreach (EnemyInfo info in nearbyEnemies)
        {
            sb.AppendLine(GetAlertText(info));
        }

        uiInfoText.text = sb.ToString();
    }

    // =========================================================================
    // 유틸리티 메서드
    // =========================================================================

    private Color GetDirectionColor(Direction dir)
    {
        switch (dir)
        {
            case Direction.Front:
                return Color.green;
            case Direction.Back:
                return Color.red;
            case Direction.Left:
                return new Color(1f, 0.5f, 0f);
            case Direction.Right:
                return Color.cyan;
            default:
                return Color.gray;
        }
    }

    private string GetDirectionText(Direction dir)
    {
        switch (dir)
        {
            case Direction.Front:
                return "전방";
            case Direction.Back:
                return "후방";
            case Direction.Left:
                return "좌측";
            case Direction.Right:
                return "우측";
            default:
                return "???";
        }
    }

    private string GetAlertText(EnemyInfo info)
    {
        string dirText = GetDirectionText(info.direction);
        string colorTag;
        switch (info.direction)
        {
            case Direction.Front:
                colorTag = "green";
                break;
            case Direction.Back:
                colorTag = "red";
                break;
            case Direction.Left:
                colorTag = "orange";
                break;
            case Direction.Right:
                colorTag = "#00FFFF";
                break;
            default:
                colorTag = "#A0A0A0";
                break;
        }
        return $"  <color={colorTag}>▶ {dirText}에서 적 접근! (거리: {info.distance:F1})</color>";
    }
}
