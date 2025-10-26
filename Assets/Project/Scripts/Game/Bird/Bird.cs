using UnityEngine;

public class Bird : MonoBehaviour
{
    public GameObject game_Manager;
    public GameObject birdController;
    public GameObject wall;
    public GameObject game_Score;
    public GameObject ui_controller;

    Animator animator;

    public GameObject eff_CharacterJump;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    //충돌 판정
    //8 : Player
    //9 : GardLine(플레이어 화면 벗어남 방지)
    //10 : Wall(벽)
    //11 : WallLine(점수에 사용)
    //12 : Gem
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == 10)
        {
            game_Manager.GetComponent<Game_Manager>().BirdStatus = false;// 케릭터 죽음
            game_Manager.GetComponent<Game_Manager>().GameOver_SaveData(); //게임오버시 데이터 저장
            game_Manager.GetComponent<Game_Manager>().CompleteUkjuk(); //업적 데이터 저장

            birdController.GetComponent<BirdController>().BirdChungdol(); //케릭터 충돌
            wall.GetComponent<Wall>().WallDestroy(); //케릭터 충돌시 전체 벽 destory
            ui_controller.GetComponent<UIController>().GameOver_DataSetting(); //gameover score,bestScore,gem 세팅
            ui_controller.GetComponent<UIController>().GameOver_Active(); //gameover ui 보임

            if (game_Manager.GetComponent<Game_Manager>().GameOver_PlayCount() % 10 == 0)
            {
                game_Manager.GetComponent<Game_Manager>().GameOver_PlayCountVideo(); // playcount 7마다 일반광고
            }
            else
            {
                if (game_Manager.GetComponent<Game_Manager>().vibrationStatus) birdController.GetComponent<BirdController>().BirdChungdolVibration(); //케릭터 충돌 진동
            }
        }
        else if (other.gameObject.layer == 11)
        {
            //score 9999 제한
            if (game_Score.GetComponent<Game_Score>().score < 9999)
            {
                game_Score.GetComponent<Game_Score>().score++; //score ++
                game_Score.GetComponent<Game_Score>().ScoreSet(); //점수 text에 세팅
            }
            wall.GetComponent<Wall>().WallCreateCheck(transform.position); //벽 생성을 위한 케릭터 position 체크 
        }
        else if (other.gameObject.layer == 12)
        {
            game_Manager.GetComponent<Game_Manager>().Gem_savaData();//보석의 경우 먹을때마다 데이터 저장

            other.gameObject.layer = 0; //먹은 gem layer 변경
            other.gameObject.GetComponent<SpriteRenderer>().sprite = null; //먹은 gem 이미지 null
            game_Score.GetComponent<Game_Score>().gem++; //gem ++
            game_Score.GetComponent<Game_Score>().GemSet(); //보석 text에 세팅
            game_Score.GetComponent<Game_Score>().GemSetSound(); //보석 상승시 사운드
            game_Score.GetComponent<Game_Score>().GemSetEff(other.gameObject.transform.position); //보석 상승시 이팩트
        }
    }

    //케릭터 점프 애니메이션
    public void JumpAni()
    {
        animator.SetTrigger("JumpTrriger");
    }

    //케릭터 점프 이펙트
    public void JumpEff(Vector3 birdPosition)
    {
        eff_CharacterJump.transform.position = birdPosition;
        Instantiate(eff_CharacterJump);
    }

}
