using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    [Header("Scene Settings")]
    [Tooltip("Индекс сцены главного меню в Build Settings (обычно 0)")]
    [SerializeField] private int menuSceneIndex = 0;

    [Header("Android Test Ad Unit IDs")]
    [SerializeField] private string bannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    [SerializeField] private string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
    [SerializeField] private string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";

    [Header("Interstitial Cooldown (Seconds)")]
    [SerializeField] private float interstitialCooldown = 180f;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private float lastInterstitialTime = -999f;
    private bool isInitialized = false;
    private Action pendingRewardCallback;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        DestroyBanner();
        interstitialAd?.Destroy();
        rewardedAd?.Destroy();
    }

    void Start()
    {
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            isInitialized = true;
            LoadInterstitial();
            LoadRewarded();
            UpdateBannerForScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!isInitialized) return;

        UpdateBannerForScene(scene.buildIndex);

        if (interstitialAd == null)
        {
            LoadInterstitial();
        }

        if (rewardedAd == null)
        {
            LoadRewarded();
        }
    }

    // --- BANNER (только в главном меню) ---
    private void UpdateBannerForScene(int sceneBuildIndex)
    {
        if (sceneBuildIndex == menuSceneIndex)
        {
            ShowBanner();
        }
        else
        {
            DestroyBanner();
        }
    }

    public void ShowBanner()
    {
        if (!isInitialized) return;
        if (SceneManager.GetActiveScene().buildIndex != menuSceneIndex) return;

        if (bannerView != null)
        {
            bannerView.Show();
            return;
        }

        // Размещаем сбоку по центру справа (можно поменять на AdPosition.TopRight / BottomRight)
        bannerView = new BannerView(bannerAdUnitId, AdSize.Banner, AdPosition.TopRight);
        bannerView.LoadAd(new AdRequest());
    }

    public void DestroyBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    // --- INTERSTITIAL (между уровнями, не чаще раза в 3 минуты = 180 сек) ---
    public void LoadInterstitial()
    {
        if (!isInitialized) return;

        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(interstitialAdUnitId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"Interstitial failed to load: {error}");
                return;
            }

            interstitialAd = ad;

            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                LoadInterstitial();
            };

            interstitialAd.OnAdFullScreenContentFailed += (AdError adError) =>
            {
                Debug.LogWarning($"Interstitial failed to show: {adError}");
                LoadInterstitial();
            };
        });
    }

    public void TryShowInterstitial()
    {
        if (!isInitialized) return;

        // Не чаще раза в 3 минуты (180 секунд)
        if (Time.unscaledTime - lastInterstitialTime < interstitialCooldown)
        {
            return;
        }

        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            lastInterstitialTime = Time.unscaledTime;
            interstitialAd.Show();
        }
        else
        {
            LoadInterstitial();
        }
    }

    // --- REWARDED (награда выдаётся только внутри reward callback) ---
    public void LoadRewarded()
    {
        if (!isInitialized) return;

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(rewardedAdUnitId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning($"Rewarded failed to load: {error}");
                return;
            }

            rewardedAd = ad;

            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                pendingRewardCallback = null;
                LoadRewarded();
            };

            rewardedAd.OnAdFullScreenContentFailed += (AdError adError) =>
            {
                Debug.LogWarning($"Rewarded failed to show: {adError}");
                pendingRewardCallback = null;
                LoadRewarded();
            };
        });
    }

    public bool IsRewardedReady()
    {
        return isInitialized && rewardedAd != null && rewardedAd.CanShowAd();
    }

    public void ShowRewarded(Action onRewardEarned)
    {
        if (!isInitialized || rewardedAd == null || !rewardedAd.CanShowAd())
        {
            LoadRewarded();
            return;
        }

        pendingRewardCallback = onRewardEarned;

        rewardedAd.Show((Reward reward) =>
        {
            // Награда вызывается строго внутри reward callback
            Action callbackToInvoke = pendingRewardCallback;
            pendingRewardCallback = null;
            callbackToInvoke?.Invoke();
        });
    }
}