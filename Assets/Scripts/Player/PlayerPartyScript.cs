using UnityEngine;
using System.Collections.Generic;
public class PlayerPartyScript : MonoBehaviour
{
    public List<Creature> playerCreatures = new List<Creature>();

    void Awake()
    {
        BattleSceneDataHolder.playerParty = playerCreatures;
    }
}
