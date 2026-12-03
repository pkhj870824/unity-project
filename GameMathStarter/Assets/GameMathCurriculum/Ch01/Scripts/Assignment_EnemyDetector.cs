// =============================================================================
// Assignment_EnemyDetector.cs
// -----------------------------------------------------------------------------
// 기본 과제: 시야각과 거리 기반으로 적을 탐지하는 시스템
// 할 일: IsDetected()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: 시야각(노란 부채꼴) 안 + 감지 거리 안의 적만 초록색으로 바뀌면 성공.
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

/// <summary>
/// [기본 과제] 적 감지 시스템 — 시야각 + 거리 기반 탐지
/// </summary>
public class Assignment_EnemyDetector : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 감지 설정 ===")]
    [Tooltip("시야각 (전체 각도)")]
    [Range(10f, 360f)]
    [SerializeField]
    private float detectionFOV = 120f;

    [Tooltip("감지 거리")]
    [Range(1f, 30f)]
    [SerializeField]
    private float detectionRange = 10f;

    [Header("=== UI 연결 ===")]
    [Tooltip("정보 표시용 TMP_Text (Canvas 하위에 배치)")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [Tooltip("현재 탐지된 적의 수")]
    [SerializeField]
    private int detectedCount = 0;

    // 탐지된 적 리스트
    private List<Transform> detectedEnemies = new List<Transform>();

    // 씬의 모든 적과 그 Renderer (Start에서 한 번만 찾아 둔다)
    private GameObject[] allEnemies;
    private Renderer[] enemyRenderers;

    // 적마다 직전 프레임의 탐지 상태 — 상태가 바뀔 때만 색을 칠하기 위해 기억한다
    private bool[] wasDetected;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemyRenderers = new Renderer[allEnemies.Length];
        wasDetected = new bool[allEnemies.Length];

        for (int i = 0; i < allEnemies.Length; i++)
        {
            enemyRenderers[i] = allEnemies[i].GetComponent<Renderer>();
            SetEnemyColor(i, false); // 처음에는 모두 미탐지(빨강)
        }

        Debug.Log($"[EnemyDetector] 씬에서 {allEnemies.Length}개의 적을 발견했습니다.");
    }

    // =========================================================================
    // 매 프레임 탐지 갱신
    // =========================================================================

    private void Update()
    {
        detectedEnemies.Clear();

        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i] == null)
                continue;

            Transform enemy = allEnemies[i].transform;
            bool detected = IsDetected(enemy);

            if (detected)
            {
                detectedEnemies.Add(enemy);
            }

            // 탐지 상태가 바뀐 적만 색을 바꾼다 (매 프레임 머티리얼을 건드리지 않음)
            if (detected != wasDetected[i])
            {
                wasDetected[i] = detected;
                SetEnemyColor(i, detected);
            }
        }

        detectedCount = detectedEnemies.Count;
        UpdateUI();
    }

    /// <summary>
    /// 탐지 상태에 따라 적의 색을 칠합니다. (탐지: 초록 / 미탐지: 빨강)
    /// </summary>
    private void SetEnemyColor(int index, bool detected)
    {
        Renderer renderer = enemyRenderers[index];
        if (renderer == null)
            return;

        renderer.material.color = detected ? Color.green : Color.red;
    }

    /// <summary>
    /// 대상이 탐지 조건(시야각 + 거리)을 만족하는지 판별합니다.
    /// </summary>
    private bool IsDetected(Transform enemy)
    {
        // TODO 1: 플레이어에서 적까지의 방향 벡터를 구한다.
        //   힌트: 방향 = 도착점 - 출발점 → enemy.position - transform.position
        Vector3 direction = enemy.position - transform.position;
        // TODO 2: 거리를 구하고, detectionRange보다 멀면 false를 반환한다.
        //   힌트: 벡터의 길이 = .magnitude
        float distance = direction.magnitude;

        if (distance > detectionRange)
            return false;

        // TODO 3: 내적으로 시야각 안에 있는지 판정해 결과를 반환한다.
        //   힌트: Vector3.Dot(transform.forward, 방향.normalized) → 두 방향 사이 각도의 cos 값
        //   힌트: 시야각 절반의 cos = Mathf.Cos(detectionFOV * 0.5f * Mathf.Deg2Rad)
        //   힌트: 내적 값 >= 시야각 절반의 cos 이면 시야 안
        float dotcos = Vector3.Dot(transform.forward, direction.normalized);
        float halfFoWCos = Mathf.Cos(detectionFOV * 0.5f * Mathf.Deg2Rad);
        if(dotcos >= halfFoWCos)
        {
            return true;
        }
        return false;
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        Vector3 origin = transform.position;

        VectorGizmoHelper.DrawFOV(
            origin,
            transform.forward,
            detectionFOV * 0.5f,
            detectionRange,
            new Color(1f, 1f, 0f, 0.3f)
        );

        VectorGizmoHelper.DrawCircleXZ(origin, detectionRange, new Color(1f, 1f, 1f, 0.2f));

        foreach (Transform enemy in detectedEnemies)
        {
            if (enemy != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(origin, enemy.position);
            }
        }
    }

    // =========================================================================
    // UI 표시 (UGUI)
    // =========================================================================

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        uiInfoText.text =
            $"[과제] 적 감지 시스템\n"
            + $"탐지된 적: {detectedCount}마리\n"
            + $"FOV: {detectionFOV}° / 거리: {detectionRange}";
    }
}
