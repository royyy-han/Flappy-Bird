using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Digunakan untuk memuat ulang atau pindah level (Scene)
using UnityEngine.UI;              // Digunakan untuk mengakses elemen UI seperti Text

public class PlayerController : MonoBehaviour
{
    // Komponen fisika 2D agar karakter bisa jatuh (gravitasi) dan melompat
    Rigidbody2D rb;

    // Kekuatan lompat yang bisa diatur langsung dari Inspector Unity
    public float jumpForce;

    // Tampilan antarmuka (UI) yang muncul saat pemain kalah
    public GameObject LoseScreenUI;

    // Variabel penyimpan angka skor saat ini dan skor tertinggi
    public int score, HighScore;
    
    // Referensi ke teks UI di layar untuk menampilkan angka skor
    public Text scoreUI, HighScoreUI;
    
    // Kata kunci untuk menyimpan dan memuat data skor tertinggi ke memori perangkat
    string HIGHSCORE = "HIGHSCORE";
    
    private void Awake()
    {
        // Menyambungkan variabel rb dengan komponen Rigidbody2D yang ada di karakter
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Memuat skor tertinggi dari memori penyimpanan perangkat saat game baru dimulai
        HighScore = PlayerPrefs.GetInt(HIGHSCORE);
    }

    void Update()
    {
        // Memanggil fungsi lompat setiap saat (setiap frame)
        PlayerJump();
    }

    void PlayerJump()
    {
        // Mengecek apakah pemain menekan klik kiri mouse atau menyentuh layar
        if (Input.GetMouseButtonDown(0))
        {
            // Memainkan efek suara indeks ke-0 (suara lompat)
            AudioManager.singleton.PlaySound(0);
            
            // Memberikan dorongan kecepatan ke arah atas (melompat)
            rb.velocity = Vector2.up * jumpForce;
        }
    }

    private void PlayerLose()
    {
        // Memainkan efek suara indeks ke-1 (suara menabrak/kalah)
        AudioManager.singleton.PlaySound(1);
        
        // Mengecek apakah skor saat ini lebih besar dari skor tertinggi sebelumnya
        if (score > HighScore) 
        {
            // Jika ya, perbarui skor tertinggi dan simpan ke memori perangkat
            HighScore = score;
            PlayerPrefs.SetInt(HIGHSCORE, HighScore);
        }
        
        // Menampilkan teks skor tertinggi di layar kekalahan
        HighScoreUI.text = "HighScore: " + HighScore.ToString();
        
        // Memunculkan panel layar kalah (Game Over)
        LoseScreenUI.SetActive(true);
        
        // Menghentikan waktu permainan (membuat game pause/berhenti bergerak)
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        // Mengembalikan waktu berjalan normal (agar tidak pause lagi)
        Time.timeScale = 1;
        
        // Memuat ulang level (Scene) yang sedang aktif saat ini dari awal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void AddScore()
    {
        // Memainkan efek suara indeks ke-2 (suara dapat poin)
        AudioManager.singleton.PlaySound(2);
        
        // Menambah nilai skor sebanyak 1 poin
        score++;
        
        // Memperbarui tampilan teks skor di layar permainan
        scoreUI.text = "score:" + score.ToString();
    }

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        // Mendeteksi tabrakan fisik: jika objek yang ditabrak memiliki tag "obstacle" (rintangan)
        if (collision.collider.CompareTag("obstacle"))
        {
            // Panggil fungsi kalah
            PlayerLose();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Mendeteksi sensor area (tanpa tabrakan fisik): jika melewati objek ber-tag "score"
        if(collision.CompareTag("score"))
        {
            // Panggil fungsi tambah skor
            AddScore();
        }
    }
}