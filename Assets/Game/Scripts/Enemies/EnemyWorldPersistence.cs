using UnityEngine;

/// <summary>
/// Persists a defeated enemy or boss through the schema-3 world-flag system.
/// Place this beside EnemyHealth on every enemy that must remain defeated.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyHealth))]
public sealed class EnemyWorldPersistence : MonoBehaviour
{
    [Header("Persistence")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private string defeatedFlagId = "level_01_echoing_ravine.enemy_01_defeated";

    private EnemyHealth enemyHealth;
    private bool isApplyingSavedState;

    public bool IsPersistentlyDefeated { get; private set; }

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();

        if (enemyHealth != null)
        {
            enemyHealth.Defeated -= HandleDefeated;
            enemyHealth.Defeated += HandleDefeated;
        }

        if (saveService != null)
        {
            saveService.WorldStateLoaded -= HandleWorldStateLoaded;
            saveService.WorldStateLoaded += HandleWorldStateLoaded;
        }
    }

    private void Start()
    {
        // Covers unusual scene execution orders where the save loaded before
        // this component subscribed to WorldStateLoaded.
        HandleWorldStateLoaded();
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.Defeated -= HandleDefeated;

        if (saveService != null)
            saveService.WorldStateLoaded -= HandleWorldStateLoaded;
    }

    private void HandleWorldStateLoaded()
    {
        if (saveService == null || string.IsNullOrWhiteSpace(defeatedFlagId))
            return;

        if (!saveService.GetWorldFlag(defeatedFlagId))
        {
            IsPersistentlyDefeated = false;
            return;
        }

        IsPersistentlyDefeated = true;
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyHealth == null)
            return;

        isApplyingSavedState = true;
        enemyHealth.ApplyPersistentDefeatFromSave();
        isApplyingSavedState = false;
    }

    private void HandleDefeated()
    {
        if (isApplyingSavedState || IsPersistentlyDefeated)
            return;

        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();

        if (saveService == null || string.IsNullOrWhiteSpace(defeatedFlagId))
        {
            Debug.LogWarning("EnemyWorldPersistence: Missing save service or defeated flag ID; this defeat is not persistent.", this);
            return;
        }

        if (saveService.SetWorldFlag(defeatedFlagId, true))
            IsPersistentlyDefeated = true;
        else
            Debug.LogWarning("EnemyWorldPersistence: Defeat could not be saved; this enemy may reset on respawn.", this);
    }
}
