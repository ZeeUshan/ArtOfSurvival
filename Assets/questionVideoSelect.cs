using UnityEngine;
using UnityEngine.Video;
using System.Linq;

public class questionVideoSelect : MonoBehaviour
{
    [SerializeField] private VideoClip[] videoClips; // Array to store video clips
    [SerializeField] private VideoPlayer videoPlayer; // Reference to the Video Player component
    [SerializeField] private string[] _videoNames;

    private static int lastSelectedIndex = -1; // Static to persist between scenes
    public static int LastSelectedIndex => lastSelectedIndex; // Public getter for the index

    private void Awake()
    {
        // Get the VideoPlayer component if not assigned
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }
    }

    private void Start()
    {
        SelectRandomVideo();
    }

    public void SelectRandomVideo()
    {
        if (videoClips == null || _videoNames.Length == 0)
        {
            Debug.LogWarning("No video clips assigned to questionVideoSelect script!");
            return;
        }

        // Select a random video from the array
        lastSelectedIndex = Random.Range(0, _videoNames.Length);
        // VideoClip selectedClip = videoClips[lastSelectedIndex];

        // Assign the selected clip to the video player
        // videoPlayer.clip = selectedClip;

        var _videoName = _videoNames[lastSelectedIndex];
        PlayVideo(_videoName);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayVideo(string videoName)
    {
        if (videoPlayer == null)
        {
            Debug.LogError("VideoPlayer is not assigned!");
            return;
        }

        var _url = Application.streamingAssetsPath + "/" + videoName+ ".mp4";
        PrepareForUrl(_url );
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

}
