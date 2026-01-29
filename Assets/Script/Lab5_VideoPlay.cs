using UnityEngine;
using UnityEngine.Video;

public class Lab5_VideoPlay : MonoBehaviour
{
    public VideoPlayer player;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            player.Play();
        }
    }
}
