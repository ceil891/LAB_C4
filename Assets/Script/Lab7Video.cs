using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class Lab7Video : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnFinished;

        videoPlayer.Prepare();
    }

    void OnPrepared(VideoPlayer vp)
    {
        vp.Play();
    }

    void OnFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene("Gameplay");
    }
}
