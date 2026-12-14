using UnityEngine;
using UnityEngine.Pool;

public class PooledEffect : MonoBehaviour
{
    private IObjectPool<ParticleSystem> pool;
    private ParticleSystem effect;

    public void Init(IObjectPool<ParticleSystem> owner, ParticleSystem system)
    {
        pool = owner;
        effect = system;
    }

    private void OnParticleSystemStopped()
    {
        pool.Release(effect);
    }
}
