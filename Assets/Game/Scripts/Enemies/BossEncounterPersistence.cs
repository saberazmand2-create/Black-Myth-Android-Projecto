using UnityEngine;

/// <summary>
/// Saves and restores a boss's health, poise and phase while an encounter is unfinished.
/// Attach to the same GameObject as EnemyHealth, BossPoiseController and BossPhaseController.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(BossPoiseController))]
[RequireComponent(typeof(BossPhaseController))]
public sealed class BossEncounterPersistence : MonoBehaviour
{
    [Header("Persistence")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private string encounterId = "level_01_echoing_ravine.guardian_encounter";

    private EnemyHealth enemyHealth;
    private BossPoiseController bossPoise;
    private BossPhaseController bossPhases;
    private IronstoneGuardianAI bossAI;
    private bool isApplyingSnapshot;

    private void Awake()
    {
        CacheComponents();
    }

    private void CacheComponents()
    {
        if (enemyHealth == null) enemyHealth = GetComponent<EnemyHealth>();
        if (bossPoise == null) bossPoise = GetComponent<BossPoiseController>();
        if (bossPhases == null) bossPhases = GetComponent<BossPhaseController>();
        if (bossAI == null) bossAI = GetComponent<IronstoneGuardianAI>();
    }

    private void OnEnable()
    {
        CacheComponents();
        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();

        if (enemyHealth != null)
        {
            enemyHealth.HealthChanged -= HandleHealthChanged;
            enemyHealth.Defeated -= HandleDefeated;
            enemyHealth.HealthChanged += HandleHealthChanged;
            enemyHealth.Defeated += HandleDefeated;
        }

        if (bossPoise != null)
        {
            bossPoise.PoiseChanged -= HandlePoiseChanged;
            bossPoise.PoiseBroken -= HandlePoiseStateChanged;
            bossPoise.PoiseRecovered -= HandlePoiseStateChanged;
            bossPoise.PoiseChanged += HandlePoiseChanged;
            bossPoise.PoiseBroken += HandlePoiseStateChanged;
            bossPoise.PoiseRecovered += HandlePoiseStateChanged;
        }

        if (bossPhases != null)
        {
            bossPhases.PhaseChanged -= HandlePhaseChanged;
            bossPhases.PhaseChanged += HandlePhaseChanged;
        }

        if (saveService != null)
        {
            saveService.WorldStateLoaded -= HandleWorldStateLoaded;
            saveService.WorldStateLoaded += HandleWorldStateLoaded;
        }
    }

    private void Start()
    {
        HandleWorldStateLoaded();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            SaveSnapshot();
    }

    private void OnApplicationQuit()
    {
        SaveSnapshot();
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.HealthChanged -= HandleHealthChanged;
            enemyHealth.Defeated -= HandleDefeated;
        }

        if (bossPoise != null)
        {
            bossPoise.PoiseChanged -= HandlePoiseChanged;
            bossPoise.PoiseBroken -= HandlePoiseStateChanged;
            bossPoise.PoiseRecovered -= HandlePoiseStateChanged;
        }

        if (bossPhases != null)
            bossPhases.PhaseChanged -= HandlePhaseChanged;

        if (saveService != null)
            saveService.WorldStateLoaded -= HandleWorldStateLoaded;
    }

    private void HandleWorldStateLoaded()
    {
        if (saveService == null || enemyHealth == null || enemyHealth.IsDefeated)
            return;

        BossEncounterEntry snapshot;
        if (saveService.TryGetBossEncounter(encounterId, out snapshot))
            ApplySnapshot(snapshot);
    }

    private void HandleHealthChanged(float currentHealth, float maximumHealth)
    {
        if (!isApplyingSnapshot && !enemyHealth.IsDefeated)
            SaveSnapshot();
    }

    private void HandlePoiseChanged(float currentPoise, float maximumPoise)
    {
        if (!isApplyingSnapshot && enemyHealth != null && !enemyHealth.IsDefeated)
            SaveSnapshot();
    }

    private void HandlePoiseStateChanged()
    {
        if (!isApplyingSnapshot && enemyHealth != null && !enemyHealth.IsDefeated)
            SaveSnapshot();
    }

    private void HandlePhaseChanged(int previousPhase, int nextPhase)
    {
        if (!isApplyingSnapshot && enemyHealth != null && !enemyHealth.IsDefeated)
            SaveSnapshot();
    }

    private void HandleDefeated()
    {
        // The persistent defeat flag owns the terminal defeated state.
        // Do not write a resumable snapshot with zero health.
    }

    private void SaveSnapshot()
    {
        if (saveService == null || enemyHealth == null || enemyHealth.IsDefeated ||
            bossPoise == null || bossPhases == null || string.IsNullOrWhiteSpace(encounterId))
            return;

        if (!saveService.SaveBossEncounter(encounterId, enemyHealth.CurrentHealth,
            bossPoise.CurrentPoise, bossPhases.CurrentPhase, bossPoise.IsBroken))
        {
            Debug.LogWarning("BossEncounterPersistence: Encounter progress could not be saved.", this);
        }
    }

    private void ApplySnapshot(BossEncounterEntry snapshot)
    {
        if (snapshot == null || enemyHealth == null || enemyHealth.IsDefeated)
            return;

        isApplyingSnapshot = true;
        enemyHealth.RestoreHealthFromEncounterSave(snapshot.health);
        bossPoise.RestoreState(snapshot.poise, snapshot.poiseBroken);
        bossPhases.RestorePhase(snapshot.phase);
        isApplyingSnapshot = false;
    }

    /// <summary>
    /// Resets the boss object for player respawn, then reapplies its saved encounter state.
    /// Suppresses intermediate full-health events so they cannot overwrite the saved snapshot.
    /// </summary>
    public void ResetForPlayerRespawn()
    {
        CacheComponents();
        isApplyingSnapshot = true;

        if (enemyHealth != null)
            enemyHealth.ResetForRespawn();

        if (bossAI != null)
            bossAI.ResetForRespawn();

        isApplyingSnapshot = false;
        HandleWorldStateLoaded();
    }
}
