using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class ShowDay : MonoBehaviour
{
    [SerializeField] CanvasGroup showDayEndGroup;


    [SerializeField] Button nextDayButton;
    [SerializeField] TextMeshProUGUI day;
    [SerializeField] TextMeshProUGUI satisfied;
    [SerializeField] TextMeshProUGUI meh;
    [SerializeField] TextMeshProUGUI unsatisfied;

    [SerializeField] GameManager gameManager;

    [Header("Infinite Info")]
    [SerializeField] CanvasGroup showDayEndGroupI;

    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI satisfiedI;
    [SerializeField] TextMeshProUGUI mehI;
    [SerializeField] TextMeshProUGUI highScoreText;
    [SerializeField] TextMeshProUGUI newHighScoreText;

    public void Awake()
    {
        gameManager = GameObject.FindFirstObjectByType<GameManager>();
    }

    public void DisplayDayEnd(int satisfiedAmount, int unsatisifedAmount, int mehAmount, int currentDay, int starAmount)
    {
        showDayEndGroup.alpha = 1;
        showDayEndGroup.blocksRaycasts = true;
        showDayEndGroup.interactable = true;

        if(currentDay >= 5 || !gameManager.NextDayUnlocked())
        {
            nextDayButton.interactable = false;
            nextDayButton.enabled = false;
        }
        else
        {
            nextDayButton.interactable = true;
            nextDayButton.enabled = true;
        }

        day.text = $"Day: {currentDay}";
        unsatisfied.text = $"Unhappy: {unsatisifedAmount}";
        satisfied.text = $"Happy: {satisfiedAmount}";
        meh.text = $"Ok: {mehAmount}";
    }

    public void DisplayDayEndI(int satisfiedAmount, int mehAmount, int score, int currentDay)
    {
        newHighScoreText.enabled = false;

        showDayEndGroupI.alpha = 1;
        showDayEndGroupI.blocksRaycasts = true;
        showDayEndGroupI.interactable = true;

        day.text = $"Day: Infinite";

        scoreText.text = $"{score}";
        satisfiedI.text = $"Happy: {satisfiedAmount}";
        mehI.text = $"Ok: {mehAmount}";

        int highScore = gameManager.GetHighScore((currentDay * -6) - 1);

        if(highScore < score)
        {
            gameManager.SetHighScore((currentDay * -6) - 1, score);
            newHighScoreText.enabled = true;
            highScore = score;
        }

        highScoreText.text = $"{highScore}";
    }

    public void HideDay()
    {
        showDayEndGroup.alpha = 0;
        showDayEndGroup.blocksRaycasts = false;
        showDayEndGroup.interactable = false;

        showDayEndGroupI.alpha = 0;
        showDayEndGroupI.blocksRaycasts = false;
        showDayEndGroupI.interactable = false;
    }
}