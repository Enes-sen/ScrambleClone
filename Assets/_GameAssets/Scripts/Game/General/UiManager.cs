using System;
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
    [SerializeField] Image[] _livesImages;
    [SerializeField] private PlayerController _playerController;
    void Awake()
    {
        // Singleton pattern to ensure only one instance of UiManager exists
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    void OnEnable()
    {
        
        // Subscribe to the OnScoreChanged event from ScoreManager
        ScoreManager.OnScoreChanged += UpdateScoreUI;
    }
    void OnDisable()
    {
        // Unsubscribe from the OnScoreChanged event to prevent memory leaks
        ScoreManager.OnScoreChanged -= UpdateScoreUI;
    }

    private void UpdateScoreUI(int score, int highScore)
    {
        if(_playerController.IsDied) 
        {
            PlayerPrefs.SetFloat(Consts.GameStrings.HighScore,0f); 
            return;
        }
        
        // Update the score and high score UI elements with the latest values
        _scoreText.text = score.ToString();
        _highScoreText.text = highScore.ToString();
    }

    private void Update()
    {
        if(_playerController.IsDied) return;
        // Check the player's movement direction and update the UI accordingly
        if (InputManager.Instance.MoveDirection != Vector2.zero)
        {
            UpdateUI(4);
        }else
            UpdateUI(1);
    }
    public void UpdateUI( int fuelAmount = 0)
    {
        
        DecreaseFuel(fuelAmount);
    }
    private void DecreaseFuel(float amount)
    {
        // Decrease the fuel bar fill amount based on the provided amount and time delta
        if (_fuelBar.fillAmount > 0)
        {
            _fuelBar.fillAmount -= (amount*Time.deltaTime)/100;
        }
    }
    public void UpdateLives(int live)
    {
        // Update the lives UI elements based on the current number of lives
        _livesImages[live-1].gameObject.SetActive(false);
    }
    public void ResetFuel() => _fuelBar.fillAmount = 1f;
}
