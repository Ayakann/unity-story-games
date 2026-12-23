
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Fungus;

public class LocationManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mapPanel;
    public GameObject locationPanel;

    [Header("Location UI")]
    public Image locationBackground;
    public Image characterImage;
    public TMP_Text characterName;
    public TMP_Text dialogueText;

    [Header("Hospital Images")]
    public Sprite hospitalBackground;
    public Sprite drEmmaImage;

    [Header("Fungus")]
    public Flowchart flowchart;

    public void OpenHospital()
    {
        mapPanel.SetActive(false);
        locationPanel.SetActive(true);

        locationBackground.sprite = hospitalBackground;
        characterImage.sprite = drEmmaImage;

        characterName.text = "Dr. Emma";
        dialogueText.text = "";

        if (flowchart != null)
        {
            flowchart.ExecuteBlock("HOSPITAL_INTRO");
        }
        else
        {
            Debug.LogError("Flowchart is not assigned!");
        }
    }

    public void BackToMap()
    {
        locationPanel.SetActive(false);
        mapPanel.SetActive(true);
    }
}
