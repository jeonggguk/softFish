using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class GooglePlayServiceManager : MonoBehaviour
{

    static private GooglePlayServiceManager googleInstance;

    public static GooglePlayServiceManager GoogleInstance
    {
        get
        {
            //dojunController 가 null일 경우 존재하는지 찾아주고
            //찾아도 없으경우 만들어준다
            if (googleInstance == null)
            {
                googleInstance = FindObjectOfType<GooglePlayServiceManager>();
                if (googleInstance == null)
                {
                    googleInstance = new GameObject("Google Play Service").AddComponent<GooglePlayServiceManager>();
                }
            }
            return googleInstance;
        }
    }

    public GameObject user_Data; // user data

    // 설정값을 만들어준다
    void Awake()
    {
        //Builder 다음으로 오는것에 . 을찍어 설정값을 지정할수 있다
        PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder().EnableSavedGames().Build();
        //config를 가지고 playgame관리자를 생성
        PlayGamesPlatform.InitializeInstance(config);
        //디버그로그를 남길지의 true, false
        PlayGamesPlatform.DebugLogEnabled = false;
        //playgame을 활성화
        PlayGamesPlatform.Activate();

        Login();
    }

    public void Login()
    {
        //플레이어의 인증을 시도
        //로그인을 시도햇을때 성공,실패의 유무를 로그로 남김
        PlayGamesPlatform.Instance.Authenticate((bool success) => { if (!success) { Debug.Log("Login Fail"); } }
        );
    }

    //사용자가 로그인이 되었는지 반환해준다
    public bool isAuthenticated
    {
        get
        {
            return Social.localUser.authenticated;
        }
    }

    //업적클리어(로그인 되었을 경우에만 인정)
    public void Complete10Points()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_10, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("10Points");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("10Points", 1);
            }
        });
    }

    public void Complete30Points()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_30, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("30Points");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("30Points", 1);
            }
        });
    }

    public void Complete50Points()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_50, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("50Points");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("50Points", 1);
            }
        });
    }

    public void Complete100Points()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_100, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("100Points");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("100Points", 1);
            }
        });
    }

    public void Complete10GamePlay()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_10_2, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("10GamePlay");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("10GamePlay", 1);
            }
        });
    }

    public void Complete50GamePlay()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_50_2, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("50GamePlay");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("50GamePlay", 1);
            }
        });
    }

    public void Complete100GamePlay()
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportProgress(GPGSIds.achievement_100_2, 100f, (bool success) =>
        {
            if (success)
            {
                List<string> savaData_UpjukClearList = user_Data.GetComponent<User_Data>().UserData_Load_UpjukClearList();
                savaData_UpjukClearList.Add("100GamePlay");
                user_Data.GetComponent<User_Data>().UserData_Save_UpjukClearList(savaData_UpjukClearList);
                PlayerPrefs.SetInt("100GamePlay", 1);
            }
        });
    }

    //리더보드에 점수저장
    public void ReportScore(int score)
    {
        if (!isAuthenticated)
        {
            Login();
            return;
        }
        PlayGamesPlatform.Instance.ReportScore(score, GPGSIds.leaderboard, (bool success) =>
        {
            if (success)
            {
                // Report 성공
            }
            else
            {
                // Report 실패
            }
        });
    }

    //ShowAchievementsUI를 이용하여 ui를 띄운다
    public void ShowAchivementUI()
    {
        Social.ShowAchievementsUI();
    }

    //ShowLeaderboardUI 이용하여 ui를 띄운다
    public void ShowLeaderboardUI()
    {
        // Sign In 이 되어있지 않은 상태라면
        // Sign In 후 리더보드 UI 표시 요청할 것
        if (isAuthenticated == false)
        {
            Social.localUser.Authenticate((bool success) =>
            {
                if (success)
                {
                    // Sign In 성공
                    // 바로 리더보드 UI 표시 요청
                    Social.ShowLeaderboardUI();
                    return;
                }
                else
                {
                    // Sign In 실패 
                    // 그에 따른 처리
                    return;
                }
            });
        }
        PlayGamesPlatform.Instance.ShowLeaderboardUI();
    }

}
