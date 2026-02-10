using UnityEngine;
using System.Collections.Generic;

public class DepthCallReader : MonoBehaviour
{
    public Camera cam;
    public Transform[] cubes;

    [Header("Fake Depth Settings")]
    public float depthNoise = 0.02f;

    private SimulatedKinectPlayer[] players;
    private Vector3[] lastPositions;

    private List<SimulatedKinectPlayer[]> history = new List<SimulatedKinectPlayer[]>();

    void Start()
    {
        players = new SimulatedKinectPlayer[cubes.Length];
        lastPositions = new Vector3[cubes.Length];

        for (int i = 0; i < cubes.Length; i++)
        {
            players[i] = new SimulatedKinectPlayer(i + 1);

            if (cubes[i] != null)
                lastPositions[i] = cubes[i].position;
        }
    }

    void Update()
    {
        for (int i = 0; i < cubes.Length; i++)
        {
            if (cubes[i] == null) continue;

            Vector3 currentPos = cubes[i].position;

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 velocity = (currentPos - lastPositions[i]) / dt;

            float depth = CalculateFakeDepth(cubes[i]);

            players[i].position = currentPos;
            players[i].velocity = velocity;
            players[i].depth = depth;

            lastPositions[i] = currentPos;
        }

        RecordSnapshot();
    }

    float CalculateFakeDepth(Transform target)
    {
        float rawDepth = Vector3.Distance(cam.transform.position, target.position);
        float noise = Random.Range(-depthNoise, depthNoise);
        return rawDepth + noise;
    }

    void RecordSnapshot()
    {
        SimulatedKinectPlayer[] snapshot = new SimulatedKinectPlayer[players.Length];

        for (int i = 0; i < players.Length; i++)
        {
            snapshot[i] = new SimulatedKinectPlayer(players[i].playerID)
            {
                position = players[i].position,
                velocity = players[i].velocity,
                depth = players[i].depth
            };
        }

        history.Add(snapshot);
    }

    void OnGUI()
    {
        GUI.color = Color.red;

        for (int i = 0; i < players.Length; i++)
        {
            GUI.Label(
                new Rect(10, 10 + (20 * i), 700, 20),
                $"Player {players[i].playerID} | Pos: {players[i].position:F2} | Vel: {players[i].velocity.magnitude:F2} | Depth: {players[i].depth:F2}"
            );
        }
    }
    public SimulatedKinectPlayer[] GetPlayers()
    {
        return players;
    }
    public List<SimulatedKinectPlayer[]> GetHistory()
    {
        return history;
    }
}
