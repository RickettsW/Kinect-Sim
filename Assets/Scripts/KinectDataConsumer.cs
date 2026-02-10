using UnityEngine;

public class KinectDataConsumer : MonoBehaviour
{
    public DepthCallReader reader;

    void Update()
    {
        if (reader == null) return;

        SimulatedKinectPlayer[] players = reader.GetPlayers();

        foreach (var player in players)
        {
            Debug.Log($"Player {player.playerID} Depth: {player.depth}");
        }
    }
}
