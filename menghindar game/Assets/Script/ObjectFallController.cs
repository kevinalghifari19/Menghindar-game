using UnityEngine;

public class ObjectFallController : MonoBehaviour
{
    public GameObject fallingObject;
    [Tooltip("Jarak antar spawn (detik). Kecil = sulit. 0.1 = 10 bom/detik.")]
    public float spawnInterval = 0.1f;

    private float minX, maxX, spawnY;

    void Start()
    {
        Camera cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect;
        minX = -halfWidth + 0.5f;
        maxX = halfWidth - 0.5f;
        spawnY = cam.orthographicSize + 1.5f; // sedikit di atas tepi layar

        InvokeRepeating(nameof(Fall), spawnInterval, spawnInterval);
    }

    void Fall()
    {
        Instantiate(fallingObject, new Vector3(Random.Range(minX, maxX), spawnY, 0f), Quaternion.identity);
    }
}