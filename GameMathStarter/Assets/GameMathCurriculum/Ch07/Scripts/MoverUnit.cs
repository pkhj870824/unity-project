using UnityEngine;

public class MoverUnit : MonoBehaviour
{
    private Vector3 p0, p1, p2, p3;
    private float duration;
    private float elapsedTime;
    private bool isInitialized;

    private void Awake()
    {
        Color color = Random.ColorHSV(
            0f, 1f,
            0.6f, 1f,
            0.7f, 1f);

        MeshRenderer renderer = GetComponent<MeshRenderer>();

        if (renderer != null)
        {
            renderer.material.color = color;
        }

        TrailRenderer trail = GetComponent<TrailRenderer>();

        if (trail != null)
        {
            trail.startColor = color;
            trail.endColor = new Color(
                color.r, color.g, color.b, 0f);
        }
    }

    public void Init(Vector3 p0, Vector3 p1,
                     Vector3 p2, Vector3 p3, float duration)
    {
        this.p0 = p0;
        this.p1 = p1;
        this.p2 = p2;
        this.p3 = p3;

        this.duration = duration;
        elapsedTime = 0f;

        transform.position = p0;
        isInitialized = true;
    }

    void Update()
    {
        if (!isInitialized)
            return;

        elapsedTime += Time.deltaTime;

        float t = Mathf.Clamp(
            elapsedTime / duration, 0f, 1f);

        transform.position = cubicBezier(
            p0, p1, p2, p3, t);

        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }

    private Vector3 cubicBezier(
        Vector3 p0, Vector3 p1,
        Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 point = uuu * p0;
        point += 3f * uu * t * p1;
        point += 3f * u * tt * p2;
        point += ttt * p3;

        return point;
    }
}