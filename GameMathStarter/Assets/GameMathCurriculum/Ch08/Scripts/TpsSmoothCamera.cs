using UnityEngine;

public class TpsSmoothCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);
    [SerializeField] private float smoothTime = 0.3f;
    [SerializeField] private float rotationSpeed = 5f;

    private Vector3 velocity;

    void LateUpdate()
    {
        if (target == null)
            return;

        // TODO 1. 카메라의 목표 위치 계산
        Vector3 targetPosition = target.position + offset;

        // TODO 2. SmoothDamp를 이용한 카메라 이동
        transform.position = Vector3.SmoothDamp(
            transform.position, targetPosition,
            ref velocity, smoothTime);

        // TODO 3. 플레이어를 바라보는 방향 계산
        Vector3 direction = (target.position - transform.position).normalized;

        // TODO 4. 목표 회전값 계산
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // TODO 5. Slerp를 이용한 부드러운 회전
        transform.rotation = Quaternion.Slerp(
            transform.rotation, targetRotation,
            rotationSpeed * Time.deltaTime);
    }
}