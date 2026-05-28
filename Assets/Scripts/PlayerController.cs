using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;

    public float jumpForce;

    public GameObject LoseScreenUI;

    public int score, HighScore;
    public Text scoreUI, HighScoreUI;
    string HIGHSCORE = "HIGHSCORE";
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update
    void Start()
    {
        HighScore = PlayerPrefs.GetInt(HIGHSCORE);
    }

    // Update is called once per frame
    void Update()
    {
        PlayerJump();
    }
    void PlayerJump()
    {
        if (Input.GetMouseButtonDown(0))
        {
            AudioManager.singleton.PlaySound(0);
            rb.velocity = Vector2.up * jumpForce;
        }
    }
    private void PlayerLose()
    {
        AudioManager.singleton.PlaySound(1);
        if (score > HighScore) 
        {
            HighScore = score;
            PlayerPrefs.SetInt(HIGHSCORE, HighScore);
        }
        
        HighScoreUI.text = "HighScore: " + HighScore.ToString();
        
        LoseScreenUI.SetActive(true);
        Time.timeScale = 0;
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    void AddScore()
    {
        AudioManager.singleton.PlaySound(2);
        score++;
        scoreUI.text = "score:" + score.ToString();
    }

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.collider.CompareTag("obstacle"))
        {
            PlayerLose();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("score"))
        {
            AddScore();
        }
    }
}
