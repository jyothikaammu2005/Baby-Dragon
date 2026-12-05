using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject settingsPanel;
    public void OpenSettingsMenu()
    {
        settingsPanel.SetActive(true);

    }
public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }
}