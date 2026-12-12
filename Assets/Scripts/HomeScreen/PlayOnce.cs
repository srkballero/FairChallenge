using UnityEngine;
using UnityEngine.Video;

public class PlayOnce : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    private bool played = false;

    void OnEnable()
    {
        if (!played)
        {
            videoPlayer.Play();
            played = true;
        }
    }
}