// =============================================================================
// Assignment_RotationTrail.cs
// -----------------------------------------------------------------------------
// 심화 과제: Matrix4x4로 회전하는 팔 끝점의 월드 좌표를 구하고 궤적을 그리는 시스템
// 할 일: Update()의 TODO 1~3을 채운다. 나머지 코드는 완성되어 있다.
// 확인: Play하면 빨간 팔이 Z축을 중심으로 돌고, 끝점을 따라 하늘색 궤적이 꼬리처럼
//       그려지며, UI의 '궤적 길이'가 trailLength까지 올라가서 멈추면 성공.
// 씬: Ch03_Matrix
// =============================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// [심화 과제] Matrix4x4를 이용한 회전 궤적 시스템
/// </summary>
public class Assignment_RotationTrail : MonoBehaviour
{
    // =========================================================================
    // Inspector 설정
    // =========================================================================

    [Header("=== 회전 설정 ===")]
    [Tooltip("회전 반경 (원점에서 끝점까지)")]
    [Range(1f, 5f)]
    [SerializeField]
    private float armLength = 2f;

    [Tooltip("회전 각도 (Z축 기준)")]
    [Range(0f, 360f)]
    [SerializeField]
    private float rotationAngle = 0f;

    [Header("=== 궤적 설정 ===")]
    [Tooltip("기록할 궤적의 최대 길이 (프레임 수)")]
    [Range(5, 60)]
    [SerializeField]
    private int trailLength = 30;

    [Tooltip("궤적의 색상")]
    [SerializeField]
    private Color trailColor = new Color(0f, 1f, 1f, 1f);

    [Header("=== 자동 회전 ===")]
    [Tooltip("자동 회전 속도 (도/초)")]
    [Range(30f, 360f)]
    [SerializeField]
    private float rotationSpeed = 120f;

    [Tooltip("자동 회전을 활성화할지 여부")]
    [SerializeField]
    private bool autoRotate = true;

    [Header("=== UI 연결 ===")]
    [Tooltip("궤적 정보를 표시할 TMP_Text")]
    [SerializeField]
    private TMP_Text uiText;

    // 궤적 데이터
    private List<Vector3> trailPositions = new List<Vector3>();
    private Vector3 lastTipPos;

    // =========================================================================
    // 매 프레임 업데이트
    // =========================================================================

    private void Update()
    {
        // 자동 회전 활성화시 각도 자동 갱신
        if (autoRotate)
        {
            rotationAngle += rotationSpeed * Time.deltaTime;
            rotationAngle %= 360f;
        }

        // TODO 1: Matrix4x4.TRS로 변환 행렬을 만든다.
        //   힌트: Matrix4x4.TRS(위치, 회전, 스케일)
        //   힌트: 위치 = transform.position, 스케일 = Vector3.one
        //   힌트: 회전 = transform.rotation * Quaternion.Euler(0, 0, rotationAngle)  (오브젝트 회전 + Z축 회전)
        Matrix4x4 matrix = Matrix4x4.TRS(transform.position, transform.rotation * Quaternion.Euler(0, 0, rotationAngle), Vector3.one);
        Vector3 location = transform.position;
        Quaternion rotation = transform.rotation * Quaternion.Euler(0, 0, rotationAngle);

        // TODO 2: 팔 끝점(로컬 (0, armLength, 0))의 월드 좌표를 구한다.
        //   힌트: 행렬.MultiplyPoint3x4(new Vector3(0, armLength, 0))
        Vector3 tipPos = matrix.MultiplyPoint3x4(new Vector3(0, armLength, 0));

        // TODO 3: 끝점을 trailPositions에 추가하고, trailLength를 넘으면 가장 오래된 점을 지운다.
        //   힌트: trailPositions.Add(끝점), 가장 오래된 점 = 인덱스 0 → trailPositions.RemoveAt(0)
        //   힌트: Gizmos가 팔을 그릴 수 있게 lastTipPos = 끝점 도 넣는다
        trailPositions.Add(tipPos);
        if (trailPositions.Count > trailLength)
        {
            trailPositions.RemoveAt(0);
        }

        lastTipPos = tipPos;


        UpdateUI();
    }

    // =========================================================================
    // Gizmos 시각화
    // =========================================================================

    private void OnDrawGizmos()
    {
        if (!enabled)
            return;

        // 현재 회전 팔 라인
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, lastTipPos);

        // 궤적 라인
        if (trailPositions.Count > 1)
        {
            for (int i = 0; i < trailPositions.Count - 1; i++)
            {
                // 궤적이 점점 희미해지는 효과를 주기 위해 알파값 계산
                float alpha = (float)i / trailPositions.Count;
                Color fadeColor = new Color(trailColor.r, trailColor.g, trailColor.b, alpha);

                Gizmos.color = fadeColor;
                Gizmos.DrawLine(trailPositions[i], trailPositions[i + 1]);
            }
        }
    }

    // =========================================================================
    // UI 표시
    // =========================================================================

    private void UpdateUI()
    {
        if (uiText == null)
            return;

        uiText.text =
            $"[과제] Matrix4x4 회전 궤적\n"
            + $"회전 반경: {armLength:F2}\n"
            + $"회전 각도: {rotationAngle:F1}°\n"
            + $"궤적 길이: {trailPositions.Count} / {trailLength}\n"
            + $"회전 속도: {rotationSpeed:F0}°/sec";
    }
}
