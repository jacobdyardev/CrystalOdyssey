using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public float posX;
    public float posY;
    public float timerTime;
    public bool resolveAsDeath;
    public List<string> collectedIds;

    // Casual checkpoints
    public List<Vector2> checkpoints;

    public bool forceNewRunAfterFinish;
}
