using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class HitEffectSpawner : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem hitEffectPrefab;

    [SerializeField]
    private Camera viewCamera;

    [SerializeField]
    private float maxDistance = 100f;

    private ObjectPool<ParticleSystem> pool;

    private void Awake()
    {
        pool = new ObjectPool<ParticleSystem>(
            createFunc: CreateEffect,
            actionOnGet: effect => effect.gameObject.SetActive(true),
            actionOnRelease: effect => effect.gameObject.SetActive(false),
            actionOnDestroy: effect => Destroy(effect.gameObject),
            defaultCapacity: 8,
            maxSize: 32
        );
    }

    private ParticleSystem CreateEffect()
    {
        ParticleSystem effect = Instantiate(hitEffectPrefab, transform);
        effect.gameObject.AddComponent<PooledEffect>().Init(pool, effect);
        return effect;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return;

        Ray ray = viewCamera.ScreenPointToRay(mouse.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            Spawn(hit.point, hit.normal);
    }

    public void Spawn(Vector3 position, Vector3 normal)
    {
        ParticleSystem effect = pool.Get();
        effect.transform.SetPositionAndRotation(position, Quaternion.LookRotation(normal));
        effect.Play();
    }
}
