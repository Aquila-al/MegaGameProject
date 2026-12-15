using UnityEngine;
using UnityEngine.UI;
using Biobreach.Weapons;

namespace Biobreach.UI
{
    // Отображает только состояние боезапаса.
    [RequireComponent(typeof(Text))]
    public sealed class AmmoHUD : MonoBehaviour
    {
        [SerializeField] private WeaponController weapon;

        private Text label;
        private bool subscribed;

        public void Configure(WeaponController weaponController)
        {
            Unsubscribe();
            weapon = weaponController;
            Subscribe();
        }

        private void Awake()
        {
            label = GetComponent<Text>();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void Start()
        {
            if (weapon != null)
                Refresh(weapon.CurrentAmmo, weapon.MagazineSize, weapon.IsReloading);
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (!isActiveAndEnabled || weapon == null || subscribed)
                return;

            weapon.AmmoChanged += Refresh;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (weapon == null || !subscribed)
                return;

            weapon.AmmoChanged -= Refresh;
            subscribed = false;
        }

        private void Refresh(int current, int maximum, bool reloading)
        {
            if (label == null)
                return;

            label.text = reloading
                ? "RELOADING..."
                : string.Format("AMMO  {0:00} / {1:00}", current, maximum);
        }
    }
}
