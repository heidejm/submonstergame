using UnityEngine;
using UnityEngine.UI;
using SubGame.Core.Entities;
using SubGame.Core.Equipment;
using System;
using System.Linq;

namespace SubGame.Unity.UI
{
    /// <summary>
    /// HUD panel showing quick status for the active submarine.
    /// Displays crew, health, movement, and weapon readiness at a glance.
    /// </summary>
    public class SubmarineHUD : MonoBehaviour
    {
        [Header("Main Panel")]
        [SerializeField] private GameObject _panel;
        [SerializeField] private Text _subNameText;

        [Header("Health Display")]
        [SerializeField] private Image _healthFill;
        [SerializeField] private Text _healthText;

        [Header("Crew Display")]
        [SerializeField] private Text _crewText;
        [SerializeField] private Image _crewWarningIcon;

        [Header("Movement Display")]
        [SerializeField] private Text _movementText;
        [SerializeField] private Image _movementIcon;
        [SerializeField] private Color _movementActiveColor = Color.green;
        [SerializeField] private Color _movementDisabledColor = Color.red;

        [Header("System Status Icons")]
        [SerializeField] private Image _navigationIcon;
        [SerializeField] private Image _engineIcon;
        [SerializeField] private Color _systemOnlineColor = Color.green;
        [SerializeField] private Color _systemOfflineColor = Color.red;

        private Submarine _currentSub;

        /// <summary>
        /// Event to subscribe to for active entity changes.
        /// Call SetActiveSub when the active entity changes.
        /// </summary>
        public event Action OnDisplayUpdated;

        private void Awake()
        {
            AutoBindReferences();
        }

        private void Start()
        {
            // Hide panel initially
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

            // Panel and name
            UIAutoBinder.BindGameObject(t, ref _panel, "Panel");
            UIAutoBinder.Bind(t, ref _subNameText, "SubName");

            // Health
            UIAutoBinder.Bind(t, ref _healthFill, "HealthFilled");
            UIAutoBinder.Bind(t, ref _healthText, "HealthNumbers");

            // Crew
            UIAutoBinder.Bind(t, ref _crewText, "CrewNumbers");
            UIAutoBinder.Bind(t, ref _crewWarningIcon, "CrewWarningIcon");

            // Movement
            UIAutoBinder.Bind(t, ref _movementText, "MovementNumbers");
            UIAutoBinder.Bind(t, ref _movementIcon, "MovementIcon");

            // System icons
            UIAutoBinder.Bind(t, ref _navigationIcon, "NavigationIcon");
            UIAutoBinder.Bind(t, ref _engineIcon, "EngineIcon");
        }

        /// <summary>
        /// Sets the submarine to display. Call this when active entity changes.
        /// </summary>
        public void SetActiveSub(Submarine sub)
        {
            // Unsubscribe from previous sub
            if (_currentSub != null)
            {
                UnsubscribeFromSub(_currentSub);
            }

            _currentSub = sub;

            if (sub != null)
            {
                SubscribeToSub(sub);
                UpdateDisplay();
                if (_panel != null) _panel.SetActive(true);
            }
            else
            {
                if (_panel != null) _panel.SetActive(false);
            }
        }

        /// <summary>
        /// Clears the display (call when a non-submarine entity is active).
        /// </summary>
        public void Clear()
        {
            SetActiveSub(null);
        }

        private void OnDestroy()
        {
            if (_currentSub != null)
            {
                UnsubscribeFromSub(_currentSub);
            }
        }

        private void SubscribeToSub(Submarine sub)
        {
            sub.OnDamageTaken += HandleDamageTaken;
            sub.Hardpoints.OnCapabilitiesChanged += UpdateDisplay;
            sub.Hardpoints.Crew.OnCrewDied += HandleCrewDied;
        }

        private void UnsubscribeFromSub(Submarine sub)
        {
            sub.OnDamageTaken -= HandleDamageTaken;
            sub.Hardpoints.OnCapabilitiesChanged -= UpdateDisplay;
            sub.Hardpoints.Crew.OnCrewDied -= HandleCrewDied;
        }

        private void HandleDamageTaken(IEntity entity, int damage)
        {
            UpdateDisplay();
        }

        private void HandleCrewDied(int casualties)
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (_currentSub == null) return;

            // Name
            if (_subNameText != null)
            {
                _subNameText.text = _currentSub.Name;
            }

            UpdateHealthDisplay();
            UpdateCrewDisplay();
            UpdateMovementDisplay();
            UpdateSystemStatus();

            OnDisplayUpdated?.Invoke();
        }

        private void UpdateHealthDisplay()
        {
            float healthPercent = (float)_currentSub.Health / _currentSub.MaxHealth;

            if (_healthFill != null)
            {
                _healthFill.fillAmount = healthPercent;
                _healthFill.color = Color.Lerp(Color.red, Color.green, healthPercent);
            }

            if (_healthText != null)
            {
                _healthText.text = $"{_currentSub.Health}/{_currentSub.MaxHealth}";
            }
        }

        private void UpdateCrewDisplay()
        {
            var crew = _currentSub.Hardpoints.Crew;

            if (_crewText != null)
            {
                _crewText.text = $"Crew: {crew.CurrentCrew}/{crew.Capacity}";
            }

            if (_crewWarningIcon != null)
            {
                bool hasInoperableSystems = _currentSub.Hardpoints.Crew.GetInoperableSlots().Any();
                _crewWarningIcon.gameObject.SetActive(hasInoperableSystems);
            }
        }

        private void UpdateMovementDisplay()
        {
            bool canMove = _currentSub.Hardpoints.CanMove;

            if (_movementText != null)
            {
                _movementText.text = $"Move: {(canMove ? _currentSub.MovementRange.ToString() : "0")}";
            }

            if (_movementIcon != null)
            {
                _movementIcon.color = canMove ? _movementActiveColor : _movementDisabledColor;
            }
        }

        private void UpdateSystemStatus()
        {
            if (_navigationIcon != null)
            {
                bool navOnline = _currentSub.Hardpoints.GetSlots(HardpointType.Navigation)
                    .Any(s => s.IsOperational);
                _navigationIcon.color = navOnline ? _systemOnlineColor : _systemOfflineColor;
            }

            if (_engineIcon != null)
            {
                bool engineOnline = _currentSub.Hardpoints.GetSlots(HardpointType.Engine)
                    .Any(s => s.IsOperational);
                _engineIcon.color = engineOnline ? _systemOnlineColor : _systemOfflineColor;
            }
        }
    }
}
