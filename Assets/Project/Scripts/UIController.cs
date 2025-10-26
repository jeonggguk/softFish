using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Advertisements;

public class UIController : MonoBehaviour
{
    public GameObject user_Data; // user data
    public GameObject game_Manager;
    public GameObject UIE_GameOver;
    public GameObject UIE_Game;
    public GameObject UIE_Walls;
    public GameObject text_MainBestScore; //main bestScore
    public GameObject text_MainGem; //main gem

    public GameObject text_StoreGem; //store gem
    public GameObject text_StoreBoyu001; //store boyuCharacter
    public GameObject img_SelectCharacter; //store img_SelectCharacter
    public GameObject selectCharacterList; //store SelectCharacter

    public GameObject settingSoundTrue; //setting Sound true
    public GameObject settingVibrationTrue; //setting Vibration true
    public GameObject settingSoundFalse; //setting Sound false
    public GameObject settingVibrationFalse; //setting Vibration false

    public GameObject text_gameGem; //game gem
    public GameObject img_GameCharacter; //game img_GameCharacter
    public GameObject text_GameOverScore; //gameover score
    public GameObject text_GameOverBestScore; //gameover bestScore
    public GameObject text_GameOverGem; //gameover gem

    public GameObject unityADS; //UnityADS
    public GameObject googleAdMob; //GoogleAdMob

    public GameObject birdController;

    string buyCharacter;//구입 선택 케릭터
    //int buyCharacterAmount;//구입 선택 케릭터 가격

    private void Start()
    {
        Main_DataSetting();
        Store_DataSetting();
        Main_CharacterSetting();
        List<string> characterList = user_Data.GetComponent<User_Data>().UserData_Load_CharacterList();
        Store_BuyCharacterList(characterList.Count);
        foreach (string butCharacter in characterList)
        {
            GameObject buyBird = selectCharacterList.GetComponent<SelectCharacter>().Store_BuyCharacter(butCharacter);
            Store_BuyCharacterActive(buyBird);
        }
        Main_SoundSetting();
    }

    //디바이스 back button
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    //Main,Store 케릭터 세팅(유저 데이터에 따른)
    public void Main_CharacterSetting()
    {
        string character_num = user_Data.GetComponent<User_Data>().UserData_Load_Character().ToString();
        Sprite selectSprite = selectCharacterList.GetComponent<SelectCharacter>().Store_SelectCharacter(character_num);
        img_SelectCharacter.GetComponent<Image>().sprite = selectSprite;//store 케릭터 이미지변경
        img_GameCharacter.GetComponent<SpriteRenderer>().sprite = selectSprite;//game 케릭터 이미지변경
    }

    //main bestScore,Gem 세팅
    public void Main_DataSetting()
    {
        text_MainBestScore.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_BestScore().ToString();
        text_MainGem.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_GemCount().ToString();
    }

    //main 사운드,진동 상태 세팅
    public void Main_SoundSetting()
    {
        string soundStatus = "0";
        string vibrationStatus = "0";

        if (user_Data.GetComponent<User_Data>().UserData_Load_SoundStatus()) soundStatus = "1";
        if (user_Data.GetComponent<User_Data>().UserData_Load_VibrationStatus()) vibrationStatus = "1";

        Setting_BtnSound_Onclick(soundStatus);
        Setting_BtnVibration_Onclick(vibrationStatus);

    }

    //main 시작버튼(게임 시작)
    public void Main_BtnStart_Onclick()
    {
        game_Manager.GetComponent<Game_Manager>().BirdStatus = true;
        birdController.GetComponent<BirdController>().BirdGameCamera();
        birdController.GetComponent<BirdController>().BirdMove();
        birdController.GetComponent<BirdController>().BirdGameMove();

        googleAdMob.GetComponent<GoogleAdMob>().HandleBannerHide();
    }

    //main 버튼 사운드
    public void Main_BtnSound_Onclick()
    {
        if (game_Manager.GetComponent<Game_Manager>().soundStatus) GetComponent<AudioSource>().Play();
    }

    //main 업적버튼
    public void Main_BtnUpjuk_Onclick()
    {
        GooglePlayServiceManager.GoogleInstance.ShowAchivementUI();
    }

    //main 리더보드버튼
    public void Main_BtnRank_Onclick()
    {
        GooglePlayServiceManager.GoogleInstance.ShowLeaderboardUI();
    }

    //main 마켓링크버튼
    public void Main_BtnRink_Onclick()
    {
        Application.OpenURL("market://details?id=com.timemachineboy.softfish");
    }

    //main 외 케릭터 일시적으로 숨김
    public void Main_BtnStore_Onclick()
    {
        birdController.GetComponent<BirdController>().BirdActiceFalse();
    }

    //main 케릭터 나타남 
    public void Store_Back_Onclick()
    {
        StartCoroutine(BirdActiveTime());
    }

    //main 케릭터 나타남 시간 텀주기
    IEnumerator BirdActiveTime()
    {
        yield return new WaitForSeconds(0.5f);
        birdController.GetComponent<BirdController>().BirdActiceTrue();
    }

    //game Gem 세팅
    public void Game_DataSetting()
    {
        text_gameGem.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_GemCount().ToString();
    }

    //store gem 세팅
    public void Store_DataSetting()
    {
        text_StoreGem.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_GemCount().ToString();
    }

    //store 케릭터 구매 버튼 클릭
    public void Store_BuyCharacter1_Onclick(string character_num)
    {
        buyCharacter = character_num;
    }
    public void Store_BuyCharacter2_Onclick(string character_amount)
    {
        int buyCharacterAmount = int.Parse(character_amount);
        int gem = user_Data.GetComponent<User_Data>().UserData_Load_GemCount();

        if (buyCharacterAmount > gem)
        {
            return;
        }
        else
        {
            if (game_Manager.GetComponent<Game_Manager>().soundStatus) text_StoreGem.GetComponent<AudioSource>().Play();

            //구매케릭터 데이터 저장
            List<string> savaData_characterList = user_Data.GetComponent<User_Data>().UserData_Load_CharacterList();
            savaData_characterList.Add(buyCharacter);
            user_Data.GetComponent<User_Data>().UserData_Save_CharacterList(savaData_characterList);

            //구매케릭터 보석 차감
            int savaData_GemCount = user_Data.GetComponent<User_Data>().UserData_Load_GemCount() - buyCharacterAmount;
            user_Data.GetComponent<User_Data>().UserData_Save_GemCount(savaData_GemCount);
            Main_DataSetting();
            Store_DataSetting();
            Game_DataSetting();

            //store 구매케릭터 세팅
            GameObject buyBird = selectCharacterList.GetComponent<SelectCharacter>().Store_BuyCharacter(buyCharacter);
            Store_BuyCharacterActive(buyBird);
            Store_BuyCharacterList(savaData_characterList.Count);

        }
    }

    //store 구매케릭터 세팅
    public void Store_BuyCharacterActive(GameObject buyBird)
    {
        buyBird.SetActive(false);
    }

    //store 구매케릭터 갯수 세팅
    public void Store_BuyCharacterList(int characterListCount)
    {
        text_StoreBoyu001.GetComponent<Text>().text = characterListCount.ToString();
    }

    //store 케릭터 버튼 클릭
    public void Store_SelectCharacter_Onclick(string character_num)
    {
        user_Data.GetComponent<User_Data>().UserData_Save_Character(character_num);//케릭터 변경시마다 데이터 저장

        Sprite selectSprite = selectCharacterList.GetComponent<SelectCharacter>().Store_SelectCharacter(character_num);
        img_SelectCharacter.GetComponent<Image>().sprite = selectSprite;//store 케릭터 이미지변경
        img_GameCharacter.GetComponent<SpriteRenderer>().sprite = selectSprite;//game 케릭터 이미지변경

    }

    //store GetGem 버튼 클릭(보상형 광고)
    public void Store_GetGem_Onclick()
    {
        unityADS.GetComponent<UnityADS>().ADS_ShowRewardedVideo();
    }

    //setting 사운드 버튼 클릭(on : 1, out : 0)
    public void Setting_BtnSound_Onclick(string status)
    {
        if (status == "0")
        {
            game_Manager.GetComponent<Game_Manager>().soundStatus = false;//전역변수 상태 변경
            game_Manager.GetComponent<Game_Manager>().Sound_savaData(false);
            settingSoundTrue.SetActive(false);
            settingSoundFalse.SetActive(true);
        }
        else
        {
            game_Manager.GetComponent<Game_Manager>().soundStatus = true;//전역변수 상태 변경
            game_Manager.GetComponent<Game_Manager>().Sound_savaData(true);
            settingSoundTrue.SetActive(true);
            settingSoundFalse.SetActive(false);
        }
    }

    //setting 진동 버튼 클릭
    public void Setting_BtnVibration_Onclick(string status)
    {
        if (status == "0")
        {
            game_Manager.GetComponent<Game_Manager>().vibrationStatus = false;//전역변수 상태 변경
            game_Manager.GetComponent<Game_Manager>().Vibration_savaData(false);
            settingVibrationTrue.SetActive(false);
            settingVibrationFalse.SetActive(true);
        }
        else
        {
            game_Manager.GetComponent<Game_Manager>().vibrationStatus = true;//전역변수 상태 변경
            game_Manager.GetComponent<Game_Manager>().Vibration_savaData(true);
            settingVibrationTrue.SetActive(true);
            settingVibrationFalse.SetActive(false);
        }
    }

    //setting 진동 버튼 클릭2
    public void Setting_BtnVibration2_Onclick()
    {
        birdController.GetComponent<BirdController>().BirdChungdolVibration();
    }


    //gameover score,bestScore,gem 세팅
    public void GameOver_DataSetting()
    {
        text_GameOverScore.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_Score().ToString();
        text_GameOverBestScore.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_BestScore().ToString();
        text_GameOverGem.GetComponent<Text>().text = user_Data.GetComponent<User_Data>().UserData_Load_GemCount().ToString();
    }

    //gameover ui 보임, game ui 숨김
    public void GameOver_Active()
    {
        UIE_Game.SetActive(false);
        UIE_GameOver.SetActive(true);
        UIE_Walls.SetActive(false);
    }

    //gameover 재시작버튼 클릭시 메인화면
    public void GameOver_BtnReturn_Onclick()
    {
        SceneManager.LoadScene("MainAndPaly");
    }

    //gameover 공유 버튼 클릭
    public void GameOver_BtnShare_Onclick()
    {
    }

}
