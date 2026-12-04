// =============================================================================
// BarChartUI.cs
// -----------------------------------------------------------------------------
// 목적: 확률 분포를 Game 뷰에 막대그래프로 그리는 UI 보조 컴포넌트 (Ch05 공용)
// 사용법: Canvas 아래 RectTransform(배경 Image 권장)에 부착하고 labelFont에 한글 폰트를 연결한다.
//         다른 스크립트가 SetData()로 값을 넘기면 막대·라벨·기준선을 다시 그린다.
//         막대·라벨은 Play 중에 자식 오브젝트로 자동 생성된다 (씬에는 배경만 저장).
// 씬: Ch05_Dice, Ch05_DropTable, Ch05_Gacha
// 수업 단계: 보조 스크립트 — 수업에서 다루지 않으며 학생이 고치지 않는다
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BarChartUI : MonoBehaviour
{
    [Header("=== 표시 설정 ===")]
    [Tooltip("그래프 위에 표시할 제목 (SetTitle로 바꿀 수 있음)")]
    [SerializeField]
    private string title = "분포";

    [Tooltip("제목·라벨 폰트 (한글 폰트 필요)")]
    [SerializeField]
    private TMP_FontAsset labelFont;

    [Tooltip("제목 글자 크기")]
    [Range(10f, 48f)]
    [SerializeField]
    private float titleFontSize = 24f;

    [Tooltip("막대 아래 라벨 글자 크기")]
    [Range(8f, 40f)]
    [SerializeField]
    private float labelFontSize = 22f;

    [Tooltip("막대 사이 빈 공간 비율 (0 = 붙음)")]
    [Range(0f, 0.9f)]
    [SerializeField]
    private float barGap = 0.25f;

    [Tooltip("이론값 기준선 색")]
    [SerializeField]
    private Color markerColor = Color.white;

    [Tooltip("강조할 막대 뒤 배경색 (highlightIndex)")]
    [SerializeField]
    private Color highlightColor = new Color(1f, 1f, 1f, 0.2f);

    // 그래프 안쪽 여백 (px): 위 = 제목, 아래 = 라벨
    private const float PadTop = 48f;
    private const float PadBottom = 58f;
    private const float PadSide = 16f;
    private const float MarkerThickness = 4f;

    private RectTransform plotArea;
    private TMP_Text titleText;
    private Image highlightFrame;
    private readonly List<Image> bars = new List<Image>();
    private readonly List<Image> markers = new List<Image>();
    private readonly List<TMP_Text> labels = new List<TMP_Text>();

    /// <summary>그래프 제목을 바꾼다 (rich text 사용 가능).</summary>
    public void SetTitle(string text)
    {
        EnsureBuilt();
        titleText.text = text;
    }

    /// <summary>
    /// 막대그래프를 다시 그린다.
    /// values[i] / maxValue 가 막대 높이 비율이다 (maxValue 이상은 꼭대기에서 잘림).
    /// colors: 막대 색 (null이면 흰색, 개수가 모자라면 마지막 색 반복)
    /// labelTexts: 막대 아래 라벨 (null 또는 빈 문자열이면 표시 안 함)
    /// markerValues: 막대마다 그릴 가로 기준선 값 (예: 이론 확률, null이면 없음)
    /// highlightIndex: 뒤 배경을 칠해 강조할 막대 (-1이면 없음)
    /// </summary>
    public void SetData(
        IList<float> values,
        float maxValue,
        IList<Color> colors = null,
        IList<string> labelTexts = null,
        IList<float> markerValues = null,
        int highlightIndex = -1
    )
    {
        EnsureBuilt();

        int count = values != null ? values.Count : 0;
        if (maxValue <= 0f)
            maxValue = 1f;

        float slot = count > 0 ? 1f / count : 1f;
        float halfGap = slot * barGap * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float x0 = i * slot + halfGap;
            float x1 = (i + 1) * slot - halfGap;
            float h = Mathf.Clamp01(values[i] / maxValue);

            // 막대: 아래(0)부터 값 높이(h)까지
            Image bar = GetOrCreate(bars, i, "Bar", plotArea);
            bar.color = colors != null && colors.Count > 0 ? colors[Mathf.Min(i, colors.Count - 1)] : Color.white;
            SetAnchors(bar.rectTransform, new Vector2(x0, 0f), new Vector2(x1, h));
            bar.gameObject.SetActive(true);

            // 기준선: 이론값 높이에 얇은 가로선
            Image marker = GetOrCreate(markers, i, "Marker", plotArea);
            bool hasMarker = markerValues != null && i < markerValues.Count && markerValues[i] >= 0f;
            marker.gameObject.SetActive(hasMarker);
            if (hasMarker)
            {
                float m = Mathf.Clamp01(markerValues[i] / maxValue);
                marker.color = markerColor;
                RectTransform mr = marker.rectTransform;
                SetAnchors(mr, new Vector2(x0 - halfGap * 0.5f, m), new Vector2(x1 + halfGap * 0.5f, m));
                mr.sizeDelta = new Vector2(0f, MarkerThickness);
            }

            // 라벨: 막대 아래
            TMP_Text label = GetOrCreateLabel(i);
            string text = labelTexts != null && i < labelTexts.Count ? labelTexts[i] : null;
            label.gameObject.SetActive(!string.IsNullOrEmpty(text));
            if (!string.IsNullOrEmpty(text))
            {
                label.text = text;
                RectTransform lr = label.rectTransform;
                float cx = (x0 + x1) * 0.5f;
                lr.anchorMin = new Vector2(cx, 0f);
                lr.anchorMax = new Vector2(cx, 0f);
                lr.pivot = new Vector2(0.5f, 1f);
                lr.anchoredPosition = new Vector2(0f, -4f);
                lr.sizeDelta = new Vector2(160f, PadBottom - 4f);
            }
        }

        // 남는 막대는 숨긴다
        for (int i = count; i < bars.Count; i++)
            bars[i].gameObject.SetActive(false);
        for (int i = count; i < markers.Count; i++)
            markers[i].gameObject.SetActive(false);
        for (int i = count; i < labels.Count; i++)
            labels[i].gameObject.SetActive(false);

        // 강조 배경 (막대 슬롯 전체 높이, 막대 뒤)
        bool hasHighlight = highlightIndex >= 0 && highlightIndex < count;
        highlightFrame.gameObject.SetActive(hasHighlight);
        if (hasHighlight)
        {
            highlightFrame.color = highlightColor;
            SetAnchors(
                highlightFrame.rectTransform,
                new Vector2(highlightIndex * slot, 0f),
                new Vector2((highlightIndex + 1) * slot, 1f)
            );
            highlightFrame.rectTransform.SetAsFirstSibling();
        }
    }

    // =========================================================================
    // 내부: 자식 UI 생성
    // =========================================================================

    private void EnsureBuilt()
    {
        if (plotArea != null)
            return;

        // 막대를 그릴 영역 (제목·라벨 자리를 뺀 안쪽)
        plotArea = new GameObject("PlotArea", typeof(RectTransform)).GetComponent<RectTransform>();
        plotArea.SetParent(transform, false);
        plotArea.anchorMin = Vector2.zero;
        plotArea.anchorMax = Vector2.one;
        plotArea.offsetMin = new Vector2(PadSide, PadBottom);
        plotArea.offsetMax = new Vector2(-PadSide, -PadTop);

        // 바닥선
        Image baseline = CreateImage("Baseline", plotArea);
        baseline.color = new Color(1f, 1f, 1f, 0.5f);
        RectTransform br = baseline.rectTransform;
        SetAnchors(br, new Vector2(0f, 0f), new Vector2(1f, 0f));
        br.pivot = new Vector2(0.5f, 1f);
        br.sizeDelta = new Vector2(0f, 2f);

        // 제목
        titleText = CreateText("Title", transform, titleFontSize);
        RectTransform tr = titleText.rectTransform;
        tr.anchorMin = new Vector2(0f, 1f);
        tr.anchorMax = new Vector2(1f, 1f);
        tr.pivot = new Vector2(0.5f, 1f);
        tr.offsetMin = new Vector2(PadSide, -PadTop);
        tr.offsetMax = new Vector2(-PadSide, -6f);
        titleText.alignment = TextAlignmentOptions.TopLeft;
        titleText.text = title;

        // 강조 배경 (반투명 사각형)
        highlightFrame = CreateImage("Highlight", plotArea);
        highlightFrame.gameObject.SetActive(false);
    }

    private Image GetOrCreate(List<Image> pool, int index, string name, Transform parent)
    {
        while (pool.Count <= index)
            pool.Add(CreateImage($"{name}_{pool.Count}", parent));
        return pool[index];
    }

    private TMP_Text GetOrCreateLabel(int index)
    {
        while (labels.Count <= index)
        {
            TMP_Text t = CreateText($"Label_{labels.Count}", plotArea, labelFontSize);
            t.alignment = TextAlignmentOptions.Top;
            labels.Add(t);
        }
        return labels[index];
    }

    private static Image CreateImage(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        return img;
    }

    private TMP_Text CreateText(string name, Transform parent, float size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TMP_Text t = go.GetComponent<TextMeshProUGUI>();
        if (labelFont != null)
            t.font = labelFont;
        t.fontSize = size;
        t.color = Color.white;
        t.richText = true;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        return t;
    }

    private static void SetAnchors(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
