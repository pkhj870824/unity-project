using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class VfxControl : MonoBehaviour
{
    VisualEffect vfx;

    static readonly int SpawnRateId = Shader.PropertyToID("SpawnRate");

    [Header("실시간 분출량 조절")]
    [SerializeField]
    float spawnRate = 30f;

    [SerializeField]
    float rampPerSecond = 300f;

    [SerializeField]
    float maxRate = 5000f;

    void Awake()
    {
        vfx = GetComponent<VisualEffect>();

        ApplySpawnRate();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        if (kb.spaceKey.wasPressedThisFrame)
            vfx.SendEvent("OnExplode");

        if (kb.pKey.wasPressedThisFrame)
            vfx.pause = !vfx.pause;
        if (kb.rKey.wasPressedThisFrame)
            vfx.Reinit();

        float dir = (kb.upArrowKey.isPressed ? 1f : 0f) - (kb.downArrowKey.isPressed ? 1f : 0f);
        if (dir != 0f)
        {
            spawnRate = Mathf.Clamp(spawnRate + dir * rampPerSecond * Time.deltaTime, 0f, maxRate);
            ApplySpawnRate();
        }
    }

    void ApplySpawnRate()
    {
        if (vfx.HasFloat(SpawnRateId))
            vfx.SetFloat(SpawnRateId, spawnRate);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 320, 24), $"SpawnRate: {spawnRate:0} /s  (↑/↓ 조절 · Space 폭발)");
    }
}
