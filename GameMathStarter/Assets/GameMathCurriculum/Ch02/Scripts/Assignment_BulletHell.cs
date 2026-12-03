// =============================================================================
// Assignment_BulletHell.cs
// -----------------------------------------------------------------------------
// 목적: 삼각함수를 이용한 다양한 탄막 패턴 생성 및 발사 (과제)
// 할 일: 방향 계산 메서드 3개의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: Pattern Type을 Circle / Spiral / Fan으로 바꿔 가며 Play — 원형으로 퍼짐,
//       회오리처럼 돌며 이어짐, forward 방향 부채꼴로 퍼지면 성공. 노란 Gizmo 선이 발사 방향이다.
// 사용법:
//   1. 씬에 빈 GameObject 생성 후 이 스크립트 부착
//   2. Bullet Prefab 할당
//   3. Inspector에서 Pattern Type 선택 후 Play
// 씬: Ch02_Assignment
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Assignment_BulletHell : MonoBehaviour
{
    // ─────────────────────────────────────────────────────────────────────
    // 패턴 타입 Enum
    // ─────────────────────────────────────────────────────────────────────
    public enum PatternType
    {
        Circle, // 원형 탄막
        Spiral, // 나선형 탄막
        Fan, // 부채꼴 탄막
    }

    // ─────────────────────────────────────────────────────────────────────
    // Inspector 설정
    // ─────────────────────────────────────────────────────────────────────
    [Header("=== 탄막 설정 ===")]
    [SerializeField]
    private GameObject bulletPrefab;

    [Tooltip("원형·부채꼴 한 번에 발사하는 탄막 개수 (8~36권장)")]
    [Range(8, 36)]
    [SerializeField]
    private int bulletCount = 16;

    [Tooltip("발사된 탄막 속도 (단위/초)")]
    [Range(1f, 20f)]
    [SerializeField]
    private float bulletSpeed = 10f;

    [Tooltip("원형·부채꼴 발사 간격 (초)")]
    [Range(0.1f, 2f)]
    [SerializeField]
    private float fireInterval = 0.5f;

    [Tooltip("총알이 사라지기까지의 시간 (초)")]
    [Range(1f, 10f)]
    [SerializeField]
    private float bulletLifetime = 3f;

    [Header("=== 패턴 선택 ===")]
    [SerializeField]
    private PatternType patternType = PatternType.Circle;

    [Header("=== 나선형 패턴 파라미터 ===")]
    [Tooltip("나선형 팔 개수 (한 번에 발사하는 탄막 수)")]
    [Range(1, 8)]
    [SerializeField]
    private int spiralArmCount = 3;

    [Tooltip("나선형 회전 속도 (라디안/초)")]
    [Range(0.5f, 5f)]
    [SerializeField]
    private float spiralTurnSpeed = 2f;

    [Tooltip("나선형 발사 간격 (초, 짧을수록 촘촘한 나선)")]
    [Range(0.05f, 0.3f)]
    [SerializeField]
    private float spiralFireInterval = 0.1f;

    [Header("=== 부채꼴 패턴 파라미터 ===")]
    [Tooltip("부채꼴 각도 범위 (도, 이 오브젝트의 forward 기준, 360까지)")]
    [Range(30f, 360f)]
    [SerializeField]
    private float fanAngle = 120f;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private TextMeshProUGUI debugUI;

    [SerializeField]
    private float fireTimer = 0f;

    // 발사한 총알 목록 — Destroy된 총알은 null이 되므로 매 프레임 정리해 활성 개수를 센다
    private readonly List<GameObject> activeBullets = new List<GameObject>();

    // ─────────────────────────────────────────────────────────────────────
    // 라이프사이클
    // ─────────────────────────────────────────────────────────────────────
    private void Start()
    {
        fireTimer = 0f;
    }

    private void Update()
    {
        // 발사 타이머 감소
        fireTimer -= Time.deltaTime;

        // 타이머가 0 이하면 탄막 발사
        if (fireTimer <= 0f)
        {
            FireBulletPattern();
            fireTimer = (patternType == PatternType.Spiral) ? spiralFireInterval : fireInterval;
        }

        // 수명이 다해 파괴된 총알 정리
        activeBullets.RemoveAll(bullet => bullet == null);

        // UI 업데이트
        UpdateDebugUI();
    }

    // ─────────────────────────────────────────────────────────────────────
    // 탄막 발사 메서드
    // ─────────────────────────────────────────────────────────────────────
    private void FireBulletPattern()
    {
        if (bulletPrefab == null)
        {
            Debug.LogWarning("[BulletHell] bulletPrefab이 할당되지 않았습니다!");
            return;
        }

        // 나선형은 팔 개수만큼, 나머지는 bulletCount만큼 일제 발사
        int fireCount = (patternType == PatternType.Spiral) ? spiralArmCount : bulletCount;

        for (int i = 0; i < fireCount; i++)
        {
            // 패턴 타입에 따라 방향 계산
            Vector3 direction = patternType switch
            {
                PatternType.Circle => CalculateCircleDirection(i, bulletCount),
                PatternType.Spiral => CalculateSpiralDirection(i, spiralArmCount),
                PatternType.Fan => CalculateFanDirection(i, bulletCount),
                _ => Vector3.forward,
            };

            // 탄막 생성 및 속도 설정
            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = direction * bulletSpeed;
            }

            // 수명이 지나면 자동 삭제 — 없으면 총알이 끝없이 쌓인다
            Destroy(bullet, bulletLifetime);
            activeBullets.Add(bullet);
        }
    }

    private Vector3 CalculateCircleDirection(int index, int total)
    {
        // TODO 1: 원형 탄막 — 360도를 total개로 균등분할한 index번째 방향 (XZ 평면)
        //   힌트: 각도(도) = 360f / total * index → Mathf.Deg2Rad를 곱해 라디안으로
        //   힌트: 방향 = new Vector3(Mathf.Cos(라디안), 0, Mathf.Sin(라디안))
        float degree = 360f / total * index * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Cos(degree), 0, Mathf.Sin(degree));
        return direction;
    }

    private Vector3 CalculateSpiralDirection(int index, int total)
    {
        // TODO 2: 나선형 탄막 — 원형처럼 팔(total개)을 균등분할하고, 전체를 Time.time * spiralTurnSpeed 만큼 회전
        //   힌트: 기준 각도(라디안) = Time.time * spiralTurnSpeed  (spiralTurnSpeed는 이미 rad/s)
        //   힌트: 팔 간격(라디안) = 2f * Mathf.PI / total * index → 둘을 더한 각도로 TODO 1처럼 cos/sin
        float degree = Time.time * spiralTurnSpeed;
        float interver = 2f * Mathf.PI / total * index;
        Vector3 direction = new Vector3(Mathf.Cos(degree + interver), 0, Mathf.Sin(degree + interver));
        return direction;
    }

    private Vector3 CalculateFanDirection(int index, int total)
    {
        // TODO 3: 부채꼴 탄막 — transform.forward를 중심으로 fanAngle 범위에 total개 균등 분배
        //         (fanAngle이 360이면 첫 발과 마지막 발이 겹치지 않게)
        //   힌트: 중심 각도(도) = Mathf.Atan2(transform.forward.z, transform.forward.x) * Mathf.Rad2Deg
        //   힌트: 간격 = fanAngle / (total - 1), 단 fanAngle >= 360이면 fanAngle / total
        //   힌트: index번째 각도 = 중심 - fanAngle / 2 + 간격 * index → 라디안으로 바꿔 cos/sin
        float degree = Mathf.Atan2(transform.forward.z, transform.forward.x) * Mathf.Rad2Deg;
        float interver = fanAngle / (total - 1);
        if (fanAngle >= 360)
        {
            interver = fanAngle / total;
        }
        float indexdegree = degree - fanAngle / 2 + interver * index;
        float radian = indexdegree * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Cos(radian), 0, Mathf.Sin(radian));
        return direction;
    }

    // ─────────────────────────────────────────────────────────────────────
    // UI 업데이트
    // ─────────────────────────────────────────────────────────────────────
    private void UpdateDebugUI()
    {
        if (debugUI == null)
            return;

        debugUI.text =
            $"<b>[BulletHell]</b>\n"
            + $"패턴: <color=yellow>{patternType}</color>\n"
            + $"활성 총알: {activeBullets.Count}개 (수명 {bulletLifetime:F1}s)\n"
            + $"발사속도: {bulletSpeed:F1} u/s\n"
            + $"다음 발사: {Mathf.Max(fireTimer, 0f):F2}s";

        if (patternType == PatternType.Spiral)
            debugUI.text +=
                $"\n나선팔: {spiralArmCount}개 | 회전: {spiralTurnSpeed:F2} rad/s | 간격: {spiralFireInterval:F2}s";
        else if (patternType == PatternType.Fan)
            debugUI.text += $"\n탄막개수: {bulletCount} | 부채꼴각도: {fanAngle:F0}°";
        else
            debugUI.text += $"\n탄막개수: {bulletCount}";
    }

    // ─────────────────────────────────────────────────────────────────────
    // Gizmos 시각화
    // ─────────────────────────────────────────────────────────────────────
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        Gizmos.color = new Color(1f, 1f, 0f, 0.6f);
        float previewRadius = 3f;

        // 나선형은 현재 시간 기준 팔 방향 (플레이 모드에서 회전)
        int gizmoCount = (patternType == PatternType.Spiral) ? spiralArmCount : bulletCount;

        for (int i = 0; i < gizmoCount; i++)
        {
            Vector3 direction = patternType switch
            {
                PatternType.Circle => CalculateCircleDirection(i, bulletCount),
                PatternType.Spiral => CalculateSpiralDirection(i, spiralArmCount),
                PatternType.Fan => CalculateFanDirection(i, bulletCount),
                _ => Vector3.forward,
            };

            Vector3 endPos = transform.position + direction * previewRadius;
            Gizmos.DrawLine(transform.position, endPos);
            Gizmos.DrawSphere(endPos, 0.15f);
        }
    }
#endif
}
