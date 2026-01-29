using UnityEngine;

public class Lab1_AudioControl : MonoBehaviour
{
    private AudioSource myAudio;

    void Start()
    {
        // Lấy component AudioSource đang gắn trên cùng object này
        myAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            myAudio.Play(); // Phát nhạc
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            myAudio.Stop(); // Dừng nhạc
        }
    }
}