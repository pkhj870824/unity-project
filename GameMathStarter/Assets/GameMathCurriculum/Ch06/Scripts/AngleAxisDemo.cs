// =============================================================================
// AngleAxisDemo.cs
// -----------------------------------------------------------------------------
// 목적: Quaternion.AngleAxis를 사용한 임의 축 회전 데모 (수업용 따라하기)
// 할 일: Update()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: 큐브가 Inspector의 회전축을 중심으로 돌고, UI의 쿼터니언 (x, y, z, w) 값이 바뀌면 성공.
// 씬: Ch06_Quaternion
// =============================================================================

using TMPro;
using UnityEngine;

public class AngleAxisDemo : MonoBehaviour
{
    [Header("=== 회전 축 설정 ===")]
    [SerializeField]
    private Vector3 rotationAxis = Vector3.up;

    [SerializeField]
    [Range(0f, 360f)]
    private float rotationAngle = 0f;

    [SerializeField]
    private bool autoRotate = false;

    [SerializeField]
    [Range(10f, 360f)]
    private float rotateSpeed = 90f;

    [Header("=== 시각화 ===")]
    [SerializeField]
    private bool showAxis = true;

    [SerializeField]
    [Range(1f, 5f)]
    private float axisLength = 3f;

    [Header("=== UI 연결 ===")]
    [SerializeField]
    private TMP_Text uiInfoText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [SerializeField]
    private float currentAngle = 0f;

    [SerializeField]
    private Vector4 currentQuaternion;

    private float accumulatedAngle = 0f;

    private void Update()
    {
        if (autoRotate)
        {
            // TODO 1: 자동 회전일 때 매 프레임 각도를 누적하고 0~360도로 감싸세요
            accumulatedAngle += rotateSpeed * Time.deltaTime;
            accumulatedAngle %= 360f;
            currentAngle = accumulatedAngle;
        }
        else
        {
            accumulatedAngle = rotationAngle;
            currentAngle = rotationAngle;
        }

        // 정규화된 축으로 AngleAxis 쿼터니언 생성
        // TODO 2: 회전축을 정규화해 AngleAxis 쿼터니언을 만들고 오브젝트에 적용하세요
        Vector3 normalizedAxis = rotationAxis.normalized;

        Quaternion angleAxisQuat = Quaternion.AngleAxis(currentAngle, normalizedAxis);

        // 디버그 정보 저장
        // TODO 3: 쿼터니언의 네 성분(x, y, z, w)을 currentQuaternion에 저장하세요
        currentQuaternion = new Vector4(angleAxisQuat.x, angleAxisQuat.y, angleAxisQuat.z, angleAxisQuat.w);
        transform.rotation = angleAxisQuat;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (uiInfoText == null)
            return;

        Vector3 normalizedAxis = rotationAxis.normalized;
        string axisStr = $"({normalizedAxis.x:F2}, {normalizedAxis.y:F2}, {normalizedAxis.z:F2})";

        uiInfoText.text =
            $"[AngleAxisDemo]\n"
            + $"회전축: {axisStr}\n"
            + $"회전각: {currentAngle:F1}°\n"
            + $"\n<color=#00FFFF>쿼터니언: "
            + $"({currentQuaternion.x:F3}, {currentQuaternion.y:F3}, "
            + $"{currentQuaternion.z:F3}, {currentQuaternion.w:F3})</color>";
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        if (!Application.isPlaying)
            return;

        DrawAngleAxisGizmos(transform.position, rotationAxis, currentAngle);
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            DrawAngleAxisGizmos(transform.position, rotationAxis, currentAngle);
        }
    }

    private void DrawAngleAxisGizmos(Vector3 pos, Vector3 axis, float angle)
    {
        if (!showAxis)
            return;

        Vector3 normalizedAxis = axis.normalized;

        // 회전축 표시 (노란색 선)
        Gizmos.color = Color.yellow;
        VectorGizmoHelper.DrawArrow(pos, pos + normalizedAxis * axisLength, Color.yellow, 0.2f, 20f);

        // 회전 경로 표시 (흰색 원호)
        // 축에 수직인 평면에서 원 그리기
        Vector3 perp1 = Mathf.Abs(normalizedAxis.x) < 0.9f ? Vector3.right : Vector3.up;
        Vector3 perp2 = Vector3.Cross(normalizedAxis, perp1).normalized;
        perp1 = Vector3.Cross(perp2, normalizedAxis).normalized;

        int segments = 32;
        float radius = 1.5f;
        Gizmos.color = Color.white;

        for (int i = 0; i < segments; i++)
        {
            float t1 = (float)i / segments * Mathf.PI * 2f;
            float t2 = (float)(i + 1) / segments * Mathf.PI * 2f;

            Vector3 p1 = pos + (Mathf.Cos(t1) * perp1 + Mathf.Sin(t1) * perp2) * radius;
            Vector3 p2 = pos + (Mathf.Cos(t2) * perp1 + Mathf.Sin(t2) * perp2) * radius;

            Gizmos.DrawLine(p1, p2);
        }

        // 현재 회전 위치 표시
        float angleRad = angle * Mathf.Deg2Rad;
        Vector3 currentPos = pos + (Mathf.Cos(angleRad) * perp1 + Mathf.Sin(angleRad) * perp2) * radius;
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(currentPos, 0.1f);

        // 축에서 현재 위치로 선 그리기
        Gizmos.color = Color.red;
        Gizmos.DrawLine(pos, currentPos);
    }
#endif
}
