using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public GameObject impactPrefab; // isi: prefab ExplosionVFX (ledakan kecil di tanah)

    private float spinSpeed;
    private float killY;

    void Start()
    {
        spinSpeed = Random.Range(90f, 270f) * (Random.value < 0.5f ? -1f : 1f);
        GetComponent<Rigidbody2D>().gravityScale = Random.Range(0.85f, 1.25f);
        killY = -Camera.main.orthographicSize - 2f;
    }

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        if (transform.position.y < killY) Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Ledakan + SFX saat kena player diurus PlayerController (§1)
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("Platform"))
        {
            if (impactPrefab != null)
            {
                GameObject fx = Instantiate(impactPrefab, transform.position, Quaternion.identity);
                fx.transform.localScale = Vector3.one * 0.5f; // versi kecil, tanpa suara
            }
            Destroy(gameObject);
        }
    }
}