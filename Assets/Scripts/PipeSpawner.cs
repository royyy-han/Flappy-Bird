using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    // Menyimpan cetakan objek pipa (Prefab) yang akan diduplikasi/dimunculkan
    public GameObject pipe;
    
    // Waktu jeda (dalam detik) antara kemunculan pipa satu dengan pipa berikutnya
    public float spawnTime;
    
    // Batas tinggi terendah (min) dan tertinggi (max) agar pipa muncul di posisi yang acak
    public float yPosMin, yPosMax;
    
    void Start()
    {
        // Memulai fungsi Coroutine saat objek spawner ini pertama kali aktif
        StartCoroutine(SpawnPipeCoroutine());
    }

    // IEnumerator menandakan fungsi ini adalah Coroutine (fungsi yang bisa diberi jeda waktu)
    IEnumerator SpawnPipeCoroutine()
    {
        // Memberi jeda/menunggu selama beberapa detik sesuai nilai 'spawnTime'
        yield return new WaitForSeconds(spawnTime);
        
        // Mengkloning (Instantiate) pipa di posisi spawner, ditambah dengan tinggi acak (Random.Range)
        Instantiate(pipe, transform.position + Vector3.up * Random.Range(yPosMin, yPosMax), Quaternion.identity); 
        
        // Memanggil fungsi ini sendiri lagi dari awal, sehingga menciptakan siklus (loop) tanpa henti
        StartCoroutine(SpawnPipeCoroutine());
    }
}