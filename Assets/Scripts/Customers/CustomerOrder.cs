using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class CustomerOrder : MonoBehaviour
{
	public bool boss;
	private Menu menu;
	private Recipe order;
	[SerializeField] private SpriteRenderer indicator;
	[SerializeField] Sprite goodSprite, badSprite, mehSprite;
	[SerializeField] AudioClip correctOrderGiven, incorrectOrderGiven;
    private AudioSource giveOrderSource;
	[SerializeField] AudioMixerGroup mixerGroup;

	[SerializeField] CustomerVisuals visuals;
	[SerializeField] float ehTime = 30, madTime = 60;

	private float waitTimer = 0;
	bool taken = false;
	bool canTake = false;

	[SerializeField] TextMeshPro orderText;
	[SerializeField] SpriteRenderer timerImage;
	[SerializeField] Sprite[] coloredTimers;

	private CustomerSatisfaction currentHappiness = CustomerSatisfaction.Satisfied;

    void Awake()
	{
		menu = GameObject.FindFirstObjectByType<Menu>();

		giveOrderSource = gameObject.AddComponent<AudioSource>();
		giveOrderSource.outputAudioMixerGroup = mixerGroup;
    }

	public float GetSeconds()
	{
		return waitTimer;
	}

	public bool GetTaken()
	{
		return taken;
	}

	public bool GetCanTake()
	{
		return canTake;
	}

    public CustomerSatisfaction TakeMeal(Recipe meal)
	{
		taken = true;

		if(meal == null || meal.recipeName != order.recipeName)
		{
			BadOrder();
			visuals.PlayVisual(CustomerSatisfaction.Unsatisfied);
			return CustomerSatisfaction.Unsatisfied;
        }
		else if (waitTimer > madTime)
		{
			BadOrder();
            visuals.PlayVisual(CustomerSatisfaction.Mad);
            return CustomerSatisfaction.Mad;
		}
		else if (waitTimer > ehTime)
		{
			MehOrder();
            visuals.PlayVisual(CustomerSatisfaction.Meh);
            return CustomerSatisfaction.Meh;
		}
		else
		{
			GoodOrder();
            visuals.PlayVisual(CustomerSatisfaction.Satisfied);
            return CustomerSatisfaction.Satisfied;
		}
	}

	public void SetOrder()
	{
        order = menu.GetRandomRecipe();
	}

	public void SetOrder(bool isBoss)
	{
		if(isBoss)
		{
            order = menu.GetBossRecipe();
		}
		else
		{
			SetOrder();
		}
	}

	public void ShowOrder()
	{
		if (order != null)
		{
			orderText.text = order.recipeName;
			canTake = true;
			StartCoroutine("IncreaseWaitTimer");
		}
    }

	public Recipe GetOrder()
	{
        Invoke("ShowOrder", 2);
        return order;
	}

	public void GoodOrder()
	{
        Color newColor = Color.white;
        newColor.a = 1;
        indicator.sprite = goodSprite;
		indicator.color = newColor;
		giveOrderSource.PlayOneShot(correctOrderGiven);


        Invoke("DisappearIndicator", 2);
    }

	public void MehOrder()
	{
        Color newColor = Color.white;
        newColor.a = 1;
        indicator.sprite = mehSprite;
        indicator.color = newColor;
        giveOrderSource.PlayOneShot(correctOrderGiven);


        Invoke("DisappearIndicator", 2);
    }

	public void BadOrder()
	{
        Color newColor = Color.white;
        newColor.a = 1;
        indicator.sprite = badSprite;
		indicator.color = newColor;
		giveOrderSource.PlayOneShot(incorrectOrderGiven);

        Invoke("DisappearIndicator", 2);
    }

	public void DisappearIndicator()
	{
		Color newColor = Color.white;
		newColor.a = 0;
		indicator.color = newColor;
	}

	public IEnumerator IncreaseWaitTimer()
	{
		timerImage.sprite = coloredTimers[0];

		while(waitTimer <= madTime)
		{
			waitTimer += Time.deltaTime;
			if((waitTimer>ehTime && waitTimer < madTime) && currentHappiness != CustomerSatisfaction.Meh)
			{
				currentHappiness = CustomerSatisfaction.Meh;
				timerImage.sprite = coloredTimers[1];
            }

			if(waitTimer >=madTime && currentHappiness != CustomerSatisfaction.Mad)
			{
				currentHappiness = CustomerSatisfaction.Mad;
                timerImage.sprite = coloredTimers[2];
            }

            yield return null;
		}
	}
}