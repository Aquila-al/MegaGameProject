using UnityEngine;

namespace Biobreach.Weapons
{
    // Простая мишень для проверки попаданий и урона.
    public sealed class TargetDummy : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float health = 60f;
        private float currentHealth;

        private void Awake()
        {
            currentHealth = health;
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f || currentHealth <= 0f)
                return;

            currentHealth = Mathf.Max(0f, currentHealth - amount);

            if (currentHealth <= 0f)
                gameObject.SetActive(false);
        }
    }
}
