using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;
    [Header("UI Elements")]
    [SerializeField] Image _fuelBar;
    [SerializeField] Text _scoreText;
    [SerializeField] Text _highScoreText;
    void Start()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Update()
    {
        if (InputManager.Instance.MoveDirection != Vector2.zero)
        {
            UpdateUI(0, 0, 4);
        }else
            UpdateUI(0, 0, 1);
    }
    public void UpdateUI(int score = 0, int highScore = 0, int fuelAmount = 0)
    {
        _scoreText.text = "Score: " + score.ToString();
        _highScoreText.text = "High Score: " + highScore.ToString();
        DecreaseFuel(fuelAmount);
    }
    private void DecreaseFuel(float amount)
    {
        if (_fuelBar.fillAmount > 0)
        {
            _fuelBar.fillAmount -= (amount*Time.deltaTime)/100;
        }
    }
}
