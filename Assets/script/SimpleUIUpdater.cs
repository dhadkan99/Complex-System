using UnityEngine;
using TMPro;

public class SimpleUIUpdater : MonoBehaviour
{
    public TextMeshProUGUI tableText;
    public TextMeshProUGUI collisionText;
    public AgentUIData[] agents;

    void Update()
    {
        tableText.text =
            "Agent       Speed        Total Distance        Package     Delivery Status\n" +
            "--------------------------------------------------------------------------\n";

        foreach (AgentUIData a in agents)
        {
            tableText.text +=
                $"{a.agentName,-11} " +
                $"{a.speed,6:F2} m/s   " +
                $"{a.distance,8:F1} m           " +
                $"{a.parcels,3}         " +
                $"{a.status}\n";
        }
    }

    public void SetCollisionMessage(string msg)
    {
        if (collisionText != null)
            collisionText.text = msg;
    }
}
