using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DeforestTheForest.Core;
using DeforestTheForest.EconomyAndUpgrades;

namespace DeforestTheForest.UI
{
    public class CampShopRowUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private Image iconImage;
        [SerializeField] private Button buyButton;

        private ShopOfferDefinition _offer;
        private CampShop _shop;

        private void OnDestroy()
        {
            if (buyButton != null)
            {
                buyButton.onClick.RemoveListener(HandleBuyClicked);
            }
        }

        public void Bind(ShopOfferDefinition offer, CampShop shop)
        {
            _offer = offer;
            _shop = shop;

            if (titleText != null)
            {
                titleText.text = offer != null ? offer.DisplayName : string.Empty;
            }

            if (descriptionText != null)
            {
                descriptionText.text = offer != null ? offer.Description : string.Empty;
            }

            if (iconImage != null)
            {
                bool hasIcon = offer != null && offer.Icon != null;
                iconImage.enabled = hasIcon;
                if (hasIcon)
                {
                    iconImage.sprite = offer.Icon;
                }
            }

            if (buyButton != null)
            {
                buyButton.onClick.RemoveListener(HandleBuyClicked);
                buyButton.onClick.AddListener(HandleBuyClicked);
            }

            Refresh();
        }

        public void Refresh()
        {
            if (_offer == null || _shop == null)
            {
                return;
            }

            bool soldOut = _shop.IsSoldOut(_offer);
            int owned = _shop.GetOwnedCount(_offer);

            if (statusText != null)
            {
                if (soldOut)
                {
                    statusText.text = _offer.OfferKind == ShopOfferKind.Tool ? "Owned" : "Owned";
                }
                else if (_offer.MaxPurchases > 1)
                {
                    statusText.text = $"Owned {owned}/{_offer.MaxPurchases}";
                }
                else
                {
                    statusText.text = _offer.OfferKind == ShopOfferKind.Vehicle ? "Transport" : "Tool";
                }
            }

            if (costText != null)
            {
                costText.text = soldOut ? "OWNED" : NumberFormatter.FormatCurrency(_shop.GetNextCost(_offer));
            }

            if (buyButton != null)
            {
                buyButton.interactable = _shop.CanPurchase(_offer);
            }
        }

        private void HandleBuyClicked()
        {
            if (_shop != null && _offer != null)
            {
                _shop.TryPurchase(_offer);
            }
        }
    }
}
