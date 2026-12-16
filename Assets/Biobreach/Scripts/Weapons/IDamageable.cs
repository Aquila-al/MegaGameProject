namespace Biobreach.Weapons
{
    // Контракт для объектов, которые могут получать урон от оружия.
    public interface IDamageable
    {
        void TakeDamage(float amount);
    }
}
