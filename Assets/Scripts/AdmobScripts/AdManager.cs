using System;
using System.IO;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;

//using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

public class AdManager : MonoBehaviour
{

    // Singleton instence
    public static AdManager Instance;

    // Ad Unit IDs (use test IDs for development)
#if UNITY_ANDROID
    private string bannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    private string interestitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
    private string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
    private string nativeAdUnitId = "ca-app-pub-3940256099942544/2247696110";
#elif UNITY_IPHONE
    private string bannerAdUnitId = "ca-app-pub-3940256099942544/2934735716";
    private string interestitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";
    private string rewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";
    private string nativeAdUnitId = "ca-app-pub-3940256099942544/3986624511";
#else
    private string bannerAdUnitId = "unused";
    private string interestitialAdUnitId = "unused";
    private string rewardedAdUnitId = "unused";
    private string nativeAdUnitId = "unused";
    
#endif


    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    public RewardedAd rewardedAd;
    private NativeOverlayAd nativeOverlayAd;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }


    }

    void Start()
    {
        // REMOVE these two lines:
        // MobileAds.RaiseAdEventsOnUnityMainThread = true;
        // MobileAdsEventExecutor.ExecuteInUpdate();

        // Initialize the Google Mobile Ads SDK
        MobileAds.Initialize(initStatus =>
        {
            // Wrap everything that touches Unity in ExecuteInUpdate
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log("Admob SDK Initialized");
                // Load ads after initialization
                LoadBannerAd();
                LoadInterstitialAd();
                LoadRewardedAd();
            });
        });
    }

    private void LoadBannerAd()
    {
        bannerView = new BannerView(bannerAdUnitId, AdSize.Banner, AdPosition.Bottom);
        AdRequest request = new AdRequest();

        bannerView.OnBannerAdLoaded += () =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log("Banner ad loaded.");
            });
        };

        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log("Banner ad failed to load: " + error.GetMessage());
            });
        };

        bannerView.LoadAd(request);
    }

    private void LoadInterstitialAd()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(interestitialAdUnitId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.LogError("Interstitial ad failed to load: " + error?.GetMessage());
                });
                return;
            }

            interstitialAd = ad;
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log("Interstitial ad loaded");
            });

            // Register ad events (wrap these too)
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.Log("Interstitial ad closed");
                    LoadInterstitialAd(); // Preload next
                });
            };

            interstitialAd.OnAdFullScreenContentFailed += (error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.Log("Interstitial ad failed to show: " + error.GetMessage());
                });
            };
        });
    }

    // Do the same for LoadRewardedAd() and its events:
    private void LoadRewardedAd()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(rewardedAdUnitId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.LogError("Rewarded ad failed to load:" + error?.GetMessage());
                });
                return;
            }

            rewardedAd = ad;
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                Debug.Log("Rewarded ad loaded.");
            });

            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.Log("Rewarded ad closed.");
                    LoadRewardedAd();
                });
            };

            rewardedAd.OnAdFullScreenContentFailed += (error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    Debug.Log("Rewarded ad failed to show:" + error.GetMessage());
                });
            };
        });
    }


    /*  void Start()
      {

          // Initialize the google mobile ads SDK
          *//*MobileAds.Initialize(initStatus =>
          {
              Debug.Log("Admob SDK Initilized");
              //Load ads after initialization
              LoadBannerAd();
              LoadInterstitialAd();
              LoadRewardedAd();

          });*//*


          MobileAds.Initialize(initStatus =>
          {
              // Wrap everything that touches Unity in ExecuteInUpdate
              MobileAdsEventExecutor.ExecuteInUpdate(() =>
              {
                  Debug.Log("Admob SDK Initialized");
                  // Load ads after initialization
                  LoadBannerAd();
                  LoadInterstitialAd();
                  LoadRewardedAd();
              });
          });
      }*/

    /*   private void LoadBannerAd()
       {
           // Create a banner view at the bottom of the screen
           bannerView = new BannerView(bannerAdUnitId, AdSize.Banner, AdPosition.Bottom);

           // Create an empty ad request
           AdRequest request = new AdRequest();

           // Register event handlers for the banner ad
           bannerView.OnBannerAdLoaded += () =>
           {
               Debug.Log("Banner ad loaded.");
           };

           bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
           {
               Debug.Log("Banner ad failed to load: " + error.GetMessage());
           };

           // Load the banner ad
           bannerView.LoadAd(request);


       }*/

    /*   private void LoadInterstitialAd()
       {

           // Clean up any existing interstitial ad
           if (interstitialAd != null)
           {
               interstitialAd.Destroy();
               interstitialAd = null;
           }

           // Load a new interstitial ad
           InterstitialAd.Load(interestitialAdUnitId, new AdRequest(), (InterstitialAd ad, LoadAdError error) => {

               if (error != null || ad == null)
               {
                   Debug.LogError("Interstitial ad failed to load: " + error?.GetMessage());
                   return;
               }
               ;

               interstitialAd = ad;
               Debug.Log("Interstitial ad loaded");

               // Register ad events
               interstitialAd.OnAdFullScreenContentClosed += () =>
               {
                   Debug.Log("Interstitial ad closed");
                   LoadInterstitialAd(); // Preload the next ad
               };

               interstitialAd.OnAdFullScreenContentFailed += (error) =>
               {
                   Debug.Log("Interstitial ad failed to show: " + error.GetMessage());
               };
           });

       }*/


    public void ShowInterstialAd()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial ad not ready");
        }
    }

  /*  private void LoadRewardedAd()
    {

        // Clean up any existing rewarded ad
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;

        }

        // Load a new rewarded ad
        RewardedAd.Load(rewardedAdUnitId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Rewarded ad failed to load:" + error?.GetMessage());
                return;
            }

            rewardedAd = ad;
            Debug.Log("Rewarded ad loaded.");

            // Register ad events
            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.LogError("Rewarded ad closed.");
                LoadRewardedAd();
            };
            rewardedAd.OnAdFullScreenContentFailed += (error) =>
            {
                Debug.LogError("Rewarded ad failed to show:" + error.GetMessage());
            };
        });


    }*/


    public void ShowRewardedAd()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log($"User earned reward: {reward.Amount} {reward.Type}");

            });
        }
        else
        {
            Debug.Log("Rewarded ad not ready");
        }
    }



    public void RewardHint()
    {
        GameManager.instance.IncreaseHints();

        if (rewardedAd != null)
        {
            ShowRewardedAd();
        }

        else
        {
            InterstitialAdExample.Instance.ShowAd();
        }
        
    }

    public void RewardCoins()
    {
        GameManager.instance.IncreaseCoins();
        if (rewardedAd != null)
        {
            ShowRewardedAd();
        }

        else
        {
            InterstitialAdExample.Instance.ShowAd();
        }
    }

    public void RewardHealth()
    {
        GameManager.instance.IncreaseHealth();
        if (rewardedAd != null)
        {
            ShowRewardedAd();
        }

        else
        {
            InterstitialAdExample.Instance.ShowAd();
        }
    }
}