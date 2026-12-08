// =============================================================================
// SplineFollower.cs
// -----------------------------------------------------------------------------
// 목적: Unity Splines 패키지의 SplineContainer를 이용하여 오브젝트를 스플라인
//       경로 따라 이동시키는 데모. 접선 방향으로 자동 회전 지원.
// 사용법: SplineContainer가 부착된 게임 오브젝트에 추가하고, mover에 이동할 오브젝트 할당
// 씬: Ch07_CurvesSplines
// =============================================================================

using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

/// <summary>
/// SplineContainer의 스플라인 경로를 따라 오브젝트를 이동시킵니다.
/// 접선(tangent) 방향으로 자동 회전하며, duration으로 이동 속도를 조절합니다.
/// </summary>
[RequireComponent(typeof(SplineContainer))]
public class SplineFollower : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 이동 설정 ===")]
    [Tooltip("스플라인 경로를 따라 이동할 오브젝트")]
    [SerializeField]
    private Transform mover;

    [Tooltip("전체 경로 이동에 걸리는 시간 (초)")]
    [Range(1f, 20f)]
    [SerializeField]
    private float duration = 5f;

    // =========================================================================
    // 내부 상태
    // =========================================================================

    private SplineContainer splineContainer;
    private float t;

    // =========================================================================
    // 초기화
    // =========================================================================

    private void Start()
    {
        splineContainer = GetComponent<SplineContainer>();
    }

    // =========================================================================
    // 매 프레임 업데이트
    // =========================================================================

    private void Update()
    {
        if (mover == null || splineContainer == null)
            return;
        if (splineContainer.Spline == null || splineContainer.Spline.Count < 2)
            return;

        // 시간 기반 t 값 진행 (0~1 순환)
        t += Time.deltaTime / duration;
        t = Mathf.Repeat(t, 1f);

        // SplineContainer.Evaluate: 월드 스페이스로 position, tangent, up 반환
        // (SplineUtility.Evaluate는 로컬 스페이스이므로 사용하지 않는다)
        if (
            !splineContainer.Evaluate(splineContainer.Spline, t, out float3 position, out float3 tangent, out float3 up)
        )
            return;

        mover.position = position;

        // 접선 방향으로 회전 (진행 방향을 바라봄)
        if (math.length(tangent) > 0.001f)
            mover.rotation = Quaternion.LookRotation(tangent, up);
    }
}
