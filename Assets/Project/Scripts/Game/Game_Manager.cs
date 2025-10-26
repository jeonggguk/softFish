using UnityEngine;
using UnityEngine.UI;

public class Game_Manager : MonoBehaviour
{
    public bool BirdStatus = true; //케릭터 상태(live, die)
    public bool soundStatus = true; //사운드 상태
    public bool vibrationStatus = true; //진동 상태

    public GameObject user_Data; // user data
    public GameObject text_Score; // 점수 UI
    public GameObject text_Gem; // 보석 UI

    public GameObject unityADS; //UnityADS

    int savaData_PlayCount;
    int savaData_Score;
    int savaData_BestScore;
    int savaData_GemCount;
    int savaData_Character;

    void Awake()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    //보석의 경우 먹을때마다 데이터 저장
    public void Gem_savaData()
    {
        savaData_GemCount = user_Data.GetComponent<User_Data>().UserData_Load_GemCount() + 1;
        user_Data.GetComponent<User_Data>().UserData_Save_GemCount(savaData_GemCount);
    }

    //사운드의 경우 변경시 마다 데이터 저장
    public void Sound_savaData(bool status)
    {
        user_Data.GetComponent<User_Data>().UserData_Save_SoundStatus(status);
    }

    //진동의 경우 변경시 마다 데이터 저장
    public void Vibration_savaData(bool status)
    {
        user_Data.GetComponent<User_Data>().UserData_Save_VibrationStatus(status);
    }

    //게임플레이 카운트 체크
    public int GameOver_PlayCount()
    {
        return user_Data.GetComponent<User_Data>().UserData_Load_PlayCount();
    }

    //게임오버시 5의 배수마다 일반광고
    public void GameOver_PlayCountVideo()
    {
        unityADS.GetComponent<UnityADS>().ADS_ShowVideo();
    }

    //게임오버시 데이터 저장(플레이카운트,현재점수,최고점수)
    public void GameOver_SaveData()
    {
        savaData_PlayCount = user_Data.GetComponent<User_Data>().UserData_Load_PlayCount() + 1;
        savaData_Score = int.Parse(text_Score.GetComponent<Text>().text);
        savaData_BestScore = user_Data.GetComponent<User_Data>().UserData_Load_BestScore();
        if (savaData_BestScore < savaData_Score)
        {
            savaData_BestScore = savaData_Score;
            GooglePlayServiceManager.GoogleInstance.ReportScore(savaData_BestScore); //리더보드에 저장
        }
        user_Data.GetComponent<User_Data>().UserData_Save_PlayCount(savaData_PlayCount);
        user_Data.GetComponent<User_Data>().UserData_Save_Score(savaData_Score);
        user_Data.GetComponent<User_Data>().UserData_Save_BestScore(savaData_BestScore);
    }

    //업적 확인(업적 클리어시 저장)
    public void CompleteUkjuk()
    {
        savaData_Score = user_Data.GetComponent<User_Data>().UserData_Load_Score();
        savaData_PlayCount = user_Data.GetComponent<User_Data>().UserData_Load_PlayCount();

        if (savaData_Score > 10)
        {
            if (savaData_Score > 30)
            {
                if (savaData_Score > 50)
                {
                    if (savaData_Score > 100)
                    {
                        if (!PlayerPrefs.HasKey("100points")) GooglePlayServiceManager.GoogleInstance.Complete100Points();
                    }
                    if (!PlayerPrefs.HasKey("50points")) GooglePlayServiceManager.GoogleInstance.Complete50Points();
                }
                if (!PlayerPrefs.HasKey("30points")) GooglePlayServiceManager.GoogleInstance.Complete30Points();
            }
            if (!PlayerPrefs.HasKey("10points")) GooglePlayServiceManager.GoogleInstance.Complete10Points();
        }

        if (savaData_PlayCount > 10)
        {
            if (savaData_Score > 50)
            {
                if (savaData_Score > 100)
                {
                    if (!PlayerPrefs.HasKey("100GamePlay")) GooglePlayServiceManager.GoogleInstance.Complete100GamePlay();
                }
                if (!PlayerPrefs.HasKey("50GamePlay")) GooglePlayServiceManager.GoogleInstance.Complete50GamePlay();
            }
        }
        if (!PlayerPrefs.HasKey("10GamePlay")) GooglePlayServiceManager.GoogleInstance.Complete10GamePlay();
    }

}
