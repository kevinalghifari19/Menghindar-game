using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float movementSpeed = 10f;
    public GameObject explosionPrefab; // isi dengan prefab ExplosionVFX (§4)

    public event Action playerDied;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Collider2D col;
    private float horizontalInput;
    private float minX, maxX;
    private bool isDead;

    private static readonly int IsRunning = Animator.StringToHash("isRunning");

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        col = GetComponent<Collider2D>();

        // Batas layar otomatis mengikuti kamera (tidak perlu objek dinding)
        Camera cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect;
        float ext = col.bounds.extents.x;
        minX = -halfWidth + ext;
        maxX = halfWidth - ext;
    }

    void Update()
    {
        if (isDead) return;

        horizontalInput = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontalInput = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontalInput = 1f;

        // Sprite default hadap kanan -> flipX saat ke kiri
        if (horizontalInput < 0) spriteRenderer.flipX = true;
        else if (horizontalInput > 0) spriteRenderer.flipX = false;

        // Penggerak animasi idle <-> run
        if (animator != null) animator.SetBool(IsRunning, horizontalInput != 0f);
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.linearVelocity = new Vector2(horizontalInput * movementSpeed, rb.linearVelocity.y);

        // Clamp posisi supaya tidak tembus layar
        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        rb.position = pos;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Object"))
        {
            isDead = true;
            if (explosionPrefab != null)
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayExplosion();

            playerDied?.Invoke();
            Destroy(gameObject);
        }
    }
}