using UnityEngine;

[System.Serializable]
public class SimulatedKinectPlayer
{
    public int playerID;    
    public Vector3 position;
    public Vector3 velocity;
    public float depth;

    public SimulatedKinectPlayer(int id)
    {
        playerID = id;
    }
}
