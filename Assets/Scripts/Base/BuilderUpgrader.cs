using System;
using UnityEngine;

[Serializable]
public class TierUpgrade
{
    public GameObject tierObject;
    public ResourceAmount[] upgradeCost;
}

public class BuilderUpgrader : MonoBehaviour
{
    public string buildingID = "";

    public TierUpgrade[] tiers;

    private string ID => buildingID;

    public int CurrentTier
    {
        get { return PlayerProgress.GetTier(ID); }
    }

    public bool IsMaxTier
    {
        get { return CurrentTier >= tiers.Length - 1; }
    }

    void Start()
    {
        UpdateVisuals();
    }

    private void Update()
    {
        //Testing purposes. Comment or remove before building
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (CanAffordNextUpgrade())
            {
                BuyUpgrade();
                Debug.Log($"Upgraded to tier {CurrentTier}!");
            }
            else
            {
                Debug.Log("Not enough resources (or max tier)!");
                PlayerProgress.AddResource(ResourceType.Wood, 1000);
                PlayerProgress.AddResource(ResourceType.Stone, 1000);
                PlayerProgress.AddResource(ResourceType.ScrapMetal, 1000);
                PlayerProgress.AddResource(ResourceType.Gold, 1000);
                Debug.Log("Added 1000 Wood, Stone, Scrap Metal, and Gold. Press Space again!");
            }
        }
    }

    public ResourceAmount[] GetNextUpgradeCost()
    {
        if (IsMaxTier)
        {
            return new ResourceAmount[0];
        }
        return tiers[CurrentTier + 1].upgradeCost;
    }

    public bool CanAffordNextUpgrade()
    {
        if (IsMaxTier)
        {
            return false;
        }
        return PlayerProgress.HasResources(GetNextUpgradeCost());
    }

    public bool BuyUpgrade()
    {
        if (IsMaxTier)
        {
            return false;
        }

        ResourceAmount[] cost = GetNextUpgradeCost();
        if (PlayerProgress.SpendResources(cost))
        {
            PlayerProgress.SetTier(ID, CurrentTier + 1);
            UpdateVisuals();
            return true;
        }
        return false;
    }

    void UpdateVisuals()
    {
        if (tiers == null || tiers.Length == 0)
        {
            return;
        } 
        
        int current = CurrentTier;
        for (int i = 0; i < tiers.Length; i++)
        {
            if (tiers[i].tierObject != null)
            {
                tiers[i].tierObject.SetActive(i == current);
            }
        }
    }
}