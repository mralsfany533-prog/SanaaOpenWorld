using UnityEngine;
using UnityEngine.Events;

namespace SanaaOpenWorld.Core
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("المال (الرصيد النقدي)")]
        [SerializeField] private int startingCash = 5000;
        public int CurrentCash { get; private set; }

        [Header("الصحة والطاقة والدرع")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float maxArmor = 100f;

        [SerializeField] private float staminaDrainRate = 18f;
        [SerializeField] private float staminaRegenRate = 12f;

        public float CurrentHealth { get; private set; }
        public float CurrentStamina { get; private set; }
        public float CurrentArmor { get; private set; }

        [Header("أحداث تحديث الواجهة والحالة")]
        public UnityEvent<int> OnCashChanged;
        public UnityEvent<float, float> OnHealthChanged;
        public UnityEvent<float, float> OnStaminaChanged;
        public UnityEvent<float, float> OnArmorChanged;
        public UnityEvent OnPlayerDied;

        private void Awake()
        {
            CurrentCash = Mathf.Max(0, startingCash);
            CurrentHealth = maxHealth;
            CurrentStamina = maxStamina;
            CurrentArmor = 0f;
        }

        private void Start()
        {
            NotifyAllStats();
        }

        public void AddCash(int amount)
        {
            if (amount <= 0) return;
            CurrentCash += amount;
            OnCashChanged?.Invoke(CurrentCash);
        }

        public bool TrySpendCash(int amount)
        {
            if (amount <= 0) return true;
            if (CurrentCash < amount) return false;

            CurrentCash -= amount;
            OnCashChanged?.Invoke(CurrentCash);
            return true;
        }

        public void TakeDamage(float damage)
        {
            if (damage <= 0f || CurrentHealth <= 0f) return;

            float remainingDamage = damage;

            if (CurrentArmor > 0f)
            {
                float absorbed = Mathf.Min(CurrentArmor, remainingDamage);
                CurrentArmor -= absorbed;
                remainingDamage -= absorbed;
                OnArmorChanged?.Invoke(CurrentArmor, maxArmor);
            }

            if (remainingDamage > 0f)
            {
                CurrentHealth = Mathf.Clamp(CurrentHealth - remainingDamage, 0f, maxHealth);
                OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            }

            if (CurrentHealth <= 0f)
            {
                OnPlayerDied?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || CurrentHealth <= 0f) return;
            CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void RestoreStamina(float amount)
        {
            if (amount <= 0f) return;
            CurrentStamina = Mathf.Clamp(CurrentStamina + amount, 0f, maxStamina);
            OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
        }

        public void AddArmor(float amount)
        {
            if (amount <= 0f) return;
            CurrentArmor = Mathf.Clamp(CurrentArmor + amount, 0f, maxArmor);
            OnArmorChanged?.Invoke(CurrentArmor, maxArmor);
        }

        public void UpdateSprintStamina(bool isSprinting, float deltaTime)
        {
            float previousStamina = CurrentStamina;

            if (isSprinting && CurrentStamina > 0f)
            {
                CurrentStamina = Mathf.Clamp(CurrentStamina - staminaDrainRate * deltaTime, 0f, maxStamina);
            }
            else if (!isSprinting && CurrentStamina < maxStamina)
            {
                CurrentStamina = Mathf.Clamp(CurrentStamina + staminaRegenRate * deltaTime, 0f, maxStamina);
            }

            if (!Mathf.Approximately(previousStamina, CurrentStamina))
            {
                OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
            }
        }

        public void NotifyAllStats()
        {
            OnCashChanged?.Invoke(CurrentCash);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            OnStaminaChanged?.Invoke(CurrentStamina, maxStamina);
            OnArmorChanged?.Invoke(CurrentArmor, maxArmor);
        }
    }
}
