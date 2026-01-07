using UnityEngine;
using UnityEngine.UI;

public class PlayerCtrl : MonoBehaviour {
    public float hareketHizi = 14;
    public float ziplamaHizi = 1300;
    private bool ziplamaDurum;
    private float move;
    private Rigidbody2D rb;
    private Animator anim;

    // --- PUAN, EFEKT VE SES ---
    public int skor = 0;
    public Text skorYazisi;
    public GameObject coinEfekti;
    public AudioClip coinSesi; //  Ses dosyasını buraya koydum
    private AudioSource audioSource; // Sesi çalacak bileşen

    void Start () {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        // Santa'nın üzerindeki Audio Source bileşenini bulma
        audioSource = GetComponent<AudioSource>(); 
    }

    void Update () {
        move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(move * hareketHizi, rb.linearVelocity.y);

        if (move < 0) transform.eulerAngles = new Vector3(0, 180, 0);
        else if (move > 0) transform.eulerAngles = new Vector3(0, 0, 0);

        if (Input.GetButtonDown("Jump") && !ziplamaDurum) {
            rb.AddForce(new Vector2(rb.linearVelocity.x, ziplamaHizi));
            ziplamaDurum = true;
        }
        
        if (anim != null) {
            anim.SetFloat("Hareket", Mathf.Abs(move));
            anim.SetBool("ziplamaDurum", ziplamaDurum);
        }
    }

    private void OnCollisionEnter2D (Collision2D other) {
        if (other.gameObject.CompareTag("Zemin")) {
            ziplamaDurum = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            skor += 1; 
            
            if(skorYazisi != null) skorYazisi.text = "Skor: " + skor.ToString();

            if(coinEfekti != null) Instantiate(coinEfekti, other.transform.position, Quaternion.identity);

            // --- SES ÇALMA KISMI ---
            if(audioSource != null && coinSesi != null) {
                // PlayOneShot: Üst üste para toplarsan sesler birbirini kesmez, üst üste biner.
                audioSource.PlayOneShot(coinSesi); 
            }

            Destroy(other.gameObject); 
        }
    }
}