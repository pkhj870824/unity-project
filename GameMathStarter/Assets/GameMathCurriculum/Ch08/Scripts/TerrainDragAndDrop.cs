using UnityEngine;

public class TerrainDragAndDrop : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Terrain terrain;
    [SerializeField] private Transform[] dropZones;
    [SerializeField] private LayerMask groundLayer;

    [Header("설정")]
    [SerializeField] private float dropRadius = 20f;
    [SerializeField] private float smoothTime = 0.3f;

    private Transform selectedObject;
    private Vector3 originalPosition;
    private Vector3 velocity;

    private float heightOffset;
    private bool isDragging;
    private bool isReturning;

    private void Update()
    {
        // 복귀 중에는 다른 오브젝트를 선택하지 않는다.
        if (isReturning)
        {
            ReturnToOrigin();
            return;
        }

        // 마우스 좌클릭
        if (Input.GetMouseButtonDown(0))
        {
            SelectObject();
        }

        // 마우스를 누르고 있는 동안
        if (isDragging && Input.GetMouseButton(0))
        {
            DragObject();
        }

        // 마우스 버튼을 놓았을 때
        if (isDragging && Input.GetMouseButtonUp(0))
        {
            DropObject();
        }
    }

    // =====================================================
    // 1. 오브젝트 선택
    // =====================================================
    private void SelectObject()
    {
        Ray ray = mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.CompareTag("Draggable"))
            {
                selectedObject = hit.transform;

                // 드래그 이전 위치 저장
                originalPosition = selectedObject.position;

                // 오브젝트가 지형에 파묻히지 않도록 높이 저장
                heightOffset = hit.collider.bounds.extents.y;

                velocity = Vector3.zero;
                isDragging = true;
            }
        }
    }

    // =====================================================
    // 2. 지형 위에서 드래그
    // =====================================================
    private void DragObject()
    {
        Ray ray = mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            Mathf.Infinity,
            groundLayer))
        {
            if (hit.collider.CompareTag("Ground"))
            {
                selectedObject.position =
                    hit.point + Vector3.up * heightOffset;
            }
        }
    }

    // =====================================================
    // 3. 드롭존 배치 여부 확인
    // =====================================================
    private void DropObject()
    {
        isDragging = false;

        Transform nearestDropZone = null;
        float nearestDistance = float.MaxValue;

        // 모든 드롭존을 검사한다.
        foreach (Transform dropZone in dropZones)
        {
            if (dropZone == null)
                continue;

            Vector3 objectPosition = selectedObject.position;
            Vector3 zonePosition = dropZone.position;

            // 높이를 제외하고 X, Z 거리만 비교한다.
            objectPosition.y = 0f;
            zonePosition.y = 0f;

            float distance = Vector3.Distance(
                objectPosition,
                zonePosition
            );

            // 허용 반경 안에 있는 가장 가까운 드롭존
            if (distance <= dropRadius &&
                distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestDropZone = dropZone;
            }
        }

        // 배치 성공
        if (nearestDropZone != null)
        {
            Vector3 snapPosition = nearestDropZone.position;

            // 드롭존 위치의 지형 높이 계산
            snapPosition.y =
                terrain.SampleHeight(snapPosition)
                + terrain.transform.position.y
                + heightOffset;

            selectedObject.position = snapPosition;
            selectedObject = null;
        }
        // 배치 실패
        else
        {
            velocity = Vector3.zero;
            isReturning = true;
        }
    }

    // =====================================================
    // 4. 지형 표면을 따라 원래 위치로 복귀
    // =====================================================
    private void ReturnToOrigin()
    {
        Vector3 current = selectedObject.position;
        Vector3 target = originalPosition;

        // 수평 이동만 계산하기 위해 Y값 제거
        current.y = 0f;
        target.y = 0f;

        // 원래 위치를 향해 부드럽게 이동
        Vector3 nextPosition = Vector3.SmoothDamp(
            current,
            target,
            ref velocity,
            smoothTime
        );

        // 복귀 완료 확인
        if (Vector3.Distance(nextPosition, target) < 0.05f)
        {
            selectedObject.position = originalPosition;

            selectedObject = null;
            velocity = Vector3.zero;
            isReturning = false;

            return;
        }

        // 이동할 위치의 지형 높이 계산
        nextPosition.y =
            terrain.SampleHeight(nextPosition)
            + terrain.transform.position.y
            + heightOffset;

        selectedObject.position = nextPosition;
    }
}