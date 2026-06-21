using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public float timeLimit = 60f;
    private float timeRemaining;
    private TextMeshProUGUI text;

    private int minutesLeft
    {
        get => Mathf.FloorToInt(timeRemaining / 60);
    }

    private int secondsLeft
    {
        get => Mathf.FloorToInt(timeRemaining % 60);
    }
    void Start()
    {
        timeRemaining = timeLimit;
        text = GetComponent<TextMeshProUGUI>();
        UpdateText();
    }

    // Update is called once per frame
    void Update()
    {
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            SceneManager.LoadScene("WinScene");
        }

        UpdateText();
    }

    private void UpdateText()
    {
        text.text = $"{minutesLeft:00}:{secondsLeft:00}";
    }
}
