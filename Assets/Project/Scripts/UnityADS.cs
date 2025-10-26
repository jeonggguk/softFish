using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class UnityADS : MonoBehaviour
{
    private const string android_game_id = "169393";
    //private const string ios_game_id = "xxxxxxx";

    private const string video_id = "video";
    private const string rewarded_video_id = "rewardedVideo";

    public GameObject user_Data;
    public GameObject uiController;

    void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
#if UNITY_ANDROID
        Advertisement.Initialize(android_game_id);
#elif UNITY_IOS
        Advertisement.Initialize(ios_game_id);
#endif
    }

    public void ADS_ShowVideo()
    {
        if (Advertisement.IsReady(video_id))
        {
            var options = new ShowOptions { resultCallback = ADS_ShowVideoResult };

            Advertisement.Show(video_id, options);
        }
    }

    private void ADS_ShowVideoResult(ShowResult result)
    {
        if (result == ShowResult.Finished)
        {
            return;
        }
        else if (result == ShowResult.Skipped)
        {
            return;
        }
        else if (result == ShowResult.Failed)
        {
            return;
        }
    }

    public void ADS_ShowRewardedVideo()
    {
        if (Advertisement.IsReady(rewarded_video_id))
        {
            var options = new ShowOptions { resultCallback = ADS_ShowRewardedVideoResult };

            Advertisement.Show(rewarded_video_id, options);
        }
    }

    private void ADS_ShowRewardedVideoResult(ShowResult result)
    {
        if (result == ShowResult.Finished)
        {
            int savaData_GemCount = user_Data.GetComponent<User_Data>().UserData_Load_GemCount() + 100;
            user_Data.GetComponent<User_Data>().UserData_Save_GemCount(savaData_GemCount);

            uiController.GetComponent<UIController>().Main_DataSetting(); //main 보석세팅
            uiController.GetComponent<UIController>().Store_DataSetting(); //store 보석세팅
            uiController.GetComponent<UIController>().Game_DataSetting(); //game 보석세팅
        }
        else if (result == ShowResult.Skipped)
        {
            return;
        }
        else if (result == ShowResult.Failed)
        {
            return;
        }
    }



}
