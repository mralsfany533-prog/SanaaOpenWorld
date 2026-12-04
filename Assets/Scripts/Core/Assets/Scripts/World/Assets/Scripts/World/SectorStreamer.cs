using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SanaaOpenWorld.World
{
    public class SectorStreamer : MonoBehaviour
    {
        [Header("الهدف الذي تتبع حوله القطاعات (اللاعب أو السيارة)")]
        [SerializeField] private Transform focusTarget;

        [Header("إعدادات التحديث للجوال")]
        [SerializeField] private float updateInterval = 0.35f;
        [SerializeField] private float unloadBuffer = 60f;
        [SerializeField] private bool autoFindSectorsInScene = true;

        [Header("قائمة القطاعات المسجلة يدوياً (اختياري)")]
        [SerializeField] private List<StreetSector> sectors = new List<StreetSector>();

        [Header("أحداث تغيير الشارع أو القطاع الحالي")]
        public UnityEvent<string> OnCurrentStreetChanged;

        private float timer;
        private string currentStreetName = string.Empty;

        public string CurrentStreetName => currentStreetName;

        private void Awake()
        {
            if (autoFindSectorsInScene)
            {
                RefreshSectorsList();
            }
        }

        public void SetFocusTarget(Transform newTarget)
        {
            focusTarget = newTarget;
        }

        public void RefreshSectorsList()
        {
            sectors.Clear();
            sectors.AddRange(FindObjectsOfType<StreetSector>(true));
        }

        private void Update()
        {
            if (focusTarget == null) return;

            timer += Time.deltaTime;
            if (timer >= updateInterval)
            {
                timer = 0f;
                UpdateSectorsAroundTarget();
            }
        }

        public void UpdateSectorsAroundTarget()
        {
            if (focusTarget == null || sectors.Count == 0) return;

            Vector3 targetPos = focusTarget.position;
            StreetSector nearestSector = null;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < sectors.Count; i++)
            {
                StreetSector sector = sectors[i];
                if (sector == null) continue;

                float dist = sector.DistanceTo(targetPos);

                if (dist < nearestDistance)
                {
                    nearestDistance = dist;
                    nearestSector = sector;
                }

                float activeThreshold = sector.IsLoaded
                    ? sector.LoadRadius + unloadBuffer
                    : sector.LoadRadius;

                bool shouldBeLoaded = dist <= activeThreshold;
                sector.SetSectorLoaded(shouldBeLoaded);
            }

            if (nearestSector != null && nearestSector.StreetOrAreaNameAr != currentStreetName)
            {
                currentStreetName = nearestSector.StreetOrAreaNameAr;
                OnCurrentStreetChanged?.Invoke(currentStreetName);
            }
        }
    }
}
