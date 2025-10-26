using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class User_Data : MonoBehaviour
{
    public int userData_PlayCount; //게임 플레이 카운트
    public int userData_Score; //현재 점수
    public int userData_BestScore; //최고 점수
    public int userData_GemCount ; //보석 갯수
    public string userData_Character; //현재 선택한 케릭터
    public List<string> userData_CharacterList; //보유 케릭터 리스트
    public bool userData_SoundStatus; //현재 사운드 상태
    public bool userData_VibrationStatus; //현재 진동 상태
    public List<string> userData_UpjukClearList; //업적 클리어 리스트

    //처음 시작한 유저 초기 데이터 셋팅
    //접속시 유저 데이터 세팅
    private void Awake()
    {
        //PlayerPrefs.DeleteAll(); //저장되어 있는 모든 키,값 삭제

        //신규 유저 체크
        if (!PlayerPrefs.HasKey("userData_FirstPlay"))
        {
            PlayerPrefs.SetInt("userData_FirstPlay", 1);

            UserData_Save_PlayCount(0);
            UserData_Save_Score(0);
            UserData_Save_BestScore(0);
            UserData_Save_GemCount(0);
            UserData_Save_Character("Bird001");
            userData_CharacterList.Add("Buy_Bird001");
            UserData_Save_CharacterList(userData_CharacterList);
            UserData_Save_SoundStatus(true);
            UserData_Save_VibrationStatus(true);
            userData_UpjukClearList.Add("FirstPlay");
            UserData_Save_UpjukClearList(userData_UpjukClearList);
        }

        userData_PlayCount = UserData_Load_PlayCount();
        userData_Score = UserData_Load_Score();
        userData_BestScore = UserData_Load_BestScore();
        userData_GemCount = UserData_Load_GemCount();
        userData_Character = UserData_Load_Character();
        userData_CharacterList = UserData_Load_CharacterList();
        userData_SoundStatus = UserData_Load_SoundStatus();
        userData_VibrationStatus = UserData_Load_VibrationStatus();
        userData_UpjukClearList = UserData_Load_UpjukClearList();


        Debug.Log(
        "=================================\r\n" +
        "userData_PlayCount : " + userData_PlayCount + ",\r\n" +
        "userData_Score : " + userData_Score + ",\r\n" +
        "userData_BestScore : " + userData_BestScore + ",\r\n" +
        "userData_GemCount : " + userData_GemCount + ",\r\n" +
        "userData_Character : " + userData_Character + ",\r\n" +
        "userData_CharacterList : " + userData_CharacterList + ",\r\n" +
        "userData_SoundStatus : " + userData_SoundStatus + ",\r\n" +
        "userData_VibrationStatus : " + userData_VibrationStatus + ",\r\n" +
        "userData_UpjukClearList : " + userData_UpjukClearList +
        "\r\n================================="
        );

    }

    //게임 플레이 카운트
    public void UserData_Save_PlayCount(int savaData)
    {
        userData_PlayCount = savaData;
        ES2.Save(userData_PlayCount, "myFile.txt?tag=userData_PlayCount");
    }

    public int UserData_Load_PlayCount()
    {
        return ES2.Load<int>("myFile.txt?tag=userData_PlayCount");
    }

    //현재 점수
    public void UserData_Save_Score(int savaData)
    {
        userData_Score = savaData;
        ES2.Save(userData_Score, "myFile.txt?tag=userData_Score");
    }

    public int UserData_Load_Score()
    {
        return ES2.Load<int>("myFile.txt?tag=userData_Score");
    }

    //최고 점수
    public void UserData_Save_BestScore(int savaData)
    {
        userData_BestScore = savaData;
        ES2.Save(userData_BestScore, "myFile.txt?tag=userData_BestScore");
    }

    public int UserData_Load_BestScore()
    {
        return ES2.Load<int>("myFile.txt?tag=userData_BestScore");
    }

    //보석 갯수
    public void UserData_Save_GemCount(int savaData)
    {
        userData_GemCount = savaData;
        ES2.Save(userData_GemCount, "myFile.txt?tag=userData_GemCount");
    }

    public int UserData_Load_GemCount()
    {
        return ES2.Load<int>("myFile.txt?tag=userData_GemCount");
    }

    //현재 선택한 케릭터
    public void UserData_Save_Character(string savaData)
    {
        userData_Character = savaData;
        ES2.Save(userData_Character, "myFile.txt?tag=userData_Character");
    }

    public string UserData_Load_Character()
    {
        return ES2.Load<string>("myFile.txt?tag=userData_Character");
    }

    //보유 케릭터 리스트
    public void UserData_Save_CharacterList(List<string> savaData)
    {
        userData_CharacterList = savaData;
        ES2.Save(userData_CharacterList, "myFile.txt?tag=userData_CharacterList");
    }

    public List<string> UserData_Load_CharacterList()
    {
        return ES2.LoadList<string>("myFile.txt?tag=userData_CharacterList");
    }

    //현재 사운드 상태
    public void UserData_Save_SoundStatus(bool savaData)
    {
        userData_SoundStatus = savaData;
        ES2.Save(userData_SoundStatus, "myFile.txt?tag=userData_SoundStatus");
    }

    public bool UserData_Load_SoundStatus()
    {
        return ES2.Load<bool>("myFile.txt?tag=userData_SoundStatus");
    }

    //현재 진동 상태
    public void UserData_Save_VibrationStatus(bool savaData)
    {
        userData_VibrationStatus = savaData;
        ES2.Save(userData_VibrationStatus, "myFile.txt?tag=userData_VibrationStatus");
    }

    public bool UserData_Load_VibrationStatus()
    {
        return ES2.Load<bool>("myFile.txt?tag=userData_VibrationStatus");
    }

    //업적 클리어 리스트
    public void UserData_Save_UpjukClearList(List<string> savaData)
    {
        userData_UpjukClearList = savaData;
        ES2.Save(userData_UpjukClearList, "myFile.txt?tag=userData_UpjukClearList");
    }

    public List<string> UserData_Load_UpjukClearList()
    {
        return ES2.LoadList<string>("myFile.txt?tag=userData_UpjukClearList");
    }

}
