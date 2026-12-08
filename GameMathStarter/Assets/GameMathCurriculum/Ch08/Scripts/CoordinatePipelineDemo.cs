// =============================================================================
// CoordinatePipelineDemo.cs
// -----------------------------------------------------------------------------
// 목적: 좌표 변환 파이프라인(스크린→뷰포트→NDC→월드) 각 단계를 실시간 디버그 출력 (수업용 따라하기)
// 할 일: Update()의 TODO 1~4를 채운다. 나머지 코드는 완성되어 있다.
// 확인: 마우스를 움직이면 UI의 스크린·뷰포트·NDC·월드 좌표가 함께 바뀌고, 화면 중앙에서 NDC가 (0, 0)이면 성공.
// 씬: Ch08_SpaceTransform
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// 마우스 커서의 좌표를 스크린/뷰포트/NDC/월드 좌표계로 동시에 보여주는 데모.
/// 좌표계 파이프라인의 각 단계를 직관적으로 이해하는 데 사용합니다.
///
/// 변환 파이프라인:
///   월드(3D) → 카메라 공간 → 클립/NDC → 뷰포트(0~1) → 스크린(px)
///   (역방향으로 거슬러 올라가는 것이 마우스 인터랙션)
/// </summary>
public class CoordinatePipelineDemo : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 변환 설정 ===")]
    [Tooltip("ScreenToWorldPoint에 사용할 z값 (카메라로부터의 거리)")]
    [Range(1f, 50f)]
    [SerializeField]
    private float worldDepth = 10f;

    [Header("=== UI 연결 ===")]
    [Tooltip("좌표 파이프라인 표시용 TMP_Text (우측 상단 패널)")]
    [SerializeField]
    private TMP_Text uiCoordText;

    [Tooltip("간단 정보 표시용 TMP_Text (좌측 상단 공용 패널)")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 시각화 ===")]
    [Tooltip("월드 좌표 위치에 마커 표시")]
    [SerializeField]
    private bool showWorldMarker = true;

    [SerializeField]
    private Color markerColor = new Color(0f, 0.82f, 1f, 0.8f);

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private Vector3 screenCoord;

    [SerializeField]
    private Vector3 viewportCoord;

    [SerializeField]
    private Vector2 ndcCoord;

    [SerializeField]
    private Vector3 worldCoord;

    // =========================================================================
    // 내부 변수
    // =========================================================================

    private Camera cam;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("[CoordinatePipelineDemo] MainCamera를 찾을 수 없습니다.");
            enabled = false;
        }
    }

    // =========================================================================
    // 매 프레임 좌표 변환
    // =========================================================================

    private void Update()
    {
        if (cam == null)
            return;

        // =================================================================
        // 좌표 변환 파이프라인 (각 단계)
        // =================================================================

        // 1단계: 스크린 좌표 — 픽셀 단위, 좌하단 원점
        //   Input.mousePosition → (x: 0~Width, y: 0~Height, z: 0)
        // TODO 1: 마우스의 스크린 좌표(픽셀)를 screenCoord에 저장하세요
        screenCoord = Input.mousePosition;

        // 2단계: 뷰포트 좌표 — 0~1 범위, 해상도 무관
        //   ScreenToViewportPoint(screenPos) = screenPos / ScreenSize
        //   (0,0) = 좌하단, (1,1) = 우상단, (0.5,0.5) = 중앙
        // TODO 2: 스크린 좌표를 뷰포트 좌표(0~1)로 바꾸세요
        viewportCoord = cam.ScreenToViewportPoint(screenCoord);
        // 3단계: NDC (Normalized Device Coordinates) — -1~1 범위
        //   뷰포트 좌표를 -1~1로 리매핑
        //   NDC.x = viewport.x * 2 - 1
        //   NDC.y = viewport.y * 2 - 1
        // TODO 3: 뷰포트 좌표를 NDC(-1~1)로 리매핑하세요
        ndcCoord.x = viewportCoord.x * 2f - 1f;
        ndcCoord.y = viewportCoord.y * 2f - 1f;

        // 4단계: 월드 좌표 — 3D 게임 세계 좌표
        //   ScreenToWorldPoint(screenPos + z깊이)
        //   = Projection⁻¹ × View⁻¹ × clipCoord
        // TODO 4: 스크린 좌표에 깊이(worldDepth)를 붙여 월드 좌표로 바꾸세요
        Vector3 screenPosWithDepth = screenCoord;
        screenPosWithDepth.z = worldDepth;
        worldCoord = cam.ScreenToWorldPoint(screenPosWithDepth);

        UpdateUI();
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (!Application.isPlaying || !showWorldMarker)
            return;

        // 카메라에서 월드 좌표까지 연결선
        Gizmos.color = new Color(markerColor.r, markerColor.g, markerColor.b, 0.3f);
        Gizmos.DrawLine(cam.transform.position, worldCoord);

        // 월드 좌표 위치에 십자 마커
        Gizmos.color = markerColor;
        float crossSize = 0.5f;
        Gizmos.DrawLine(worldCoord - Vector3.right * crossSize, worldCoord + Vector3.right * crossSize);
        Gizmos.DrawLine(worldCoord - Vector3.up * crossSize, worldCoord + Vector3.up * crossSize);
        Gizmos.DrawLine(worldCoord - Vector3.forward * crossSize, worldCoord + Vector3.forward * crossSize);

        Gizmos.DrawWireSphere(worldCoord, 0.2f);

#if UNITY_EDITOR
        VectorGizmoHelper.DrawLabel(
            worldCoord + Vector3.up * 0.8f,
            $"Screen: ({screenCoord.x:F0}, {screenCoord.y:F0})\n"
                + $"Viewport: ({viewportCoord.x:F2}, {viewportCoord.y:F2})\n"
                + $"NDC: ({ndcCoord.x:F2}, {ndcCoord.y:F2})\n"
                + $"World: ({worldCoord.x:F1}, {worldCoord.y:F1}, {worldCoord.z:F1})",
            markerColor
        );
#endif
    }

    // =========================================================================
    // UI 표시 (UGUI)
    // =========================================================================

    private void UpdateUI()
    {
        // 좌표 파이프라인 상세 (우측 상단)
        if (uiCoordText != null)
        {
            uiCoordText.text =
                $"<color=#00d2ff>=== 좌표 변환 파이프라인 ===</color>\n\n"
                + $"<color=#aaa>① 스크린 (px)</color>\n"
                + $"   <color=white>({screenCoord.x:F0}, {screenCoord.y:F0})</color>\n"
                + $"   범위: 0~{Screen.width} × 0~{Screen.height}\n\n"
                + $"<color=#aaa>② 뷰포트 (0~1)</color>\n"
                + $"   <color=#ffd369>({viewportCoord.x:F3}, {viewportCoord.y:F3})</color>\n"
                + $"   = 스크린 ÷ 해상도\n\n"
                + $"<color=#aaa>③ NDC (-1~1)</color>\n"
                + $"   <color=#ff8c32>({ndcCoord.x:F3}, {ndcCoord.y:F3})</color>\n"
                + $"   = 뷰포트 × 2 - 1\n\n"
                + $"<color=#aaa>④ 월드 (3D)</color>\n"
                + $"   <color=#4ecca3>({worldCoord.x:F2}, {worldCoord.y:F2}, {worldCoord.z:F2})</color>\n"
                + $"   depth(z) = {worldDepth:F1}";
        }

        // 간단 정보 (좌측 상단)
        if (uiInfoText != null)
        {
            uiInfoText.text =
                $"[CoordinatePipelineDemo] 좌표계 파이프라인\n"
                + $"해상도: {Screen.width} × {Screen.height}\n"
                + $"카메라: {cam.transform.position:F1}\n"
                + $"투영: {(cam.orthographic ? "직교 (Orthographic)" : "원근 (Perspective)")}\n"
                + $"depth(z): <color=yellow>{worldDepth:F1}</color>";
        }
    }
}
