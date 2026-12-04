// =============================================================================
// Assignment_GachaSimulator.cs
// -----------------------------------------------------------------------------
// 과제 2 (심화): 소프트/하드 천장(Pity)이 있는 뽑기 시뮬레이터
// 할 일: GetRate()의 TODO 1~3(천장 확률)과 ExecutePull()의 TODO 4~5(판정·카운터)를 채운다.
//        나머지 코드(기댓값·기록·UI·그래프)는 완성되어 있다.
// 확인: 왼쪽 아래 확률 그래프가 파랑(0.6%) → 주황(상승) → 빨강(100%) 모양이 되고, T를 누르면 90번 안에 ★이 나온다.
//       F(1만 회) 뒤 '시뮬레이션 평균'이 '이론 기댓값'(약 55.6회)과 비슷하면 성공.
// 사용법: GachaManager에 부착, statusText·historyText·rateChart·pityChart(BarChartUI) 연결.
//         키: Space 1회 / R 10회 / T SSR 나올 때까지 / F 1만 회 / C 기록 초기화
// 씬: Ch05_Gacha
// 수업 단계: 이론③ + 심화 과제 — 천장 시스템 (70~85분)
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Assignment_GachaSimulator : MonoBehaviour
{
    [Header("=== 뽑기 파라미터 ===")]
    [Tooltip("기본 SSR 확률 (0.006 = 0.6%)")]
    [SerializeField]
    [Range(0.001f, 0.1f)]
    private float baseRate = 0.006f;

    [Tooltip("연속 실패가 이 횟수에 도달하면 다음 뽑기부터 확률 상승 (소프트 천장)")]
    [SerializeField]
    [Range(1, 88)]
    private int softPityStart = 61;

    [Tooltip("이 횟수째 뽑기는 100% SSR (하드 천장)")]
    [SerializeField]
    [Range(2, 90)]
    private int hardPity = 90;

    [Header("=== UI 참조 ===")]
    [Tooltip("통계·기대값·키 안내")]
    [SerializeField]
    private TMP_Text statusText;

    [Tooltip("최근 뽑기 기록")]
    [SerializeField]
    private TMP_Text historyText;

    [Tooltip("천장 확률 곡선: n번째 뽑기의 SSR 확률 (현재 위치 강조)")]
    [SerializeField]
    private BarChartUI rateChart;

    [Tooltip("SSR까지 걸린 횟수 분포 (히스토그램)")]
    [SerializeField]
    private BarChartUI pityChart;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private int totalPulls;

    [SerializeField]
    private int totalSSRs;

    [Tooltip("지금까지 연속 실패 횟수 (SSR이 나오면 0)")]
    [SerializeField]
    private int currentPityCount;

    [Tooltip("마지막 뽑기에 적용된 확률")]
    [SerializeField]
    private float lastRate;

    private readonly List<bool> pullHistory = new List<bool>();
    private readonly List<int> ssrPityList = new List<int>(); // SSR마다 "몇 번째 뽑기에 나왔나"
    private const int MAX_HISTORY = 30;
    private const int HISTOGRAM_BIN = 10;

    private void OnValidate()
    {
        // 소프트 천장은 하드 천장보다 앞이어야 한다
        hardPity = Mathf.Max(hardPity, softPityStart + 2);
    }

    private void Start()
    {
        ResetStats();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            PullMany(1);
        if (Input.GetKeyDown(KeyCode.R))
            PullMany(10);
        if (Input.GetKeyDown(KeyCode.T))
            PullUntilSSR();
        if (Input.GetKeyDown(KeyCode.F))
            PullMany(10000);
        if (Input.GetKeyDown(KeyCode.C))
            ResetStats();
    }

    // =========================================================================
    // 핵심: 천장 확률과 1회 뽑기 (과제)
    // =========================================================================

    /// <summary>
    /// 연속 실패 pity번 뒤의 다음 뽑기 SSR 확률. (이번 뽑기 = pity + 1 번째)
    ///   하드 천장:  pity ≥ hardPity - 1            → 1 (hardPity번째 뽑기는 확정)
    ///   기본 구간:  pity < softPityStart             → baseRate
    ///   소프트 구간: 그 사이                        → 선형 증가
    ///       한 번에 오르는 양 step = (1 - baseRate) / (hardPity - softPityStart)
    ///       rate = baseRate + (pity - softPityStart + 1) × step
    ///   예: baseRate 0.006, softPityStart 61, hardPity 90
    ///       step = 0.994 / 29 ≈ 0.0343 (3.43%p씩 상승)
    ///       pity 61(62번째) → 4.0%,  pity 75(76번째) → 52.0%,  pity 89(90번째) → 100%
    /// </summary>
    private float GetRate(int pity)
    {
        // TODO 1: 하드 천장 — pity가 hardPity - 1 이상이면 1f(100%)를 반환한다.
        if (pity >= hardPity - 1)
            return 1f;
        // TODO 2: 기본 구간 — pity가 softPityStart보다 작으면 baseRate를 반환한다.
        if (pity < softPityStart)
            return baseRate;
        // TODO 3: 소프트 구간 — 한 번에 오르는 양 step을 구해, 선형으로 올린 확률을 반환한다.
        
        float step = (1 - baseRate) / (hardPity - softPityStart);
        float rate = baseRate + (pity - softPityStart + 1) * step;
        return rate;
    }

    /// <summary>
    /// 1회 뽑기. SSR이면 true.
    ///   판정: Random.value < rate 이면 성공 (Random.value는 0~1 균등 → rate 비율만큼 성공)
    ///   성공: "몇 번째에 나왔는지"(pity + 1)를 기록하고 pity = 0
    ///   실패: pity + 1
    /// </summary>
    private bool ExecutePull()
    {
        bool isSSR = false;

        // TODO 4: 현재 천장 카운트의 확률을 lastRate에 저장하고, 그 확률로 SSR인지 판정해 isSSR에 저장한다.
        lastRate = GetRate(currentPityCount);
        isSSR = Random.value < lastRate;

        // TODO 5: SSR이면 몇 번째에 나왔는지 기록하고 카운터를 0으로, 아니면 카운터를 1 올린다.
        if(isSSR)
        {
            ssrPityList.Add(currentPityCount + 1);
            currentPityCount = 0;
            totalSSRs++;
        }
        else
        {
            currentPityCount++;
        }

        totalPulls++;
        pullHistory.Insert(0, isSSR);
        if (pullHistory.Count > MAX_HISTORY)
            pullHistory.RemoveAt(pullHistory.Count - 1);

        return isSSR;
    }

    // =========================================================================
    // 뽑기 실행 (완성 코드)
    // =========================================================================

    private void PullMany(int times)
    {
        for (int i = 0; i < times; i++)
            ExecutePull();
        UpdateUI();
    }

    private void PullUntilSSR()
    {
        // 최대 hardPity번까지만 (과제를 덜 채웠을 때 무한 반복 방지)
        for (int i = 0; i < hardPity; i++)
        {
            if (ExecutePull())
                break;
        }
        UpdateUI();
    }

    private void ResetStats()
    {
        totalPulls = 0;
        totalSSRs = 0;
        currentPityCount = 0;
        lastRate = 0f;
        pullHistory.Clear();
        ssrPityList.Clear();
        UpdateUI();
    }

    // =========================================================================
    // 기대값 (완성 코드)
    // =========================================================================

    /// <summary>
    /// 연속 실패 pity번인 상태에서 SSR이 나올 때까지 평균 몇 번 더 뽑아야 하는가 (기댓값).
    ///   E = Σ P(k번째 뽑기까지 가게 될 확률)
    ///     = 1 + (1 - p₀) + (1 - p₀)(1 - p₁) + (1 - p₀)(1 - p₁)(1 - p₂) + …
    ///   (pₖ = 지금부터 k+1번째 뽑기의 확률. 첫 뽑기는 무조건 하므로 1부터 시작하고,
    ///    다음 뽑기까지 갈 확률은 "앞에서 모두 실패할 확률"이다. 확정 뽑기에서 0이 되어 끝난다)
    ///   확률이 p로 일정하면 1/p 이 된다 (0.6%면 약 167회). 천장이 이 값을 크게 줄인다.
    ///   주의: "(남은 횟수) / 확률" 같은 식은 기댓값이 아니다.
    /// </summary>
    private float ExpectedPullsFrom(int pity)
    {
        float expected = 0f;
        float reachProbability = 1f; // 이 뽑기까지 오게 될 확률 (앞에서 모두 실패)
        for (int p = pity; p < hardPity && reachProbability > 0f; p++)
        {
            expected += reachProbability;
            reachProbability *= 1f - GetRate(p);
        }
        return expected;
    }

    /// <summary>
    /// 앞으로 n번 안에 SSR이 한 번이라도 나올 확률 = 1 - (n번 모두 실패할 확률)
    /// </summary>
    private float ChanceWithin(int n)
    {
        float failAll = 1f;
        for (int k = 0; k < n; k++)
            failAll *= 1f - GetRate(currentPityCount + k);
        return 1f - failAll;
    }

    // =========================================================================
    // UI
    // =========================================================================

    private void UpdateUI()
    {
        if (statusText != null)
        {
            float simAverage = 0f;
            for (int i = 0; i < ssrPityList.Count; i++)
                simAverage += ssrPityList[i];
            if (ssrPityList.Count > 0)
                simAverage /= ssrPityList.Count;

            string simText = ssrPityList.Count > 0 ? $"{simAverage:F1}회 (SSR {ssrPityList.Count}개)" : "-";

            statusText.text =
                $"<b>[과제] 가챠 시뮬레이터</b>\n"
                + $"총 뽑기 {totalPulls}회 · SSR <color=yellow>{totalSSRs}</color>개\n"
                + $"천장 진행: <color=orange>{currentPityCount}</color> / {hardPity}\n"
                + $"다음 뽑기 확률: <color=#55DDFF>{GetRate(currentPityCount) * 100f:F2}%</color>\n"
                + $"다음 10회 안에 SSR: {ChanceWithin(10) * 100f:F0}%\n"
                + $"\n<b>SSR까지 평균 뽑기 수</b>\n"
                + $"이론 (기댓값): <color=#55DDFF>{ExpectedPullsFrom(0):F1}회</color>\n"
                + $"시뮬레이션 평균: <color=yellow>{simText}</color>\n"
                + $"지금부터: {ExpectedPullsFrom(currentPityCount):F1}회 더\n"
                + $"<size=80%><color=#AAAAAA>Space 1회 · R 10회 · T SSR까지 · F 1만 회 · C 초기화</color></size>";
        }

        if (historyText != null)
        {
            string history = $"<b>최근 {pullHistory.Count}회</b> <size=75%>(왼쪽이 최신)</size>\n";
            for (int i = 0; i < pullHistory.Count; i++)
            {
                history += pullHistory[i] ? "<color=yellow>★</color>" : "<color=#777777>○</color>";
                history += (i + 1) % 10 == 0 ? "\n" : " ";
            }
            historyText.text = history;
        }

        UpdateRateChart();
        UpdatePityChart();
    }

    private void UpdateRateChart()
    {
        if (rateChart == null)
            return;

        var values = new float[hardPity];
        var colors = new Color[hardPity];
        var labels = new string[hardPity];
        for (int i = 0; i < hardPity; i++)
        {
            values[i] = GetRate(i) * 100f;
            colors[i] =
                i >= hardPity - 1 ? new Color(1f, 0.3f, 0.3f)
                : i >= softPityStart ? new Color(1f, 0.65f, 0.2f)
                : new Color(0.4f, 0.7f, 1f);
        }
        labels[0] = "1";
        labels[softPityStart] = $"{softPityStart + 1}";
        labels[hardPity - 1] = $"{hardPity}";

        rateChart.SetTitle(
            $"천장 확률 — n번째 뽑기의 SSR 확률 <size=80%>(파랑 기본 · 주황 소프트 · 빨강 확정 · 밝은 칸 = 다음 뽑기)</size>"
        );
        rateChart.SetData(values, 100f, colors, labels, null, currentPityCount);
    }

    private void UpdatePityChart()
    {
        if (pityChart == null)
            return;

        int binCount = Mathf.CeilToInt(hardPity / (float)HISTOGRAM_BIN);
        var counts = new float[binCount];
        for (int i = 0; i < ssrPityList.Count; i++)
        {
            int bin = Mathf.Clamp((ssrPityList[i] - 1) / HISTOGRAM_BIN, 0, binCount - 1);
            counts[bin]++;
        }

        var percents = new float[binCount];
        var labels = new string[binCount];
        float max = 0f;
        for (int b = 0; b < binCount; b++)
        {
            percents[b] = ssrPityList.Count > 0 ? counts[b] * 100f / ssrPityList.Count : 0f;
            max = Mathf.Max(max, percents[b]);
            int from = b * HISTOGRAM_BIN + 1;
            int to = Mathf.Min((b + 1) * HISTOGRAM_BIN, hardPity);
            labels[b] = $"{from}~{to}\n{percents[b]:F0}%";
        }

        pityChart.SetTitle($"SSR이 몇 번째에 나왔나 — 비율 <size=80%>(SSR {ssrPityList.Count}개 · F로 많이 모으기)</size>");
        pityChart.SetData(percents, Mathf.Max(10f, max * 1.15f), new[] { new Color(1f, 0.85f, 0.2f) }, labels);
    }
}
