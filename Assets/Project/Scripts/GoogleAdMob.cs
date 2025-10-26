using UnityEngine;
using System.Collections;
using System;
using GoogleMobileAds.Api;

public class GoogleAdMob : MonoBehaviour
{
    private InterstitialAd interstitialAd;
    private BannerView banner;

    void Start()
    {
        RequestBanner();
        ShowBannerAd();
    }

    private void RequestBanner()
    {
#if UNITY_ANDROID
	            string AdUnitID = "ca-app-pub-2241408891940075/4996052605";
        
#else
        string AdUnitID = "unDefind";
#endif
        banner = new BannerView(AdUnitID, AdSize.SmartBanner, AdPosition.Bottom);

        //AdRequest request = new AdRequest.Builder().AddTestDevice(AdRequest.TestDeviceSimulator).AddTestDevice("2180278FD8DA3F1F").Build();
        //AdRequest request = new AdRequest.Builder().Build();
        AdRequest request = new AdRequest.Builder().TagForChildDirectedTreatment(true).Build();

        banner.LoadAd(request);

    }

    public void HandleBannerHide()
    {
        banner.Hide();
    }

    private void RequestInterstitial()
    {
#if UNITY_ANDROID
        string AdUnitID = "ca-app-pub-2241408891940075/2642309864";
#else
        string AdUnitID = "unDefind";
#endif

        interstitialAd = new InterstitialAd(AdUnitID);

        //AdRequest request = new AdRequest.Builder().AddTestDevice(AdRequest.TestDeviceSimulator).AddTestDevice("2180278FD8DA3F1F").Build();
        AdRequest request = new AdRequest.Builder().Build();

        interstitialAd.LoadAd(request);// 전면 광고 요청
        interstitialAd.OnAdClosed += HandleOnInterstitialAdClosed;

    }

    public void HandleOnInterstitialAdClosed(object sender, EventArgs args)
    {
        RequestInterstitial();
    }

    IEnumerator AdMobShow()
    {
        yield return new WaitForSeconds(1f);
        interstitialAd.Show();
    }

    public void ShowBannerAd()
    {
        banner.Show();
    }


}