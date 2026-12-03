using UnityEngine;

namespace DeforestTheForest.Machines
{
    public interface IMachine
    {
        MachineDefinition Definition { get; }
        bool IsPowered { get; }
        bool IsRunning { get; }
        float CycleProgress { get; }
        void SetPowered(bool powered);
        bool TryAcceptInput(GameObject item);
    }
}
