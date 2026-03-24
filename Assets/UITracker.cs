using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

[Serializable]
public class StringIntPair { public string key; public int value; }
[Serializable]
public class StringFloatPair { public string key; public float value; }

public class SessionData
{
    public string state;

    public float mouseIdleTime = 0f;
    public float mouseMoveTime = 0f;
    public int clickCount = 0;
    public float clickAccuracy = 0f;
    public float totalTime = 0f;

    public List<string> clickedButtonList = new List<string>();
    public List<StringIntPair> buttonClickCounts = new List<StringIntPair>();
    public List<StringFloatPair> pageTimeSpent = new List<StringFloatPair>();
}

public class UITracker : MonoBehaviour
{
    public static UITracker Instance;
    public string state;
    private SessionData data = new SessionData();
    private float startTime;
    private Vector3 lastMousePosition;
    private float currentPageStartTime;
    private string currentPage = "MainPage";
    private bool sessionEnded = false;

    private Dictionary<string, int> buttonClickDict = new();
    private Dictionary<string, float> pageTimeDict = new();

    private int totalClicks = 0;
    private int validClicks = 0;

    void Awake() => Instance = this;

    public float clickAccuracy;
    public float pageTimeSpent;

    void Start()
    {
        startTime = Time.time;
        lastMousePosition = Input.mousePosition;
        currentPageStartTime = Time.time;

        pageTimeDict[currentPage] = 0f;
    }

    void Update()
    {
        TrackMouseMovement();
        TrackMouseClicks(); 
    }

    private float idleThreshold = 1.0f;
    private float timeSinceLastMove = 0f;

    private void TrackMouseMovement()
    {
        float dist = Vector3.Distance(Input.mousePosition, lastMousePosition);

        if (dist > 0.5f)
        {
            data.mouseMoveTime += Time.deltaTime;
            timeSinceLastMove = 0f;
        }
        else
        {
            timeSinceLastMove += Time.deltaTime;
            if (timeSinceLastMove >= idleThreshold)
                data.mouseIdleTime += Time.deltaTime;
        }

        lastMousePosition = Input.mousePosition;
    }

    private void TrackMouseClicks()
    {
        if (Input.GetMouseButtonDown(0))
        {
            totalClicks++;
            GameObject clicked = EventSystem.current.currentSelectedGameObject;

            if (clicked != null && clicked.GetComponent<UnityEngine.UI.Button>() != null)
            {
                validClicks++;
                string btnName = clicked.name;
                data.clickedButtonList.Add(btnName);

                if (!buttonClickDict.ContainsKey(btnName))
                    buttonClickDict[btnName] = 0;
                buttonClickDict[btnName]++;
            }
        }
    }

    public void SwitchPage(string newPage)
    {
        float timeSpent = Time.time - currentPageStartTime;

        if (!pageTimeDict.ContainsKey(currentPage))
            pageTimeDict[currentPage] = 0f;

        pageTimeDict[currentPage] += timeSpent;

        currentPage = newPage;
        currentPageStartTime = Time.time;
    }

    public void EndSession(string input)
    {
        state = input;
        if (sessionEnded) return;

        data.state = input;
        sessionEnded = true;
        data.totalTime = Time.time - startTime;

        float lastPageTime = Time.time - currentPageStartTime;
        if (!pageTimeDict.ContainsKey(currentPage))
            pageTimeDict[currentPage] = 0f;
        pageTimeDict[currentPage] += lastPageTime;

        data.clickCount = totalClicks;
        data.clickAccuracy = totalClicks > 0 ? (float)validClicks / totalClicks : 0f;

        SaveJSON();
    }

    private void SaveJSON()
    {
        foreach (var kv in buttonClickDict)
            data.buttonClickCounts.Add(new StringIntPair { key = kv.Key, value = kv.Value });

        foreach (var kv in pageTimeDict)
            data.pageTimeSpent.Add(new StringFloatPair { key = kv.Key, value = kv.Value });

        string json = JsonUtility.ToJson(data, true);

        string dir = Application.dataPath + "/UserData/";
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        int fileIndex = 0;
        string path;
        do
        {
            path = Path.Combine(dir, $"session{fileIndex}.json");
            fileIndex++;
        } while (File.Exists(path));

        File.WriteAllText(path, json);
        Debug.Log("Saved session to " + path);

    }
}
