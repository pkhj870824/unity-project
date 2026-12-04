// =============================================================================
// DiceHistogram.cs
// -----------------------------------------------------------------------------
// 목적: 주사위를 많이 굴릴수록 실제 비율이 이론 확률에 가까워지는 모습(큰 수의 법칙)과,
//       주사위 여러 개의 "합"은 균등하지 않다는 것(가중 분포)을 막대그래프로 보여준다.
// 사용법: 빈 GameObject에 부착, infoText(TMP_Text)·chart(BarChartUI) 연결.
//         키: Space 1회 / R 100회 / F 1만 회 / A 자동 굴리기 / C 초기화
//         Inspector의 diceCount를 1 → 2로 바꾸면 합의 분포(2~12)로 바뀐다.
// 씬: Ch05_Dice
// 수업 단계: 이론① — 균등 분포와 큰 수의 법칙 (15~20분), 이론② 도입 — 주사위 2개 합 (35~40분)
// =============================================================================

using TMPro;
using UnityEngine;

public class DiceHistogram : MonoBehaviour
{
    [Header("=== 주사위 설정 ===")]
    [Tooltip("한 번에 굴리는 주사위 개수 (결과 = 눈의 합)")]
    [Range(1, 3)]
    [SerializeField]
    private int diceCount = 1;

    [Tooltip("자동 굴리기 속도 (초당 횟수)")]
    [Range(1, 1000)]
    [SerializeField]
    private int autoRollsPerSecond = 30;

    [Tooltip("켜면 매 프레임 자동으로 굴린다 (A 키로도 전환)")]
    [SerializeField]
    private bool autoRoll;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text infoText;

    [Tooltip("이론 확률(흰 선)과 실제 비율(막대)을 비교하는 막대그래프")]
    [SerializeField]
    private BarChartUI chart;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private int totalRolls;

    [SerializeField]
    private int lastResult;

    [Tooltip("이론 확률과 실제 비율의 가장 큰 차이 (%p) — 많이 굴릴수록 0에 가까워짐")]
    [SerializeField]
    private float maxDifference;

    private int[] counts; // counts[i] = 합이 (diceCount + i)인 횟수
    private float[] theory; // theory[i] = 그 합의 이론 확률 (0~1)
    private int builtDiceCount;
    private float autoAccumulator;

    private void Start()
    {
        ResetStats();
    }

    private void Update()
    {
        // Inspector에서 주사위 개수를 바꾸면 처음부터 다시
        if (builtDiceCount != diceCount)
            ResetStats();

        if (Input.GetKeyDown(KeyCode.Space))
            Roll(1);
        if (Input.GetKeyDown(KeyCode.R))
            Roll(100);
        if (Input.GetKeyDown(KeyCode.F))
            Roll(10000);
        if (Input.GetKeyDown(KeyCode.A))
            autoRoll = !autoRoll;
        if (Input.GetKeyDown(KeyCode.C))
            ResetStats();

        if (autoRoll)
        {
            autoAccumulator += autoRollsPerSecond * Time.deltaTime;
            int n = Mathf.FloorToInt(autoAccumulator);
            if (n > 0)
            {
                autoAccumulator -= n;
                Roll(n);
            }
        }
    }

    // =========================================================================
    // 굴리기
    // =========================================================================

    /// <summary>
    /// 주사위 1개: Random.Range(1, 7) → 1~6 (int 버전은 최댓값 7 제외), 각 1/6 균등
    /// 주사위 n개: 눈을 모두 더한 값 (n ~ 6n)
    /// </summary>
    private void Roll(int times)
    {
        for (int t = 0; t < times; t++)
        {
            int sum = 0;
            for (int d = 0; d < diceCount; d++)
                sum += Random.Range(1, 7);

            lastResult = sum;
            counts[sum - diceCount]++;
            totalRolls++;
        }

        UpdateUI();
    }

    private void ResetStats()
    {
        builtDiceCount = diceCount;
        int faces = diceCount * 5 + 1; // 합이 나올 수 있는 가짓수 (n ~ 6n)
        counts = new int[faces];
        theory = BuildTheory(diceCount);
        totalRolls = 0;
        lastResult = 0;
        autoAccumulator = 0f;
        UpdateUI();
    }

    /// <summary>
    /// 주사위 n개 합의 이론 확률 = (그 합이 나오는 경우의 수) / 6ⁿ
    ///   1개: 1~6 각각 1/6 ≈ 16.7% → 평평한 "균등 분포"
    ///   2개: 합 7이 6/36 ≈ 16.7%로 가장 많고, 2와 12는 1/36 ≈ 2.8% → 가운데가 높은 산 모양
    ///   경우의 수는 주사위를 하나씩 더하며 센다 (합 s의 경우의 수 = 직전 합 s-1 … s-6 의 경우의 수 합)
    /// </summary>
    private static float[] BuildTheory(int dice)
    {
        long[] ways = { 1 }; // 주사위 0개: 합 0이 1가지
        for (int d = 0; d < dice; d++)
        {
            var next = new long[ways.Length + 6];
            for (int s = 0; s < ways.Length; s++)
            for (int face = 1; face <= 6; face++)
                next[s + face] += ways[s];
            ways = next;
        }

        // 합 dice ~ 6*dice 구간만 확률로 변환
        float total = Mathf.Pow(6f, dice);
        var result = new float[dice * 5 + 1];
        for (int i = 0; i < result.Length; i++)
            result[i] = ways[dice + i] / total;
        return result;
    }

    // =========================================================================
    // UI
    // =========================================================================

    private void UpdateUI()
    {
        int faces = counts.Length;
        var observed = new float[faces];
        var theoryPercent = new float[faces];
        var labels = new string[faces];
        float max = 0f;
        maxDifference = 0f;

        for (int i = 0; i < faces; i++)
        {
            observed[i] = totalRolls > 0 ? counts[i] * 100f / totalRolls : 0f;
            theoryPercent[i] = theory[i] * 100f;
            if (totalRolls > 0)
                maxDifference = Mathf.Max(maxDifference, Mathf.Abs(observed[i] - theoryPercent[i]));
            max = Mathf.Max(max, observed[i], theoryPercent[i]);
            labels[i] = $"{diceCount + i}\n{observed[i]:F1}%";
        }

        if (chart != null)
        {
            string what = diceCount == 1 ? "주사위 눈" : $"주사위 {diceCount}개의 합";
            chart.SetTitle($"{what} — 막대: 실제 비율({totalRolls}회) · 흰 선: 이론 확률");
            chart.SetData(observed, Mathf.Max(5f, max * 1.15f), new[] { new Color(0.4f, 0.75f, 1f) }, labels, theoryPercent);
        }

        if (infoText == null)
            return;

        string diffColor = maxDifference < 1f ? "green" : maxDifference < 5f ? "yellow" : "red";
        infoText.text =
            $"<b>[DiceHistogram] 큰 수의 법칙</b>\n"
            + $"주사위 {diceCount}개 · 굴린 횟수 <color=yellow>{totalRolls}</color>\n"
            + $"마지막 결과: {(lastResult > 0 ? lastResult.ToString() : "-")}\n"
            + $"이론과 최대 차이: <color={diffColor}>{(totalRolls > 0 ? $"{maxDifference:F1}%p" : "-")}</color>\n"
            + $"자동 굴리기: {(autoRoll ? "<color=green>켜짐</color>" : "꺼짐")}\n"
            + $"<size=80%><color=#AAAAAA>Space 1회 · R 100회 · F 1만 회 · A 자동 · C 초기화</color></size>";
    }

    // =========================================================================
    // Gizmos — Scene 뷰에도 같은 분포를 막대로 표시 (실제 = 채운 상자, 이론 = 선 상자)
    // =========================================================================

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled || counts == null || theory == null || counts.Length != theory.Length)
            return;

        const float width = 0.6f;
        const float heightScale = 20f; // 확률 1.0 = 높이 20
        Vector3 origin = transform.position - Vector3.right * (counts.Length - 1) * 0.5f;

        for (int i = 0; i < counts.Length; i++)
        {
            Vector3 basePos = origin + Vector3.right * i;
            float observedHeight = totalRolls > 0 ? counts[i] / (float)totalRolls * heightScale : 0f;
            float theoryHeight = theory[i] * heightScale;

            Gizmos.color = new Color(0.4f, 0.75f, 1f, 0.8f);
            Gizmos.DrawCube(basePos + Vector3.up * observedHeight * 0.5f, new Vector3(width, observedHeight, width));

            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(basePos + Vector3.up * theoryHeight * 0.5f, new Vector3(width, theoryHeight, width));

            VectorGizmoHelper.DrawLabel(basePos + Vector3.down * 0.3f, $"{diceCount + i}", Color.white);
        }
    }
#endif
}
