/// <summary>
/// Contract for receiving gameplay damage. Implement on enemy health components.
/// </summary>
public interface IDamageable
{
    void ReceiveDamage(float amount);
}
