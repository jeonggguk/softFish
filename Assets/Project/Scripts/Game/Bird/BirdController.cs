using System.Collections;
using UnityEngine;
using DG.Tweening;
using Com.LuisPedroFonseca.ProCamera2D;

public class BirdController : MonoBehaviour
{
    public GameObject bird;
    public GameObject game_Manager;

    public GameObject UIE_GameOver;

    public float speed = 3; //케릭터 속도

    public void BirdGameCamera()
    {
        if (!game_Manager.GetComponent<Game_Manager>().BirdStatus) return;
        ProCamera2D.Instance.AddCameraTarget(bird.transform,1f,1f,2f,new Vector2(2.5f,0f));
    }

    //지정한 방향으로 무한정 이동(오른쪽,중력효과처럼 아래로 계속떨어짐)
    public void BirdGameMove()
    {
        if (!game_Manager.GetComponent<Game_Manager>().BirdStatus) return;
        bird.GetComponent<Rigidbody2D>().velocity = new Vector3(speed, -2 * speed, 0);
    }

    //케릭터 점프
    public void BirdMove()
    {
        if (!game_Manager.GetComponent<Game_Manager>().BirdStatus) return;

        BirdMoveSound();
        Vector3 birdPosition = bird.transform.position;
        bird.GetComponent<Bird>().JumpAni();
        bird.GetComponent<Bird>().JumpEff(birdPosition);
        bird.transform.DOMoveY(birdPosition.y + 1.0f, 0.3f, false);
    }

    //케릭터 점프 사운드
    public void BirdMoveSound()
    {
        if (game_Manager.GetComponent<Game_Manager>().soundStatus) GetComponent<AudioSource>().Play();
    }

    //케릭터 충돌
    public void BirdChungdol()
    {
        Destroy(bird);
    }

    //케릭터 충돌 사운드
    public void BirdChungdolSound()
    {
    }

    //케릭터 충돌 진동
    public void BirdChungdolVibration()
    {
        #if UNITY_ANDROID
        Handheld.Vibrate();
        #endif
    }

    //케릭터 active true 나타남/false 숨겨짐
    public void BirdActiceTrue()
    {
        bird.SetActive(true);
    }
    public void BirdActiceFalse()
    {
        bird.SetActive(false);
    }



}
