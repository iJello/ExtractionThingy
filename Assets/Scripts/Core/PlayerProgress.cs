using System;
using UnityEngine;
using System.Collections.Generic;

public enum ResourceType
{
    Wood,
    Stone,
    ScrapMetal,
    Gold
}

[Serializable]
public struct ResourceAmount
{
    public ResourceType type;
    public int amount;
}

public static class PlayerProgress 
{
    private static Dictionary<ResourceType, int> inventory = new Dictionary<ResourceType, int>();
    private static Dictionary<string, int> buildingTiers = new Dictionary<string, int>();
    private static Dictionary<ResourceType, int> expeditionInventory = new Dictionary<ResourceType, int>();
    
    public static string currentBuildingInside = "";

    private static string selectedZone = "";
    private static int selectedTime = 1;
    
    
    public static int GetResource(ResourceType type)
    {
        return inventory.TryGetValue(type, out int count) ? count : 0;
    }
    
    public static void AddResource(ResourceType type, int amount)
    {
        inventory[type] = GetResource(type) + amount;
    }
    
    public static bool HasResources(ResourceAmount[] costs)
    {
        foreach (var cost in costs)
        {
            if (GetResource(cost.type) < cost.amount)
            {
                return false;
            }
        }
        return true;
    }

    public static bool SpendResources(ResourceAmount[] costs)
    {
        if (!HasResources(costs))
        {
            return false;
        }

        foreach (var cost in costs)
        {
            inventory[cost.type] -= cost.amount;
        }
        return true;
    }

    public static int GetTier(string buildingID)
    {
        if (!buildingTiers.ContainsKey(buildingID))
        {
            buildingTiers[buildingID] = 0;
        }

        return buildingTiers[buildingID];
    }

    public static void SetTier(string buildingID, int tier)
    {
        buildingTiers[buildingID] = tier;
        Debug.Log($"Tier set: {buildingID} -> {tier}");
    }
    
    public static string GetSelectedZone()
    {
        return selectedZone;
    }

    public static void SetSelectedZone(string zone)
    {
        selectedZone = zone;
    }
    
    public static int GetSelectedTime()
    {
        return selectedTime;
    }

    public static void SetSelectedTime(int time)
    {
        selectedTime = time;
    }
    
    public static void ClearZoneSelection()
    {
        selectedZone = "";
        selectedTime = 1;
    }

    public static int GetExpeditionResource(ResourceType type)
    {
        return expeditionInventory.TryGetValue(type, out int count) ? count : 0;
    }

    public static void AddExpeditionResources(ResourceType type, int amount)
    {
        expeditionInventory[type] = GetExpeditionResource(type) + amount;
    }

    public static void CommitExpeditionResources()
    {
        foreach (ResourceType type in expeditionInventory.Keys)
        {
            int amount = expeditionInventory[type];
            AddResource(type, amount);
        }

        expeditionInventory.Clear();
    }

    public static void ClearExpeditionResources()
    {
        expeditionInventory.Clear();
    }
}

