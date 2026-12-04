// =============================================================================
// Assignment_DropTable.cs
// -----------------------------------------------------------------------------
// 과제 1: 가중치 기반 드롭 테이블 — 누적 가중치로 아이템을 고른다
// 할 일: PickIndex()의 TODO 1~3을 채운다. 나머지 코드(기록·UI·그래프)는 완성되어 있다.
// 확인: Play 후 F(1000회)를 누르면 막대(실제 비율)가 흰 선(이론 70% / 25% / 5%)과 거의 같으면 성공.
//       TODO를 채우기 전에는 항상 0번(일반)만 나온다.
// 사용법: DropTableManager에 부착, resultText·historyText·distributionChart(BarChartUI) 연결.
//         키: Space 1회 / R 10회 / F 1000회 / C 기록 초기화
// 씬: Ch05_DropTable
// 수업 단계: 실습② — 드롭 테이블 과제 (55~70분)
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Assignment_DropTable : MonoBehaviour
{
    [System.Serializable]
    public struct DropItem
    {
        public string name;

        [Range(0.1f, 100f)]
        public float weight;
        public Color color;
    }

    [Header("=== 드롭 테이블 설정 ===")]
    [SerializeField]
    private DropItem[] items = new DropItem[]
    {
        new DropItem
        {
            name = "일반",
            weight = 70f,
            color = new Color(0.3f, 0.85f, 0.3f),
        },
        new DropItem
        {
            name = "희귀",
            weight = 25f,
            color = new Color(0.25f, 0.6f, 1.0f),
        },
        new DropItem
        {
            name = "전설",
            weight = 5f,
            color = new Color(1.0f, 0.35f, 1.0f),
        },
    };

    [Header("=== UI 참조 ===")]
    [Tooltip("마지막 결과·누적 횟수·키 안내")]
    [SerializeField]
    private TMP_Text resultText;

    [Tooltip("최근 드롭 기록")]
    [SerializeField]
    private TMP_Text historyText;

    [Tooltip("이론 확률(흰 선)과 실제 비율(막대)을 비교하는 막대그래프")]
    [SerializeField]
    private BarChartUI distributionChart;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private float totalWeight;

    [SerializeField]
    private int lastSelectedIndex = -1;

    [SerializeField]
    private int totalDrops;

    [SerializeField]
    private int[] dropCounts = new int[0];

    private readonly List<int> dropHistory = new List<int>();
    private const int MAX_HISTORY = 20;

    private void Start()
    {
        ResetStats();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            DropMany(1);
        if (Input.GetKeyDown(KeyCode.R))
            DropMany(10);
        if (Input.GetKeyDown(KeyCode.F))
            DropMany(1000);
        if (Input.GetKeyDown(KeyCode.C))
            ResetStats();
    }

    // =========================================================================
    // 핵심: 가중치로 아이템 고르기 (과제)
    // =========================================================================

    /// <summary>
    /// 누적 가중치 방식으로 아이템 인덱스를 하나 고른다.
    ///   1) 전체 가중치 합: totalWeight = Σ weight
    ///   2) [0, totalWeight) 구간의 난수 하나
    ///   3) 가중치를 차례로 더해 가다가(누적), 난수가 누적값보다 작아지는 첫 아이템을 고른다
    ///   예: 70 / 25 / 5 → 누적 [70, 95, 100]
    ///       난수 82 → 70 ≤ 82 < 95 → 1번(희귀),  난수 97 → 2번(전설)
    ///   결과: 각 아이템이 뽑힐 확률 = weight / totalWeight (70%, 25%, 5%)
    /// </summary>
    private int PickIndex()
    {
        // TODO 1: 모든 아이템의 가중치를 더해 totalWeight에 저장한다.
        totalWeight = 0f;

        for (int i = 0; i < items.Length; i++)
        {
            totalWeight += items[i].weight;
        }

        // TODO 2: 0 ~ totalWeight 사이의 난수 하나를 randomValue에 저장한다.
        float randomValue = Random.Range(0f, totalWeight);

        // TODO 3: 가중치를 차례로 누적하다가 randomValue < 누적값이 되는 첫 아이템의 인덱스를 반환한다.
        float cumulativeWeight = 0f;
        for (int i = 0; i < items.Length; i++)
        {
            cumulativeWeight += items[i].weight;
            if (randomValue < cumulativeWeight)
                return i;
        }
        return 0;
    }

    // =========================================================================
    // 드롭 실행·기록 (완성 코드)
    // =========================================================================

    private void DropMany(int times)
    {
        if (items.Length == 0)
        {
            Debug.LogError("[Assignment_DropTable] 드롭 아이템이 없습니다.");
            return;
        }
        if (dropCounts.Length != items.Length)
            ResetStats();

        for (int n = 0; n < times; n++)
        {
            int index = PickIndex();
            if (index < 0 || index >= items.Length)
                continue;

            lastSelectedIndex = index;
            dropCounts[index]++;
            totalDrops++;

            dropHistory.Insert(0, index);
            if (dropHistory.Count > MAX_HISTORY)
                dropHistory.RemoveAt(dropHistory.Count - 1);
        }

        UpdateUI();
    }

    private void ResetStats()
    {
        dropCounts = new int[items.Length];
        totalDrops = 0;
        lastSelectedIndex = -1;
        dropHistory.Clear();
        UpdateUI();
    }

    /// <summary>
    /// 이론 확률(%) = weight / Σweight × 100
    /// </summary>
    private float TheoryPercent(int index)
    {
        float sum = 0f;
        for (int i = 0; i < items.Length; i++)
            sum += items[i].weight;
        return sum > 0f ? items[index].weight / sum * 100f : 0f;
    }

    private string ColorTag(int index) => ColorUtility.ToHtmlStringRGB(items[index].color);

    // =========================================================================
    // UI
    // =========================================================================

    private void UpdateUI()
    {
        if (resultText != null)
        {
            string last =
                lastSelectedIndex >= 0 && lastSelectedIndex < items.Length
                    ? $"<color=#{ColorTag(lastSelectedIndex)}>{items[lastSelectedIndex].name}</color>"
                    : "<color=#A0A0A0>아직 없음</color>";

            resultText.text =
                $"<b>[과제] 드롭 테이블</b>\n"
                + $"마지막 결과: {last}\n"
                + $"총 드롭: {totalDrops}회\n"
                + $"<size=80%><color=#AAAAAA>Space 1회 · R 10회 · F 1000회 · C 초기화</color></size>";
        }

        if (historyText != null)
        {
            string history = $"<b>최근 {dropHistory.Count}회</b> <size=75%>(왼쪽이 최신)</size>\n";
            for (int i = 0; i < dropHistory.Count; i++)
            {
                history += $"<color=#{ColorTag(dropHistory[i])}>●</color>";
                history += (i + 1) % 10 == 0 ? "\n" : " ";
            }
            historyText.text = history;
        }

        if (distributionChart != null && items.Length > 0)
        {
            var observed = new float[items.Length];
            var theory = new float[items.Length];
            var colors = new Color[items.Length];
            var labels = new string[items.Length];
            float max = 0f;
            for (int i = 0; i < items.Length; i++)
            {
                int count = i < dropCounts.Length ? dropCounts[i] : 0;
                observed[i] = totalDrops > 0 ? count * 100f / totalDrops : 0f;
                theory[i] = TheoryPercent(i);
                colors[i] = items[i].color;
                labels[i] = $"{items[i].name}\n이론 {theory[i]:F1}% · 실제 {observed[i]:F1}%";
                max = Mathf.Max(max, observed[i], theory[i]);
            }

            distributionChart.SetTitle($"드롭 분포 — 막대: 실제 비율({totalDrops}회) · 흰 선: 이론 확률");
            distributionChart.SetData(observed, Mathf.Max(10f, max * 1.15f), colors, labels, theory);
        }
    }
}
