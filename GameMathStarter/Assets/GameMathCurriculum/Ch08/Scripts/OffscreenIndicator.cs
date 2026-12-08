using UnityEngine;

public class OffscreenIndicator : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform[] targets;
    [SerializeField] private RectTransform[] indicators;
    [SerializeField] private float padding = 30f;

    void LateUpdate()
    {
        if (mainCamera == null || targets == null || indicators == null)
            return;

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null || indicators[i] == null)
                continue;

            // TODO 1. 타겟의 월드 좌표를 스크린 좌표로 변환
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(targets[i].position);

            // TODO 2. 타겟이 화면 내부에 있는지 판별
            bool isOnScreen =
                screenPosition.z > 0 &&
                screenPosition.x >= 0 &&
                screenPosition.x <= Screen.width &&
                screenPosition.y >= 0 &&
                screenPosition.y <= Screen.height;

            // TODO 3. 인디케이터 표시 여부
            if (isOnScreen)
            {
                indicators[i].gameObject.SetActive(false);
            }
            else
            {
                indicators[i].gameObject.SetActive(true);

                // TODO 4. 화면 중심과 타겟 방향 계산
                Vector2 screenCenter = new Vector2(
                    Screen.width * 0.5f,
                    Screen.height * 0.5f);

                Vector2 direction = (Vector2)screenPosition - screenCenter;

                // TODO 5. 카메라 뒤쪽 타겟 방향 보정
                if (screenPosition.z < 0)
                {
                    direction = -direction;
                }

                // 방향이 없는 경우 아래쪽으로 표시
                if (direction.sqrMagnitude < 0.0001f)
                {
                    direction = Vector2.down;
                }

                direction.Normalize();

                // TODO 6. 화면 가장자리 위치 계산
                float halfWidth = Screen.width * 0.5f - padding;
                float halfHeight = Screen.height * 0.5f - padding;

                float scaleX = halfWidth / Mathf.Abs(direction.x);
                float scaleY = halfHeight / Mathf.Abs(direction.y);

                float scale = Mathf.Min(scaleX, scaleY);

                Vector2 edgePosition = screenCenter + direction * scale;

                indicators[i].position = new Vector3(
                    edgePosition.x, edgePosition.y, 0f);

                // TODO 7. 인디케이터 회전
                float angle = Mathf.Atan2(direction.y, direction.x)
                              * Mathf.Rad2Deg;

                indicators[i].rotation = Quaternion.Euler(0f, 0f, angle + 90f);
            }
        }
    }
}