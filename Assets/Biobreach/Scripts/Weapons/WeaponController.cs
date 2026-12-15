using System;
using System.Collections;
using UnityEngine;
using Biobreach.Player;

namespace Biobreach.Weapons
{
    // Отвечает за выстрелы, боезапас и перезарядку одного оружия.
    public sealed class WeaponController : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private WeaponConfig config;
        [SerializeField] private LayerMask hitMask = ~0;

        public int CurrentAmmo { get; private set; }
        public int MagazineSize => config != null ? config.magazineSize : 0;
        public bool IsReloading { get; private set; }
        public event Action<int, int, bool> AmmoChanged;

        private float nextShotTime;
        private Coroutine reloadRoutine;
        private Transform playerRoot;

        public void Configure(
            PlayerInputReader inputReader,
            Camera cameraToUse,
            WeaponConfig weaponConfig,
            Transform ownerRoot)
        {
            input = inputReader;
            playerCamera = cameraToUse;
            config = weaponConfig;
            playerRoot = ownerRoot;

            if (config != null)
                CurrentAmmo = config.magazineSize;
        }

        private void Awake()
        {
            if (playerRoot == null)
                playerRoot = transform.root;

            if (config != null && CurrentAmmo <= 0)
                CurrentAmmo = config.magazineSize;
        }

        private void Start()
        {
            NotifyAmmoChanged();
        }

        private void Update()
        {
            if (input == null || config == null || playerCamera == null || IsReloading)
                return;

            if (input.ReloadPressed)
            {
                TryReload();
                return;
            }

            if (input.FireHeld)
                TryFire();
        }

        private void TryFire()
        {
            if (CurrentAmmo <= 0 || Time.time < nextShotTime)
                return;

            float rate = Mathf.Max(0.1f, config.shotsPerSecond);
            nextShotTime = Time.time + 1f / rate;
            CurrentAmmo--;
            NotifyAmmoChanged();

            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit[] hits = Physics.RaycastAll(
                ray, config.range, hitMask, QueryTriggerInteraction.Ignore);

            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (playerRoot != null &&
                    (hit.transform == playerRoot || hit.transform.IsChildOf(playerRoot)))
                    continue;

                MonoBehaviour[] behaviours =
                    hit.collider.GetComponentsInParent<MonoBehaviour>();

                foreach (MonoBehaviour behaviour in behaviours)
                {
                    if (behaviour is IDamageable damageable)
                    {
                        damageable.TakeDamage(config.damage);
                        break;
                    }
                }

                // Один выстрел воздействует только на первый объект на линии огня.
                break;
            }
        }

        private void TryReload()
        {
            if (IsReloading || CurrentAmmo >= config.magazineSize)
                return;

            reloadRoutine = StartCoroutine(Reload());
        }

        private IEnumerator Reload()
        {
            IsReloading = true;
            NotifyAmmoChanged();

            yield return new WaitForSeconds(config.reloadDuration);

            CurrentAmmo = config.magazineSize;
            IsReloading = false;
            reloadRoutine = null;
            NotifyAmmoChanged();
        }

        private void NotifyAmmoChanged()
        {
            if (config != null)
                AmmoChanged?.Invoke(CurrentAmmo, config.magazineSize, IsReloading);
        }

        private void OnDisable()
        {
            if (reloadRoutine != null)
            {
                StopCoroutine(reloadRoutine);
                reloadRoutine = null;
                IsReloading = false;
            }
        }
    }
}
