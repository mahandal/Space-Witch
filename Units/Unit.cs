using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Units, for battles.
// For explore mode, see Explorer.cs
public partial class Unit : MonoBehaviour
{
    [Header("Meta")]
    // Whether this unit is good or evil.
    public bool good = true;

    // Which direction this unit is facing.
    public int direction = 1;

    // How far this unit is willing to go.
    //  1 : Aggressive - Fights till the end.
    //  0 : Adventurous - Avoids enemy territory.
    // -1 : Friendly - Stays within yer territory.
    public int aggression = 0;
    
    // This unit's name.
    public string myName;

    // This unit's mana cost.
    public int manaCost;

    // This unit's deploy time.
    public float deployTime;

    // This unit's card type.
    // Types:
    // - Unit
    // - Structure
    // - Spell
    // - Item
    public string cardType = "Unit";

    // This unit's role.
    public string role;

    // This unit's level.
    public int level = 1;

    // A list of items this unit has equipped, picked up, and/or consumed.
    public List<string> equipped = new List<string>();

    [Header("MVP Stats")]
    // How long this unit has been alive.
    public float timeAlive = 0f;

    // How much mana this unit has gathered.
    public int manaGathered = 0;

    // How much damage this unit has dealt.
    public float damageDealt = 0f;

    // How many foes this unit has slain.
    public int kills = 0;

    // How many tiles this unit has walked through.
    public int tilesTraveled = 0;


    [Header("Core Stats")]
    // The maximum amount of health this unit can have.
    public float maxHealth = 10f;

    // The current amount of health this unit has.
    public float currentHealth = 10f;

    // How much damage this unit does per attack.
    public float damage = 5f;

    // How much damage this unit negates per incoming attack.
    public float armor = 0f;

    // How fast this unit moves.
    // (In tiles per second?)
    public float speed = 3f;

    // How many tiles away this unit can attack.
    public float range = 1f;

    // How many tiles away this unit can see.
    public float vision = 3f;

    [Header("BAT (calculated)")]
    // How many seconds it takes for this unit to attack.
    // Note: Descriptive, not prescriptive! Meaning, you don't get to set it here and have that matter.
    // It is calculated using the animation times of the unit's sprite.
    // To modify attack speed we would need to modify animation speed which gets wonky so for now at least we just don't!
    public float attackTime = -1f;

    [Header("Keywords")]
    // Keywords
    public List<string> keywords = new List<string>();

    [Header("Spells")]
    // List of known spells.
    public List<string> spellbook = new List<string>();

    // Timer tracking how long until we can cast another spell.
    public float spellCooldown = 0f;

    [Header("Production")]
    // For units that produce other units periodically.

    // Which unit to spawn.
    public string producedUnit = "";

    // How many seconds to wait before spawning again.
    public float timePerSpawn = 6f;

    // The timer tracking time between spawns.
    public float spawnTimer = 0f;

    [Header("Farm")]
    // For farms which generate mana periodically.

    // How many seconds to wait before generating mana again.
    public float farmTime = -1;

    // The timer tracking time between generating mana.
    public float farmTimer = 0f;

    [Header("State")]
    // This unit's current state.
    // States:
    // =  0: Deploying
    // =  1: Moving
    // =  2: Attacking
    // =  3: Stunned
    // =  4: Going home
    // = -1: Dying
    public int state = 0;

    // How many more seconds this until has until it finishes deploying.
    public float deployTimer = 1f;

    // How many more seconds until our stun ends.
    public float stunTimer = 0f;

    // This unit's current target.
    public Unit target;

    // Which tile this unit is currently in.
    public Tile currentTile;

    // What lane this unit is in.
    public int laneIndex = 0;

    [Header("Machinery")]
    // Show our full deployment, rather than hiding for the first half of it.
    public bool showFullDeployment = false;

    // Hurt damage flash timer.
    // How many seconds until this returns to normal color.
    public float hurtTimer = 0f;

    // This unit's vision circle.
    public SpriteMask visionCircle;

    // This unit's attack range circle.
    public SpriteRenderer attackCircle;

    // The Animator component for this unit's animations.
    public Animator animator;

    // The sprite renderer for this unit.
    public SpriteRenderer spriteRenderer;

    // The line renderer to display this unit's attacks.
    // (For lasers.)
    public LineRenderer attackLine;

    // Audio source to play this unit's movement sounds.
    public AudioSource movementAudioSource;

    // + Initialization

    // Initialize.
    public void Initialize()
    {
        // Get animator.
        animator = GetComponent<Animator>();

        // Get sprite renderer.
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Get rigid body.
        rb = GetComponent<Rigidbody2D>();

        // In explore mode, set rigid body to dynamic.
        // In battle mode, set rigid body to kinematic.
        if (rb != null)
        {
            if (GM.I != null && GM.I.gameObject.activeSelf)
                rb.bodyType = RigidbodyType2D.Dynamic;
            else
                rb.bodyType = RigidbodyType2D.Kinematic;
        }
            

        // Get collider.
        collider = GetComponent<BoxCollider2D>();

        // Get attack time.
        attackTime = CalculateAttackTime();

        // Add audio source.
        movementAudioSource = DJ.I.CreateMovementAudioSource(this);
    }

    // Calculate this unit's attack time.
    // Averages time per attack for units with multiple attacks.
    // Counts total time, including backswing, not time to first attack.
    // Who hits first is another question entirely!
    private float CalculateAttackTime()
    {
        // + Get base name.
        string baseName = GetBaseName();

        // + Find unit's attacks.
        // Get this unit's animation clips.
        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;

        // Look at each clip.
        foreach (AnimationClip clip in clips)
        {
            // Check if this is our attack animation.
            // Note: All unit attack animations must be strictly named, because of this line here!
            string attackAnimationName = baseName.Replace(" ", "") + "Attack";
            if (clip.name == attackAnimationName)
            {
                // Count how many attacks we have.
                int attackCount = 0;

                // Look through each function call in this animation clip.
                foreach (AnimationEvent evt in clip.events)
                {
                    // Make sure it is an attack, then count it!
                    if (evt.functionName == "Attack")
                        attackCount++;
                }

                // Avoid dividing by zero.
                if (attackCount == 0)
                {
                    Debug.LogWarning("Failed to find attack time for: " + myName);
                    return -1f;
                }

                // Return this unit's attack time.
                return clip.length / attackCount;
            }
        }

        // Debug.LogWarning("Failed to find attack time for: " + myName);
        return -1f;
    }

    // Awaken!
    void Awake()
    {
        // Set vision circle size.
        SetVision(vision);

        // Hide vision, until deployment finishes.
        visionCircle.gameObject.SetActive(false);
    }

    // Start er up!
    void Start()
    {
        // + Explore
        if (GM.I.gameObject.activeSelf)
        {
            // Deploy timer is set to 0.1f for units in explore mode.
            if (this == GM.I.player || deployTimer <= 0.1f)
            {
                // All real units come through here.
                InitializeExplorer();
            }
            else
            {
                // Starting units re-deploy from here.

                // Add difficulty to level.
                if (good && MainMenu.I.difficulty < 0)
                    level -= MainMenu.I.difficulty;
                if (!good && MainMenu.I.difficulty > 0)
                    level += MainMenu.I.difficulty;

                // Deploy.
                Unit u = GM.I.SpawnUnit(myName, transform.position, level, 0.1f);

                // Copy over alignment.
                u.good = good;

                // Deactivate this unit.
                gameObject.SetActive(false);
            }
        }

        // + Battle
        if (DM.I.gameObject.activeSelf)
        {
            // Starting units are deployed here.
            if (currentTile == null && role != "Base" && myName != "Violet Flower")
            {
                // Get tile.
                Tile tile = GetCurrentTile();

                // Add difficulty to level.
                if (good && MainMenu.I.difficulty < 0)
                    level -= MainMenu.I.difficulty;
                if (!good && MainMenu.I.difficulty > 0)
                    level += MainMenu.I.difficulty;

                // Deploy to tile.
                GetLeader().SpawnUnit(myName, tile, level, deployTime);

                // Deactivate this unit.
                gameObject.SetActive(false);
            } else {
                // Register with DM.
                RegisterWithDM();
            }
        }
    }

    // Get base name.
    // Parse myName to ignore 'Level X' at the beginning for higher level units.
    public string GetBaseName()
    {
        // Split name into parts.
        string[] parts = myName.Split(' ', 3);

        // Check if the card name has a level.
        if (parts[0] == "Level")
            return parts[2];
        else
            return myName;
    }

    // Get level.
    // Parse myName to find if it starts with 'Level X' and if so to return X.
    // If no level is found, return 1.
    public int GetLevel()
    {
        // Split name into parts.
        string[] parts = myName.Split(' ', 3);

        // Check if the card name has a level.
        if (parts[0] == "Level")
            return int.Parse(parts[1]);
        else
            return 1;
    }

    // Register with DM.
    // Units, structures, and summons register with DM when played in battle mode.
    public void RegisterWithDM()
    {
        // Check card type.
        if (cardType == "Unit" || cardType == "Structure" || role == "Summon")
        {
            if (good)
            {
                // Good units.
                DM.I.goodUnits[laneIndex].Add(this);
            }
            else
            {
                // Evil units.
                DM.I.evilUnits[laneIndex].Add(this);
            }
        }
    }

    // Set our vision stat and update our vision circle size accordingly.
    public void SetVision(float newVision)
    {
        // Update vision.
        vision = newVision;

        // Set vision circle size.
        // Vision circles are children of the unit they're attached to so they scale with them, which has to be accounted for.
        // Also we scale by 2 for some reason?
        float visionScale = 1 / transform.localScale.x;
        visionScale *= vision * 2;
        visionCircle.transform.localScale = new Vector3(visionScale, visionScale, visionScale);
    }

    // Set our range stat and update our attack range circle size accordingly.
    public void SetRange(float newRange)
    {
        // Update range.
        range = newRange;

        // Set attack range circle size.
        float attackScale = 1 / transform.localScale.x;
        attackScale *= range * 2;
        attackCircle.transform.localScale = new Vector3(attackScale, attackScale, attackScale);
    }

    // + Spawning
    // Spawn a new unit at this unit's position.
    // Note: Unit in this case refers to the class, possibly spawning structures, items, or spells as well as units.
    public void SpawnUnit(string unitName)
    {
        if (GM.I.gameObject.activeSelf)
            GM.I.SpawnUnit(unitName, transform.position); // In explore mode, GM spawns units.
        else
            GetLeader().SpawnUnit(unitName, currentTile); // In battle mode, leaders spawn units.
    }

    // + Upkeep
    void FixedUpdate()
    {
        // Wait for battle.
        if (MenuManager.I.currentMenu == "Pre-Battle Intro") return;

        // Deploying.
        if (state == 0 && deployTimer > 0f)
        {
            // Count down deploy timer.
            deployTimer -= Time.fixedDeltaTime;

            // Get percent deployed.
            float percentDeployed = 1f - (deployTimer / deployTime);

            // Set opacity, once halfway done.
            // (Some things always show, e.g. Violet Flowers).
            if (percentDeployed >= 0.5f || showFullDeployment)
                Utility.SetOpacity(spriteRenderer, percentDeployed);

            // Set color.
            spriteRenderer.color = new Color(percentDeployed / 3f, percentDeployed, percentDeployed / 2f);

            // Set health.
            currentHealth = maxHealth * percentDeployed;

            // Done?
            if (deployTimer <= 0f)
                FinishDeploying();

            // Return.
            return;
        }

        // Count time alive.
        timeAlive += Time.fixedDeltaTime;

        // OnTick
        OnTick();

        // Dying.
        if (currentHealth <= 0)
            state = -1;
        
        if (state == -1)
            return;

        // Going home?
        if (state == 4)
        {
            // Move.
            transform.position += Vector3.right * direction * speed * SpeedModifiers() * Time.fixedDeltaTime;

            // Off screen?
            if (transform.position.x < -7f || transform.position.x > DM.I.gridWidth + 7f)
                Death();

            // Return.
            return;
        }

        // Hurt?
        if (hurtTimer > 0)
        {
            // Decrement.
            hurtTimer -= Time.fixedDeltaTime;

            // Done?
            if (hurtTimer <= 0)
            {
                // Reset color.
                spriteRenderer.color = Color.white;

                // Cleanly set hurt timer to 0.
                hurtTimer = 0f;
            }
        }
        

        // Spells.
        if (cardType == "Spell")
        {
            state = 1;
            animator.SetInteger("State", state);
            return;
        }

        // Items.
        if (cardType == "Item")
        {
            // Look for someone to pick us up.
            Item();

            // Return.
            return;
        }

        // Stunned?
        if (state == 3)
        {
            // Decrement stun timer.
            stunTimer -= Time.fixedDeltaTime;

            // Dwarves resist stuns.
            if (keywords.Contains("Dwarf"))
                stunTimer -= Time.fixedDeltaTime;

            // Done?
            if (stunTimer <= 0f)
                Unstun();
            
            return;
        }

        // + Explorers branch here.
        if (GM.I.gameObject.activeSelf)
        {
            // Delegate to ExploreUpdate.
            ExploreUpdate();

            // Return to avoid battle behavior.
            return;
        }

        // + Battle units continue here.
        // Look for an enemy unit, and target them if we can.
        LookForEnemy();

        // If an enemy unit is found, attack.
        // Otherwise, move on.
        if (target != null)
            state = 2;
        else
            state = 1;

        // Animations.
        animator.SetInteger("State", state);

        // Movement audio
        if (state == 1 && !movementAudioSource.isPlaying)
            movementAudioSource.Play();
        else if (state != 1 && movementAudioSource.isPlaying)
            movementAudioSource.Stop();

        // Hover
        if (this == InputBattle.I.hoveredUnit)
            Utility.SetOpacity(spriteRenderer, 0.5f);
        else
            Utility.SetOpacity(spriteRenderer, 1f);

        // Production
        if (timePerSpawn > 0)
        {
            // Decrement spawn timer.
            spawnTimer -= Time.fixedDeltaTime;

            // Check if it is time to spawn again.
            if (spawnTimer <= 0f)
            {
                // Produce a unit!
                Unit myBaby = GetLeader().SpawnUnit(producedUnit, currentTile, level, 0.1f);

                // Reset spawn timer.
                spawnTimer = timePerSpawn;
            }
        }

        // Farm
        if (farmTime > 0)
        {
            // Decrement farm timer.
            farmTimer -= Time.fixedDeltaTime;

            // Check if it is time to generate mana.
            if (farmTimer <= 0f)
            {
                // Gain mana.
                GetLeader().GenerateMana(1, this);

                // Reset farm timer.
                farmTimer = farmTime;
            }
        }

        // Structures return here to avoid movement.
        if (cardType == "Structure")
            return;

        // - Movement
        if (state == 1)
        {
            // Move
            transform.position += Vector3.right * direction * speed * SpeedModifiers() * Time.fixedDeltaTime;

            // Update current tile.
            GetCurrentTile();

            // + Aggression
            // Friendly
            if (aggression < 0)
                Civilian();

            // Adventurous
            if (aggression == 0)
                Adventurer();

            // Aggressive:
            // March on!
        }
    }

    // Adventurers turn around when entering enemy territory.
    private void Adventurer()
    {
        if (good)
        {
            // + Good
            // Check if ye've entered enemy territory.
            if (direction == 1 && currentTile.claim < 0)
                SetDirection(-1);

            // Check if ye've reached yer base.
            if (direction == -1 && state != 4 && currentTile.structure != null &&
                currentTile.structure.good == good && currentTile.structure.role == "Base")
                GoHome();
                // SetDirection(1);
        }
        else
        {
            // + Evil
            // Check if ye've entered enemy territory.
            if (direction == -1 && currentTile.claim > 0)
                SetDirection(1);

            // Check if ye've reached yer base.
            if (direction == 1 && state != 4 && currentTile.structure != null && 
                currentTile.structure.good == good && currentTile.structure.role == "Base")
                GoHome();
                // SetDirection(-1);
        }
    }

    // Civilians go home after returning to base.
    private void GoHome()
    {
        // Set state.
        state = 4;

        // Leader gains mana.
        // GetLeader().GatherMana(manaCost, this);

        // Leader gains power.
        GetLeader().GainPower(manaCost, this);
    }

    // Civilians turn around when leaving their territory.
    private void Civilian()
    {
        if (good)
        {
            // + Good
            // Check if ye've left yer territory.
            if (direction == 1 && currentTile.claim < 1)
                SetDirection(-1);

            // Check if ye've reached yer base.
            if (direction == -1 && state != 4 && currentTile.structure != null &&
                currentTile.structure.good == good && currentTile.structure.role == "Base")
                GoHome();
                // SetDirection(1);
        }
        else
        {
            // + Evil
            // Check if ye've left yer territory.
            if (direction == -1 && currentTile.claim > -1)
                SetDirection(1);

            // Check if ye've reached yer base.
            if (direction == 1 && state != 4 && currentTile.structure != null &&
                currentTile.structure.good == good && currentTile.structure.role == "Base")
                GoHome();
                // SetDirection(-1);
        }
    }

    // Return this unit's current tile.
    public Tile GetCurrentTile()
    {
        // Get the closest tile's position in grid.
        int tileX = Mathf.Clamp(Mathf.FloorToInt(transform.position.x), 0, DM.I.gridWidth - 1);
        laneIndex = Mathf.Clamp(Mathf.RoundToInt(transform.position.y), 0, DM.I.gridHeight - 1);

        // Set sprite sorting order.
        spriteRenderer.sortingOrder = 600 - Mathf.RoundToInt(transform.position.y * 100f);

        // Get tile.
        Tile tile = DM.I.grid[tileX, laneIndex];

        // Check if tile is new.
        if (tile != currentTile)
        {
            // Increment tiles traveled.
            tilesTraveled++;

            // Set current tile.
            currentTile = tile;
        }

        // Return.
        return tile;
    }

    // Return this unit's leader.
    public Leader GetLeader()
    {
        if (good)
            return DM.I.goodLeader;
        else
            return DM.I.evilLeader;
    }

    // Return the enemy leader.
    public Leader GetEnemyLeader()
    {
        if (good)
            return DM.I.evilLeader;
        else
            return DM.I.goodLeader;
    }


    // + Stunned
    // Stun.
    public void Stun(float duration)
    {
        // Set state.
        state = 3;

        // Set stun time.
        stunTimer = duration;

        // Freeze animations.
        animator.speed = 0f;
        animator.SetInteger("State", 0);
    }

    // Unstun.
    public void Unstun()
    {
        // Set state.
        state = 1;

        // Resume animations.
        animator.speed = 1f;
        animator.SetInteger("State", state);
    }

    // + Direction
    public void SetDirection(int newDirection)
    {
        // Set direction.
        direction = newDirection;

        // Rotate to face direction.
        if (newDirection == 1)
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
        else
            transform.eulerAngles = new Vector3(0, 180f, 0);
    }

    // + Vision

    // Look for an enemy unit to attack.
    // Targets the enemy unit, if a valid one is found.
    public void LookForEnemy()
    {
        // Civilians don't attack!
        if (keywords.Contains("Civilian")) return;
        
        // Reset target if target is dying.
        if (target != null && target.state < 1)
            target = null;

        // Reset target if target has joined our side.
        if (target != null && target.good == good)
            target = null;

        // Reset target if target is out of range.
        if (target != null)
        {
            // Find distance between us and our target.
            float distance = Mathf.Abs(target.transform.position.x - transform.position.x);

            // Units (but not structures) gain a buffer to hit units running away from them.
            float effectiveRange = range;
            if (cardType == "Unit")
                effectiveRange *= 1.3f;

            // Reset target if they are out of our range.
            if (distance > effectiveRange)
                target = null;
        }
            

        // Get list of enemy units.
        List<Unit> enemyUnits = DM.I.GetEnemiesInLane(this);

        // Look through each enemy unit.
        foreach (Unit enemy in enemyUnits)
        {
            // Ignore deploying and dying units.
            if (enemy.state <= 0) continue;

            // Ignore spells and items.
            if (enemy.cardType == "Spell" || enemy.cardType == "Item") continue;

            // Only aggressive units attack structures.
            if (cardType == "Unit" && enemy.cardType == "Structure" && aggression < 1) continue;

            // Ignore units behind us.
            if (direction == 1 && transform.position.x > enemy.transform.position.x)
                continue;
            if (direction == -1 && transform.position.x < enemy.transform.position.x)
                continue;
            
            // Check if they are within our range.
            float distance = Mathf.Abs(enemy.transform.position.x - transform.position.x);
            if (distance <= range)
            {
                // If we have no target, set this enemy as our new target.
                if (target == null)
                {
                    target = enemy;
                } else {
                    // If this enemy is closer than our current target, set it as our new target.
                    float distanceToTarget = Mathf.Abs(target.transform.position.x - transform.position.x);
                    if (distance < distanceToTarget)
                        target = enemy;
                }
            }
        }
    }

    // Are we visible to the enemy?
    // Look through every enemy unit and compare its vision with its distance.
    public bool IsVisible()
    {
        // Get list of all enemy units.
        List<Unit> enemyUnits = DM.I.GetAllEnemies(this);

        // Iterate through each enemy.
        foreach(Unit enemy in enemyUnits)
        {
            // Get distance.
            float distance = Vector3.Distance(enemy.transform.position, transform.position);

            // Compare distance with enemy's vision.
            if (distance <= enemy.vision)
                return true;
        }

        // No enemy unit could see us, return false.
        return false;
    }

    // + Items

    // Look for a nearby unit to pick us up.
    // (of either side!)
    public void Item()
    {
        // + Look for a nearby unit.
        // Get all colliders within 0.5f of our position.
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.5f);

        // Look through each collider.
        foreach (Collider2D hit in hits)
        {
            // Get the unit attached to the collider.
            Unit unit = hit.GetComponent<Unit>();

            // Ignore non-units.
            if (unit == null) continue;

            // Ignore deploying and dead units.
            if (unit.state < 1) continue;

            // Ignore structures and items.
            if (unit.cardType == "Structure" || unit.cardType == "Item") continue;

            // We got someone to pick us up!
            unit.PickUp(this);
        }
    }

    // Pick up an item.
    public void PickUp(Unit item)
    {
        // Flight
        if (FlightManager.I.gameObject.activeSelf)
        {
            // Gain stardust.
            SaveData.I.stardust += item.manaCost;

            // Feedback.
            GlobalUI.I.CreatePopup("Stardust", item.transform.position);

            // Equip.
            equipped.Add(item.myName);
        }
        // Treasure
        else if (item.role == "Treasure")
        {
            // Gain mana.
            GetLeader().GatherMana(item.manaCost, item);

            // Gain power.
            GetLeader().GainPower(item.manaCost, item);

            // Count flowers.
            manaGathered += item.manaCost;
        }
        else
        {
            // Get a bit bigger.
            // transform.localScale *= 1f + (0.01f * item.manaCost);

            // Add to list of equipped items.
            equipped.Add(item.myName);
        }

        // + Food poisoning
        if (item.role == "Food")
        {
            if (good != item.good)
            {
                // TBD: Figure out why food poisons yer own dudes sometimes!
                // Debug.Log(item.myName + " is poisoning " + myName + " item.good: " + item.good + ". unit.good: " + good);
                keywords.Add("Poisoned");
            }

            // Roll a d100.
            int d100 = Random.Range(1, 101);

            // Ogres turn into Giants!
            if (d100 == 100 && GetBaseName() == "Ogre")
                LoadUnit("Giant");

            // Ogrites turn into Ogres!
            if (d100 >= 50 && GetBaseName() == "Ogrite")
            {
                // Grow into an ogre!
                LoadUnit("Ogre");

                // Reset direction.
                if (good) SetDirection(1);
                if (!good) SetDirection(-1);
            }
        }

        // + Gain stats.

        // Meta
        manaCost += item.manaCost;

        // Health.
        maxHealth += item.maxHealth;
        GainHealth(item.currentHealth);

        // Damage.
        damage += item.damage;

        // Armor.
        armor += item.armor;

        // Vision.
        if (item.vision > 0f)
            SetVision(vision + item.vision);

        // Range?
        // range += item.range;

        // Speed.
        speed += item.speed;

        // Keywords.
        foreach(string keyword in item.keywords)
        {
            keywords.Add(keyword);
        }

        // Clean up item object.
        item.BeginDying();
    }

    // - Combat
    // Attack our target!
    public void Attack()
    {
        // In explore mode, player stops attacking after each attack.
        if (GM.I.gameObject.activeSelf && this == GM.I.player)
        {
            // Unless we're dying!
            if (state == -1) return;

            // Set state to idle.
            state = 0;
            animator.SetInteger("State", state);
        }

        // Fail if we have no target.
        if (target == null) return;

        // Check if target is in range.
        float distance = Mathf.Abs(target.transform.position.x - transform.position.x);

        // Fail if target has moved far enough out of our range.
        if (distance > (range * 1.5f)) return;

        // Attack is going through!

        // Play sound effect.
        DJ.I.PlayAttackSound(this);

        // Handle keywords and other attack triggers.
        OnAttack();

        // Check we're still alive and well.
        if (currentHealth <= 0 || target == null) return;

        // Deal damage to our target.
        target.LoseHealth(damage, this);
    }

    // Get a list of all enemy units near the target.
    // Used for cleave and similar effects.
    // Note: Does NOT include the target!
    public List<Unit> GetEnemiesNear(Unit target, float radius = 0.5f)
    {
        // Initialize a new list of units.
        List<Unit> nearbyEnemies = new List<Unit>();

        // Get all colliders within radius of the target.
        Collider2D[] hits = Physics2D.OverlapCircleAll(target.transform.position, radius, Constance.I.unitLayer);

        // Look through each collider.
        foreach (Collider2D hit in hits)
        {
            // Get the unit attached to the collider.
            Unit unit = hit.GetComponent<Unit>();

            // Ignore non-units.
            if (unit == null) continue;

            // Ignore allies.
            if (unit.good == good) continue;

            // Ignore the target.
            if (unit == target) continue;

            // Ignore deploying and dead units.
            if (unit.state < 1) continue;

            // Ignore spells and items.
            if (unit.cardType == "Spell" || unit.cardType == "Item") continue;

            // Add to list.
            nearbyEnemies.Add(unit);
        }

        // Return list.
        return nearbyEnemies;
    }

    // Gain health.
    public void GainHealth(float healthGained, Unit source = null)
    {
        // On heal.
        healthGained = OnHeal(healthGained, source);

        // Vital(?)
        if (GetLeader().vitalUnits.Contains(this))
        {
            GetLeader().GainHealth(healthGained);
            return;
        }

        // Gain health.
        currentHealth += healthGained;

        // Cap at max.
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    // Lose health.
    public void LoseHealth(float healthLost, Unit source = null, bool ignoreArmor = false, bool damageFlash = true)
    {
        // Treasure can't be killed.
        if (role == "Treasure") return;

        // Dodging.
        if (isDodging) return;

        // Explore mode: Aggro units that attack us. (Unless we're dying.)
        if (GM.I.gameObject.activeSelf && state != -1 && source != null)
            target = source;

        // Flash red when hurt.
        if (damageFlash)
        {
            // Set color.
            spriteRenderer.color = Color.red;

            // Set timer.
            hurtTimer = 0.1f;
        }
            
        // Armor
        if (!ignoreArmor)
        {
            // Reduce incoming damage by armor.
            healthLost -= armor;
            
            // Minimum of 1.
            if (healthLost < 1)
                healthLost = 1;
        }

        // Other modifiers.
        healthLost *= DamageReceivedModifiers();

        // Keywords
        if (source != null)
            healthLost = source.OnDealDamage(this, healthLost);
        healthLost = OnReceiveDamage(source, healthLost);

        // Vital units
        if (keywords.Contains("Vital"))
        {
            // Leader loses health.
            if (good)
                DM.I.goodLeader.LoseHealth(healthLost, source);
            else
                DM.I.evilLeader.LoseHealth(healthLost, source);

            // Return.
            return;
        }

        // Lose health.
        currentHealth -= healthLost;

        // Death.
        if (currentHealth <= 0 && state != -1)
        {
            // Set our killer as our target, for vengeance death effects and stat tracking.
            target = source;

            // Track stats.
            if (source != null)
                source.kills++;

            // Begin dying.
            BeginDying();

            // Our killer moves on.
            if (source != null && source.target == this)
                source.target = null;
        }
    }

    // Begin dying.
    public void BeginDying()
    {
        // Sound effect.
        DJ.I.PlayDeathSound(this);

        // Track stats.
        if (cardType != "Item")
            GetLeader().losses++;

        if (target != null && target.good != good)
            GetEnemyLeader().kills++;

        // Unstun, if we were stunned.
        if (state == 3)
            Unstun();
        
        // Charming
        if (target != null && target != this && target.keywords.Contains("Charming"))
        {
            // Charm.
            ChangeSides(true);

            // Return.
            return;
        }

        // Set state.
        state = -1;
        animator.SetInteger("State", state);
    }

    // Death.
    public void Death()
    {
        // Explore mode:
        if (GM.I.gameObject.activeSelf)
        {
            // Player death.
            if (this == GM.I.player)
            {
                // Lose half yer stardust.
                SaveData.I.stardust /= 2;
                    
                // Re-deploy.
                GM.I.Deploy(this);

                // Return.
                return;
            } else {
                // Evil units have bounties on their heads, rewarding credits for killing them.
                // if (!good)
                    // MenuManager.I.saveData.credits += creditCost;

                // Disable unit.
                gameObject.SetActive(false);

                // Return.
                return;
            }
        }
            
            
        // Bases.
        if (role == "Base")
        {
            // Reset to deploying.
            ReDeploy();

            // Avoid destroying bases.
            return;
        }

        // Structures.
        if (cardType == "Structure" && currentTile != null && currentTile.structure == this)
        {
            // Clear tile's structure.
            currentTile.structure = null;
            
            // Lose claim of tiles.
            GetLeader().LoseClaim(currentTile);
        }

        // On death triggers.
        OnDeath();

        // Remove from DM's list of units.
        if (good)
            DM.I.goodUnits[laneIndex].Remove(this);
        else
            DM.I.evilUnits[laneIndex].Remove(this);

        // If an item, remove from leader's list of items.
        if (cardType == "Item")
        {
            // Treasure is neutral(?)
            if (role == "Treasure")
                DM.I.flowers.Remove(this);
            else
                GetLeader().items.Remove(this);
        }

        

        // Check if we're an mvp candidate.
        GetLeader().MVP(this);

        // Clean up.
        // Units are added to graveyard and deactivated.
        // Everything else is destroyed here.
        if (cardType == "Unit")
        {
            // Add to graveyard.
            if (good)
                DM.I.goodGraveyard.Add(this);
            else
                DM.I.evilGraveyard.Add(this);

            // Deactivate game object.
            gameObject.SetActive(false);
        } else {
            // Destroy.
            Destroy(gameObject);
        }
    }

    // + Deployment

    // Finish deploying.
    private void FinishDeploying()
    {
        // Sound effect!
        DJ.I.PlayDeployedSound(this);

        // Set state.
        state = 1;

        // Set health cleanly to max health.
        currentHealth = maxHealth;

        // Items can go above max health.
        if (cardType == "Item")
        {
            // Set health from progenitor.
            Unit p = Progenitors.I.GetProgenitor(myName);
            if (p != null)
                currentHealth = p.currentHealth;

            // Get leader modifier.
            float leaderModifier = 1f;
            if (GetLeader().homeStar.myName == "Bedegraine" || GetLeader().homeStar.myName == "Logres")
                leaderModifier = 1.3f;
            if (GetLeader().homeStar.myName == "Gorr")
                leaderModifier = 0.7f;

            // Multiply current health.
            currentHealth *= Utility.LevelScalar(level) * leaderModifier;
        }

        // Set color.
        spriteRenderer.color = Color.white;

        // Enable vision for good.
        if (good)
            visionCircle.gameObject.SetActive(true);

        // Stop here in explore mode.
        if (!DM.I.gameObject.activeSelf) return;

        // Structures.
        if (cardType == "Structure")
        {
            // Claim tiles.
            GetLeader().ClaimTiles(currentTile, 2);

            // Structure on structure?
            if (currentTile.structure != null && currentTile.structure != this)
            {
                // Heal current structure.
                currentTile.structure.GainHealth(currentHealth);

                // Level up?
                if (currentTile.structure.GetBaseName() == GetBaseName())
                    currentTile.structure.LevelUp(level);

                // Crumble.
                BeginDying();
            } else {
                // Assign structure?
                currentTile.structure = this;
            }
        }
    }

    // Redeploy
    public void ReDeploy()
    {
        // Reset deploy timer.
        deployTimer = deployTime;

        // Set state.
        state = 0;

        // Remove vision.
        visionCircle.gameObject.SetActive(false);
    }

    // + Levels
    // Level up a given number of times.
    public void LevelUp(int numberOfLevels)
    {
        for (int i = 0; i < numberOfLevels; i++)
        {
            LevelUp();
        }
    }

    // Gain a level!
    // UNITS:
    // - Bulwarks gain health.
    // - Hunters gain damage.
    // - Scouts gain vision.
    // - Mages gain range.
    // STRUCTURES:
    // - Walls gain health.
    // - Turrets gain damage.
    // - Farms farm faster.
    // - Production produces faster.
    // ITEMS:
    // - Equipment and traps gain damage.
    // - Food gain health.
    // SPELLS:
    // - Hexes gain damage.
    // - Curses and blessings gain range.
    // - Summons gain health.
    public void LevelUp()
    {
        // Gain a level.
        level++;

        // Set name.
        myName = "Level " + level + " " + GetBaseName();

        // Increase size by 2%.
        // transform.localScale *= 1.02f;

        // Bulwarks, walls, food, and summons gain health.
        if (role == "Bulwark" || role == "Wall" || role == "Food" || role == "Summon")
        {
            maxHealth *= Utility.LevelScalar();
            currentHealth *= Utility.LevelScalar();
        }

        // Hunters, turrets, equipment, traps, and hexes gain damage.
        if (role == "Hunter" || role == "Turret" || role == "Equipment" || role == "Trap" || role == "Hex")
            damage *= Utility.LevelScalar();

        // Scouts gain vision.
        if (role == "Scout")
            vision *= Utility.LevelScalar();

        // Mages, blessings and curses gain range.
        if (role == "Mage" || role == "Blessing" || role == "Curse")
            range *= Utility.LevelScalar();

        // Production - Increase production speed.
        if (role == "Production")
            timePerSpawn /= Utility.LevelScalar();

        // Farm - Increase farm speed.
        if (role == "Farm")
            farmTime /= Utility.LevelScalar();
    }

    // Level to the given level.
    public void LevelTo(int targetLevel)
    {
        while (level < targetLevel)
        {
            LevelUp();
        }
    }


    // + Magic
    // Cast a spell.
    // Called from a spell's cast animation.
    public void CastSpell()
    {
        // Avoid repeat casting(?).
        if (cardType != "Spell") return;

        // Cast this spell.
        Spell.Cast(this);
    }

    // Change sides.
    public void ChangeSides(bool fullHeal = false)
    {
        // Full heal!
        if (fullHeal)
            currentHealth = maxHealth;

        // + Explore
        if (GM.I.gameObject.activeSelf)
        {
            // Assumed to be the player charming enemies.
            // (for now at least!)

            // Add to player's squad.
            GM.I.player.AddToSquad(this);

            // Add card to deck.
            SaveData.I.campaignSave.decklist.Add(myName);
        }

        // + Battle
        if (DM.I.gameObject.activeSelf)
        {
            // Good to evil?
            if (good)
            {
                // Reset target.
                target = null;

                // Set bool.
                good = false;

                // Set direction.
                SetDirection(-1);

                // Hide vision.
                visionCircle.gameObject.SetActive(false);

                // Remove from DM's list of good units.
                DM.I.goodUnits[laneIndex].Remove(this);

                // Add to DM's list of evil units.
                DM.I.evilUnits[laneIndex].Add(this);
            } else {
                // Evil to good?

                // Reset target.
                target = null;

                // Set bool.
                good = true;

                // Set direction.
                SetDirection(1);

                // Reveal vision.
                visionCircle.gameObject.SetActive(true);

                // Remove from DM's list of evil units.
                DM.I.evilUnits[laneIndex].Remove(this);

                // Add to DM's list of good units.
                DM.I.goodUnits[laneIndex].Add(this);
            }

            // Structure?
            if (cardType == "Structure")
                GetLeader().ClaimTilesInRow(laneIndex);
        }
            
    }
}
