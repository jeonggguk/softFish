using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Game_Score : MonoBehaviour
{
    public GameObject user_Data; // user data
    public GameObject game_Manager;
    public GameObject text_Score; // 점수 UI
    public GameObject text_Gem; // 보석 UI

    public GameObject eff_GetGem;// 보석획득 이펙트

    public int score = 0;
    public int gem = 0;

    void Start()
    {
        ScoreSet();
        gem = user_Data.GetComponent<User_Data>().UserData_Load_GemCount();
        GemSet();
    }

    //점수 text에 세팅
    public void ScoreSet()
    {
        text_Score.GetComponent<Text>().text = score.ToString();
    }

    //보석 text에 세팅
    public void GemSet()
    {
        gem = user_Data.GetComponent<User_Data>().UserData_Load_GemCount();
        text_Gem.GetComponent<Text>().text = gem.ToString();
    }

    //보석 상승시 사운드
    public void GemSetSound()
    {
        if (game_Manager.GetComponent<Game_Manager>().soundStatus) GetComponent<AudioSource>().Play();
    }

    //보석 상승시 이팩트
    public void GemSetEff(Vector3 gemPosition)
    {
        eff_GetGem.transform.position = gemPosition;
        Instantiate(eff_GetGem);
    }
}
