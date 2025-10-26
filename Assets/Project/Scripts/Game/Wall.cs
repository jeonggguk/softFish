using UnityEngine;
using PathologicalGames;

public class Wall : MonoBehaviour
{
    Quaternion wallrot = new Quaternion(0, 0, 0, 0); //장애물 기울기
    Vector3 wallPos_next = new Vector3(15, 0, 0); //다음에 생성할 장애물 position(default 0,0,0)
    float Wall_hyunjae = 20; //가름레 생성할 장애물 x 좌표
    int wallNum = 1; // wallNum(1~10)

    //시작하자마자 wall 생성
    void Start()
    {
        WallCreate();
        wallPos_next.x = wallPos_next.x + 35;
    }

    //벽 생성을 위한 케릭터 position 체크
    //postion이 반정도 왔을 경우 다음 wall 세팅
    public void WallCreateCheck(Vector3 birdPosition)
    {
        if (birdPosition.x > Wall_hyunjae)
        {
            Wall_hyunjae = Wall_hyunjae + 35;
            WallCreate();
            wallPos_next.x = wallPos_next.x + 35;
        }
    }

    //벽 생성
    void WallCreate()
    {
        wallNum = Random.Range(1, 11);
        if (wallNum == 10) PoolManager.Pools["Walls"].Spawn("Wall_010", wallPos_next, wallrot);
        else PoolManager.Pools["Walls"].Spawn("Wall_00" + wallNum, wallPos_next, wallrot);
    }

    //벽 전체 삭제
    public void WallDestroy()
    {
        Destroy(gameObject);
    }
}
