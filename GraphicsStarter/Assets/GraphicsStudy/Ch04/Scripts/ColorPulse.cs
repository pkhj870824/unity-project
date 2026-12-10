using UnityEngine;

public class ColorPulse : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField]
    private Color colorA = Color.white;

    [SerializeField]
    private Color colorB = Color.red;

    private Material material;

    private void Start()
    {
        material = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        float t = (Mathf.Sin(Time.time * 3f) + 1f) * 0.5f;
        material.SetColor(BaseColorId, Color.Lerp(colorA, colorB, t));
    }
}
