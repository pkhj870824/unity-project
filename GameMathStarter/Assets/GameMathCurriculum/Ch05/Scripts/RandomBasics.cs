// =============================================================================
// RandomBasics.cs
// -----------------------------------------------------------------------------
// 목적: 시드(Seed) 기반 난수와 균등 분포(Uniform Distribution) 이해 (수업용 따라하기)
//       동일한 시드는 항상 동일한 난수 수열을 생성함을 시연
// 할 일: GenerateGrid()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: 그리드 높이가 무작위로 나오고, 같은 seed로 다시 만들면 같은 모양이 나오며 UI의 최소·최대·평균이 맞으면 성공.
// 씬: Ch05_SeedGrid
// 수업 단계: 실습① — 시드 기반 그리드 라이브코딩 (20~35분)
// =============================================================================

using TMPro;
using UnityEngine;

public class RandomBasics : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 난수 생성 설정 ===")]
    [Tooltip("난수 생성기를 초기화할 시드값. 같은 시드 = 같은 결과")]
    [SerializeField]
    private int seed = 12345;

    [Tooltip("그리드 크기 (N x N)")]
    [Range(3, 20)]
    [SerializeField]
    private int gridSize = 10;

    [Tooltip("각 셀의 높이 배율")]
    [Range(0.1f, 5f)]
    [SerializeField]
    private float heightScale = 1f;

    [Tooltip("그리드 셀 간 간격")]
    [Range(0.5f, 2f)]
    [SerializeField]
    private float cellSpacing = 1f;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private float debugMinValue;

    [SerializeField]
    private float debugMaxValue;

    [SerializeField]
    private float debugAverageValue;

    [SerializeField]
    private int debugPreviousSeed = -1;

    // =========================================================================
    // 내부 변수
    // =========================================================================

    private float[,] gridValues;
    private Color[,] gridColors;

    // =========================================================================
    // Unity 생명주기
    // =========================================================================

    private void Start()
    {
        GenerateGrid();
    }

    private void OnValidate()
    {
        // Inspector에서 시드나 그리드 크기가 변경되면 자동 재생성
        if (debugPreviousSeed != seed || gridValues == null || gridValues.GetLength(0) != gridSize)
        {
            debugPreviousSeed = seed;
            GenerateGrid();
        }
    }

    // =========================================================================
    // 그리드 생성 및 시각화
    // =========================================================================

    /// <summary>
    /// 수학 공식: 균등 분포 난수 생성
    /// Random.Range(0f, 1f) ∈ [0, 1] — 균등 분포
    /// gridValue[i,j] = Random.value * heightScale
    ///
    /// 시드 설정 후 난수 생성:
    /// Random.InitState(seed) → 동일한 시드는 동일한 난수 수열 생성
    /// </summary>
    private void GenerateGrid()
    {
        // 배열 초기화
        gridValues = new float[gridSize, gridSize];
        gridColors = new Color[gridSize, gridSize];

        // 시드를 이용한 난수 생성기 초기화
        // TODO 1: 시드를 사용하여 난수 생성기를 초기화하세요
        Random.InitState(seed);

        float minVal = float.MaxValue;
        float maxVal = float.MinValue;
        float sumVal = 0f;

        // N x N 그리드에 난수 생성
        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                // Random.value: [0, 1] 범위의 균등 분포 난수
                // TODO 2: 난수를 생성하고, 높이 배율을 곱하여 그리드에 저장하세요
                float randomValue = Random.value;
                gridValues[x, y] = randomValue * heightScale;

                // TODO 3: 최소값, 최대값을 갱신하고 합계를 누적하세요
                minVal = Mathf.Min(minVal, gridValues[x, y]);
                maxVal = Mathf.Max(maxVal, gridValues[x, y]);
                sumVal += gridValues[x, y];
                // 높이에 따라 색상 결정 (파랑 → 초록 → 노랑 → 빨강)
                gridColors[x, y] = GetHeightColor(randomValue);
            }
        }

        // 디버그 정보 저장
        debugMinValue = minVal;
        debugMaxValue = maxVal;
        debugAverageValue = sumVal / (gridSize * gridSize);

        UpdateUI();
    }

    /// <summary>
    /// 정규화된 높이값(0~1)에 따라 색상 반환
    /// 낮음(0) 파랑 → 초록 → 노랑 → 높음(1) 빨강
    /// </summary>
    private Color GetHeightColor(float normalizedValue)
    {
        // 색상 그래디언트: 파랑(낮음) → 초록 → 노랑 → 빨강(높음)
        if (normalizedValue < 0.25f)
            return Color.Lerp(Color.blue, Color.green, normalizedValue / 0.25f);
        else if (normalizedValue < 0.5f)
            return Color.Lerp(Color.green, Color.yellow, (normalizedValue - 0.25f) / 0.25f);
        else if (normalizedValue < 0.75f)
            return Color.Lerp(Color.yellow, new Color(1f, 0.5f, 0f), (normalizedValue - 0.5f) / 0.25f);
        else
            return Color.Lerp(new Color(1f, 0.5f, 0f), Color.red, (normalizedValue - 0.75f) / 0.25f);
    }

    // =========================================================================
    // UI 업데이트
    // =========================================================================

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        string infoText = $"<b>[RandomBasics]</b>\n";
        infoText += $"시드: <color=yellow>{seed}</color>\n";
        infoText += $"그리드 크기: {gridSize}×{gridSize}\n";
        infoText += $"높이 배율: {heightScale:F2}\n\n";
        infoText += $"<b>통계 정보:</b>\n";
        infoText += $"최소값: <color=blue>{debugMinValue:F3}</color>\n";
        infoText += $"최대값: <color=red>{debugMaxValue:F3}</color>\n";
        infoText += $"평균값: <color=green>{debugAverageValue:F3}</color>\n\n";
        infoText += $"<b>원리:</b>\n";
        infoText += $"<size=80%>Random.InitState(seed)로\n";
        infoText += $"같은 시드 = 같은 난수 수열</size>";

        uiInfoText.text = infoText;
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (gridValues == null)
            return;

        Vector3 gridCenter = transform.position;
        float halfGridWidth = (gridSize - 1) * cellSpacing * 0.5f;
        float halfGridHeight = (gridSize - 1) * cellSpacing * 0.5f;

        // 그리드 바닥 그리기
        Gizmos.color = Color.gray;
        for (int y = 0; y < gridSize; y++)
        {
            Vector3 start = gridCenter + new Vector3(-halfGridWidth, 0, (y - gridSize * 0.5f) * cellSpacing);
            Vector3 end = gridCenter + new Vector3(halfGridWidth, 0, (y - gridSize * 0.5f) * cellSpacing);
            Gizmos.DrawLine(start, end);
        }
        for (int x = 0; x < gridSize; x++)
        {
            Vector3 start = gridCenter + new Vector3((x - gridSize * 0.5f) * cellSpacing, 0, -halfGridHeight);
            Vector3 end = gridCenter + new Vector3((x - gridSize * 0.5f) * cellSpacing, 0, halfGridHeight);
            Gizmos.DrawLine(start, end);
        }

        // 각 셀마다 높이 큐브 그리기
        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                Vector3 cellPos =
                    gridCenter
                    + new Vector3(
                        (x - gridSize * 0.5f) * cellSpacing,
                        gridValues[x, y] * 0.5f,
                        (y - gridSize * 0.5f) * cellSpacing
                    );

                float height = gridValues[x, y];
                Vector3 scale = new Vector3(cellSpacing * 0.4f, height, cellSpacing * 0.4f);

                Gizmos.color = gridColors[x, y];
                DrawCube(cellPos, scale);
            }
        }
    }

    /// <summary>
    /// Gizmos로 큐브 테두리(선)를 그리는 헬퍼 함수
    /// (Gizmos.DrawWireCube와 같은 결과 — 꼭짓점 8개와 모서리 12개를 직접 계산해 보는 예시)
    /// </summary>
    private void DrawCube(Vector3 center, Vector3 size)
    {
        Vector3 halfSize = size * 0.5f;
        Vector3[] corners = new Vector3[8];

        corners[0] = center + new Vector3(-halfSize.x, -halfSize.y, -halfSize.z);
        corners[1] = center + new Vector3(halfSize.x, -halfSize.y, -halfSize.z);
        corners[2] = center + new Vector3(halfSize.x, halfSize.y, -halfSize.z);
        corners[3] = center + new Vector3(-halfSize.x, halfSize.y, -halfSize.z);
        corners[4] = center + new Vector3(-halfSize.x, -halfSize.y, halfSize.z);
        corners[5] = center + new Vector3(halfSize.x, -halfSize.y, halfSize.z);
        corners[6] = center + new Vector3(halfSize.x, halfSize.y, halfSize.z);
        corners[7] = center + new Vector3(-halfSize.x, halfSize.y, halfSize.z);

        // 아래 면
        Gizmos.DrawLine(corners[0], corners[1]);
        Gizmos.DrawLine(corners[1], corners[5]);
        Gizmos.DrawLine(corners[5], corners[4]);
        Gizmos.DrawLine(corners[4], corners[0]);

        // 위 면
        Gizmos.DrawLine(corners[2], corners[3]);
        Gizmos.DrawLine(corners[3], corners[7]);
        Gizmos.DrawLine(corners[7], corners[6]);
        Gizmos.DrawLine(corners[6], corners[2]);

        // 세로 선
        Gizmos.DrawLine(corners[0], corners[3]);
        Gizmos.DrawLine(corners[1], corners[2]);
        Gizmos.DrawLine(corners[4], corners[7]);
        Gizmos.DrawLine(corners[5], corners[6]);
    }
#endif
}
