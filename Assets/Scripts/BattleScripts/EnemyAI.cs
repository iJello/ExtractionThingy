
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    public BattleManager battleManager;

    [Header("Healing")]
    [Range(0f, 1f)]
    public float healThreshold = 0.35f;

    public int healAP = 2;

    [Header("AI Settings")]
    public float actionDelay = 0.75f;

    private bool isTakingTurn = false;

    public void TakeTurn()
    {
        if (isTakingTurn)
            return;

        StartCoroutine(ExecuteTurn());
    }

    private IEnumerator ExecuteTurn()
    {
        isTakingTurn = true;

        yield return new WaitForSeconds(actionDelay);

        if (battleManager.IsPlayerTurn)
        {
            isTakingTurn = false;
            yield break;
        }

        Creature enemy = battleManager.currentCreature;

        if (enemy == null)
        {
            isTakingTurn = false;
            yield break;
        }

        while (battleManager.CurrentAP > 0 && enemy.IsAlive())
        {

            Creature player = battleManager.targetCreature;

            if (player == null || !player.IsAlive())
                break;

            bool performedAction = false;

            // HEAL
            if (ShouldHeal(enemy))
            {
                int points = Mathf.Min(
                    healAP,
                    battleManager.CurrentAP
                );

                battleManager.Heal(points);
                performedAction = true;
            }

            // Store
            else if (ShouldSaveAP(enemy))
            {
                Debug.Log("Enemy is saving AP for a stronger move.");
                break;
            }

            // ATTACK
            else
            {
                MovesBase chosenMove = ChooseMove(enemy);

                if (chosenMove != null)
                {
                    battleManager.Attack(chosenMove);
                    performedAction = true;
                }
            }

            battleManager.HandleUI();

            if (!enemy.IsAlive())
                break;


            player = battleManager.targetCreature;

            if (player == null || !player.IsAlive())
                break;

            if (!performedAction)
                break;

            yield return new WaitForSeconds(actionDelay);
        }

        // END 
        Creature currentTarget = battleManager.targetCreature;

        if (enemy.IsAlive() &&
            currentTarget != null &&
            currentTarget.IsAlive())
        {
            yield return new WaitForSeconds(actionDelay);

            battleManager.EndTurn();
        }

        isTakingTurn = false;
    }

    // heals?
    private bool ShouldHeal(Creature enemy)
    {
        float healthPercentage =
            (float)enemy.health / enemy.maxHealth;

        return healthPercentage <= healThreshold &&
               battleManager.CurrentAP >= healAP &&
               enemy.health < enemy.maxHealth;
    }

    // moves
    private MovesBase ChooseMove(Creature enemy)
    {
        MovesBase bestMove = null;
        float highestScore = 0f;

        foreach (MovesBase move in enemy.moves)
        {
            if (move == null || move.actionPointCost <= 0)
                continue;

            if (move.actionPointCost > battleManager.CurrentAP)
                continue;

            float score =
                (float)move.aiPriority / move.actionPointCost;

            score += Random.Range(0f, 0.2f);

            if (score > highestScore)
            {
                highestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    private bool ShouldSaveAP(Creature enemy)
    {
        MovesBase affordableMove = ChooseMove(enemy);

        if (affordableMove == null)
            return false;

        foreach (MovesBase move in enemy.moves)
        {
            if (move == null || move.actionPointCost <= 0)
                continue;

            
            if (move.actionPointCost > battleManager.CurrentAP &&
                move.aiPriority > affordableMove.aiPriority)
            {
                
                float saveChance = Mathf.Clamp01(move.aiPriority / 10f);

                
                if (Random.value < saveChance)
                {
                    Debug.Log("Enemy decided to save AP for " + move.moveName);
                    return true;
                }
            }
        }

        return false;
    }
}
