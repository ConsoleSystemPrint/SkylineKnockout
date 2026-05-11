using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class YandexGamesService : MonoBehaviour
{
    public static YandexGamesService Instance { get; private set; }

    private Action rewardedCallback;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void YG_Init(string objectName);

    [DllImport("__Internal")]
    private static extern void YG_ShowFullscreenAd(string objectName);

    [DllImport("__Internal")]
    private static extern void YG_ShowRewardedAd(string objectName);

    [DllImport("__Internal")]
    private static extern void YG_ShowBannerAd();

    [DllImport("__Internal")]
    private static extern void YG_HideBannerAd();
#endif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YG_Init(gameObject.name);
#endif
    }

    public void ShowFullscreenAd()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YG_ShowFullscreenAd(gameObject.name);
#else
        Debug.Log("Yandex fullscreen ad placeholder. Works in WebGL build on Yandex Games.");
#endif
    }

    public void ShowRewardedAd(Action onRewarded)
    {
        rewardedCallback = onRewarded;
#if UNITY_WEBGL && !UNITY_EDITOR
        YG_ShowRewardedAd(gameObject.name);
#else
        Debug.Log("Yandex rewarded ad placeholder. Reward granted in Editor for testing.");
        OnRewardedAdRewarded();
#endif
    }

    public void ShowBannerAd()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YG_ShowBannerAd();
#endif
    }

    public void HideBannerAd()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        YG_HideBannerAd();
#endif
    }

    public void OnYandexSdkReady()
    {
        Debug.Log("Yandex Games SDK ready.");
    }

    public void OnFullscreenAdClosed(string wasShown)
    {
        Debug.Log("Yandex fullscreen ad closed. Was shown: " + wasShown);
    }

    public void OnYandexAdError(string message)
    {
        Debug.LogWarning("Yandex ad error: " + message);
    }

    public void OnRewardedAdRewarded()
    {
        rewardedCallback?.Invoke();
        rewardedCallback = null;
    }
}
