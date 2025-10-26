using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    //확률적으로 보석세팅(20%)
    void Start()
    {
        if (Random.Range(1, 3) != 1)
        {
            gameObject.layer = 0;
            gameObject.GetComponent<SpriteRenderer>().sprite = null;
        }
    }
}
