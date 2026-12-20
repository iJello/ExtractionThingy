using System;
using UnityEngine;

[Serializable]
public class QuestData
{
    public string questID = "";
    public string title = "";
    public string description = "";
    public ResourceType rewardType;
    public int rewardAmount;
}
