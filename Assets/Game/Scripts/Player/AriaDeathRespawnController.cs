using System.Collections;
using UnityEngine;

/// <summary>
/// Handles player defeat, temporary input lock, checkpoint respawn and optional enemy reset.
/// Add this component to Aria's root.
/// </summary>
public sealed class AriaDeathRespawnController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private AriaHealth playerHealth;
    [SerializeField] private AriaPlayerMotor playerMotor;
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private AriaCombatController playerCombat;
    [SerializeField] private AriaTargetLockController playerTargetLock;

    [Header("Respawn")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private Transform fallbackSpawnPoint;
    [SerializeField, Min(0f)] private float respawnDelay = 1.5f;
    [SerializeField, Range(0.1f, 1f)] private float healthOnRespawn = 1f;
    [SerializeField, Range(0f, 1f)] private float energyOnRespawn = 0.5f;

    [Header("Optional enemies to reset")]
    [SerializeField] private IronstoneGuardianAI[] enemiesToReset;

    private bool respawnInProgress;

    private void Awake()
    {
        if (playerHealth == null) playerHealth = GetComponent<AriaHealth>();
        if (playerMotor == null) playerMotor = GetComponent<AriaPlayerMotor>();
        if (playerInput == null) playerInput = GetComponent<AriaPlayerInput>();
        if (playerCombat == null) playerCombat = GetComponent<AriaCombatController>();
        if (playerTargetLock == null) playerTargetLock = GetComponent<AriaTargetLockController>();
        if (saveService == null) saveService = FindFirstObjectByType<LocalSaveService>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.Defeated += HandlePlayerDefeated;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.Defeated -= HandlePlayerDefeated;
    }

    private void HandlePlayerDefeated()
    {
        if (respawnInProgress)
            return;

        respawnInProgress = true;
        if (playerMotor != null) playerMotor.enabled = false;
        if (playerInput != null) playerInput.SetInputEnabled(false);
        if (playerCombat != null) playerCombat.CancelCurrentAttack();
        // Do not carry an enemy lock or camera tracking state through player defeat.
        if (playerTargetLock != null) playerTargetLock.ClearTarget();
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        bool restored = saveService != null &&
                        saveService.RestoreCheckpointForRespawn(healthOnRespawn, energyOnRespawn);

        if (!restored)
            RestoreFallbackSpawn();

        if (playerMotor != null)
        {
            playerMotor.ResetMotionState();
            playerMotor.enabled = true;
        }

        if (playerInput != null)
        {
            playerInput.ClearAllInput();
            playerInput.SetInputEnabled(true);
        }

        if (enemiesToReset != null)
        {
            for (int i = 0; i < enemiesToReset.Length; i++)
            {
                IronstoneGuardianAI enemy = enemiesToReset[i];
                if (enemy == null) continue;

                EnemyWorldPersistence persistence = enemy.GetComponent<EnemyWorldPersistence>();
                if (persistence != null && persistence.IsPersistentlyDefeated)
                    continue;

                BossEncounterPersistence bossPersistence = enemy.GetComponent<BossEncounterPersistence>();
                if (bossPersistence != null)
                {
                    bossPersistence.ResetForPlayerRespawn();
                    continue;
                }

                EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                    enemyHealth.ResetForRespawn();

                enemy.ResetForRespawn();
            }
        }

        respawnInProgress = false;
    }

    private void RestoreFallbackSpawn()
    {
        if (fallbackSpawnPoint != null)
        {
            CharacterController controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            transform.SetPositionAndRotation(fallbackSpawnPoint.position, fallbackSpawnPoint.rotation);
            if (controller != null) controller.enabled = true;
        }

        if (playerHealth != null)
            playerHealth.SetHealthFromSave(playerHealth.MaxHealth * healthOnRespawn);

        AriaEnergy energy = GetComponent<AriaEnergy>();
        if (energy != null)
            energy.SetEnergyFromSave(energy.MaxEnergy * energyOnRespawn);
    }
}
