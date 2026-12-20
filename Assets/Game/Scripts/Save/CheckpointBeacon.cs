using UnityEngine;

/// <summary>
/// Saves Aria when she enters a checkpoint trigger for the first time.
/// Place a child spawn-point transform where Aria should reappear.
/// </summary>
[RequireComponent(typeof(Collider))]
public sealed class CheckpointBeacon : MonoBehaviour
{
    [SerializeField] private string checkpointId = "ravine_start";
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private string playerTag = "Player";

    private bool activated;

    private void Reset()
    {
        Collider checkpointCollider = GetComponent<Collider>();
        checkpointCollider.isTrigger = true;
    }

    private void Awake()
    {
        if (spawnPoint == null)
            spawnPoint = transform;
        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated || !other.CompareTag(playerTag) || saveService == null)
            return;

        if (saveService.SaveCheckpoint(checkpointId, spawnPoint))
            activated = true;
    }
}
