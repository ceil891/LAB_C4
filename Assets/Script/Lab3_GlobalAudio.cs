using UnityEngine;

public class Lab3_GlobalAudio : MonoBehaviour
{
    bool mute = false;
    bool pause = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            mute = !mute;
            AudioListener.volume = mute ? 0 : 1;
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            pause = !pause;
            AudioListener.pause = pause;
        }
    }
}
