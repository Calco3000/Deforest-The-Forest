using System;
using UnityEngine;
using UnityEngine.Events;
using DeforestTheForest.Audio;
using DeforestTheForest.Core;

namespace DeforestTheForest.EconomyAndUpgrades
{
    [RequireComponent(typeof(Collider))]
    public class SellZone : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private UpgradeManager upgradeManager;

        [Header("Behavior")]
        [Tooltip("If false, logs must be dropped inside the SellZone before selling so walking through does not snatch held items.")]
        [SerializeField] private bool sellHeldItems = false;

        [Header("Feedback")]
        [SerializeField] private AudioEventChannel audioChannel;
        [SerializeField] private AudioCueDefinition sellCue;
        [SerializeField] private GameObject sellVfxPrefab;
        [SerializeField] private Transform feedbackSpawnPoint;
        [SerializeField] private float vfxLifetime = 2f;

        [Header("Events")]
        [SerializeField] private UnityEvent<double> onItemSoldValue;

        public event Action<string, double, Vector3> OnItemSold;

        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            TrySellCollider(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TrySellCollider(other);
        }

        private void TrySellCollider(Collider other)
        {
            if (economyManager == null)
            {
                return;
            }

            ISellable sellable = other.GetComponentInParent<ISellable>();
            if (sellable == null || !sellable.CanBeSold)
            {
                return;
            }

            if (!sellHeldItems)
            {
                IHoldable holdable = other.GetComponentInParent<IHoldable>();
                if (holdable != null && holdable.IsHeld)
                {
                    return;
                }
            }

            float valueMultiplier = upgradeManager != null
                ? upgradeManager.CurrentStats.LogValueMultiplier
                : 1f;

            double earned = sellable.GetSaleValue(valueMultiplier);
            string itemName = sellable.DisplayName;
            Vector3 feedbackPos = feedbackSpawnPoint != null
                ? feedbackSpawnPoint.position
                : other.bounds.center + Vector3.up * 0.5f;

            sellable.OnSold();

            if (earned > 0d)
            {
                economyManager.AddMoney(earned, itemName, feedbackPos);
            }

            if (sellVfxPrefab != null)
            {
                GameObject vfx = Instantiate(sellVfxPrefab, feedbackPos, Quaternion.identity);
                Destroy(vfx, vfxLifetime);
            }

            if (audioChannel != null && sellCue != null)
            {
                audioChannel.RaisePlayAtPoint(sellCue, feedbackPos);
            }

            onItemSoldValue?.Invoke(earned);
            OnItemSold?.Invoke(itemName, earned, feedbackPos);
        }
    }
}
