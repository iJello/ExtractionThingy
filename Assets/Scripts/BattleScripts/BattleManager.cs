
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class BattleManager : MonoBehaviour
{
    public Creature player;
    public Creature opponent;
    

    public AudioSource audioSource;
    public AudioClip attackSound;


    public GameObject allyPlatform;
    public GameObject enemyPlatform;

   
    public List<Creature> playerCreaturePrefabs = new List<Creature>();

    public List<Creature> playerParty = new List<Creature>();

    
    public Transform enemySpawn;

    public Transform playerSpawnPoint;

    //Active Move buttons
    public MoveButton[] moveButtons;
    public GameObject actionButtons;
    public GameObject partyButtons;

    public Creature currentCreature;
    public Creature targetCreature;

    public int currentAP;
    private int currentBaseAP;

    private int playerBaseAP = 0;
    private int opponentBaseAP = 0;

    private int playerStoredAP = 0;
    private int opponentStoredAP = 0;

    private bool playerTurn = true;

    //added var for pointer
    public bool IsPlayerTurn => playerTurn;
    public int CurrentAP => currentAP;

    public EnemyAI enemyAI;
    //UI stuff
    public Slider playerHealthBar;
    public Slider enemyHealthBar;
    public GameObject PlayerTurnIndicator;
    public GameObject EnemyTurnIndicator;
    public TMP_Text apTurnText;

    private void Awake()
    {
            
    }
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        InitializePlayerParty();
        InitializeEnemyCreature();
        
        playerHealthBar = player.healthBar;
        PlayerTurnIndicator = player.turnIndicator;

        enemyHealthBar = opponent.healthBar;
        EnemyTurnIndicator = opponent.turnIndicator;

        currentCreature = player;
        targetCreature = opponent;


        StartTurn();
        HandleUI();
    }

    public void StartTurn()
    {
        if (playerTurn)
        {
            CheckDead();

            currentCreature = player;
            targetCreature = opponent;
            actionButtons.SetActive(true);
            UpdateMoveButtons();
            playerBaseAP = Mathf.Min(6, playerBaseAP + 1);
            currentBaseAP = playerBaseAP;
            currentAP = currentBaseAP + playerStoredAP;
            PlayerTurnIndicator.SetActive(true);
            EnemyTurnIndicator.SetActive(false);
            currentAP = playerBaseAP + playerStoredAP;


            playerStoredAP = 0;
            

            
            //DefendIconStuff
            player.defensePoints = 0;
            player.RemoveStatus(StatusType.Defend); 
            //Check Status
            CheckEarlyStatus();

        }
        else
        {
            currentCreature = opponent;
            targetCreature = player;
            actionButtons.SetActive(false);
            
            opponentBaseAP = Mathf.Min(6, opponentBaseAP + 1);
            currentBaseAP = opponentBaseAP;
            currentAP = currentBaseAP + opponentStoredAP;
            PlayerTurnIndicator.SetActive(false);
            EnemyTurnIndicator.SetActive(true);
            currentAP = opponentBaseAP + opponentStoredAP;
            opponentStoredAP = 0;

          
            //Defend stuff
            opponent.defensePoints = 0;
            opponent.RemoveStatus(StatusType.Defend);
            //CheckStatuses
            CheckEarlyStatus();
            
        }
        if (!playerTurn && enemyAI != null)
        {
            enemyAI.TakeTurn();
        }

        Debug.Log(currentCreature.name +
                  "'s turn. AP: " + currentAP);
    }

    //  ATTACK stuff
    public void Attack(MovesBase move)
    {
        Debug.Log(currentCreature.name);
        
        if (move == null || currentCreature == null ||
            targetCreature == null)
            return;

        if (!currentCreature.moves.Contains(move))
        {
            Debug.Log("This creature does not know that move.");
            return;
        }

        if (currentAP < move.actionPointCost)
        {
            Debug.Log("Not enough AP!");
            return;
        }

        currentAP -= move.actionPointCost;
        currentCreature.AttackAnim();
        move.Action(currentCreature, targetCreature);
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }

        Debug.Log("Remaining AP: " + currentAP);
        HandleUI();
        CheckDead();
    }

    //  DEFEND
    public void Defend(int points)
    {
        if (!CanSpend(points))
            return;

        currentAP -= points;
        currentCreature.defensePoints += points;

        // Add defend icon
        currentCreature.AddStatus(
            StatusType.Defend,
            currentCreature.defendIcon,
            2
        );

        Debug.Log(currentCreature.name +
                  " invested " + points +
                  " AP into defense.");

        HandleUI();
    }
    // HEAL
    public void Heal(int points)
    {
        if (!CanSpend(points))
            return;

        currentAP -= points;

        
        int healAmount = Mathf.CeilToInt(
            currentCreature.maxHealth * 0.05f * points
        );

        currentCreature.Heal(healAmount);

        Debug.Log(currentCreature.name +
                  " healed for " + healAmount + " HP.");
        HandleUI();
    }

    private bool CanSpend(int points)
    {
        if (points <= 0 || points > currentAP)
        {
            Debug.Log("Invalid AP amount.");
            return false;
        }

        return true;
    }

    public void EndTurn()
    {
        if (player == null || opponent == null)
            return;

        

        //Store
        if (playerTurn)
        {
            int pointsToStore = Mathf.Min(currentAP, 6 - playerStoredAP);
            playerStoredAP += pointsToStore;
        }
        else
        {
            int pointsToStore = Mathf.Min(currentAP, 6 - opponentStoredAP);
            opponentStoredAP += pointsToStore;
        }
        currentCreature.ApplyStatusEffects();
        currentCreature.TickStatuses();
        CheckDead();
        Debug.Log(currentCreature.name +
                  " stored remaining AP. Player stored: " +
                  playerStoredAP + ", Opponent stored: " +
                  opponentStoredAP);

        // Switch turns
        playerTurn = !playerTurn;

        Debug.Log("TurnSwitch");

        StartTurn();
        HandleUI();
    }
    public void HandleUI()
    {
        if (player != null && playerHealthBar != null)
        {
            playerHealthBar.maxValue = player.maxHealth;
            playerHealthBar.value = player.health;
        }

        if (opponent != null && enemyHealthBar != null)
        {
            enemyHealthBar.maxValue = opponent.maxHealth;
            enemyHealthBar.value = opponent.health;
        }
        if(playerTurn)
        {
            if (apTurnText != null)
            {
                apTurnText.text = currentAP.ToString() + " AP / " + currentBaseAP.ToString() + " AP";
            }
        }
        else
        {
            if (apTurnText != null)
            {
                apTurnText.text = currentAP.ToString() + " AP/ " + opponentBaseAP.ToString() + " AP" ;
            }
        }
        
    }
    public void CheckDead()
    {
        if (!opponent.IsAlive())
        {
            Debug.Log("Battle is over! You win!");

            actionButtons.SetActive(false);
            partyButtons.SetActive(false);
            SavePlayerParty();
            GameManager.instance.Win();
            return;
        }

        if (!player.IsAlive())
        {
            Debug.Log(player.name + " has fainted!");

            SwitchToNextAliveCreature();
        }
    }
    public void SwitchToNextAliveCreature()
    {
        Creature nextCreature = null;

        foreach (Creature creature in playerParty)
        {
            if (creature != null &&
                creature.IsAlive() &&
                creature != player)
            {
                nextCreature = creature;
                break;
            }
        }

        if (nextCreature == null)
        {
            actionButtons.SetActive(false);
            partyButtons.SetActive(false);

            GameManager.instance.Lose();
            return;
        }

        player.gameObject.SetActive(false);

        player = nextCreature;
        player.gameObject.SetActive(true);

        if (playerTurn)
        {
            currentCreature = player;
            targetCreature = opponent;

            UpdateMoveButtons();
        }
        else
        {
            currentCreature = opponent;
            targetCreature = player;
        }

        playerHealthBar = player.healthBar;
        PlayerTurnIndicator = player.turnIndicator;

        HandleUI();

 
    }
    public void UpdateMoveButtons()
    {

        foreach (MoveButton button in moveButtons)
        {
            button.ClearButton();
        }

        for (int i = 0; i < currentCreature.moves.Count; i++)
        {
            if (i >= moveButtons.Length)
                break;

            moveButtons[i].AssignMove(currentCreature.moves[i]);
        }
    }
    public void CheckEarlyStatus()
    {
        if(currentCreature.HasStatus(StatusType.Paralyze))
        {
            currentAP -= 2;
        }
        if(currentCreature.HasStatus(StatusType.FissureDebuff))
        {
            currentAP -= currentBaseAP / 2;
        }
        if(currentCreature.HasStatus(StatusType.StoneTossDebuff))
        {
            currentAP -= 1;
        }
        currentAP = Mathf.Max(0, currentAP);

    }
    public void SwapParty(Creature newCreature)
    {
        if (!playerTurn)
            return;

        if (newCreature == null || !playerParty.Contains(newCreature))
            return;

        if (newCreature == player)
            return;

        if (!newCreature.IsAlive())
        {
            Debug.Log("This creature has fainted!");
            return;
        }

        if (currentAP < 1)
        {
            Debug.Log("Not enough AP to swap!");
            return;
        }

        currentAP--;

        Creature oldCreature = player;

        oldCreature.gameObject.SetActive(false);

        player = newCreature;
        player.gameObject.SetActive(true);

        currentCreature = player;
        targetCreature = opponent;

        playerHealthBar = player.healthBar;
        PlayerTurnIndicator = player.turnIndicator;

        UpdateMoveButtons();
        HandleUI();

        Debug.Log("Switched to " + player.name);
    }
    public void SwapToCreature(int index)
    {
        if (index < 0 || index >= playerParty.Count)
            return;

        SwapParty(playerParty[index]);
    }
    public void CreatureSwapMenu()
    {
        actionButtons.SetActive(false);
        partyButtons.SetActive(true);
    }
    public void attackMenu()
    {
        actionButtons.SetActive(true);
        partyButtons.SetActive(false);
    }
    
    public void InitializeEnemyCreature()
    {

        Creature prefab = BattleSceneDataHolder.enemyCreature;
        Creature newCreature = Instantiate(prefab, enemySpawn.position, enemySpawn.rotation, enemyPlatform.transform);
        opponent = newCreature;
    }
    public void InitializePlayerParty()
    {
        playerParty.Clear();

        playerCreaturePrefabs = BattleSceneDataHolder.playerParty;

        if (playerCreaturePrefabs.Count == 0)
        {
            Debug.LogError("No creature prefabs assigned!");
            return;
        }

        for (int i = 0; i < playerCreaturePrefabs.Count; i++)
        {
            Creature prefab = playerCreaturePrefabs[i];

            if (prefab == null)
                continue;

            Creature newCreature = Instantiate(prefab, playerSpawnPoint.position, playerSpawnPoint.rotation, allyPlatform.transform);

            if (i < BattleSceneDataHolder.playerCreatureStates.Count)
            {
                BattleSceneDataHolder.playerCreatureStates[i].ApplyTo(newCreature);

                Debug.Log(newCreature.name + " data restored!");
            }

            playerParty.Add(newCreature);

            newCreature.gameObject.SetActive(false);
        }

        if (playerParty.Count > 0)
        {
            player = playerParty[0];

            player.gameObject.SetActive(true);

            Debug.Log("Starting creature: " + player.name);
            
        }
    }

    public void SavePlayerParty()
    {
        BattleSceneDataHolder.playerCreatureStates.Clear();

        foreach (Creature creature in playerParty)
        {
            if (creature == null)
                continue;

            CreatureSaveData data = new CreatureSaveData(creature);

            BattleSceneDataHolder.playerCreatureStates.Add(data);
        }

        Debug.Log("Player party saved!");
    }


}
