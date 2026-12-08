using UnityEngine;

public class Assignment_BezierRandomMover : MonoBehaviour
{
    [SerializeField] private MoverUnit moverPrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private int spawnCount = 5;
    [SerializeField] private float minDuration = 1f;
    [SerializeField] private float maxDuration = 3f;

    public float randomRange = 5f;
    public float ratio = 0.5f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnMovers();
        }
    }

    private void SpawnMovers()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            var mover = Instantiate(
                moverPrefab,
                startPoint.position,
                Quaternion.identity);

            Vector3 p1 = GenerateRandomControlPoint(
                startPoint.position, endPoint.position, ratio);

            Vector3 p2 = GenerateRandomControlPoint(
                startPoint.position, endPoint.position, ratio);

            float duration = Random.Range(minDuration, maxDuration);

            mover.Init(startPoint.position, p1, p2,
                       endPoint.position, duration);
        }
    }

    private Vector3 GenerateRandomControlPoint(
        Vector3 start, Vector3 end, float ratio)
    {
        Vector3 basepoint = Vector3.Lerp(start, end, ratio);

        Vector3 randomOffset = new Vector3(
            Random.Range(-randomRange, randomRange),
            Random.Range(-randomRange, randomRange),
            Random.Range(-randomRange, randomRange));

        return basepoint + randomOffset;
    }
}