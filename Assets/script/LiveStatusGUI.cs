using UnityEngine;

public class LiveStatusGUI : MonoBehaviour
{
    public AgentUIData[] agents;

    public ACOCON aco;

    private string collisionMessage = "";

    void Awake()
    {
        if (aco == null)
        {
            aco = new ACOCON();
        }
    }

    void OnGUI()
    {
        if (aco == null || agents == null) return;

        float x0 = Screen.width * 0.5f;
        float y0 = Screen.height * 0.5f;
        float w = Screen.width * 0.5f;
        float h = Screen.height * 0.5f;

        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.Box(new Rect(x0, y0, w, h), "");
        GUI.color = Color.white;

        GUI.BeginGroup(new Rect(x0, y0, w, h));

        GUIStyle head = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }
        };

        GUIStyle row = new GUIStyle(GUI.skin.label)
        {
            fontSize = 12,
            normal = { textColor = Color.white }
        };

        float y = 10;

        GUI.Label(new Rect(0, y, w, 20), "Live Agent Status", head);
        y += 30;

        GUI.Label(new Rect(10, y, 70, 20), "Agent", head);
        GUI.Label(new Rect(80, y, 60, 20), "Speed", head);
        GUI.Label(new Rect(140, y, 70, 20), "Dist", head);
        GUI.Label(new Rect(210, y, 60, 20), "Time", head);
        GUI.Label(new Rect(270, y, 50, 20), "α", head);
        GUI.Label(new Rect(320, y, 50, 20), "β", head);
        GUI.Label(new Rect(370, y, 50, 20), "Q", head);
        GUI.Label(new Rect(420, y, 60, 20), "Pkgs", head);
        GUI.Label(new Rect(480, y, 120, 20), "Status", head);

        y += 25;

        foreach (var a in agents)
        {
            if (a == null) continue;

            GUI.Label(new Rect(10, y, 70, 20), a.agentName, row);
            GUI.Label(new Rect(80, y, 60, 20), a.speed.ToString("F2"), row);
            GUI.Label(new Rect(140, y, 70, 20), a.distance.ToString("F1"), row);
            GUI.Label(new Rect(210, y, 60, 20), a.timeElapsed.ToString("F1"), row);

            GUI.Label(new Rect(270, y, 50, 20), aco.Alpha.ToString("F1"), row);
            GUI.Label(new Rect(320, y, 50, 20), aco.Beta.ToString("F4"), row);
            GUI.Label(new Rect(370, y, 50, 20), aco.Q.ToString("F4"), row);

            GUI.Label(new Rect(420, y, 60, 20), a.parcels.ToString(), row);
            GUI.Label(new Rect(480, y, 120, 20), a.status, row);

            y += 20;
        }

        y += 20;
        GUI.Label(new Rect(0, y, w, 20), collisionMessage, head);

        GUI.EndGroup();
    }

    public void SetCollisionMessage(string msg)
    {
        collisionMessage = msg;
    }
}
