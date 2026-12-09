using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class HitFeedback : MonoBehaviour
{
    [SerializeField]
    private Volume hitVolume;

    [SerializeField]
    private float fadeDuration = 0.5f;

    private float timer;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            PlayHit();

        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            hitVolume.weight = Mathf.Clamp01(timer / fadeDuration);
        }
    }

    public void PlayHit()
    {
        timer = fadeDuration;
        hitVolume.weight = 1f;
    }
}
