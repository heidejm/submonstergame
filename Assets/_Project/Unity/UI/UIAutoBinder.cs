using System;
using UnityEngine;
using UnityEngine.UI;

namespace SubGame.Unity.UI
{
    /// <summary>
    /// Utility for auto-binding UI elements by name.
    /// Reduces manual Inspector wiring by finding children automatically.
    /// </summary>
    public static class UIAutoBinder
    {
        /// <summary>
        /// Finds a child Text component by GameObject name.
        /// </summary>
        public static Text FindText(Transform parent, string name)
        {
            var child = FindChild(parent, name);
            return child?.GetComponent<Text>();
        }

        /// <summary>
        /// Finds a child Image component by GameObject name.
        /// </summary>
        public static Image FindImage(Transform parent, string name)
        {
            var child = FindChild(parent, name);
            return child?.GetComponent<Image>();
        }

        /// <summary>
        /// Finds a child Button component by GameObject name.
        /// </summary>
        public static Button FindButton(Transform parent, string name)
        {
            var child = FindChild(parent, name);
            return child?.GetComponent<Button>();
        }

        /// <summary>
        /// Finds a child GameObject by name.
        /// </summary>
        public static GameObject FindGameObject(Transform parent, string name)
        {
            var child = FindChild(parent, name);
            return child?.gameObject;
        }

        /// <summary>
        /// Finds a child Transform by name (searches recursively).
        /// </summary>
        public static Transform FindChild(Transform parent, string name)
        {
            if (parent == null) return null;

            // Check direct children first
            var direct = parent.Find(name);
            if (direct != null) return direct;

            // Search recursively
            foreach (Transform child in parent)
            {
                var found = FindChild(child, name);
                if (found != null) return found;
            }

            return null;
        }

        /// <summary>
        /// Auto-binds a field if it's null, using the field name as the search key.
        /// Returns the found component or the existing value if already set.
        /// </summary>
        public static T Bind<T>(Transform parent, ref T field, string name) where T : Component
        {
            if (field != null) return field;

            var child = FindChild(parent, name);
            if (child != null)
            {
                field = child.GetComponent<T>();
            }

            if (field == null)
            {
                Debug.LogWarning($"UIAutoBinder: Could not find '{name}' under {parent.name}");
            }

            return field;
        }

        /// <summary>
        /// Auto-binds a GameObject field if it's null.
        /// </summary>
        public static GameObject BindGameObject(Transform parent, ref GameObject field, string name)
        {
            if (field != null) return field;

            var child = FindChild(parent, name);
            if (child != null)
            {
                field = child.gameObject;
            }

            if (field == null)
            {
                Debug.LogWarning($"UIAutoBinder: Could not find '{name}' under {parent.name}");
            }

            return field;
        }
    }
}
