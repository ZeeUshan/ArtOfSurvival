using System;
using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string _videoURL;

    private string videoPath;
    private void OnEnable()
    {
        PlayVideo();
    }

    // Call this method whenever you want to play the video
    public void PlayVideo()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("VideoPlayer is not assigned!");
            return;
        }

        videoPath = Application.streamingAssetsPath + "/" + _videoURL+ ".mp4";
        PrepareForUrl(videoPath );
        // Attach the event handler for when the video is prepared
        videoPlayer.prepareCompleted -= OnVideoPrepared; // prevent multiple subscriptions
        videoPlayer.prepareCompleted += OnVideoPrepared;

        // Start preparing
        // videoPlayer.Prepare();
        Debug.Log("Preparing video...");
    }

    public void PrepareForUrl(string url)
    {
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = url;
        videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video is prepared, starting playback...");
        vp.Play();
    }

    private void OnDisable()
    {
        videoPlayer.Stop();
    }
}
