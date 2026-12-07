using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    static GameObject instance;

    int totalStars;
    string currentLevelID;

    int currentIndex;
    Days days;
    DayInfo currentDay;

    [HideInInspector] public bool musicPlaying = true, sfxPlaying = true;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this.gameObject;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }

        SceneManager.sceneLoaded += CheckAtMainMenu;
        LoadGame();
    }

    public void RecheckTotalStars()
    {
        totalStars = 0;

        foreach (DayInfo day in days.days)
        {
            if (day.GetDay() > 0)
            {
                totalStars += day.earnedStars;
            }
        }

        DayInfo prevDay = null;

        for(int i = 0; i < days.days.Count; i++)
        {
            DayInfo day = days.days[i];

            if (day.unlocked)
            {
                prevDay = day;
                continue;
            }

            if(day.GetNeededStars() == -1)
            {
                for (int j = i; days.days[j].GetDay() != 1; j--)
                {
                    if (!days.days[j-1].GetCompleted())
                    {
                        break;
                    }

                    if (days.days[j-1].GetDay() == 1)
                    {
                        days.days[i].Unlock();
                    }
                }
            }
            else if(totalStars >= day.GetNeededStars() && (prevDay.completed || day.GetDay() == 1))
            {
                day.Unlock();
                prevDay = day;
            }
            else
            {
                prevDay = day;
            }
        }
    }

    public void UnlockAllLevels()
    {
        foreach(DayInfo day in days.days)
        {
            day.Unlock();
        }

        RecheckTotalStars();
    }

    public bool GetIsUnlocked(int index)
    {
        return days.days[index - 1].unlocked;
    }

    public void DayCompleted()
    {
        days.days[currentIndex].completed = true;
    }

    public void SetCurrentDay(int restaurant, int day)
    {
        currentIndex = (restaurant - 1) * 6 + day - 1;
        currentDay = days.days[currentIndex];
    }

    public int GetHighScore(int index)
    {
        return days.days[index].earnedStars;
    }

    public void SetHighScore(int index, int newHighScore)
    {
        days.days[index].earnedStars = newHighScore;
    }

    public void NextDay()
    {
        currentIndex++;
        currentDay = days.days[currentIndex];
    }

    public bool NextDayUnlocked()
    {
        return days.days[currentIndex + 1].unlocked;
    }

    public DayInfo GetDayInfo()
    {
        return currentDay;
    }

    public void SaveLevel(DayInfo dayInfo)
    {
        days.days[currentIndex] = dayInfo;
        SaveGame();
    }

    public void SaveGame()
    {
        string filePath = Application.persistentDataPath;

        if(!Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
        }

        filePath += "/Day_Data.json";

        string dayString = JsonUtility.ToJson(days);
        using (StreamWriter stream = File.CreateText(filePath))
        {
            stream.WriteLine(dayString);
        }

        Settings settings = new Settings
        {
            isMusicPlaying = musicPlaying,
            isSfxPlaying = sfxPlaying
        };

        filePath = Application.persistentDataPath + "/Settings.json";
        using(StreamWriter stream = File.CreateText(filePath))
        {
            string settingString = JsonUtility.ToJson(settings);
            stream.WriteLine(settingString);
        }
    }

    public void LoadGame()
    {
        days = new Days();

        string filePath = Application.persistentDataPath;

        if (!Directory.Exists(filePath))
        {
            Directory.CreateDirectory(filePath);
            return;
        }

        filePath += "/Day_Data.json";

        if(!File.Exists(filePath))
        {
            return;
        }

        using(StreamReader stream = new StreamReader(filePath))
        {
            var dayString = stream.ReadToEnd();
            var dayData = JsonUtility.FromJson<Days>(dayString);

            for(int i = 0; i < dayData.days.Count; i++)
            {
                days.days[i].earnedStars = dayData.days[i].earnedStars;
                days.days[i].completed = dayData.days[i].completed;
                days.days[i].unlocked = dayData.days[i].unlocked;
            }
        }

        filePath = Application.persistentDataPath + "/Settings.json";

        if(!File.Exists(filePath))
        {
            return;
        }

        using (StreamReader stream = new StreamReader(filePath))
        {
            var settingsString = stream.ReadToEnd();
            var settingsData = JsonUtility.FromJson<Settings>(settingsString);

            musicPlaying = settingsData.isMusicPlaying;
            sfxPlaying = settingsData.isSfxPlaying;
        }
    }

    public void CheckAtMainMenu(Scene scene, LoadSceneMode scene1)
    {
        if(scene.name == "MainMenu")
        {
            RecheckTotalStars();
        }
    }

    public void OnApplicationQuit()
    {
        SaveGame();
    }
}


[System.Serializable]
public class DayInfo
{
    string dayID;
    int day;
    int customerAmount;
    int neededStars;

    public int earnedStars = 0;
    public bool completed = false;
    public bool unlocked = false;

    public DayInfo(string dayID, int day, int customerAmount, int neededStars)
    {
        this.dayID = dayID;
        this.day = day;
        this.customerAmount = customerAmount;
        this.neededStars = neededStars;
    }

    public string GetID()
    {
        return dayID;
    }

    public int GetDay()
    {
        return day;
    }

    public int GetCustomerAmount()
    {
        return customerAmount;
    }

    public int GetNeededStars()
    {
        return neededStars;
    }

    public void Unlock()
    {
        unlocked = true;
    }

    public bool GetCompleted()
    {
        return completed;
    }
}

[System.Serializable]
public class GameInfo
{
    int totalStars;
}

public class Days
{
    public List<DayInfo> days;

    public Days()
    {
        days = new List<DayInfo>
        {
            new DayInfo("1-1", 1, 5, 0),
            new DayInfo("1-2", 2, 6, 0),
            new DayInfo("1-3", 3, 7, 0),
            new DayInfo("1-4", 4, 8, 0),
            new DayInfo("1-5", 5, 9, 0),
            new DayInfo("1-I", -1, -1, -1),
            new DayInfo("2-1", 1, 6, 8),
            new DayInfo("2-2", 2, 7, 10),
            new DayInfo("2-3", 3, 8, 12),
            new DayInfo("2-4", 4, 9, 14),
            new DayInfo("2-5", 5, 10, 16),
            new DayInfo("2-Infinite", -2, -1, -1),
            new DayInfo("3-1", 1, 7, 18),
            new DayInfo("3-2", 2, 8, 20),
            new DayInfo("3-3", 3, 9, 22),
            new DayInfo("3-4", 4, 10, 24),
            new DayInfo("3-5", 5, 11, 26),
            new DayInfo("1-Infinite", -3, -1, -1)
        };

        days[0].Unlock();
    }
}

[System.Serializable]
public class Settings
{
    public bool isMusicPlaying;
    public bool isSfxPlaying;
}