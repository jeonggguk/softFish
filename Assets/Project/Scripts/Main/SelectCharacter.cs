using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectCharacter : MonoBehaviour
{
    public Sprite[] characterList;
    public GameObject[] buyCharacterList;

    public Sprite Store_SelectCharacter(string character_num)
    {
        Sprite selectSprite = null;

        for (int n = 0; n < characterList.Length; n++)
        {
            if (characterList[n].name == character_num) selectSprite = characterList[n];
        }
        return selectSprite;
    }

    public GameObject Store_BuyCharacter(string character_num)
    {
        GameObject buyCharacter = null;

        for (int n = 0; n < buyCharacterList.Length; n++)
        {
            if (buyCharacterList[n].name == character_num) buyCharacter = buyCharacterList[n];
        }
        return buyCharacter;
    }

}
