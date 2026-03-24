using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject mainPage;
    public GameObject playPage;
    public GameObject shopPage;
    public GameObject inventoryPage;
    public GameObject settingsPage;
    public GameObject UIPage;

    public GameObject chatPage;
    public GameObject newsPage;
    public GameObject accountsPage;

    public SettingsManager settingsManager;

    void Start()
    {
        ShowMainPage();
    }

    public void ShowMainPage()
    {
        UITracker.Instance.SwitchPage("MainPage");
        mainPage.SetActive(true);
        playPage.SetActive(false);
        settingsPage.SetActive(false);
        inventoryPage.SetActive(false);
        shopPage.SetActive(false);
        UIPage.SetActive(false);

    }

    public void ShowPlayPage()
    {
        UITracker.Instance.SwitchPage("PlayPage");
        mainPage.SetActive(false);
        playPage.SetActive(true);
        settingsPage.SetActive(false);
        inventoryPage.SetActive(false);
        shopPage.SetActive(false);
        UIPage.SetActive(false);

    }
    public void ShowSettingsPage()
    {
        UITracker.Instance.SwitchPage("SettingsPage");
        settingsManager.ShowBasePanel();
        mainPage.SetActive(false);
        playPage.SetActive(false);
        settingsPage.SetActive(true);
        inventoryPage.SetActive(false);
        shopPage.SetActive(false);
        UIPage.SetActive(false);

    }
    public void ShowInventoryPage()
    {
        UITracker.Instance.SwitchPage("InventoryPage");
        mainPage.SetActive(false);
        playPage.SetActive(false);
        settingsPage.SetActive(false);
        inventoryPage.SetActive(true);
        shopPage.SetActive(false);
        UIPage.SetActive(false);

    }
    public void ShowShopPage()
    {
        UITracker.Instance.SwitchPage("ShopPage");
        mainPage.SetActive(false);
        playPage.SetActive(false);
        settingsPage.SetActive(false);
        inventoryPage.SetActive(false);
        shopPage.SetActive(true);
        UIPage.SetActive(false);

    }
    public void ShowUIPage()
    {
        UITracker.Instance.SwitchPage("UIPage");
        mainPage.SetActive(false);
        playPage.SetActive(false);
        settingsPage.SetActive(false);
        inventoryPage.SetActive(false);
        shopPage.SetActive(false);
        UIPage.SetActive(true);
    }

    public void None()
    {
        UITracker.Instance.EndSession("None");
    }

    public void Lost()
    {
        UITracker.Instance.EndSession("Got Lost");
    }

    public void Misclick()
    {
        UITracker.Instance.EndSession("Misclick");
    }
}