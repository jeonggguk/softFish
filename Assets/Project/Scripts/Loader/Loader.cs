using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour {

    void Start()
    {
        StartCoroutine(StartLoadingMain());
    }

    IEnumerator StartLoadingMain()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MainAndPaly");
    }
}
