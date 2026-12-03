using System;
using UnityEngine;
using UnityEngine.Events;
using DeforestTheForest.Audio;

namespace DeforestTheForest.EconomyAndUpgrades
{
    public class EconomyManager : MonoBehaviour
    {
        [Header("Starting State")]
        [SerializeField] private double startingMoney = 0d;

        [Header("Audio")]
        [SerializeField] private AudioEventChannel audioChannel;
        [SerializeField] private AudioCueDefinition moneyEarnedCue;
        [SerializeField] private AudioCueDefinition moneySpentCue;

        [Header("Events")]
        [SerializeField] private UnityEvent<double> onMoneyChanged;

        private double _currentMoney;
        private double _lifetimeEarned;
        private int _totalItemsSold;

        public double CurrentMoney => _currentMoney;
        public double LifetimeEarned => _lifetimeEarned;
        public int TotalItemsSold => _totalItemsSold;

        public event Action<double, double> OnMoneyChanged;
        public event Action<string, double, Vector3> OnSaleFeedback;

        private void OnValidate()
        {
            if (startingMoney < 0d) startingMoney = 0d;
        }

        private void Awake()
        {
            _currentMoney = Math.Max(0d, startingMoney);
        }

        private void Start()
        {
            NotifyBalanceChanged(0d);
        }

        public bool CanAfford(double cost)
        {
            return cost >= 0d && _currentMoney >= cost;
        }

        public void AddMoney(double amount, string sourceLabel = null, Vector3? worldPosition = null)
        {
            if (amount <= 0d)
            {
                return;
            }

            _currentMoney += amount;
            _lifetimeEarned += amount;

            if (!string.IsNullOrEmpty(sourceLabel))
            {
                _totalItemsSold++;
                if (worldPosition.HasValue)
                {
                    OnSaleFeedback?.Invoke(sourceLabel, amount, worldPosition.Value);
                }
            }

            if (audioChannel != null && moneyEarnedCue != null)
            {
                if (worldPosition.HasValue)
                {
                    audioChannel.RaisePlayAtPoint(moneyEarnedCue, worldPosition.Value);
                }
                else
                {
                    audioChannel.RaisePlay2D(moneyEarnedCue);
                }
            }

            NotifyBalanceChanged(amount);
        }

        public bool TrySpend(double cost)
        {
            if (cost < 0d || !CanAfford(cost))
            {
                return false;
            }

            _currentMoney -= cost;

            if (audioChannel != null && moneySpentCue != null)
            {
                audioChannel.RaisePlay2D(moneySpentCue);
            }

            NotifyBalanceChanged(-cost);
            return true;
        }

        /// <summary>
        /// Restores currency totals from an offline save without playing earn/spend cues.
        /// </summary>
        public void ApplyLoadedState(double currentMoney, double lifetimeEarned, int totalItemsSold)
        {
            _currentMoney = Math.Max(0d, currentMoney);
            _lifetimeEarned = Math.Max(0d, lifetimeEarned);
            _totalItemsSold = Math.Max(0, totalItemsSold);
            NotifyBalanceChanged(0d);
        }

        private void NotifyBalanceChanged(double delta)
        {
            onMoneyChanged?.Invoke(_currentMoney);
            OnMoneyChanged?.Invoke(_currentMoney, delta);
        }
    }
}
