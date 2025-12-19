using UnityEngine;
using TMPro;

public class PerformanceUI : MonoBehaviour
{
    [Header("Text Fields")]
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI parcelText;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI collisionText;

    [HideInInspector] public float timeElapsed;
    [HideInInspector] public float distanceTravelled;
    [HideInInspector] public float currentSpeed;
    [HideInInspector] public int parcelCount;
    [HideInInspector] public string status = "Moving";

    void Update()
    {
        timeText.text = $"Time: {timeElapsed:F1}s";
        distanceText.text = $"Total Distance: {distanceTravelled:F1} m";
        speedText.text = $"Speed: {currentSpeed:F2}";
        parcelText.text = $"Packages: {parcelCount}";
        statusText.text = $"Delivery Status: {status}";
    }

    public void SetCollision(string msg)
    {
        collisionText.text = msg;
    }
}
