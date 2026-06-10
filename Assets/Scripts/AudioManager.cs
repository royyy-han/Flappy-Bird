using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Membuat variabel 'singleton' agar script ini bisa diakses langsung oleh script lain 
    // tanpa perlu melakukan GetComponent atau mencari objeknya terlebih dahulu
    public static AudioManager singleton;

    // Array (daftar) untuk menyimpan berbagai file suara/efek suara (AudioClip) di Unity Inspector
    public AudioClip[] clips;

    // Komponen internal Unity yang berfungsi sebagai "speaker" untuk memutar suara
    AudioSource audioSource;

    private void Awake ()
    {
        // Mengisi variabel 'singleton' dengan dirinya sendiri saat game pertama kali berjalan
        singleton = this;
        
        // Menyambungkan variabel audioSource dengan komponen AudioSource yang menempel di objek ini
        audioSource = GetComponent<AudioSource>();
    }

    // Fungsi public yang bisa dipanggil dari luar untuk memutar suara berdasarkan nomor urutan (indeks)
    public void PlaySound(int clipIndex)
    {
         // Memutar suara sebanyak satu kali (OneShot) sesuai dengan nomor indeks suara yang diminta
         audioSource.PlayOneShot(clips[clipIndex]);
    }
}