using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Text scoreLabel;
    [SerializeField] private Popup popup;
    [SerializeField] private Text timerText;
    [SerializeField] private Text nameText;
    [SerializeField] private Text lifeText;
    [SerializeField] private int LifeValue=3;

    public static event Action OnDeathEvent;

    private int _score;
    private float _elapsedTime = 0f;
    private bool isRunning = false;
    private int currentLife;
    private bool resurgence;

    private Transform pac;
    private Vector3 startPos;

    void Awake()
    {
        Messenger.AddListener(GameEvent.ENEMY_HIT, OnEnemyHit);
        Messenger.AddListener(GameEvent.PACMAN_HIT, OnDeath);
        currentLife = LifeValue;
        Call.SetGameState(true);
    }

    void OnDestroy()
    {
        Messenger.RemoveListener(GameEvent.ENEMY_HIT, OnEnemyHit);
        Messenger.RemoveListener(GameEvent.PACMAN_HIT, OnDeath);
    }

    void Start()
    {
        pac = GameObject.FindGameObjectWithTag("Player").transform;
        startPos = pac.position;

        _score = 0;
        scoreLabel.text = _score.ToString();
        nameText.text = GetCurrentLevelName();
        popup.Close();
        UpdateTimerDisplay(0f);
        StartTimer();
    }
    private void FixedUpdate()
    {
        if (!Call.Call_GameState()) return;

        if (resurgence) {
            pac.GetComponent<PacmanMove>().Resurgence(startPos);
            if (pac.position == startPos) {
                resurgence = false;
                pac.position=startPos;
            }
            return;
        }
        if (isRunning)
        {
            _elapsedTime += Time.deltaTime;
            UpdateTimerDisplay(_elapsedTime);
        }
    }
    private string GetCurrentLevelName()
    {
        return SceneManager.GetActiveScene().name.Replace("_", " ");
    }
    private void UpdateTimerDisplay(float timeInSeconds)
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(timeInSeconds);

        //mm:ss:msms
        string formattedTime = string.Format("{0:D2}:{1:D2}:{2:D2}",
            timeSpan.Minutes,
            timeSpan.Seconds,
            timeSpan.Milliseconds / 10);

        timerText.text = formattedTime;
    }
    private void OnEnemyHit()
    {
        _score += 1;
        string score = (_score*10).ToString();
        int count = 6 - score.Length;
        for (int i = 0; i < count; i++)
        {
            score = "0" + score;
        }
        scoreLabel.text = score;
    }
    private void ShowLife() {
        lifeText.text=currentLife.ToString();
    }
    private void OnDeath()
    {
        currentLife--;
        ShowLife();
        if (currentLife > 0)
        {
            resurgence=true;
        }
        else {
            OnDeathEvent?.Invoke();
            popup.Open();
            Call.SetGameState(false);
        }
    }
    public bool FireBullet() {
        if (_score >= 10) {
            _score-=10;

            string score = (_score * 10).ToString();
            int count = 6 - score.Length;
            for (int i = 0; i < count; i++)
            {
                score = "0" + score;
            }
            scoreLabel.text = score;

            return true;
        }
        return false;
    }
    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }
    public bool GetResurgence() {
        return resurgence;
    }
}
