using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using SubGame.Core.Entities;
using SubGame.Core.Equipment;

namespace SubGame.Unity.UI
{
    /// <summary>
    /// Detailed submarine card showing all systems and allowing crew management.
    /// Opens as a modal panel for in-depth submarine control.
    /// </summary>
    public class SubmarineDetailCard : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _closeButton;

        [Header("Header")]
        [SerializeField] private Text _subNameText;
        [SerializeField] private Text _subClassText;

        [Header("Health Section")]
        [SerializeField] private Image _healthBar;
        [SerializeField] private Text _healthText;

        [Header("Crew Section")]
        [SerializeField] private Text _crewTotalText;
        [SerializeField] private Text _crewAssignedText;
        [SerializeField] private Text _crewUnassignedText;
        [SerializeField] private Button _autoAssignButton;

        [Header("Hardpoint List")]
        [SerializeField] private Transform _hardpointListContainer;
        [SerializeField] private GameObject _hardpointEntryPrefab;

        [Header("Stats Summary")]
        [SerializeField] private Text _movementText;
        [SerializeField] private Text _attackText;
        [SerializeField] private Text _defenseText;

        [Header("Input")]
        [SerializeField] private KeyCode _openKey = KeyCode.Tab;
        [SerializeField] private KeyCode _closeKey = KeyCode.Escape;

        private Submarine _currentSub;
        private List<HardpointEntryUI> _hardpointEntries = new List<HardpointEntryUI>();

        private void Awake()
        {
            AutoBindReferences();
        }

        private void Start()
        {
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(Hide);
            }

            if (_autoAssignButton != null)
            {
                _autoAssignButton.onClick.AddListener(AutoAssignCrew);
            }

            // Hide initially
            if (_panel != null)
            {
                _panel.SetActive(false);
            }
        }

        /// <summary>
        /// Auto-binds UI references by finding children with matching names.
        /// Only binds if the field is not already set in Inspector.
        /// </summary>
        private void AutoBindReferences()
        {
            var t = transform;

            // Panel and buttons
            UIAutoBinder.BindGameObject(t, ref _panel, "Panel");
            UIAutoBinder.Bind(t, ref _closeButton, "CloseBtn");
            UIAutoBinder.Bind(t, ref _autoAssignButton, "AutoAssignCrewBtn");

            // Header
            UIAutoBinder.Bind(t, ref _subNameText, "SubNameText");
            UIAutoBinder.Bind(t, ref _subClassText, "ClassText");

            // Health
            UIAutoBinder.Bind(t, ref _healthBar, "HealthBar");
            UIAutoBinder.Bind(t, ref _healthText, "HealthText");

            // Crew
            UIAutoBinder.Bind(t, ref _crewTotalText, "CrewTotalText");
            UIAutoBinder.Bind(t, ref _crewAssignedText, "CrewAssignedText");
            UIAutoBinder.Bind(t, ref _crewUnassignedText, "CrewUnassignedText");

            // Stats
            UIAutoBinder.Bind(t, ref _movementText, "MovementText");
            UIAutoBinder.Bind(t, ref _attackText, "AttackText");
            UIAutoBinder.Bind(t, ref _defenseText, "DefenseText");

            // Hardpoint container - find as Transform, assign as Transform
            if (_hardpointListContainer == null)
            {
                _hardpointListContainer = UIAutoBinder.FindChild(t, "HardpointListContainer");
            }
        }

        private void OnDestroy()
        {
            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveListener(Hide);
            }

            if (_autoAssignButton != null)
            {
                _autoAssignButton.onClick.RemoveListener(AutoAssignCrew);
            }
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            // Toggle card visibility
            bool openPressed = (_openKey == KeyCode.Tab && keyboard.tabKey.wasPressedThisFrame) ||
                               (_openKey != KeyCode.Tab && keyboard.anyKey.wasPressedThisFrame);
            bool closePressed = (_closeKey == KeyCode.Escape && keyboard.escapeKey.wasPressedThisFrame);

            if (openPressed)
            {
                Debug.Log($"[DetailCard] Tab pressed. CurrentSub: {(_currentSub != null ? _currentSub.Name : "null")}, Panel: {(_panel != null ? _panel.name : "null")}, PanelActive: {(_panel != null ? _panel.activeSelf : false)}");

                if (_currentSub != null && _panel != null && !_panel.activeSelf)
                {
                    Show();
                }
            }
            else if (closePressed && _panel != null && _panel.activeSelf)
            {
                Hide();
            }
        }

        /// <summary>
        /// Sets the submarine to display. Call when active entity changes.
        /// </summary>
        public void SetActiveSub(Submarine sub)
        {
            _currentSub = sub;
            if (sub == null)
            {
                Hide();
            }
        }

        /// <summary>
        /// Shows the detail card for the current submarine.
        /// </summary>
        public void Show()
        {
            if (_currentSub == null || _panel == null) return;

            _panel.SetActive(true);
            RefreshDisplay();
        }

        /// <summary>
        /// Hides the detail card.
        /// </summary>
        public void Hide()
        {
            if (_panel != null)
            {
                _panel.SetActive(false);
            }
        }

        /// <summary>
        /// Refreshes all display elements.
        /// </summary>
        public void RefreshDisplay()
        {
            if (_currentSub == null) return;

            UpdateHeader();
            UpdateHealth();
            UpdateCrew();
            UpdateHardpointList();
            UpdateStats();
        }

        private void UpdateHeader()
        {
            if (_subNameText != null)
            {
                _subNameText.text = _currentSub.Name;
            }

            if (_subClassText != null)
            {
                _subClassText.text = "Standard Submarine";
            }
        }

        private void UpdateHealth()
        {
            float healthPercent = (float)_currentSub.Health / _currentSub.MaxHealth;

            if (_healthBar != null)
            {
                _healthBar.fillAmount = healthPercent;
                _healthBar.color = Color.Lerp(Color.red, Color.green, healthPercent);
            }

            if (_healthText != null)
            {
                _healthText.text = $"Hull: {_currentSub.Health} / {_currentSub.MaxHealth}";
            }
        }

        private void UpdateCrew()
        {
            var crew = _currentSub.Hardpoints.Crew;

            if (_crewTotalText != null)
            {
                _crewTotalText.text = $"Crew: {crew.CurrentCrew} / {crew.Capacity}";
            }

            if (_crewAssignedText != null)
            {
                _crewAssignedText.text = $"Assigned: {crew.AssignedCrew}";
            }

            if (_crewUnassignedText != null)
            {
                int unassigned = crew.UnassignedCrew;
                _crewUnassignedText.text = $"Available: {unassigned}";
                _crewUnassignedText.color = unassigned > 0 ? Color.yellow : Color.white;
            }
        }

        private void UpdateHardpointList()
        {
            if (_hardpointListContainer == null) return;

            // Clear existing entries
            foreach (var entry in _hardpointEntries)
            {
                if (entry != null)
                {
                    Destroy(entry.gameObject);
                }
            }
            _hardpointEntries.Clear();

            // Create entries for each hardpoint
            foreach (var slot in _currentSub.Hardpoints.Slots)
            {
                CreateHardpointEntry(slot);
            }
        }

        private void CreateHardpointEntry(HardpointSlot slot)
        {
            if (_hardpointEntryPrefab == null) return;

            var entryGO = Instantiate(_hardpointEntryPrefab, _hardpointListContainer);
            var entry = entryGO.GetComponent<HardpointEntryUI>();

            if (entry != null)
            {
                entry.Initialize(slot, _currentSub.Hardpoints.Crew, OnCrewChanged);
                _hardpointEntries.Add(entry);
            }
        }

        private void OnCrewChanged()
        {
            UpdateCrew();
            UpdateStats();

            foreach (var entry in _hardpointEntries)
            {
                entry.Refresh();
            }
        }

        private void UpdateStats()
        {
            var stats = _currentSub.Hardpoints.TotalStats;

            if (_movementText != null)
            {
                bool canMove = _currentSub.Hardpoints.CanMove;
                _movementText.text = $"Movement: {(canMove ? _currentSub.MovementRange.ToString() : "DISABLED")}";
                _movementText.color = canMove ? Color.white : Color.red;
            }

            if (_attackText != null)
            {
                _attackText.text = $"Attack Bonus: +{stats.AttackBonus}";
            }

            if (_defenseText != null)
            {
                _defenseText.text = $"Defense Bonus: +{stats.DefenseBonus}";
            }
        }

        private void AutoAssignCrew()
        {
            if (_currentSub == null) return;

            _currentSub.Hardpoints.Crew.AutoAssignCrew();
            RefreshDisplay();
        }
    }
}
