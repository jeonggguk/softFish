using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Eff_CharacterJump : MonoBehaviour {

    public GameObject pre_CharacterJump;

    //케릭터 점프 이펙트
    public void Eff_CharacterJumpPlay(Vector3 birdPosition)
    {
        pre_CharacterJump.transform.position = birdPosition;
        Instantiate(pre_CharacterJump);
    }
}
