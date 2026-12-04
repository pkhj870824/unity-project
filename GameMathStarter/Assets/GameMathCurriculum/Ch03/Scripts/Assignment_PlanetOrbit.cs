// =============================================================================
// Assignment_PlanetOrbit.cs
// -----------------------------------------------------------------------------
// 기본 과제: Matrix4x4.TRS와 MultiplyPoint3x4로 행성-위성 궤도 구현
// 할 일: Update()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: Play하면 행성이 노란 원을 따라, 위성이 행성 주위의 하늘색 원을 따라 돌고,
//       UI의 '위성 로컬 오프셋' 길이가 항상 위성 공전 반경과 같으면 성공.
// 씬: Ch03_Matrix
// =============================================================================

using TMPro;
using UnityEngine;

/// <summary>
/// [기본 과제] 행성-위성 궤도 시스템
/// </summary>
public class Assignment_PlanetOrbit : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 행성 설정 ===")]
    [Tooltip("행성이 공전할 중심점")]
    [SerializeField]
    private Vector3 orbitCenter = Vector3.zero;

    [Tooltip("중심점을 기준으로 한 행성의 공전 반경")]
    [Range(3f, 15f)]
    [SerializeField]
    private float planetOrbitRadius = 5f;

    [Tooltip("행성의 공전 속도 (도/초)")]
    [Range(10f, 180f)]
    [SerializeField]
    private float planetOrbitSpeed = 30f;

    [Header("=== 위성 설정 ===")]
    [Tooltip("행성을 공전하는 위성 오브젝트")]
    [SerializeField]
    private Transform satellite;

    [Tooltip("행성을 기준으로 한 위성의 공전 반경")]
    [Range(1f, 5f)]
    [SerializeField]
    private float satelliteOrbitRadius = 2f;

    [Tooltip("위성의 공전 속도 (도/초)")]
    [Range(30f, 360f)]
    [SerializeField]
    private float satelliteOrbitSpeed = 90f;

    [Header("=== UI 연결 ===")]
    [Tooltip("궤도 정보를 표시할 TMP_Text")]
    [SerializeField]
    private TMP_Text uiText;

    [Header("=== 디버그 정보 (읽기 전용) ===")]
    [Tooltip("행성의 월드 좌표")]
    [SerializeField]
    private Vector3 planetWorldPos = Vector3.zero;

    [Tooltip("위성의 로컬 오프셋 (행성 기준, 행렬 계산 결과)")]
    [SerializeField]
    private Vector3 satelliteLocalPos = Vector3.zero;

    [Tooltip("위성의 월드 좌표")]
    [SerializeField]
    private Vector3 satelliteWorldPos = Vector3.zero;

    // =========================================================================
    // 매 프레임 업데이트
    // =========================================================================

    private void Update()
    {
        // TODO 1: 행렬로 행성의 공전 위치를 구해 transform.position에 넣는다.
        //   힌트: 회전 각도(도) = Time.time * planetOrbitSpeed
        //   힌트: 행렬 = Matrix4x4.TRS(orbitCenter, Quaternion.Euler(0f, 각도, 0f), Vector3.one)
        //   힌트: 위치 = 행렬.MultiplyPoint3x4(new Vector3(planetOrbitRadius, 0f, 0f))

        float rotateDegree = Time.time * planetOrbitSpeed;
        Matrix4x4 matrix = Matrix4x4.TRS(orbitCenter, Quaternion.Euler(0f, rotateDegree, 0f), Vector3.one);
        Vector3 locate = matrix.MultiplyPoint3x4(new Vector3(planetOrbitRadius, 0f, 0f));
        transform.position = locate;

        // TODO 2: 같은 방법으로 위성의 위치를 구해 satellite.position에 넣는다. (satellite가 null이면 건너뛴다)
        //   힌트: TODO 1과 같은 패턴 — 공전 중심만 행성의 현재 위치(transform.position)로 바꾼다
        //   힌트: 속도·반경은 satelliteOrbitSpeed, satelliteOrbitRadius
        if (satellite != null)
        {
            float satelliteRotateDegree = Time.time * satelliteOrbitSpeed;

            Matrix4x4 satelliteMatrix = Matrix4x4.TRS(transform.position, Quaternion.Euler(0f, satelliteRotateDegree, 0f), Vector3.one);

            Vector3 satelliteLocate = satelliteMatrix.MultiplyPoint3x4(new Vector3(satelliteOrbitRadius, 0f, 0f));

            satellite.position = satelliteLocate;
        }

        // TODO 3: 디버그 정보 3개(planetWorldPos, satelliteLocalPos, satelliteWorldPos)를 채운다.
        //   힌트: 위성 로컬 오프셋(행성 기준) = satellite.position - transform.position
        //   힌트: satellite가 null이면 Vector3.zero


        planetWorldPos = transform.position;

        if (satellite != null)
        {
            satelliteLocalPos = satellite.position - transform.position;
            satelliteWorldPos = satellite.position;
        }
        else
        {
            satelliteLocalPos = Vector3.zero;
            satelliteWorldPos = Vector3.zero;
        }

        UpdateUI();

    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        // 중심점에서 행성까지의 궤도 원
        VectorGizmoHelper.DrawCircleXZ(orbitCenter, planetOrbitRadius, new Color(1f, 1f, 0f, 0.3f));

        // 중심점 → 행성 선
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(orbitCenter, transform.position);

        // 행성 → 위성 선
        if (satellite != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, satellite.position);

            // 행성을 중심으로 한 위성의 궤도 원
            VectorGizmoHelper.DrawCircleXZ(transform.position, satelliteOrbitRadius, new Color(0f, 1f, 1f, 0.3f));
        }

        // 중심점 마커
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(orbitCenter, 0.3f);
    }

    // =========================================================================
    // UI 표시
    // =========================================================================

    private void UpdateUI()
    {
        if (uiText == null)
            return;

        uiText.text =
            $"[과제] 행성-위성 궤도\n"
            + $"\n<color=yellow>행성 월드 좌표:</color>\n"
            + $"  ({planetWorldPos.x:F2}, {planetWorldPos.y:F2}, {planetWorldPos.z:F2})\n"
            + $"\n<color=#00FFFF>위성 로컬 오프셋 (행성 기준):</color>\n"
            + $"  ({satelliteLocalPos.x:F2}, {satelliteLocalPos.y:F2}, {satelliteLocalPos.z:F2})\n"
            + $"\n<color=#00FFFF>위성 월드 좌표:</color>\n"
            + $"  ({satelliteWorldPos.x:F2}, {satelliteWorldPos.y:F2}, {satelliteWorldPos.z:F2})";
    }
}
