
using UnityEngine;
using TMPro;
using Fungus;

public class CityStatsUI : MonoBehaviour
{
    [Header("Fungus")]
    public Flowchart flowchart;

    [Header("UI Text")]
    public TMP_Text economyText;
    public TMP_Text healthcareText;
    public TMP_Text educationText;
    public TMP_Text trustText;

    [Header("Animation Settings")]
    public float animationSpeed = 35f;

    private float currentEconomy;
    private float currentHealthcare;
    private float currentEducation;
    private float currentTrust;

    private int targetEconomy;
    private int targetHealthcare;
    private int targetEducation;
    private int targetTrust;

    void Start()
    {
        if (flowchart == null) return;

        // Read the initial values
        currentEconomy = flowchart.GetVariable<IntegerVariable>("Economy").Value;
        currentHealthcare = flowchart.GetVariable<IntegerVariable>("Healthcare").Value;
        currentEducation = flowchart.GetVariable<IntegerVariable>("Education").Value;
        currentTrust = flowchart.GetVariable<IntegerVariable>("PublicTrust").Value;

        // Set initial targets
        ReadTargetValues();

        // Display initial values
        UpdateTexts();
    }

    void Update()
    {
        if (flowchart == null) return;

        // Read the latest values from Fungus
        ReadTargetValues();

        // Animate numbers gradually
        currentEconomy = Mathf.MoveTowards(
            currentEconomy, targetEconomy, animationSpeed * Time.deltaTime);

        currentHealthcare = Mathf.MoveTowards(
            currentHealthcare, targetHealthcare, animationSpeed * Time.deltaTime);

        currentEducation = Mathf.MoveTowards(
            currentEducation, targetEducation, animationSpeed * Time.deltaTime);

        currentTrust = Mathf.MoveTowards(
            currentTrust, targetTrust, animationSpeed * Time.deltaTime);

        UpdateTexts();
    }

    void ReadTargetValues()
    {
        targetEconomy = flowchart.GetVariable<IntegerVariable>("Economy").Value;
        targetHealthcare = flowchart.GetVariable<IntegerVariable>("Healthcare").Value;
        targetEducation = flowchart.GetVariable<IntegerVariable>("Education").Value;
        targetTrust = flowchart.GetVariable<IntegerVariable>("PublicTrust").Value;
    }

    void UpdateTexts()
    {
        economyText.text = "Economy: " + Mathf.RoundToInt(currentEconomy);
        healthcareText.text = "Healthcare: " + Mathf.RoundToInt(currentHealthcare);
        educationText.text = "Education: " + Mathf.RoundToInt(currentEducation);
        trustText.text = "Public Trust: " + Mathf.RoundToInt(currentTrust);
    }
}
