using UnityEngine;

public class ExplosionVFX : MonoBehaviour
{
    [Tooltip("Cadangan durasi hidup (detik), dipakai jika gagal membaca panjang clip.")]
    public float lifetime = 0.6f;

    void Start()
    {
        // Hancurkan diri sendiri tepat setelah animasi selesai
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            AnimatorClipInfo[] info = anim.GetCurrentAnimatorClipInfo(0);
            if (info.Length > 0 && info[0].clip != null)
                lifetime = info[0].clip.length;
        }
        Destroy(gameObject, lifetime);
    }
}