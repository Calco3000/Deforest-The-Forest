using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DeforestTheForest.Core;
using DeforestTheForest.EconomyAndUpgrades;
using DeforestTheForest.Player;
using DeforestTheForest.Tools;
using DeforestTheForest.TreesAndLogs;

namespace DeforestTheForest.UI
{
    public class GameplayHudController : MonoBehaviour
    {
        [Header("Gameplay References")]
        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private ToolController toolController;
        [SerializeField] private FirstPersonController playerController;
        [SerializeField] private PlayerInteractionController interactionController;
        [SerializeField] private PlayerCarryController carryController;

        [Header("Money HUD")]
        [SerializeField] private TMP_Text moneyText;

        [Header("Active Tool HUD")]
        [SerializeField] private TMP_Text activeToolNameText;
        [SerializeField] private Image activeToolIcon;

        [Header("Crosshair & Prompts")]
        [SerializeField] private Image crosshairImage;
        [SerializeField] private Color defaultCrosshairColor = Color.white;
        [SerializeField] private Color targetCrosshairColor = new Color(1f, 0.85f, 0.25f, 1f);
        [SerializeField] private GameObject promptContainer;
        [SerializeField] private TMP_Text interactPromptText;
        [SerializeField] private TMP_Text toolActionPromptText;

        [Header("Debark Progress Bar")]
        [SerializeField] private GameObject debarkProgressContainer;
        [SerializeField] private Image debarkProgressFill;
        [SerializeField] private TMP_Text debarkProgressText;

        [Header("Stamina Bar")]
        [SerializeField] private Image staminaFillImage;

        [Header("Sale Toast")]
        [SerializeField] private TMP_Text saleToastText;
        [SerializeField] private CanvasGroup saleToastGroup;
        [SerializeField] private float saleToastDuration = 2.5f;

        [Header("Progress")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private ForestZoneStreamer forestZones;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private Image xpFillImage;
        [SerializeField] private TMP_Text felledText;
        [SerializeField] private TMP_Text logsText;
        [SerializeField] private TMP_Text holdingText;
        [SerializeField] private TMP_Text noticeText;
        [SerializeField] private CanvasGroup noticeGroup;
        [SerializeField] private Image forestProgressFill;
        [SerializeField] private TMP_Text forestProgressText;

        private float _saleToastTimer;
        private float _moneyPunch;
        private float _noticeTimer;
        private int _level = 1;
        private double _xp;
        private double _xpRequired = 1d;

        private void OnEnable()
        {
            if (economyManager != null)
            {
                economyManager.OnMoneyChanged += HandleMoneyChanged;
                economyManager.OnSaleFeedback += HandleSaleFeedback;
            }

            if (toolController != null)
            {
                toolController.OnToolEquipped += HandleToolEquipped;
            }

            if (playerController != null)
            {
                playerController.OnStaminaChanged += HandleStaminaChanged;
            }

            if (gameManager != null)
            {
                gameManager.OnXpChanged += HandleXpChanged;
                gameManager.OnLevelChanged += HandleLevelChanged;
            }

            if (forestZones != null)
            {
                forestZones.OnProgressChanged += HandleForestProgress;
            }
        }

        private void OnDisable()
        {
            if (economyManager != null)
            {
                economyManager.OnMoneyChanged -= HandleMoneyChanged;
                economyManager.OnSaleFeedback -= HandleSaleFeedback;
            }

            if (toolController != null)
            {
                toolController.OnToolEquipped -= HandleToolEquipped;
            }

            if (playerController != null)
            {
                playerController.OnStaminaChanged -= HandleStaminaChanged;
            }

            if (gameManager != null)
            {
                gameManager.OnXpChanged -= HandleXpChanged;
                gameManager.OnLevelChanged -= HandleLevelChanged;
            }

            if (forestZones != null)
            {
                forestZones.OnProgressChanged -= HandleForestProgress;
            }
        }

        private void Start()
        {
            if (economyManager != null)
            {
                HandleMoneyChanged(economyManager.CurrentMoney, 0d);
            }

            if (toolController != null)
            {
                HandleToolEquipped(toolController.ActiveTool, toolController.ActiveToolIndex);
            }

            if (playerController != null)
            {
                HandleStaminaChanged(playerController.StaminaNormalized);
            }

            if (saleToastText != null)
            {
                SetToastVisible(false);
            }

            if (noticeText != null)
            {
                SetNoticeVisible(false);
            }

            RefreshProgressLabels();
            RefreshHolding();
        }

        private void Update()
        {
            UpdatePromptsAndDebarkBar();
            UpdateSaleToast();
            UpdateNotice();
            UpdateMoneyPunch();
            RefreshHolding();
        }

        private void HandleMoneyChanged(double newBalance, double delta)
        {
            if (moneyText != null)
            {
                moneyText.text = NumberFormatter.FormatCurrency(newBalance);
            }

            if (delta > 0d)
            {
                _moneyPunch = 1f;
            }
        }

        private void HandleXpChanged(double xp, double required)
        {
            _xp = xp;
            _xpRequired = required > 0d ? required : 1d;
            RefreshProgressLabels();
        }

        private void HandleLevelChanged(int level)
        {
            _level = level;
            RefreshProgressLabels();
        }

        private void HandleForestProgress(int felled, int logs, string notice)
        {
            if (felledText != null)
            {
                felledText.text = felled.ToString();
            }

            if (logsText != null)
            {
                logsText.text = logs.ToString();
            }

            if (!string.IsNullOrEmpty(notice))
            {
                ShowNotice(notice);
            }
        }

        private void HandleToolEquipped(ToolDefinition tool, int slotIndex)
        {
            if (activeToolNameText != null)
            {
                if (tool == null)
                {
                    activeToolNameText.text = "Bare Hands";
                }
                else if (slotIndex >= 0)
                {
                    activeToolNameText.text = $"[{slotIndex + 1}] {tool.DisplayName}";
                }
                else
                {
                    activeToolNameText.text = tool.DisplayName;
                }
            }

            if (activeToolIcon != null)
            {
                bool hasIcon = tool != null && tool.Icon != null;
                activeToolIcon.enabled = hasIcon;
                if (hasIcon)
                {
                    activeToolIcon.sprite = tool.Icon;
                }
            }
        }

        private void HandleStaminaChanged(float normalizedStamina)
        {
            if (staminaFillImage != null)
            {
                staminaFillImage.fillAmount = Mathf.Clamp01(normalizedStamina);
            }
        }

        private void HandleSaleFeedback(string itemName, double amount, Vector3 worldPos)
        {
            if (saleToastText == null)
            {
                return;
            }

            saleToastText.text = $"+{NumberFormatter.FormatCurrency(amount)}  {itemName}";
            SetToastVisible(true);
            _saleToastTimer = saleToastDuration;
            _moneyPunch = 1f;
        }

        private void UpdatePromptsAndDebarkBar()
        {
            if (interactionController == null)
            {
                return;
            }

            bool isInputLocked = playerController != null && playerController.IsInputLocked;
            if (isInputLocked)
            {
                SetPromptsVisible(false, string.Empty, string.Empty);
                SetDebarkBarVisible(false, 0f);
                return;
            }

            bool isCarrying = carryController != null && carryController.IsCarrying;

            if (crosshairImage != null)
            {
                crosshairImage.color = (!isCarrying && interactionController.HasAnyTarget)
                    ? targetCrosshairColor
                    : defaultCrosshairColor;
            }

            if (isCarrying)
            {
                SetPromptsVisible(true, "[E] Drop  |  [RMB] Toss", string.Empty);
                SetDebarkBarVisible(false, 0f);
                return;
            }

            string interactLine = interactionController.CurrentInteractable != null
                ? interactionController.CurrentInteractable.InteractionPrompt
                : string.Empty;

            string toolLine = BuildToolActionPrompt();
            bool hasAnyPrompt = !string.IsNullOrEmpty(interactLine) || !string.IsNullOrEmpty(toolLine);
            SetPromptsVisible(hasAnyPrompt, interactLine, toolLine);

            IDebarkable debarkable = interactionController.CurrentDebarkable;
            if (debarkable != null && debarkable.CanBeDebarked)
            {
                SetDebarkBarVisible(true, debarkable.DebarkProgress);
            }
            else
            {
                SetDebarkBarVisible(false, 0f);
            }
        }

        private string BuildToolActionPrompt()
        {
            ToolDefinition activeTool = toolController != null ? toolController.ActiveTool : null;
            IChoppable choppable = interactionController.CurrentChoppable;
            IDebarkable debarkable = interactionController.CurrentDebarkable;

            if (activeTool == null)
            {
                return string.Empty;
            }

            bool isChopTool = activeTool.Category == ToolCategory.Axe ||
                              activeTool.Category == ToolCategory.Saw ||
                              activeTool.Category == ToolCategory.Hands;

            if (isChopTool && choppable != null && choppable.CanBeChopped)
            {
                return choppable.GetChopPrompt(activeTool.ToolTier);
            }

            if (activeTool.Category == ToolCategory.Debarker && debarkable != null && debarkable.CanBeDebarked)
            {
                return debarkable.DebarkPrompt;
            }

            if (debarkable != null && debarkable.CanBeDebarked)
            {
                return "Buy / equip a Debarker to strip bark";
            }

            if (choppable != null && choppable.CanBeChopped)
            {
                return activeTool.Category == ToolCategory.Hands
                    ? choppable.GetChopPrompt(activeTool.ToolTier)
                    : "Equip an Axe to chop";
            }

            return string.Empty;
        }

        private void SetPromptsVisible(bool visible, string interactLine, string toolLine)
        {
            if (promptContainer != null)
            {
                promptContainer.SetActive(visible);
            }

            if (interactPromptText != null)
            {
                interactPromptText.text = interactLine;
                interactPromptText.gameObject.SetActive(!string.IsNullOrEmpty(interactLine));
            }

            if (toolActionPromptText != null)
            {
                toolActionPromptText.text = toolLine;
                toolActionPromptText.gameObject.SetActive(!string.IsNullOrEmpty(toolLine));
            }
        }

        private void SetDebarkBarVisible(bool visible, float progress)
        {
            if (debarkProgressContainer != null)
            {
                debarkProgressContainer.SetActive(visible);
            }

            if (!visible)
            {
                return;
            }

            if (debarkProgressFill != null)
            {
                debarkProgressFill.fillAmount = Mathf.Clamp01(progress);
            }

            if (debarkProgressText != null)
            {
                debarkProgressText.text = $"Debarking {Mathf.FloorToInt(progress * 100f)}%";
            }
        }

        private void UpdateSaleToast()
        {
            if (_saleToastTimer <= 0f || saleToastText == null)
            {
                return;
            }

            _saleToastTimer -= Time.deltaTime;
            if (saleToastGroup != null)
            {
                saleToastGroup.alpha = Mathf.Clamp01(_saleToastTimer / 0.4f);
            }

            if (_saleToastTimer <= 0f)
            {
                SetToastVisible(false);
            }
        }

        private void SetToastVisible(bool visible)
        {
            GameObject root = saleToastGroup != null ? saleToastGroup.gameObject : saleToastText.gameObject;
            root.SetActive(true);
            if (saleToastGroup != null)
            {
                saleToastGroup.alpha = visible ? 1f : 0f;
            }
            else
            {
                saleToastText.gameObject.SetActive(visible);
            }
        }

        private void ShowNotice(string message)
        {
            if (noticeText == null)
            {
                return;
            }

            noticeText.text = message;
            SetNoticeVisible(true);
            _noticeTimer = 3.2f;
        }

        private void SetNoticeVisible(bool visible)
        {
            GameObject root = noticeGroup != null ? noticeGroup.gameObject : noticeText.gameObject;
            root.SetActive(true);
            if (noticeGroup != null)
            {
                noticeGroup.alpha = visible ? 1f : 0f;
            }
            else
            {
                noticeText.gameObject.SetActive(visible);
            }
        }

        private void UpdateNotice()
        {
            if (_noticeTimer <= 0f || noticeText == null)
            {
                return;
            }

            _noticeTimer -= Time.deltaTime;
            if (noticeGroup != null)
            {
                noticeGroup.alpha = Mathf.Clamp01(_noticeTimer / 0.45f);
            }

            if (_noticeTimer <= 0f)
            {
                SetNoticeVisible(false);
            }
        }

        private void UpdateMoneyPunch()
        {
            if (moneyText == null || _moneyPunch <= 0f)
            {
                return;
            }

            _moneyPunch = Mathf.MoveTowards(_moneyPunch, 0f, Time.deltaTime * 2.4f);
            float scale = 1f + Mathf.Sin(_moneyPunch * Mathf.PI) * 0.08f;
            moneyText.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        private void RefreshHolding()
        {
            if (holdingText == null)
            {
                return;
            }

            bool holding = carryController != null && carryController.IsCarrying;
            holdingText.gameObject.SetActive(holding);
            if (holding)
            {
                holdingText.text = "Log in hand";
            }
        }

        private void RefreshProgressLabels()
        {
            if (levelText != null)
            {
                levelText.text = $"Lv {_level}  ({NumberFormatter.FormatXpProgress(_xp, _xpRequired)})";
            }

            if (xpFillImage != null)
            {
                xpFillImage.fillAmount = Mathf.Clamp01((float)(_xp / _xpRequired));
            }

            if (felledText != null && forestZones != null)
            {
                felledText.text = forestZones.TreesFelled.ToString();
            }

            if (logsText != null && forestZones != null)
            {
                logsText.text = forestZones.LogsBuckled.ToString();
            }

            if (forestZones != null)
            {
                float goal = Mathf.Max(1, ForestZoneStreamer.ClearGoal);
                float amount = Mathf.Clamp01(forestZones.TreesFelled / goal);
                if (forestProgressFill != null)
                {
                    forestProgressFill.fillAmount = amount;
                }

                if (forestProgressText != null)
                {
                    forestProgressText.text = $"{forestZones.TreesFelled:N0} / {ForestZoneStreamer.ClearGoal:N0}";
                }
            }
        }
    }
}
