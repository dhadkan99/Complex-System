using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class VisGraphWaypointManager : MonoBehaviour
{
    private enum WaypointTextColour { Blue, Cyan, Yellow }

    [SerializeField]
    private WaypointTextColour waypointTextColour = WaypointTextColour.Blue;

    [SerializeField]
    private List<VisGraphConnection> connections = new List<VisGraphConnection>();
    public List<VisGraphConnection> Connections => connections;

    private enum WaypointPropsList { Standard, Start, Goal }
    [SerializeField]
    private WaypointPropsList waypointType = WaypointPropsList.Standard;

    private const bool displayType = false;
    private bool objectSelected = false;
    private const bool displayText = true;
    private string infoText = "";
    private Color infoTextColor;

    void OnDrawGizmos()
    {
        infoText = "";

        if (displayType)
            infoText = "Type: " + waypointType.ToString() + " / ";

        infoText += gameObject.name + "\nConnections: " + Connections.Count;

        switch (waypointTextColour)
        {
            case WaypointTextColour.Blue: infoTextColor = Color.blue; break;
            case WaypointTextColour.Cyan: infoTextColor = Color.cyan; break;
            case WaypointTextColour.Yellow: infoTextColor = Color.yellow; break;
        }

        DrawWaypointAndConnections(objectSelected);

#if UNITY_EDITOR
        if (displayText)
        {
            GUIStyle style = new GUIStyle();
            style.normal.textColor = infoTextColor;
            Handles.Label(transform.position + Vector3.up * 0.5f, infoText, style);
        }
#endif

        objectSelected = false;
    }

    void OnDrawGizmosSelected()
    {
        objectSelected = true;
    }

    private void DrawWaypointAndConnections(bool selected)
    {
        Color waypointColor = selected ? Color.red : Color.yellow;
        Color arrowHeadColor = selected ? Color.magenta : Color.blue;

        Gizmos.color = waypointColor;
        Gizmos.DrawSphere(transform.position, 0.2f);

        for (int i = 0; i < Connections.Count; i++)
        {
            var connection = Connections[i];

            if (connection.ToNode != null)
            {
                if (connection.ToNode.Equals(gameObject))
                {
                    infoText = "WARNING - Connection to SELF at element: " + i;
                    infoTextColor = Color.red;
                }

                Vector3 direction = connection.ToNode.transform.position - transform.position;
                DrawConnection(transform.position, direction, arrowHeadColor);

                if (selected)
                {
                    Gizmos.color = arrowHeadColor;
                    float dist = direction.magnitude;
                    for (int j = 1; j <= 3; j++)
                        Gizmos.DrawSphere(transform.position + (direction.normalized * dist * (j * 0.1f)), 0.1f);
                }
            }
            else
            {
                infoText = "WARNING - Connection is missing at element: " + i;
                infoTextColor = Color.red;
            }
        }
    }

    private void DrawConnection(Vector3 from, Vector3 direction, Color color)
    {
        Gizmos.color = color;
        Gizmos.DrawLine(from, from + direction);
    }
}
