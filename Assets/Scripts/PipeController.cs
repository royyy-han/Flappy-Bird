using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeController : MonoBehaviour
{
    // Kecepatan pergerakan pipa, bisa diatur nilainya dari Inspector Unity
    public float pipeSpeed;

    // Start dipanggil sekali saat objek pertama kali muncul di dalam game
    void Start()
    {
        
    }

    // Update dipanggil secara terus menerus setiap frame (detak game)
    void Update()
    {
        // Menggerakkan pipa ke arah kiri (Vector2.left) berdasarkan kecepatan (pipeSpeed)
        // Time.deltaTime digunakan agar kecepatan gerak pipa stabil dan sama di semua PC/HP
        transform.Translate(Vector2.left * pipeSpeed * Time.deltaTime);
    }
}