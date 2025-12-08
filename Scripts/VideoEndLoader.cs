using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoEndLoader : MonoBehaviour
{
    [Tooltip("Optional VideoPlayer. If null, will use VideoPlayer on the same GameObject.")]
    public VideoPlayer videoPlayer;

    [Tooltip("Scene index to load after the video ends. Default = 0 (first scene in Build Settings).")]
    public int sceneIndexToLoad = 0;

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer == null)
        {
            Debug.LogWarning("VideoEndLoader: No VideoPlayer assigned or attached.");
            return;
        }

        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        Debug.Log("VideoEndLoader: video finished, loading scene index " + sceneIndexToLoad);
        SceneManager.LoadScene(sceneIndexToLoad);
    }
}
