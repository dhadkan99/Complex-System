using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ACOAgentController : MonoBehaviour
{
    public List<ACOConnection> acoRoute = new();

    public float baseSpeed = 25f;
    public float rotateSpeed = 8f;
    public float acceleration = 8f;
    public float deceleration = 12f;

    public GameObject parcelPrefab;
    public int totalParcels = 3;
    public List<GameObject> dropWaypoints = new();

    public float dropHeight = 2f;
    public float dropDuration = 0.5f;
    public float waitAtNode = 0.6f;

    public Color parcelColor = Color.white;

    private int routeIndex;
    private int parcelsDropped;

    private bool active;
    private bool waiting;
    private bool dropping;

    private float currentSpeed;
    private float targetSpeed;
    private float speedAtLastDrop;

    private PathfindingTester pathfinder;
    private AgentUIData uiData;

    private Vector3 agentOffset;

    private float timeElapsed;
    private Vector3 lastPosition;

    void Awake()
    {
        pathfinder = GetComponent<PathfindingTester>();
        uiData = GetComponent<AgentUIData>();

        if (pathfinder)
            pathfinder.enabled = false;

        agentOffset = new Vector3(
            Random.Range(-0.4f, 0.4f),
            0f,
            Random.Range(-0.4f, 0.4f)
        );

        currentSpeed = 0f;
        targetSpeed = baseSpeed;
    }

    void Update()
    {
        DrawPath();

        timeElapsed += Time.deltaTime;
        float frameDist = Vector3.Distance(transform.position, lastPosition);
        uiData.distance += frameDist;
        lastPosition = transform.position;
        uiData.timeElapsed = timeElapsed;

        if (!active || waiting || routeIndex >= acoRoute.Count)
        {
            SmoothSpeed(0f);
            return;
        }

        Vector3 target = acoRoute[routeIndex].ToNode.transform.position + agentOffset;
        target.y = transform.position.y;

        Vector3 dir = target - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                rotateSpeed * Time.deltaTime
            );

            SmoothSpeed(targetSpeed);
            Vector3 move = Vector3.ClampMagnitude(dir, currentSpeed * Time.deltaTime);
            transform.position += move;
        }

        if (dir.magnitude < 0.6f)
        {
            GameObject node = acoRoute[routeIndex].ToNode;

            if (!dropping && dropWaypoints.Contains(node) && parcelsDropped < totalParcels)
                StartCoroutine(DropParcel(node.transform.position + agentOffset));
            else if (!dropping)
                routeIndex++;
        }

        UpdateUI("Delivering (ACO)");
    }

    public void StartDelivery(List<ACOConnection> route)
    {
        acoRoute = route;
        routeIndex = 0;
        parcelsDropped = 0;

        active = true;
        waiting = false;
        dropping = false;

        currentSpeed = 0f;
        targetSpeed = baseSpeed;

        timeElapsed = 0f;
        lastPosition = transform.position;
        uiData.distance = 0f;

        uiData.parcels = totalParcels;
        uiData.status = "Delivering (ACO)";
    }

    IEnumerator DropParcel(Vector3 nodePos)
    {
        dropping = true;
        waiting = true;

        speedAtLastDrop = currentSpeed;

        SmoothSpeed(0f);
        yield return new WaitForSeconds(waitAtNode);

        if (parcelPrefab)
        {
            Vector3 start = nodePos + Vector3.up * dropHeight;
            GameObject parcel = Instantiate(parcelPrefab, start, Quaternion.identity);

            Renderer r = parcel.GetComponentInChildren<Renderer>();
            if (r != null)
            {
                r.material = new Material(r.material);
                r.material.color = parcelColor;
            }

            float t = 0f;
            while (t < dropDuration)
            {
                t += Time.deltaTime;
                parcel.transform.position = Vector3.Lerp(start, nodePos, t / dropDuration);
                yield return null;
            }

            parcel.transform.position = nodePos;
        }

        parcelsDropped++;
        targetSpeed = baseSpeed * Mathf.Pow(1.1f, parcelsDropped);

        waiting = false;
        dropping = false;
        routeIndex++;

        if (parcelsDropped >= totalParcels)
        {
            active = false;

            currentSpeed = targetSpeed;
            uiData.speed = currentSpeed;

            if (pathfinder)
            {
                pathfinder.enabled = true;
                pathfinder.EnableReturnPath(currentSpeed);
            }

            uiData.parcels = 0;
            uiData.status = "Returning (A*)";

            enabled = false;
        }
    }

    void SmoothSpeed(float desired)
    {
        float rate = desired > currentSpeed ? acceleration : deceleration;
        currentSpeed = Mathf.MoveTowards(currentSpeed, desired, rate * Time.deltaTime);
    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }

    void UpdateUI(string state)
    {
        uiData.speed = currentSpeed;
        uiData.parcels = totalParcels - parcelsDropped;
        uiData.status = state;
    }

    void DrawPath()
    {
        if (acoRoute == null) return;

        for (int i = 0; i < acoRoute.Count; i++)
        {
            Debug.DrawLine(
                acoRoute[i].FromNode.transform.position,
                acoRoute[i].ToNode.transform.position,
                Color.gray
            );
        }

        if (routeIndex < acoRoute.Count)
        {
            Debug.DrawLine(
                transform.position,
                acoRoute[routeIndex].ToNode.transform.position,
                Color.green
            );
        }
    }
}
