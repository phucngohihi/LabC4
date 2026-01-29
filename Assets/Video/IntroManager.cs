using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroManager : MonoBehaviour
{
    public VideoPlayer myVideoPlayer; // Kéo VideoSystem vào đây
    public Button skipButton;         // Kéo nút Skip vào đây
    public string sceneToLoad = "GameScene"; // Tên scene muốn chuyển tới

    void Start()
    {
        // 1. Đăng ký sự kiện: Khi video chạy hết -> Gọi hàm EndVideo
        myVideoPlayer.loopPointReached += EndVideo;

        // 2. Đăng ký sự kiện: Khi bấm nút Skip -> Gọi hàm SkipVideo
        skipButton.onClick.AddListener(SkipVideo);

        // 3. Bắt đầu phát
        myVideoPlayer.Play();
    }

    void EndVideo(VideoPlayer vp)
    {
        LoadGame();
    }

    void SkipVideo()
    {
        LoadGame();
    }

    void LoadGame()
    {
        // Chuyển sang màn chơi
        SceneManager.LoadScene(sceneToLoad);
    }
}