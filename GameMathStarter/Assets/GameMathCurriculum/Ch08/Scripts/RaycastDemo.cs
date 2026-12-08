// =============================================================================
// RaycastDemo.cs
// -----------------------------------------------------------------------------
// 목적: 마우스 클릭 → 레이캐스트 → 3D 오브젝트 선택 및 바닥에 오브젝트 배치 (수업용 따라하기)
// 할 일: Update()의 TODO 1~2, TryPlaceObject()의 TODO 3~4를 채운다. 나머지 코드는 완성되어 있다.
// 확인: UI에 Ray와 충돌 정보가 나오고, 좌클릭으로 오브젝트 선택·바닥 우클릭으로 큐브 배치가 되면 성공.
// 씬: Ch08_SpaceTransform
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// Camera.ScreenPointToRay + Physics.Raycast를 이용한 오브젝트 선택/배치 데모.
/// 좌클릭: 오브젝트 선택 (색상 변경)
/// 우클릭: 바닥에 오브젝트 배치 (Instantiate)
/// </summary>
public class RaycastDemo : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 레이캐스트 설정 ===")]
    [Tooltip("레이캐스트 최대 거리")]
    [Range(10f, 500f)]
    [SerializeField]
    private float maxRayDistance = 100f;

    [Tooltip("선택 가능한 오브젝트의 태그")]
    [SerializeField]
    private string selectableTag = "Selectable";

    [Tooltip("바닥 오브젝트의 태그")]
    [SerializeField]
    private string groundTag = "Ground";

    [Header("=== 오브젝트 배치 ===")]
    [Tooltip("우클릭 시 배치할 프리팹 (없으면 기본 큐브 생성)")]
    [SerializeField]
    private GameObject placePrefab;

    [Tooltip("배치 오브젝트의 바닥 오프셋 (y축)")]
    [Range(0f, 2f)]
    [SerializeField]
    private float placeOffsetY = 0.5f;

    [Header("=== 시각화 색상 ===")]
    [SerializeField]
    private Color colorSelected = Color.green;

    [SerializeField]
    private Color colorDefault = Color.white;

    [SerializeField]
    private Color colorRay = Color.cyan;

    [SerializeField]
    private Color colorHitPoint = Color.red;

    [Header("=== UI 연결 ===")]
    [Tooltip("정보 표시용 TMP_Text")]
    [SerializeField]
    private TMP_Text uiInfoText;

    // 디버그 정보 (매 프레임 갱신)
    private Ray lastRay;
    private RaycastHit lastHit;
    private bool isHitting;

    // =========================================================================
    // 내부 변수
    // =========================================================================

    private Camera cam;
    private GameObject selectedObject;
    private Renderer selectedRenderer;
    private Color selectedOriginalColor;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError(
                "[RaycastDemo] MainCamera를 찾을 수 없습니다. " + "카메라에 'MainCamera' 태그를 추가하세요."
            );
            enabled = false;
        }
    }

    // =========================================================================
    // 매 프레임 업데이트
    // =========================================================================

    private void Update()
    {
        if (cam == null)
            return;

        // =================================================================
        // ScreenPointToRay — 스크린 좌표에서 월드 공간의 Ray 생성
        // =================================================================
        //
        // Ray = 시작점(origin) + 방향(direction)
        //
        // 수학적으로:
        //   P(t) = Origin + t × Direction     (t ≥ 0)
        //
        // ScreenPointToRay 내부 동작:
        //   1. 스크린 좌표 → Near Plane 위의 월드 좌표 (= Ray origin)
        //   2. 스크린 좌표 → Far Plane 위의 월드 좌표
        //   3. (Far - Near).normalized = Ray direction

        // TODO 1: 마우스 위치에서 카메라 시선 방향으로 나가는 Ray를 만드세요
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        lastRay = ray;

        // =================================================================
        // Physics.Raycast — Ray와 콜라이더의 교차 검사
        // =================================================================
        //
        // 평면과 직선의 교차:
        //   t = -(n · O + d) / (n · D)
        //   n: 평면 법선, O: Ray 시작점, D: Ray 방향, d: 평면 거리
        //
        // Unity의 Physics.Raycast는 모든 콜라이더에 대해 교차를 검사하고,
        // 가장 가까운 충돌 결과를 RaycastHit에 담아 반환합니다.

        // TODO 2: Ray가 maxRayDistance 안에서 콜라이더에 맞았는지 검사하세요 (if 조건과 hit를 함께 바꿈)
        RaycastHit hit = new RaycastHit();
        if (Physics.Raycast(ray, out hit, maxRayDistance))
        {
            isHitting = true;
            lastHit = hit;

            // 좌클릭: 오브젝트 선택
            if (Input.GetMouseButtonDown(0))
            {
                TrySelectObject(hit);
            }

            // 우클릭: 바닥에 오브젝트 배치
            if (Input.GetMouseButtonDown(1))
            {
                TryPlaceObject(hit);
            }
        }
        else
        {
            isHitting = false;
        }

        UpdateUI();
    }

    // =========================================================================
    // 오브젝트 선택
    // =========================================================================

    private void TrySelectObject(RaycastHit hit)
    {
        // 이전 선택 해제
        DeselectCurrent();

        // Selectable 태그 확인
        if (hit.collider.CompareTag(selectableTag))
        {
            selectedObject = hit.collider.gameObject;
            selectedRenderer = selectedObject.GetComponent<Renderer>();

            if (selectedRenderer != null)
            {
                selectedOriginalColor = selectedRenderer.material.color;
                selectedRenderer.material.color = colorSelected;
            }

            Debug.Log($"[RaycastDemo] 선택됨: {selectedObject.name} at {hit.point}");
        }
    }

    private void DeselectCurrent()
    {
        if (selectedObject != null && selectedRenderer != null)
        {
            selectedRenderer.material.color = selectedOriginalColor;
        }
        selectedObject = null;
        selectedRenderer = null;
    }

    // =========================================================================
    // 오브젝트 배치
    // =========================================================================

    private void TryPlaceObject(RaycastHit hit)
    {
        // Ground 태그 위에만 배치
        // TODO 3: 맞은 오브젝트가 Ground 태그가 아니면 배치하지 말고 끝내세요
        if (!hit.collider.CompareTag(groundTag))
            return;

        // TODO 4: 충돌점에서 위로 placeOffsetY만큼 띄운 배치 위치를 구하세요
        Vector3 placePos = hit.point + Vector3.up * placeOffsetY;

        if (placePrefab != null)
        {
            Instantiate(placePrefab, placePos, Quaternion.identity);
        }
        else
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.position = placePos;
            cube.transform.localScale = Vector3.one * 0.5f;
            Renderer rend = cube.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = Color.cyan;
            cube.name = "Placed_Object";
        }

        Debug.Log($"[RaycastDemo] 배치됨: {hit.point}");
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (!Application.isPlaying)
            return;

        // Ray 시각화
        if (isHitting)
        {
            // Ray 직선 (origin → hit point)
            Gizmos.color = colorRay;
            Gizmos.DrawLine(lastRay.origin, lastHit.point);

            // 충돌점
            Gizmos.color = colorHitPoint;
            Gizmos.DrawWireSphere(lastHit.point, 0.15f);

            // 법선 벡터 (hit.normal)
            VectorGizmoHelper.DrawArrow(lastHit.point, lastHit.point + lastHit.normal * 1.5f, Color.magenta, 0.2f);

#if UNITY_EDITOR
            VectorGizmoHelper.DrawLabel(
                lastHit.point + Vector3.up * 0.8f,
                $"Hit: {lastHit.collider?.name ?? "없음"}\n"
                    + $"Pos: ({lastHit.point.x:F1}, {lastHit.point.y:F1}, {lastHit.point.z:F1})\n"
                    + $"Dist: {lastHit.distance:F2}",
                colorHitPoint
            );
#endif
        }
        else
        {
            // Ray가 아무것도 안 맞았을 때 — 방향만 표시
            Gizmos.color = new Color(0f, 0.8f, 1f, 0.3f);
            Gizmos.DrawRay(lastRay.origin, lastRay.direction * maxRayDistance);
        }
    }

    // =========================================================================
    // UI 표시 (UGUI)
    // =========================================================================

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        string hitStatus = isHitting
            ? $"<color=green>적중</color>: {lastHit.collider?.name ?? "없음"}"
            : "<color=red>미적중</color>";

        string selectedName = selectedObject != null ? $"<color=green>{selectedObject.name}</color>" : "없음";

        uiInfoText.text =
            $"[RaycastDemo] 레이캐스트 선택/배치\n"
            + $"Ray Origin: ({lastRay.origin.x:F1}, {lastRay.origin.y:F1}, {lastRay.origin.z:F1})\n"
            + $"Ray Dir: ({lastRay.direction.x:F2}, {lastRay.direction.y:F2}, {lastRay.direction.z:F2})\n"
            + $"판정: {hitStatus}\n"
            + $"충돌점: ({lastHit.point.x:F1}, {lastHit.point.y:F1}, {lastHit.point.z:F1})\n"
            + $"법선: ({lastHit.normal.x:F2}, {lastHit.normal.y:F2}, {lastHit.normal.z:F2})\n"
            + $"거리(t): {lastHit.distance:F2}\n"
            + $"선택: {selectedName}\n"
            + $"<color=yellow>좌클릭=선택 / 우클릭=배치</color>";
    }
}
