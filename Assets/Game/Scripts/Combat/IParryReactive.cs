using UnityEngine;

/// <summary>Optional response contract for actors that can be interrupted by a timed player parry.</summary>
public interface IParryReactive
{
    void OnParried(Transform parryingPlayer);
}
