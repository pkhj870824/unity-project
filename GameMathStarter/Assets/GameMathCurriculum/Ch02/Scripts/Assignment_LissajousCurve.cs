// =============================================================================
// Assignment_LissajousCurve.cs
// -----------------------------------------------------------------------------
// 심화 과제: 리사주(Lissajous) 곡선을 따라 오브젝트 이동
// 할 일: CalculateLissajousPosition()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: Play하면 구가 노란 미리보기 곡선을 따라 움직이고, Inspector에서 주파수·위상을
//       바꾸면 UI의 '모양'과 실제 궤적이 함께 바뀌면 성공.
// 씬: Ch02_Assignment
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Assignment_LissajousCurve : MonoBehaviour
{
    // ─────────────────────────────────────────────────────────────────────
    // Inspector 설정
    // ─────────────────────────────────────────────────────────────────────
    [Header("=== 리사주 곡선 파라미터 ===")]
    [Tooltip("X축 진폭")]
    [Range(0.5f, 5f)]
    [SerializeField]
    private float amplitudeX = 2f;

    [Tooltip("Z축 진폭")]
    [Range(0.5f, 5f)]
    [SerializeField]
    private float amplitudeZ = 2f;

    [Tooltip("X축 주파수")]
    [Range(0.1f, 3f)]
    [SerializeField]
    private float frequencyX = 1f;

    [Tooltip("Z축 주파수")]
    [Range(0.1f, 3f)]
    [SerializeField]
    private float frequencyZ = 2f;

    [Tooltip("X축 위상 (도, 0~360)")]
    [Range(0f, 360f)]
    [SerializeField]
    private float phaseX = 0f;

    [Tooltip("Z축 위상 (도, 0~360)")]
    [Range(0f, 360f)]
    [SerializeField]
    private float phaseZ = 0f;

    [Tooltip("자취 길이 (이전 위치 개수)")]
    [Range(10, 200)]
    [SerializeField]
    private int trailLength = 50;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private TextMeshProUGUI debugUI;

    [SerializeField]
    private Vector3 initialPosition;

    [SerializeField]
    private Vector3 currentPosition;

    // ─────────────────────────────────────────────────────────────────────
    // 내부 변수
    // ─────────────────────────────────────────────────────────────────────
    private Queue<Vector3> positionTrail;

    // ─────────────────────────────────────────────────────────────────────
    // 라이프사이클
    // ─────────────────────────────────────────────────────────────────────
    private void Start()
    {
        // 초기 위치 저장
        initialPosition = transform.position;
        positionTrail = new Queue<Vector3>();
    }

    private void Update()
    {
        // 리사주 곡선 위치 계산
        currentPosition = CalculateLissajousPosition(Time.time);

        // 위치 업데이트
        transform.position = currentPosition;

        // 자취 추가
        positionTrail.Enqueue(currentPosition);
        if (positionTrail.Count > trailLength)
            positionTrail.Dequeue();

        // UI 업데이트
        UpdateDebugUI();
    }

    // ─────────────────────────────────────────────────────────────────────
    // 리사주 곡선 위치 계산
    // ─────────────────────────────────────────────────────────────────────
    // 리사주 곡선(Lissajous Curve) 매개변수 방정식:
    //   x(t) = Ax * sin(2π * fx * t + φx)
    //   z(t) = Az * sin(2π * fz * t + φz)
    //
    // 주파수 비(fx:fz)와 위상 차가 모양을 정한다 (Ax = Az, φx = 0 기준):
    // - 1:1, φz = 0°   → 대각선 직선 (같은 선을 왕복)
    // - 1:1, φz = 45°  → 기울어진 타원
    // - 1:1, φz = 90°  → 원 (진폭이 다르면 타원)
    // - 1:2, φz = 0°   → 옆으로 누운 8자 (∞)
    // - 1:2, φz = 90°  → 포물선 (∩ 모양을 왕복)
    // - 1:3, φz = 0°   → S자 곡선 (왕복)
    // - 1:3, φz = 90°  → 봉우리 3개
    // - 2:3, φz = 0°   → 매듭 (프레첼) 모양
    private Vector3 CalculateLissajousPosition(float time)
    {
        // TODO 1: X 좌표를 계산한다.
        //   힌트: x = Ax × sin(2π × fx × t + φx)  →  amplitudeX, frequencyX, phaseX, time
        //   힌트: phaseX는 도(degree) — Mathf.Deg2Rad를 곱해 라디안으로 바꾼 뒤 Mathf.Sin에 넣는다
        //   힌트: 2π는 2f * Mathf.PI
        float x = amplitudeX * Mathf.Sin(2f * Mathf.PI * frequencyX * time + phaseX * Mathf.Deg2Rad);
        // TODO 2: Z 좌표를 계산한다.
        //   힌트: z = Az × sin(2π × fz × t + φz)  →  TODO 1과 같은 방법으로 Z축 값 사용
        float z = amplitudeZ * Mathf.Sin(2f * Mathf.PI * frequencyZ * time + phaseZ * Mathf.Deg2Rad);

        // TODO 3: initialPosition에 X, Z 값을 더한 위치를 반환한다.
        //   힌트: new Vector3(initialPosition.x + x, initialPosition.y, initialPosition.z + z)
        return new Vector3(initialPosition.x + x, initialPosition.y, initialPosition.z + z);
    }

    // ─────────────────────────────────────────────────────────────────────
    // UI 업데이트
    // ─────────────────────────────────────────────────────────────────────
    private void UpdateDebugUI()
    {
        if (debugUI == null)
            return;

        debugUI.text =
            $"<b>[LissajousCurve]</b>\n"
            + $"시간: {Time.time:F2}s\n"
            + $"위치: ({currentPosition.x:F2}, {currentPosition.z:F2})\n"
            + $"주파수 fx:fz = <color=#00FFFF>{frequencyX:F1} : {frequencyZ:F1}</color>\n"
            + $"위상 φx, φz = {phaseX:F0}°, {phaseZ:F0}°\n"
            + $"모양: <color=green>{PatternName()}</color>\n"
            + $"자취: {positionTrail.Count}/{trailLength}";
    }

    // ─────────────────────────────────────────────────────────────────────
    // 패턴 이름 추론 (주파수 비 + 위상 차)
    // ─────────────────────────────────────────────────────────────────────
    // 주파수 비를 가장 가까운 정수 비 a:b (1~4)로 맞춘 뒤,
    // 위상 차 δ = b·φx − a·φz 로 모양을 고른다.
    //   (시작 시간을 바꿔도 δ는 그대로이므로 δ가 모양을 정한다)
    // δ ≈ 0°(180°)와 δ ≈ 90°가 대표 모양이고, 그 사이 값은 둘의 중간 모양이다.
    private string PatternName()
    {
        if (!TryGetIntegerRatio(out int a, out int b))
            return "복합 패턴 (정수 비가 아니면 곡선이 닫히지 않음)";

        float delta = Mathf.Repeat(b * phaseX - a * phaseZ, 180f); // 0~180
        bool delta0 = delta < 5f || delta > 175f; // δ ≈ 0° 또는 180°
        bool delta90 = Mathf.Abs(delta - 90f) < 5f; // δ ≈ 90°

        if (a == 1 && b == 1)
        {
            if (delta0)
                return "대각선 직선";
            if (delta90 && Mathf.Abs(amplitudeX - amplitudeZ) < 0.05f)
                return "원";
            return "타원";
        }

        if (a * b == 2) // 1:2 또는 2:1
            return delta0 ? "8자"
                : delta90 ? "포물선"
                : "8자와 포물선의 중간";

        if (a * b == 3) // 1:3 또는 3:1
            return delta0 ? "S자 곡선"
                : delta90 ? "봉우리 3개"
                : "S자와 봉우리 3개의 중간";

        if (a * b == 6) // 2:3 또는 3:2
            return "매듭(프레첼) 모양";

        return $"복합 패턴 ({a}:{b})";
    }

    // fx:fz를 1~4 범위의 정수 비 a:b로 맞춘다 (슬라이더 오차 허용)
    private bool TryGetIntegerRatio(out int a, out int b)
    {
        for (a = 1; a <= 4; a++)
        {
            for (b = 1; b <= 4; b++)
            {
                if (Gcd(a, b) != 1)
                    continue;
                if (Mathf.Abs(frequencyX * b - frequencyZ * a) < 0.02f * Mathf.Max(a, b))
                    return true;
            }
        }

        a = b = 0;
        return false;
    }

    private static int Gcd(int x, int y) => y == 0 ? x : Gcd(y, x % y);

    // ─────────────────────────────────────────────────────────────────────
    // Gizmos 시각화 (곡선 미리보기 + 자취)
    // ─────────────────────────────────────────────────────────────────────
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        // 현재까지의 자취 표시
        if (positionTrail != null && positionTrail.Count > 1)
        {
            Gizmos.color = new Color(0f, 1f, 1f, 0.4f);
            List<Vector3> trail = new List<Vector3>(positionTrail);

            for (int i = 0; i < trail.Count - 1; i++)
            {
                Gizmos.DrawLine(trail[i], trail[i + 1]);
            }
        }

        // 곡선 전체 미리보기 — 한 주기 동안의 경로
        // 정수 비 a:b면 한 주기 = a / fx 초, 아니면 곡선이 닫히지 않으므로 5초만 그린다
        float period = TryGetIntegerRatio(out int a, out int b) ? a / frequencyX : 5f;
        int segments = Mathf.Clamp(Mathf.CeilToInt(period * Mathf.Max(frequencyX, frequencyZ) * 40f), 100, 1000);

        // 정지 중에는 initialPosition이 아직 저장되지 않았으므로 현재 위치를 중심으로 옮겨 그린다
        Vector3 center = Application.isPlaying ? initialPosition : transform.position;
        Vector3 shift = center - initialPosition;

        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Vector3 prevPos = CalculateLissajousPosition(0f) + shift;
        for (int i = 1; i <= segments; i++)
        {
            float t = period * i / segments;
            Vector3 nextPos = CalculateLissajousPosition(t) + shift;
            Gizmos.DrawLine(prevPos, nextPos);
            prevPos = nextPos;
        }
    }
#endif
}
