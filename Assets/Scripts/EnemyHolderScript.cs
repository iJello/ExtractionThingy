using UnityEngine;

public class EnemyHolderScript : MonoBehaviour
{

    public Creature creatureEnemy;
    void Awake()
    {
        BattleSceneDataHolder.enemyCreature = creatureEnemy;
    }
}
