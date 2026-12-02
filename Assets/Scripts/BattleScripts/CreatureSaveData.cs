
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CreatureSaveData
{
    public int health;
    public int maxHealth;

    public List<StatusSaveData> statuses = new List<StatusSaveData>();

    public CreatureSaveData(Creature creature)
    {
        health = creature.health;
        maxHealth = creature.maxHealth;

        foreach (StatusData status in creature.activeStatuses)
        {
            statuses.Add(new StatusSaveData( status.type, status.icon, status.duration));
        }
    }

    public void ApplyTo(Creature creature)
    {
        creature.health = health;
        creature.maxHealth = maxHealth;

        creature.activeStatuses.Clear();

        foreach (StatusSaveData status in statuses)
        {
            creature.activeStatuses.Add( new StatusData(status.type, status.icon, status.duration)
            );
        }

        creature.UpdateStatusUI();
    }
}

[Serializable]
public class StatusSaveData
{
    public StatusType type;
    public Sprite icon;
    public int duration;

    public StatusSaveData(StatusType type, Sprite icon, int duration)
    {
        this.type = type;
        this.icon = icon;
        this.duration = duration;
    }
}
