using UnityEngine;
using UnityEngine.UI;
using Biobreach.Weapons;

namespace Biobreach.UI
{
    // Отображает текущее количество патронов.
    // Состояние читается напрямую, поэтому HUD не зависит от порядка подписки на событие.
    [RequireComponent(typeof(Text))]
    public sealed class AmmoHUD : MonoBehaviour
    {
        [SerializeField] private WeaponController weapon;

        private Text label;
        private string previousText;

        public void Configure(WeaponController weaponController)
        {
            weapon = weaponController;
            Refresh();
        }

        private void Awake()
        {
            label = GetComponent<Text>();
        }

        private void Start()
        {
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (label == null || weapon == null)
                return;

            string newText = weapon.IsReloading
                ? "RELOADING..."
                : string.Format(
                    "AMMO  {0:00} / {1:00}",
                    weapon.CurrentAmmo,
                    weapon.MagazineSize);

            if (newText == previousText)
                return;

            label.text = newText;
            previousText = newText;
        }
    }
}
