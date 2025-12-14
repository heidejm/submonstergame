using System;
using UnityEngine;
using UnityEngine.UI;
using SubGame.Core.Equipment;

namespace SubGame.Unity.UI
{
    /// <summary>
    /// UI element for a single hardpoint entry in the detail card.
    /// </summary>
    public class HardpointEntryUI : MonoBehaviour
    {
        [Header("Display")]
        [SerializeField] private Text _slotNameText;
        [SerializeField] private Text _equipmentNameText;
        [SerializeField] private Text _statusText;
        [SerializeField] private Image _statusIcon;

        [Header("Crew Controls")]
        [SerializeField] private Text _crewText;
        [SerializeField] private Button _addCrewButton;
        [SerializeField] private Button _removeCrewButton;

        [Header("Colors")]
        [SerializeField] private Color _operationalColor = Color.green;
        [SerializeField] private Color _understaffedColor = Color.yellow;
        [SerializeField] private Color _offlineColor = Color.red;

        private HardpointSlot _slot;
        private CrewManager _crewManager;
        private Action _onCrewChanged;

        public void Initialize(HardpointSlot slot, CrewManager crewManager, Action onCrewChanged)
        {
            AutoBindReferences();

            _slot = slot;
            _crewManager = crewManager;
            _onCrewChanged = onCrewChanged;

            if (_addCrewButton != null)
            {
                _addCrewButton.onClick.AddListener(AddCrew);
            }

            if (_removeCrewButton != null)
            {
                _removeCrewButton.onClick.AddListener(RemoveCrew);
            }

            Refresh();
        }

        /// <summary>
        /// Auto-binds UI references by finding children with matching names.
        /// </summary>
        private void AutoBindReferences()
        {
            var t = transform;

            UIAutoBinder.Bind(t, ref _slotNameText, "SlotNameText");
            UIAutoBinder.Bind(t, ref _equipmentNameText, "EquipmentNameText");
            UIAutoBinder.Bind(t, ref _statusText, "StatusText");
            UIAutoBinder.Bind(t, ref _statusIcon, "StatusIcon");
            UIAutoBinder.Bind(t, ref _crewText, "CrewText");
            UIAutoBinder.Bind(t, ref _addCrewButton, "AddCrewBtn");
            UIAutoBinder.Bind(t, ref _removeCrewButton, "RemoveCrewBtn");
        }

        private void OnDestroy()
        {
            if (_addCrewButton != null)
            {
                _addCrewButton.onClick.RemoveListener(AddCrew);
            }

            if (_removeCrewButton != null)
            {
                _removeCrewButton.onClick.RemoveListener(RemoveCrew);
            }
        }

        public void Refresh()
        {
            if (_slot == null) return;

            if (_slotNameText != null)
            {
                _slotNameText.text = _slot.Name;
            }

            if (_equipmentNameText != null)
            {
                _equipmentNameText.text = _slot.HasEquipment
                    ? _slot.InstalledEquipment.Name
                    : "(Empty)";
            }

            if (_crewText != null)
            {
                _crewText.text = $"{_slot.AssignedCrew} / {_slot.RequiredCrew}";
            }

            UpdateStatus();
            UpdateButtons();
        }

        private void UpdateStatus()
        {
            if (!_slot.HasEquipment)
            {
                SetStatus("Empty", Color.gray);
            }
            else if (_slot.IsOperational)
            {
                SetStatus("Online", _operationalColor);
            }
            else if (_slot.AssignedCrew > 0)
            {
                SetStatus("Understaffed", _understaffedColor);
            }
            else
            {
                SetStatus("Offline", _offlineColor);
            }
        }

        private void SetStatus(string text, Color color)
        {
            if (_statusText != null)
            {
                _statusText.text = text;
                _statusText.color = color;
            }

            if (_statusIcon != null)
            {
                _statusIcon.color = color;
            }
        }

        private void UpdateButtons()
        {
            if (_addCrewButton != null)
            {
                bool canAdd = _slot.HasEquipment &&
                              _slot.AssignedCrew < _slot.RequiredCrew &&
                              _crewManager.UnassignedCrew > 0;
                _addCrewButton.interactable = canAdd;
            }

            if (_removeCrewButton != null)
            {
                _removeCrewButton.interactable = _slot.AssignedCrew > 0;
            }
        }

        private void AddCrew()
        {
            if (_crewManager.UnassignedCrew > 0)
            {
                _crewManager.AssignCrewToSlot(_slot, 1);
                Refresh();
                _onCrewChanged?.Invoke();
            }
        }

        private void RemoveCrew()
        {
            if (_slot.AssignedCrew > 0)
            {
                _crewManager.RemoveCrewFromSlot(_slot, 1);
                Refresh();
                _onCrewChanged?.Invoke();
            }
        }
    }
}
