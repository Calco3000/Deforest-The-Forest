using System.Collections.Generic;
using UnityEngine;
using DeforestTheForest.TreesAndLogs;

namespace DeforestTheForest.Machines
{
    public class AutoDebarkerMachine : MachineBase
    {
        [Header("Auto-Debarker Sockets")]
        [Tooltip("Transform where debarked logs are ejected after processing.")]
        [SerializeField] private Transform outputPoint;
        [SerializeField] private float ejectForce = 3f;

        private readonly Queue<LogPiece> _inputQueue = new Queue<LogPiece>();
        private LogPiece _currentLog;

        public override bool IsRunning => _currentLog != null || _inputQueue.Count > 0;

        public override bool TryAcceptInput(GameObject item)
        {
            if (item == null || machineDefinition == null)
            {
                return false;
            }

            LogPiece log = item.GetComponentInParent<LogPiece>();
            if (log == null || !log.CanBeDebarked || log.IsHeld)
            {
                return false;
            }

            int totalQueued = _inputQueue.Count + (_currentLog != null ? 1 : 0);
            if (totalQueued >= machineDefinition.InputCapacity)
            {
                return false;
            }

            log.gameObject.SetActive(false);
            if (_currentLog == null)
            {
                _currentLog = log;
            }
            else
            {
                _inputQueue.Enqueue(log);
            }

            return true;
        }

        private void OnTriggerEnter(Collider other)
        {
            TryAcceptInput(other.gameObject);
        }

        protected override void OnCycleCompleted()
        {
            if (_currentLog == null && _inputQueue.Count > 0)
            {
                _currentLog = _inputQueue.Dequeue();
            }

            if (_currentLog == null)
            {
                return;
            }

            LogPiece processed = _currentLog;
            _currentLog = _inputQueue.Count > 0 ? _inputQueue.Dequeue() : null;

            Vector3 spawnPos = outputPoint != null ? outputPoint.position : transform.position + transform.forward * 1.5f;
            Quaternion spawnRot = outputPoint != null ? outputPoint.rotation : transform.rotation;

            processed.transform.SetPositionAndRotation(spawnPos, spawnRot);
            processed.gameObject.SetActive(true);
            processed.CompleteDebarkInstant();

            if (processed.Body != null)
            {
                Vector3 forward = outputPoint != null ? outputPoint.forward : transform.forward;
                processed.Body.AddForce(forward * ejectForce + Vector3.up * 0.5f, ForceMode.Impulse);
            }
        }
    }
}
