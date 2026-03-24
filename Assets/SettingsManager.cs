using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public GameObject basePanel;
    public GameObject inputsPanel;
    public GameObject graphicsPanel;
    public GameObject soundsPanel;
    public GameObject othersPanel;

    public void ShowBasePanel()
    {
        basePanel.SetActive(true);
        inputsPanel.SetActive(false);
        graphicsPanel.SetActive(false);
        soundsPanel.SetActive(false);
        othersPanel.SetActive(false);
    }

    public void ShowInputsPanel()
    {
        basePanel.SetActive(false);
        inputsPanel.SetActive(true);
        graphicsPanel.SetActive(false);
        soundsPanel.SetActive(false);
        othersPanel.SetActive(false);
    }

    public void ShowGraphicsPanel()
    {
        basePanel.SetActive(false);
        inputsPanel.SetActive(false);
        graphicsPanel.SetActive(true);
        soundsPanel.SetActive(false);
        othersPanel.SetActive(false);
    }

    public void ShowSoundsPanel()
    {
        basePanel.SetActive(false);
        inputsPanel.SetActive(false);
        graphicsPanel.SetActive(false);
        soundsPanel.SetActive(true);
        othersPanel.SetActive(false);
    }

    public void ShowOthersPanel()
    {
            basePanel.SetActive(false);
            inputsPanel.SetActive(false);
            graphicsPanel.SetActive(false);
            soundsPanel.SetActive(false);
            othersPanel.SetActive(true);
    }
}
