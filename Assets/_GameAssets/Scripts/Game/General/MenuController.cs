using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
[RequireComponent(typeof(AudioSource))]
public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject StartLoader,Table;
    [SerializeField] private AudioClip _startClip,btnClick;
    [SerializeField] private Text Highp,PlayerOne;
    private AudioSource _src;
    private void Start() {
        Highp.text = PlayerPrefs.GetFloat(Consts.GameStrings.HighScore, 0f).ToString();
        StartLoader.SetActive(false);
        Table.SetActive(true);
        PlayerOne.gameObject.SetActive(false);
        _src = GetComponent<AudioSource>();
    }

    public void StartGame()
    {
        StartCoroutine(InvadeGame(0.8f));
    }
    public void EndGame()
    {
        StartCoroutine(Closer(0.3f));
    }

    private IEnumerator InvadeGame(float time)
    {
        _src.PlayOneShot(btnClick);
        yield return new WaitForSeconds(time);
        StartLoader.SetActive(true);
        yield return new WaitForSeconds(time);
        Table.SetActive(false);
        _src.PlayOneShot(_startClip);
        yield return new WaitForSeconds(time*1.3f);
        PlayerOne.gameObject.SetActive(true);
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(Consts.SceneNames.GameScene);
    }
    private IEnumerator Closer(float time)
    {
        _src.PlayOneShot(btnClick);
        yield return new WaitForSeconds(time);
        Application.Quit();
    }
}
