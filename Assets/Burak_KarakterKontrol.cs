using UnityEngine;

public class Burak_KarakterKontrol : MonoBehaviour
{
    [Header("Hareket Ayarlari")]
    public float burak_HareketHizi = 5f;
    public float burak_ZiplamaGucu = 10f;

    private Rigidbody2D burak_Rb;
    private Animator burak_Anim;
    private bool burak_YerdeMi;
    private Vector3 burak_BaslangicOlcek;

    void Start()
    {
        burak_Rb = GetComponent<Rigidbody2D>();
        burak_Anim = GetComponent<Animator>();
        burak_BaslangicOlcek = transform.localScale;
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        burak_Rb.linearVelocity = new Vector2(h * burak_HareketHizi, burak_Rb.linearVelocity.y);

        if (burak_Anim != null)
        {
            burak_Anim.SetFloat("Burak_Speed", Mathf.Abs(h));
        }

        if (h > 0)
            transform.localScale = burak_BaslangicOlcek;
        else if (h < 0)
            transform.localScale = new Vector3(-burak_BaslangicOlcek.x, burak_BaslangicOlcek.y, burak_BaslangicOlcek.z);

        if (Input.GetButtonDown("Jump") && burak_YerdeMi)
        {
            burak_Rb.linearVelocity = Vector2.up * burak_ZiplamaGucu;
            burak_YerdeMi = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Burak_Zemin_Tag"))
        {
            burak_YerdeMi = true;
        }
    }
}