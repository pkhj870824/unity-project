// =============================================================================
// ScreenToWorldDemo.cs
// -----------------------------------------------------------------------------
// 목적: ScreenToWorldPoint로 마우스 위치의 월드 좌표를 구하고 오브젝트 생성하기 (수업용 따라하기)
// 할 일: Update()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: 구체가 마우스를 따라다니고, 좌클릭한 위치에 오브젝트가 생기면 성공.
// 씬: Ch08_SpaceTransform
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// Camera.ScreenToWorldPoint를 이용한 마우스 → 월드 좌표 변환 데모.
/// 마우스 위치를 실시간으로 추적하고, 클릭 시 해당 위치에 오브젝트를 생성합니다.
/// z값(카메라로부터의 거리)의 역할을 이해하는 것이 핵심입니다.
/// </summary>
public class ScreenToWorldDemo : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 변환 설정 ===")]
    [Tooltip("카메라로부터의 거리 (z값) — 이 값에 따라 월드 좌표가 달라짐")]
    [Range(1f, 50f)]
    [SerializeField]
    private float distanceFromCamera = 10f;

    [Header("=== 오브젝트 생성 ===")]
    [Tooltip("클릭 시 생성할 프리팹 (없으면 기본 Sphere 생성)")]
    [SerializeField]
    private GameObject spawnPrefab;

    [Tooltip("한 번에 존재할 수 있는 최대 오브젝트 수")]
    [Range(1, 50)]
    [SerializeField]
    private int maxSpawnCount = 20;

    [Header("=== 시각화 ===")]
    [Tooltip("마우스 추적 오브젝트 (씬에 미리 배치, 없으면 자동 생성)")]
    [SerializeField]
    private Transform cursorFollower;

    [SerializeField]
    private Color cursorColor = Color.yellow;

    [Header("=== UI 연결 ===")]
    [Tooltip("정보 표시용 TMP_Text")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private Vector3 currentScreenPos;

    [SerializeField]
    private Vector3 currentWorldPos;

    [SerializeField]
    private int spawnedCount;

    // =========================================================================
    // 내부 변수
    // =========================================================================

    private Camera cam;
    private GameObject[] spawnedObjects;
    private int spawnIndex;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        // Camera.main 캐싱 (성능 최적화)
        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError(
                "[ScreenToWorldDemo] MainCamera를 찾을 수 없습니다. " + "카메라에 'MainCamera' 태그를 추가하세요."
            );
            enabled = false;
            return;
        }

        // 커서 팔로워 자동 생성
        if (cursorFollower == null)
        {
            GameObject follower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            follower.name = "CursorFollower";
            follower.transform.localScale = Vector3.one * 0.5f;

            // 콜라이더 제거 (레이캐스트에 방해되지 않도록)
            Destroy(follower.GetComponent<Collider>());

            Renderer rend = follower.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = cursorColor;

            cursorFollower = follower.transform;
        }

        // 스폰 풀 초기화
        spawnedObjects = new GameObject[maxSpawnCount];
        spawnIndex = 0;
        spawnedCount = 0;
    }

    // =========================================================================
    // 매 프레임 업데이트
    // =========================================================================

    private void Update()
    {
        if (cam == null)
            return;

        // =================================================================
        // ScreenToWorldPoint 핵심 코드
        // =================================================================
        //
        // Camera.ScreenToWorldPoint(Vector3 position)
        //
        // position.x = 스크린 X (픽셀)
        // position.y = 스크린 Y (픽셀)
        // position.z = 카메라로부터의 거리 (depth) ← 핵심!
        //
        // z = 0이면 카메라 위치 자체가 반환됨 (가장 흔한 실수)
        // z = 10이면 카메라에서 10m 떨어진 평면 위의 월드 좌표

        // TODO 1: 마우스 스크린 좌표를 저장하고, z에 카메라로부터의 거리를 넣으세요
        currentScreenPos = Input.mousePosition;
        Vector3 screenPosWithDepth = currentScreenPos;
        screenPosWithDepth.z = distanceFromCamera;


        // 스크린 좌표 → 월드 좌표 변환
        // TODO 2: 깊이를 붙인 스크린 좌표를 월드 좌표로 바꾸세요
        currentWorldPos = cam.ScreenToViewportPoint(screenPosWithDepth);

        // 커서 팔로워를 월드 좌표로 이동
        if (cursorFollower != null)
        {
            // TODO 3: 커서 팔로워를 변환한 월드 좌표로 옮기세요
            cursorFollower.position = currentWorldPos;
        }

        // 좌클릭: 오브젝트 생성
        if (Input.GetMouseButtonDown(0))
        {
            SpawnObject(currentWorldPos);
        }

        UpdateUI();
    }

    // =========================================================================
    // 오브젝트 생성 (순환 풀 방식)
    // =========================================================================

    private void SpawnObject(Vector3 position)
    {
        // 기존 오브젝트 제거 (풀이 꽉 찼으면)
        if (spawnedObjects[spawnIndex] != null)
        {
            Destroy(spawnedObjects[spawnIndex]);
            spawnedCount--;
        }

        // 새 오브젝트 생성
        GameObject obj;
        if (spawnPrefab != null)
        {
            obj = Instantiate(spawnPrefab, position, Quaternion.identity);
        }
        else
        {
            obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.transform.position = position;
            obj.transform.localScale = Vector3.one * 0.3f;
            Renderer rend = obj.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = Color.cyan;
        }
        obj.name = $"Spawned_{spawnIndex}";

        spawnedObjects[spawnIndex] = obj;
        spawnIndex = (spawnIndex + 1) % maxSpawnCount;
        spawnedCount = Mathf.Min(spawnedCount + 1, maxSpawnCount);
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (cam == null && Camera.main != null)
            cam = Camera.main;
        if (cam == null)
            return;

        // 카메라에서 마우스 월드 좌표까지 선 그리기
        if (Application.isPlaying)
        {
            Gizmos.color = cursorColor;
            Gizmos.DrawLine(cam.transform.position, currentWorldPos);
            Gizmos.DrawWireSphere(currentWorldPos, 0.3f);

#if UNITY_EDITOR
            VectorGizmoHelper.DrawLabel(
                currentWorldPos + Vector3.up * 0.5f,
                $"World: ({currentWorldPos.x:F1}, {currentWorldPos.y:F1}, {currentWorldPos.z:F1})\n"
                    + $"Depth: {distanceFromCamera:F1}",
                cursorColor
            );
#endif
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
            $"[ScreenToWorldDemo] 마우스 → 월드 좌표 변환\n"
            + $"스크린: ({currentScreenPos.x:F0}, {currentScreenPos.y:F0})\n"
            + $"z (depth): <color=yellow>{distanceFromCamera:F1}</color>\n"
            + $"월드: <color=green>({currentWorldPos.x:F2}, {currentWorldPos.y:F2}, {currentWorldPos.z:F2})</color>\n"
            + $"생성된 오브젝트: {spawnedCount}/{maxSpawnCount}";
    }
}
