// =============================================================================
// Assignment_UIPopup.cs
// -----------------------------------------------------------------------------
// 기본 과제: UI 팝업 등장/퇴장에 EaseOut/EaseIn 적용하기
// 할 일: UpdateAnimation()의 TODO 1~2, EaseOut()·EaseIn()의 TODO 3~4를 채운다.
//       나머지 코드(상태 전환, 키 입력, UI)는 완성되어 있다.
// 확인: Play 후 Space를 누르면 팝업이 커지며 나타나고(처음 빠르게 → 끝에서 천천히),
//       다시 Space를 누르면 줄어들며 사라지면(처음 천천히 → 끝에서 빠르게) 성공.
//       UI의 Scale·Alpha 값이 0~1 사이로 함께 바뀌어야 한다.
// 씬: Ch04_Interpolation
// =============================================================================

using TMPro;
using UnityEngine;

public class Assignment_UIPopup : MonoBehaviour
{
    // =========================================================================
    // 상태 열거형
    // =========================================================================
    private enum PopupState
    {
        Hidden, // 팝업이 완전히 숨겨짐
        Showing, // 등장 애니메이션 중
        Visible, // 팝업이 완전히 보임
        Hiding, // 퇴장 애니메이션 중
    }

    // =========================================================================
    // Inspector 설정
    // =========================================================================
    [Header("=== 애니메이션 설정 ===")]
    [SerializeField]
    private float animationDuration = 0.5f;

    [Tooltip("팝업 RectTransform (Canvas 하위 Panel)")]
    [SerializeField]
    private RectTransform popupPanel;

    [Tooltip("투명도를 조절할 CanvasGroup 컴포넌트")]
    [SerializeField]
    private CanvasGroup canvasGroup;

    [Header("=== UI 출력 ===")]
    [Tooltip("현재 상태/시간을 표시할 TextMeshPro UI")]
    [SerializeField]
    private TextMeshProUGUI stateText;

    // =========================================================================
    // 상태 추적 변수
    // =========================================================================
    private PopupState currentState = PopupState.Hidden;
    private float elapsedTime = 0f;

    // =========================================================================
    // Unity 라이프사이클
    // =========================================================================
    private void Start()
    {
        // 팝업 패널을 활성화하되 Scale=0, Alpha=0으로 숨긴 상태로 시작
        if (popupPanel != null)
        {
            popupPanel.gameObject.SetActive(true);
            popupPanel.localScale = Vector3.zero;
        }
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }

    private void Update()
    {
        // 입력 처리
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Space: 팝업 토글
            if (currentState == PopupState.Hidden || currentState == PopupState.Hiding)
            {
                ShowPopup();
            }
            else if (currentState == PopupState.Visible || currentState == PopupState.Showing)
            {
                HidePopup();
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Escape: 강제로 완전히 숨김
            currentState = PopupState.Hidden;
            elapsedTime = 0f;
            popupPanel.localScale = Vector3.zero;
            canvasGroup.alpha = 0f;
        }

        // 애니메이션 업데이트
        UpdateAnimation();

        // UI 업데이트
        UpdateUI();
    }

    // =========================================================================
    // 메인 메서드: 팝업 등장
    // =========================================================================
    private void ShowPopup()
    {
        if (currentState == PopupState.Showing || currentState == PopupState.Visible)
        {
            return; // 이미 보이고 있으면 무시
        }

        currentState = PopupState.Showing;
        elapsedTime = 0f;
    }

    // =========================================================================
    // 메인 메서드: 팝업 퇴장
    // =========================================================================
    private void HidePopup()
    {
        if (currentState == PopupState.Hiding || currentState == PopupState.Hidden)
        {
            return; // 이미 숨겨져 있으면 무시
        }

        currentState = PopupState.Hiding;
        elapsedTime = 0f;
    }

    // =========================================================================
    // 애니메이션 업데이트 (매 프레임 호출)
    // =========================================================================
    private void UpdateAnimation()
    {
        if (currentState == PopupState.Hidden || currentState == PopupState.Visible)
        {
            return; // 애니메이션 중이 아니면 업데이트 불필요
        }

        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / animationDuration);

        if (currentState == PopupState.Showing)
        {
            // TODO 1: EaseOut으로 t를 곡선으로 바꾼 뒤, Scale 0→1, Alpha 0→1로 보간한다.
            //   힌트: float easedT = EaseOut(t);
            //   힌트: popupPanel.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, easedT)
            //   힌트: canvasGroup.alpha = Mathf.Lerp(0f, 1f, easedT)
            float easedT = EaseOut(t);
            popupPanel.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, easedT);
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, easedT);

            if (t >= 1f)
            {
                // 애니메이션 완료 - 정확한 최종값 설정
                currentState = PopupState.Visible;
                popupPanel.localScale = Vector3.one;
                canvasGroup.alpha = 1f;
            }
        }
        else if (currentState == PopupState.Hiding)
        {
            // TODO 2: EaseIn으로 t를 곡선으로 바꾼 뒤, Scale 1→0, Alpha 1→0으로 보간한다.
            //   힌트: TODO 1과 같은 방법 — EaseIn(t)을 쓰고 Lerp의 시작·끝을 반대로
            float easedT = EaseIn(t);
            popupPanel.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, easedT);
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, easedT);
            if (t >= 1f)
            {
                // 애니메이션 완료 - 정확한 최종값 설정
                currentState = PopupState.Hidden;
                popupPanel.localScale = Vector3.zero;
                canvasGroup.alpha = 0f;
            }
        }
    }

    // =========================================================================
    // EaseOut 함수 — 처음엔 빠르고, 끝으로 갈수록 느려진다
    // =========================================================================
    private float EaseOut(float t)
    {
        // TODO 3: EaseOut 공식을 구현해 반환한다. (지금은 선형 t를 그대로 반환)
        //   힌트: EaseOut(t) = 1 - (1 - t)²
        //   힌트: 확인용 값 — t = 0.5 이면 0.75
        return 1 - (1 - t) * (1 - t);
    }

    // =========================================================================
    // EaseIn 함수 — 처음엔 느리고, 끝으로 갈수록 빨라진다
    // =========================================================================
    private float EaseIn(float t)
    {
        // TODO 4: EaseIn 공식을 구현해 반환한다. (지금은 선형 t를 그대로 반환)
        //   힌트: EaseIn(t) = t²
        //   힌트: 확인용 값 — t = 0.5 이면 0.25
        return t * t;
    }

    // =========================================================================
    // UI 업데이트
    // =========================================================================
    private void UpdateUI()
    {
        if (stateText == null)
            return;

        string stateLabel = currentState switch
        {
            PopupState.Hidden => "<color=red>Hidden</color>",
            PopupState.Showing => "<color=yellow>Showing</color>",
            PopupState.Visible => "<color=green>Visible</color>",
            PopupState.Hiding => "<color=orange>Hiding</color>",
            _ => "Unknown",
        };

        float progress = animationDuration > 0f ? (elapsedTime / animationDuration) : 0f;
        progress = Mathf.Clamp01(progress);

        stateText.text =
            $"<b>[과제] UI 팝업 애니메이션</b>\n"
            + $"상태: {stateLabel}\n"
            + $"진행도: {progress:P0}\n"
            + $"Scale: {popupPanel.localScale.x:F2}\n"
            + $"Alpha: {canvasGroup.alpha:F2}\n"
            + $"\n<color=#00FFFF><b>[ Space ] 토글  [ Esc ] 강제종료</b></color>";
    }
}
