using System;
using System.Collections;
using UnityEngine;
using Biobreach.Player;

namespace Biobreach.Weapons
{
    // Управляет выстрелами, боезапасом и перезарядкой.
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
        private ShotTracer shotTracer;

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

            NotifyAmmoChanged();
        }

        private void Awake()
        {
            shotTracer = GetComponent<ShotTracer>();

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

            nextShotTime = Time.time +
                1f / Mathf.Max(0.1f, config.shotsPerSecond);

            CurrentAmmo--;
            NotifyAmmoChanged();

            Ray ray = playerCamera.ViewportPointToRay(
                new Vector3(0.5f, 0.5f, 0f));

            Vector3 endPoint = ray.origin + ray.direction * config.range;

            RaycastHit[] hits = Physics.RaycastAll(
                ray,
                config.range,
                hitMask,
                QueryTriggerInteraction.Ignore);

            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (playerRoot != null &&
                    (hit.transform == playerRoot ||
                     hit.transform.IsChildOf(playerRoot)))
                    continue;

                endPoint = hit.point;

                MonoBehaviour[] components =
                    hit.collider.GetComponentsInParent<MonoBehaviour>();

                foreach (MonoBehaviour component in components)
                {
                    if (component is IDamageable damageable)
                    {
                        damageable.TakeDamage(config.damage);
                        break;
                    }
                }

                // Луч останавливается на первом объекте перед игроком.
                break;
            }

            if (shotTracer != null)
            {
                Vector3 muzzlePosition =
                    playerCamera.transform.position +
                    playerCamera.transform.forward * 0.35f +
                    playerCamera.transform.right * 0.13f -
                    playerCamera.transform.up * 0.13f;

                shotTracer.Show(muzzlePosition, endPoint);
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
