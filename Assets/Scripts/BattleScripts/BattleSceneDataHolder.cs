
using System.Collections.Generic;

public static class BattleSceneDataHolder
{
    public static List<Creature> playerParty = new List<Creature>();

    public static List<CreatureSaveData> playerCreatureStates = new List<CreatureSaveData>();

    public static Creature enemyCreature;
}
