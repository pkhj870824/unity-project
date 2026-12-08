using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private InputActionReference moveAction;

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }

    void Update()
    {
        // 1. 이동 입력 받기
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // 2. XZ 평면 이동 방향 계산
        Vector3 moveDirection = new Vector3(input.x, 0f, input.y);

        // 3. 대각선 이동 속도 보정
        moveDirection.Normalize();

        // 4. 플레이어 이동
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
}