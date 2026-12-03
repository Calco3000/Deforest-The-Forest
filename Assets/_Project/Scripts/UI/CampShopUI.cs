using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DeforestTheForest.Core;
using DeforestTheForest.EconomyAndUpgrades;
using DeforestTheForest.Player;

namespace DeforestTheForest.UI
{
    /// <summary>
    /// Camp shop panel opened from the world-space <see cref="CampShop"/> terminal ([E]).
    /// Mirrors UpgradeMenuUI patterns: locks look/move, lists buy rows, formats costs with NumberFormatter.
    /// </summary>
    public class CampShopUI : MonoBehaviour, ICampShopUi
    {
        [Header("Gameplay References")]
        [SerializeField] private CampShop campShop;
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private FirstPersonController playerController;

        [Header("UI References")]
        [SerializeField] private GameObject menuRoot;
        [SerializeField] private Transform rowsContainer;
        [SerializeField] private CampShopRowUI rowPrefab;
        [SerializeField] private TMP_Text balanceText;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private Button closeButton;
        [SerializeField] private RainforestIntro rainforestIntro;

        [Header("Input")]
        [SerializeField] private bool closeOnEscape = true;

        private readonly List<CampShopRowUI> _spawnedRows = new List<CampShopRowUI>();
        private bool _isOpen;
        private CampShop _activeShop;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseMenu);
            }

            _activeShop = campShop;
        }

        private void OnEnable()
        {
            if (economyManager != null)
            {
                economyManager.OnMoneyChanged += HandleMoneyChanged;
            }

            BindShopEvents(_activeShop);
        }

        private void OnDisable()
        {
            if (economyManager != null)
            {
                economyManager.OnMoneyChanged -= HandleMoneyChanged;
            }

            UnbindShopEvents(_activeShop);
        }

        private void OnDestroy()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseMenu);
            }
        }

        private void Start()
        {
            if (_activeShop != null)
            {
                BuildRows(_activeShop);
            }

            SetMenuOpen(false);
        }

        private bool GameplayLive => rainforestIntro == null || rainforestIntro.HandoffComplete;

        private void Update()
        {
            if (!GameplayLive || !_isOpen)
            {
                return;
            }

            if (closeOnEscape && GameInput.GetKeyDown(KeyCode.Escape))
            {
                CloseMenu();
            }
        }

        public void OpenFromShop(CampShop shop)
        {
            if (shop == null || !GameplayLive)
            {
                return;
            }

            if (!ReferenceEquals(_activeShop, shop))
            {
                UnbindShopEvents(_activeShop);
                _activeShop = shop;
                campShop = shop;
                BindShopEvents(_activeShop);
                BuildRows(_activeShop);
            }

            SetMenuOpen(true);
        }

        public void OpenMenu()
        {
            if (_activeShop == null)
            {
                _activeShop = campShop;
            }

            OpenFromShop(_activeShop);
        }

        public void CloseMenu()
        {
            SetMenuOpen(false);
        }

        public void SetMenuOpen(bool open)
        {
            if (open && !GameplayLive)
            {
                return;
            }

            bool wasOpen = _isOpen;
            _isOpen = open;

            if (menuRoot != null)
            {
                menuRoot.SetActive(_isOpen);
            }

            if (playerController != null)
            {
                playerController.SetInputLocked(_isOpen || !GameplayLive);
            }

            if (_isOpen)
            {
                if (titleText != null)
                {
                    titleText.text = "Camp Shop";
                }

                RefreshAll();
            }
            else if (wasOpen)
            {
                _activeShop?.NotifyClosed();
            }
        }

        private void BindShopEvents(CampShop shop)
        {
            if (shop != null)
            {
                shop.OnOfferPurchased += HandleOfferPurchased;
            }
        }

        private void UnbindShopEvents(CampShop shop)
        {
            if (shop != null)
            {
                shop.OnOfferPurchased -= HandleOfferPurchased;
            }
        }

        private void BuildRows(CampShop shop)
        {
            for (int i = 0; i < _spawnedRows.Count; i++)
            {
                if (_spawnedRows[i] != null)
                {
                    Destroy(_spawnedRows[i].gameObject);
                }
            }
            _spawnedRows.Clear();

            if (shop == null || rowPrefab == null || rowsContainer == null)
            {
                return;
            }

            IReadOnlyList<ShopOfferDefinition> offers = shop.Offers;
            for (int i = 0; i < offers.Count; i++)
            {
                ShopOfferDefinition offer = offers[i];
                if (offer == null)
                {
                    continue;
                }

                CampShopRowUI row = Instantiate(rowPrefab, rowsContainer, false);
                row.Bind(offer, shop);
                _spawnedRows.Add(row);
            }
        }

        private void HandleMoneyChanged(double balance, double delta)
        {
            if (balanceText != null)
            {
                balanceText.text = NumberFormatter.FormatCurrency(balance);
            }

            if (_isOpen)
            {
                RefreshRows();
            }
        }

        private void HandleOfferPurchased(ShopOfferDefinition offer, int ownedCount)
        {
            RefreshAll();
        }

        private void RefreshAll()
        {
            if (balanceText != null && economyManager != null)
            {
                balanceText.text = NumberFormatter.FormatCurrency(economyManager.CurrentMoney);
            }

            RefreshRows();
        }

        private void RefreshRows()
        {
            for (int i = 0; i < _spawnedRows.Count; i++)
            {
                if (_spawnedRows[i] != null)
                {
                    _spawnedRows[i].Refresh();
                }
            }
        }
    }
}
