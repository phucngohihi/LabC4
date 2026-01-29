using UnityEngine;
using UnityEngine.Video; // Bắt buộc có dòng này để dùng Video

public class Lab5_VideoControl : MonoBehaviour
{
    // Tạo một biến để chứa Video Player
    public VideoPlayer myVideoPlayer;

    void Start()
    {
        // Tự động tìm VideoPlayer gắn trên cùng object này (nếu bạn quên kéo thả)
        if (myVideoPlayer == null)
        {
            myVideoPlayer = GetComponent<VideoPlayer>();
        }
    }

    void Update()
    {
        // Kiểm tra nếu nhấn phím V
        if (Input.GetKeyDown(KeyCode.V))
        {
            // Nếu video đang chạy thì Pause
            if (myVideoPlayer.isPlaying)
            {
                myVideoPlayer.Pause();
                Debug.Log("Video Paused");
            }
            // Nếu video đang dừng thì Play
            else
            {
                myVideoPlayer.Play();
                Debug.Log("Video Playing");
            }
        }
    }
}