using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OnFinishedCheck : MonoBehaviour
{
    void Start()
    {
        
    }
    [SerializeField] private GameObject winT;
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.transform.TryGetComponent<IPlayer>(out _))
        {
            StartCoroutine(nameof(Final));
        }
    }
    private IEnumerator Final()
    {
        winT.SetActive(true);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(Consts.SceneNames.MenuScene);
    }
}
