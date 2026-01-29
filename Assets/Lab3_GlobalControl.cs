using UnityEngine;

public class Lab3_GlobalControl : MonoBehaviour
{
    void Update()
    {
        // Phím M: Tắt/Bật toàn bộ tiếng trong game
        if (Input.GetKeyDown(KeyCode.M))
        {
            // Nếu volume đang > 0 thì gán về 0, ngược lại gán về 1
            AudioListener.volume = (AudioListener.volume > 0) ? 0 : 1;
        }

        // Phím P: Tạm dừng toàn bộ tiếng
        if (Input.GetKeyDown(KeyCode.P))
        {
            AudioListener.pause = !AudioListener.pause;
        }
    }
}