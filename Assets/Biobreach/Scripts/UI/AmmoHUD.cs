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
        private float nextSearch;

        public void Configure(WeaponController weaponController)
        {
            weapon = weaponController;
            Refresh();
        }

        private void Awake()
        {
            label = GetComponent<Text>();
            ResolveWeapon();
        }

        private void Start()
        {
            Refresh();
        }

        private void Update()
        {
            if (weapon == null && Time.unscaledTime >= nextSearch) ResolveWeapon();
            Refresh();
        }

        private void ResolveWeapon()
        {
            if (weapon != null) return;
            nextSearch = Time.unscaledTime + 1f;
            weapon = GetComponentInParent<WeaponController>();
            if (weapon == null)
            {
                var player = GetComponentInParent<Biobreach.Player.PlayerMovement>();
                if (player != null) weapon = player.GetComponentInChildren<WeaponController>();
            }
            if (weapon == null)
            {
                var players = FindObjectsOfType<Biobreach.Player.PlayerMovement>();
                if (players.Length == 1) weapon = players[0].GetComponentInChildren<WeaponController>();
            }
        }

        private void Refresh()
        {
            if (label == null) label = GetComponent<Text>();
            if (label == null) return;
            if (weapon == null)
            {
                label.text = "AMMO  -- / --";
                previousText = null;
                return;
            }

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
