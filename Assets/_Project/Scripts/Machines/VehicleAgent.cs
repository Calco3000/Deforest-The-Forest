using System;
using UnityEngine;

namespace DeforestTheForest.Machines
{
    /// <summary>Vehicle work-loop states for the depot hauling cycle.</summary>
    public enum VehicleWorkState
    {
        Seeking = 0,
        Working = 1,
        ReturningToDepot = 2,
        Unloading = 3
    }

    /// <summary>
    /// Stub vehicle brain: Seeking → Working → ReturningToDepot → Unloading → Seeking.
    /// Wire pathfinding / harvest / cargo in a later step.
    /// </summary>
    public class VehicleAgent : MonoBehaviour
    {
        [Header("Definition")]
        [Tooltip("ScriptableObject that drives work/unload durations and cargo capacity.")]
        [SerializeField] private VehicleDefinition definition;

        [Header("Runtime")]
        [Tooltip("Starting state when the agent enables.")]
        [SerializeField] private VehicleWorkState initialState = VehicleWorkState.Seeking;

        private VehicleWorkState _state;
        private float _stateTimer;
        private int _cargoCount;

        public VehicleDefinition Definition => definition;
        public VehicleWorkState State => _state;
        public int CargoCount => _cargoCount;

        public event Action<VehicleWorkState, VehicleWorkState> OnStateChanged;

        private void OnEnable()
        {
            SetState(initialState, force: true);
        }

        private void Update()
        {
            if (definition == null)
            {
                return;
            }

            switch (_state)
            {
                case VehicleWorkState.Seeking:
                    // Stub: immediately begin working once enabled / after unload.
                    SetState(VehicleWorkState.Working);
                    break;

                case VehicleWorkState.Working:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _cargoCount = definition.CargoCapacity;
                        SetState(VehicleWorkState.ReturningToDepot);
                    }
                    break;

                case VehicleWorkState.ReturningToDepot:
                    // Stub: instant return; pathfinding lands in a later step.
                    SetState(VehicleWorkState.Unloading);
                    break;

                case VehicleWorkState.Unloading:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0f)
                    {
                        _cargoCount = 0;
                        SetState(VehicleWorkState.Seeking);
                    }
                    break;
            }
        }

        public void SetDefinition(VehicleDefinition vehicleDefinition)
        {
            definition = vehicleDefinition;
        }

        private void SetState(VehicleWorkState next, bool force = false)
        {
            if (!force && _state == next)
            {
                return;
            }

            VehicleWorkState previous = _state;
            _state = next;

            if (definition != null)
            {
                switch (next)
                {
                    case VehicleWorkState.Working:
                        _stateTimer = definition.WorkDurationSeconds;
                        break;
                    case VehicleWorkState.Unloading:
                        _stateTimer = definition.UnloadDurationSeconds;
                        break;
                    default:
                        _stateTimer = 0f;
                        break;
                }
            }
            else
            {
                _stateTimer = 0f;
            }

            OnStateChanged?.Invoke(previous, next);
        }
    }
}
