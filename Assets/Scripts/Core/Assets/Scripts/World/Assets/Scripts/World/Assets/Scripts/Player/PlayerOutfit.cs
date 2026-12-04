using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SanaaOpenWorld.Player
{
    public enum OutfitCategory
    {
        YemeniTraditional,
        GulfStyle,
        Casual
    }

    [Serializable]
    public class OutfitPreset
    {
        public string outfitId = "yemeni_classic";
        public string outfitNameAr = "الزي اليمني التقليدي";
        public OutfitCategory category = OutfitCategory.YemeniTraditional;
        public int priceCash = 0;
        public bool unlockedByDefault = true;
        public GameObject outfitVisualRoot;
    }

    public class PlayerOutfit : MonoBehaviour
    {
        [Header("أطقم الملابس المتاحة للشخصية")]
        [SerializeField] private List<OutfitPreset> outfits = new List<OutfitPreset>();

        [Header("الإعدادات والحفظ")]
        [SerializeField] private string saveKey = "SanaaOpenWorld_EquippedOutfit";
        [SerializeField] private bool saveSelectionLocally = true;

        [Header("أحداث تغيير الزي")]
        public UnityEvent<OutfitPreset> OnOutfitChanged;

        private readonly HashSet<string> unlockedOutfitIds = new HashSet<string>();
        private OutfitPreset currentOutfit;

        public OutfitPreset CurrentOutfit => currentOutfit;

        private void Awake()
        {
            InitializeUnlockedOutfits();
        }

        private void Start()
        {
            string savedId = saveSelectionLocally ? PlayerPrefs.GetString(saveKey, string.Empty) : string.Empty;

            if (!string.IsNullOrEmpty(savedId) && TryEquipOutfitById(savedId, false))
            {
                return;
            }

            if (outfits.Count > 0)
            {
                EquipOutfit(outfits[0], false);
            }
        }

        private void InitializeUnlockedOutfits()
        {
            unlockedOutfitIds.Clear();

            for (int i = 0; i < outfits.Count; i++)
            {
                OutfitPreset preset = outfits[i];
                if (preset == null || string.IsNullOrEmpty(preset.outfitId)) continue;

                if (preset.unlockedByDefault)
                {
                    unlockedOutfitIds.Add(preset.outfitId);
                }

                if (preset.outfitVisualRoot != null)
                {
                    preset.outfitVisualRoot.SetActive(false);
                }
            }
        }

        public bool IsOutfitUnlocked(string outfitId)
        {
            return !string.IsNullOrEmpty(outfitId) && unlockedOutfitIds.Contains(outfitId);
        }

        public void UnlockOutfit(string outfitId)
        {
            if (string.IsNullOrEmpty(outfitId)) return;
            unlockedOutfitIds.Add(outfitId);
        }

        public bool TryEquipOutfitById(string outfitId, bool save = true)
        {
            if (string.IsNullOrEmpty(outfitId)) return false;

            for (int i = 0; i < outfits.Count; i++)
            {
                OutfitPreset preset = outfits[i];
                if (preset != null && preset.outfitId == outfitId)
                {
                    return EquipOutfit(preset, save);
                }
            }

            return false;
        }

        public bool EquipOutfit(OutfitPreset targetOutfit, bool save = true)
        {
            if (targetOutfit == null) return false;

            if (!targetOutfit.unlockedByDefault && !IsOutfitUnlocked(targetOutfit.outfitId))
            {
                return false;
            }

            for (int i = 0; i < outfits.Count; i++)
            {
                OutfitPreset preset = outfits[i];
                if (preset != null && preset.outfitVisualRoot != null)
                {
                    preset.outfitVisualRoot.SetActive(preset == targetOutfit);
                }
            }

            currentOutfit = targetOutfit;

            if (save && saveSelectionLocally && !string.IsNullOrEmpty(targetOutfit.outfitId))
            {
                PlayerPrefs.SetString(saveKey, targetOutfit.outfitId);
                PlayerPrefs.Save();
            }

            OnOutfitChanged?.Invoke(currentOutfit);
            return true;
        }
    }
}
