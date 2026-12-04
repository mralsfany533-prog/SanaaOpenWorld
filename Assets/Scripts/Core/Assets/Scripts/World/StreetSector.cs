using UnityEngine;

namespace SanaaOpenWorld.World
{
    public enum SectorDistrictType
    {
        OldSanaa,
        MainArterialStreet,
        CommercialAndResidential,
        OutskirtsAndHighlands
    }

    public class StreetSector : MonoBehaviour
    {
        [Header("معلومات الشارع أو القطاع")]
        [SerializeField] private string sectorId = "sec_cairo";
        [SerializeField] private string streetOrAreaNameAr = "شارع القاهرة";
        [SerializeField] private SectorDistrictType districtType = SectorDistrictType.CommercialAndResidential;

        [Header("إعدادات التحميل والعرض للجوال")]
        [SerializeField] private GameObject sectorContentRoot;
        [SerializeField] private float loadRadius = 260f;
        [SerializeField] private bool startsLoaded = true;

        public string SectorId => sectorId;
        public string StreetOrAreaNameAr => streetOrAreaNameAr;
        public SectorDistrictType DistrictType => districtType;
        public float LoadRadius => loadRadius;
        public bool IsLoaded { get; private set; }

        private void Awake()
        {
            if (sectorContentRoot == null)
            {
                sectorContentRoot = gameObject;
            }

            SetSectorLoaded(startsLoaded);
        }

        public void SetSectorLoaded(bool shouldLoad)
        {
            IsLoaded = shouldLoad;
            if (sectorContentRoot != null && sectorContentRoot.activeSelf != shouldLoad)
            {
                sectorContentRoot.SetActive(shouldLoad);
            }
        }

        public float DistanceTo(Vector3 worldPosition)
        {
            return Vector3.Distance(transform.position, worldPosition);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.15f, 0.75f, 0.45f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, loadRadius);
        }
    }
}
