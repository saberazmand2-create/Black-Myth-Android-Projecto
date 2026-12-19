/// <summary>
/// Optional contract for damageable actors that can lose balance from hits.
/// </summary>
public interface IStaggerable
{
    void ApplyStagger(float amount);
}
