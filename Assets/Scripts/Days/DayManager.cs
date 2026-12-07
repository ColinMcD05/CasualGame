using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DayManager : MonoBehaviour
{
    GameManager gameManager;
    DayInfo dayInfo;

    int currentDay = 1;
    [SerializeField] ShowDay showDay;
    [SerializeField] CustomersManager customersManager;

    [SerializeField] TextMeshProUGUI dayText;

    [SerializeField] Sprite fullStarSprite, noStarSprite;

    [SerializeField] Image[] images;

    public void Start()
    {
        gameManager = GameObject.FindFirstObjectByType<GameManager>();
        dayInfo = gameManager.GetDayInfo();
        if (dayInfo != null)
            currentDay = dayInfo.GetDay();
        else currentDay = 1;

            DayStarted();
    }

    public void DayStarted()
    {
        Time.timeScale = 1;

        Invoke("ResetUI", 1.5f);

        int customerAmount = 5;

        if(dayInfo != null)
        {
            customerAmount = dayInfo.GetCustomerAmount();
        }
        customersManager.StartDay(customerAmount);

        print(dayInfo.GetID());

        if(customerAmount == -1)
        {
            GameObject.FindFirstObjectByType<Inventory>().InfiniteStart();


            print("Hello");
            dayText.text = $"Day: Infinite";
        }
        else
        {
            dayText.text = $"Day: {currentDay}";
        }

        dayText.enabled = true;
    }

    public void StartNewDay()
    {
        showDay.HideDay();
        gameManager.NextDay();
        dayInfo = gameManager.GetDayInfo();
        if (dayInfo != null)
            currentDay = dayInfo.GetDay();
        else currentDay = 1;

        DayStarted();
    }

    public void ResetUI()
    {
        dayText.enabled = false;
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }

    public void FinishDay(int satisfiedAmount, int unsatisifedAmount, int mehAmount, int starAmount)
    {
        showDay.DisplayDayEnd(satisfiedAmount, unsatisifedAmount, mehAmount, currentDay, starAmount);
        currentDay++;

        for(int i = 0; i < images.Length; i++)
        {
            if(i <= starAmount-1)
            {
                images[i].sprite = fullStarSprite;
            }
            else
            {
                images[i].sprite = noStarSprite;
            }
        }

        if(starAmount > 0)
        gameManager.DayCompleted();
        dayInfo.earnedStars = starAmount;
        gameManager.SaveLevel(dayInfo);
    }

    public void FinishDayI(int satisfiedAmount, int mehAmount)
    {
        int score = satisfiedAmount * 5 + mehAmount * 2;

        showDay.DisplayDayEndI(satisfiedAmount, mehAmount, score, dayInfo.GetDay());

        gameManager.DayCompleted();
    }

    public void RetryDay()
    {
        showDay.HideDay();
        DayStarted();
    }
}
