using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    private int _score;
    private int _highScore;
    public static event Action<int,int> OnScoreChanged;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    void Start()
    {
        _highScore = (int)PlayerPrefs.GetFloat(Consts.GameStrings.HighScore, 0f);
        _score = 0;
        StartCoroutine(UpdateScoreRoutine());
    }

    private IEnumerator UpdateScoreRoutine()
    {
        while (true)
        {
            UpdateScore();
            yield return new WaitForSeconds(1f);
        }
    }

    public void UpdateScore(int amount=10)
    {
        _score += amount;
        if (_score > _highScore)
        {
            _highScore = _score;
            PlayerPrefs.SetFloat(Consts.GameStrings.HighScore, _highScore);
        }
        OnScoreChanged?.Invoke(_score,_highScore);
    }
}
