using System.Collections;
using UnityEngine;

namespace Biobreach.Weapons
{
    // Отвечает только за кратковременное отображение траектории выстрела.
    [RequireComponent(typeof(LineRenderer))]
    public sealed class ShotTracer : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float visibleTime = 0.075f;

        private LineRenderer line;
        private Coroutine hideRoutine;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            ConfigureLine();
        }

        public void Configure(LineRenderer lineRenderer)
        {
            line = lineRenderer;
            ConfigureLine();
        }

        private void ConfigureLine()
        {
            if (line == null)
                line = GetComponent<LineRenderer>();

            if (line == null)
                return;

            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = 0.025f;
            line.endWidth = 0.008f;
            line.numCapVertices = 4;
            line.startColor = new Color(0.25f, 0.95f, 1f, 1f);
            line.endColor = new Color(0.25f, 0.95f, 1f, 0.15f);
            line.enabled = false;
        }

        public void Show(Vector3 start, Vector3 end)
        {
            if (line == null)
                return;

            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.enabled = true;

            if (hideRoutine != null)
                StopCoroutine(hideRoutine);

            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(visibleTime);

            if (line != null)
                line.enabled = false;

            hideRoutine = null;
        }

        private void OnDisable()
        {
            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
                hideRoutine = null;
            }

            if (line != null)
                line.enabled = false;
        }
    }
}
