using System;
using System.Collections.Generic;
using OpusGrade.DailyCarry.Enums;
using UnityEngine;
using Object = UnityEngine.Object;

namespace OpusGrade.DailyCarry.Utilities {

    /// <summary>
    /// Static utility methods shared across projects.
    /// </summary>
    public static class UtilitiesLibrary {

        #region OrDefault

        /// <summary>
        /// Returns <paramref name="obj"/> if it is not null (using Unity's overloaded null check,
        /// which correctly detects destroyed/"fake-null" objects), otherwise returns <paramref name="fallback"/>.
        /// Safe alternative to the <c>??</c> operator for <see cref="UnityEngine.Object"/>-derived types,
        /// since <c>??</c> uses a raw CLR null check and does not detect destroyed Unity objects.
        /// </summary>
        /// <typeparam name="T">A type derived from <see cref="UnityEngine.Object"/>.</typeparam>
        /// <param name="obj">The object to check.</param>
        /// <param name="fallback">The value to return if <paramref name="obj"/> is null or destroyed.</param>
        /// <returns><paramref name="obj"/> if valid; otherwise <paramref name="fallback"/>.</returns>
        public static T OrDefault<T>(T obj, T fallback) where T : Object => obj ? obj : fallback;

        #endregion

        #region InstantiateChild (Component)

        /// <summary>
        /// Instantiates a prefab as a child of the given component with optional position and rotation overrides.
        /// </summary>
        /// <param name="parent">Parent of the instantiated prefab.</param>
        /// <param name="prefab">Prefab to instantiate.</param>
        /// <param name="position">World position. Defaults to the parent's position.</param>
        /// <param name="rotation">World rotation. Defaults to the parent's rotation.</param>
        /// <returns>Transform of the instantiated GameObject.</returns>
        public static Transform InstantiateChild(Component parent, GameObject prefab, Vector3? position = null, Quaternion? rotation = null)
            => Object.Instantiate(prefab, position ?? parent.transform.position, rotation ?? parent.transform.rotation, parent.transform).transform;

        /// <summary>
        /// Instantiates a UI prefab as a child and sets its <see cref="RectTransform.anchoredPosition"/>.
        /// </summary>
        /// <param name="parent">Parent of the instantiated prefab.</param>
        /// <param name="prefab">Prefab to instantiate.</param>
        /// <param name="anchoredPosition">Anchored position to apply to the RectTransform.</param>
        /// <returns>Instantiated GameObject.</returns>
        public static GameObject InstantiateChildGui(Component parent, GameObject prefab, Vector2 anchoredPosition) {
            GameObject go = InstantiateChild(parent, prefab).gameObject;
            go.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;

            return go;
        }

        #endregion

        #region InstantiateEmpty (Component)

        /// <summary>
        /// Creates an empty GameObject with a given name, sets its parent.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <param name="name">Name of the GameObject.</param>
        /// <returns>The created GameObject.</returns>
        public static Transform InstantiateEmptyComponent(Component parent, string name)
            => InstantiateEmptyComponent(parent, name, parent.transform.position, parent.transform.rotation);

        /// <summary>
        /// Creates an empty GameObject with a given name, sets its parent,
        /// and applies local position and rotation.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <param name="name">Name of the GameObject.</param>
        /// <param name="position">Local position relative to parent.</param>
        /// <param name="rotation">Local rotation relative to parent.</param>
        /// <returns>The created GameObject.</returns>
        public static Transform InstantiateEmptyComponent(Component parent, string name, Vector3 position, Quaternion rotation = default) {
            GameObject go = new(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.position = position;
            go.transform.rotation = rotation;

            return go.transform;
        }

        #endregion

        #region AddComponentOnChildEmpty (Component)

        /// <summary>
        /// Creates a new empty child GameObject under the given component and adds a component of type T to it.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <typeparam name="T">Component type to add.</typeparam>
        /// <returns>The newly added component.</returns>
        public static T AddComponentOnChildEmptyComponent<T>(Component parent) where T : Component
            => InstantiateEmptyComponent(parent, typeof(T).Name, parent.transform.position, parent.transform.rotation).gameObject.AddComponent<T>();

        /// <summary>
        /// Creates an empty UI GameObject as a child and sets its <see cref="RectTransform.anchoredPosition"/>.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <param name="name">Name of the GameObject.</param>
        /// <param name="anchoredPosition">Anchored position to apply to the RectTransform.</param>
        /// <returns>The created GameObject.</returns>
        public static GameObject InstantiateEmptyUI(Component parent, string name, Vector2 anchoredPosition) {
            GameObject go = InstantiateEmptyComponent(parent, name).gameObject;
            go.AddComponent<RectTransform>().anchoredPosition = anchoredPosition;

            return go;
        }

        #endregion

        #region AddConfiguredCollider (Component)

        /// <summary>
        /// Adds a collider on the given gameObject and configures it with the appropriate collider data.
        /// </summary>
        /// <param name="component">Component of which gameObject to add the collider on.</param>
        /// <param name="colliderData">Collider data on how to configure the new collider.</param>
        /// <returns>The newly added collider.</returns>
        public static Collider AddConfiguredCollider(Component component, ColliderData colliderData) {
            switch (colliderData.colliderType) {
                case ColliderType.Box: {
                    BoxCollider boxCollider = component.gameObject.AddComponent<BoxCollider>();
                    boxCollider.isTrigger = colliderData.isTrigger;
                    boxCollider.center = colliderData.center;
                    boxCollider.size = colliderData.size;

                    return boxCollider;
                }

                case ColliderType.Sphere: {
                    SphereCollider sphereCollider = component.gameObject.AddComponent<SphereCollider>();
                    sphereCollider.isTrigger = colliderData.isTrigger;
                    sphereCollider.center = colliderData.center;
                    sphereCollider.radius = colliderData.radius;

                    return sphereCollider;
                }

                case ColliderType.Capsule: {
                    CapsuleCollider capsuleCollider = component.gameObject.AddComponent<CapsuleCollider>();
                    capsuleCollider.isTrigger = colliderData.isTrigger;
                    capsuleCollider.center = colliderData.center;
                    capsuleCollider.radius = colliderData.radius;
                    capsuleCollider.height = colliderData.height;
                    capsuleCollider.direction = (int)colliderData.direction;

                    return capsuleCollider;
                }

                default: {
                    throw new ArgumentOutOfRangeException(nameof(colliderData.colliderType), colliderData.colliderType, "Unsupported collider type.");
                }
            }
        }

        #endregion

        #region GetOrAddComponent (Component)

        /// <summary>
        /// Tries to get component on the same common gameObject, if the component does not exist it adds the component of the gameObject.
        /// </summary>
        /// <param name="component">Component on whose gameObject to ensure new component on.</param>
        /// <typeparam name="T">Type of component to ensure on gameObject.</typeparam>
        /// <returns>Component to ensure on gameObject.</returns>
        public static T GetOrAddComponent<T>(Component component) where T : Component {
            if (!component.TryGetComponent(out T newComponent)) newComponent = component.gameObject.AddComponent<T>();

            return newComponent;
        }

        #endregion

        #region GetForemostComponentInChildren (Component)

        /// <summary>
        /// Gets component attached to the foremost child of origin component.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost child component.</returns>
        public static T GetForemostComponentInChildrenOf<T>(Component component, bool includeInactive = true) where T : Object {
            if (!component) return null;
            T myComponent = component.GetComponent<T>();
            Component[] components = component.GetComponentsInChildren(typeof(T), includeInactive);

            return !IsNullOrEmpty(components) ? components[!myComponent ? 0 : 1] as T : null;
        }

        #endregion

        #region GetForemostComponent (Component)

        /// <summary>
        /// Gets component attached to the foremost child of origin component.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost child component.</returns>
        public static T GetForemostComponentIn<T>(Component component, bool includeInactive = true) where T : Object
            => component ? component.GetComponentInChildren(typeof(T), includeInactive) as T : null;

        #endregion

        #region GetAllComponentsInChildren (Component)

        /// <summary>
        /// Gets all components attached to all children of origin component.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all child components.</returns>
        public static List<T> GetAllComponentsInChildrenOf<T>(Component component, bool includeInactive = true) where T : Object {
            if (!component) return null;
            List<T> allComponents = new();
            Component[] subComponents = component.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < subComponents.Length; i++) {
                if (subComponents[i].transform == component) continue;
                allComponents.Add(subComponents[i] as T);
            }

            return allComponents;
        }

        #endregion

        #region GetAllComponents (Component)

        /// <summary>
        /// Gets all components attached to origin component and all its children.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all components.</returns>
        public static List<T> GetAllComponentsIn<T>(Component component, bool includeInactive = true) where T : Object {
            if (!component) return null;
            List<T> allComponents = new();
            Component[] subComponents = component.GetComponentsInChildren(typeof(T), includeInactive);
            for (int i = 0; i < subComponents.Length; i++) allComponents.Add(subComponents[i] as T);

            return allComponents;
        }

        #endregion

        #region GetForemostComponentInParents (Component)

        /// <summary>
        /// Gets component attached to the foremost parent of origin component.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive parents.</param>
        /// <returns>Foremost parent component.</returns>
        public static T GetForemostComponentInParentsOf<T>(Component component, bool includeInactive = true) where T : Object {
            if (!component) return null;
            Transform parent = component.transform.parent;

            while (parent) {
                T parentComponent = parent.GetComponent<T>();

                if (parentComponent && (parent.gameObject.activeSelf || includeInactive)) return parentComponent;
                parent = parent.parent;
            }

            return null;
        }

        #endregion

        #region GetAllComponentsInParents (Component)

        /// <summary>
        /// Gets all components attached to all parents of origin component.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive parents.</param>
        /// <returns>List of all parent components.</returns>
        public static List<T> GetAllComponentsInParentsOf<T>(Component component, bool includeInactive = true) {
            if (!component) return null;
            List<T> allComponents = new();
            Transform parent = component.transform.parent;

            while (parent) {
                T parentComponent = parent.GetComponent<T>();
                if (parentComponent != null && (parent.gameObject.activeSelf || includeInactive)) allComponents.Add(parentComponent);
                parent = parent.parent;
            }

            return allComponents;
        }

        #endregion

        #region GetDirectChildren (Component)

        /// <summary>
        /// Gets only the direct children of the origin component.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all children.</returns>
        public static List<Component> GetDirectChildrenOf(Component component, bool includeInactive = true) {
            if (!component) return null;
            Transform transform = component.transform;
            List<Component> children = new();

            for (int i = 0; i < transform.childCount; i++) {
                Transform child = transform.GetChild(i);
                if (child.gameObject.activeSelf || includeInactive) children.Add(child);
            }

            return children;
        }

        #endregion

        #region GetAllChildren (Component)

        /// <summary>
        /// Gets all children, grandchildren and so on, from origin component.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all children.</returns>
        public static List<Component> GetAllChildrenOf(Component component, bool includeInactive = true)
            => GetAllComponentsInChildrenOf<Component>(component, includeInactive);

        #endregion

        #region GetForemostTaggedChild (Component)

        /// <summary>
        /// Gets the foremost child, grandchild and so on, by tag.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost tagged child.</returns>
        public static Component GetForemostTaggedChildOf(Component component, string tag,
            bool includeInactive = true) {
            if (!component) return null;

            List<Component> children = GetAllChildrenOf(component, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (children[i].CompareTag(tag))
                    return children[i];

            return null;
        }

        #endregion

        #region GetAllTaggedChildren (Component)

        /// <summary>
        /// Gets all children, grandchildren and so on, by tag.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all tagged children.</returns>
        public static List<Component> GetAllTaggedChildrenOf(Component component, string tag,
            bool includeInactive = true) {
            if (!component) return null;
            List<Component> taggedChildren = new();
            List<Component> children = GetAllChildrenOf(component, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (children[i].CompareTag(tag))
                    taggedChildren.Add(children[i]);

            return taggedChildren;
        }

        #endregion

        #region GetForemostLayeredChild (Component)

        /// <summary>
        /// Gets the foremost child, grandchild and so on, by layer.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost layered child.</returns>
        public static Component GetForemostLayeredChildOf(Component component, LayerMask layerMask, bool includeInactive = true) {
            if (!component || layerMask.value == 0) return null;
            List<Component> children = GetAllChildrenOf(component, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (((1 << children[i].gameObject.layer) & layerMask) != 0)
                    return children[i];

            return null;
        }

        #endregion

        #region GetAllLayeredChildren (Component)

        /// <summary>
        /// Gets all children, grandchildren and so on, by layer.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all layered children.</returns>
        public static List<Component> GetAllLayeredChildrenOf(Component component, LayerMask layerMask, bool includeInactive = true) {
            if (!component || layerMask.value == 0) return null;
            List<Component> taggedChildren = new();
            List<Component> children = GetAllChildrenOf(component, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (((1 << children[i].gameObject.layer) & layerMask) != 0)
                    taggedChildren.Add(children[i]);

            return taggedChildren;
        }

        #endregion

        #region GetForemostTaggedComponentInChildren (Component)

        /// <summary>
        /// Gets component attached to the foremost tagged child of origin component.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost tagged child component.</returns>
        public static T GetForemostTaggedComponentInChildrenOf<T>(Component component, string tag, bool includeInactive = true)
            where T : Object {
            if (!component) return null;
            Component[] components = component.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (components[i].CompareTag(tag))
                    return components[i] as T;

            return null;
        }

        #endregion

        #region GetAllTaggedComponentsInChildren (Component)

        /// <summary>
        /// Gets all components attached to all tagged children of origin component.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all tagged child components.</returns>
        public static List<T> GetAllTaggedComponentsInChildrenOf<T>(Component component, string tag, bool includeInactive = true)
            where T : Object {
            if (!component) return null;
            List<T> taggedComponents = new();
            Component[] components = component.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (components[i].CompareTag(tag))
                    taggedComponents.Add(components[i] as T);

            return taggedComponents;
        }

        #endregion

        #region GetForemostLayeredComponentInChildren (Component)

        /// <summary>
        /// Gets component attached to the foremost layered child of origin component.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost layered child component.</returns>
        public static T GetForemostLayeredComponentInChildrenOf<T>(Component component, LayerMask layerMask, bool includeInactive = true)
            where T : Object {
            if (!component || layerMask.value == 0) return null;
            Component[] components = component.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (((1 << components[i].gameObject.layer) & layerMask) != 0)
                    return components[i] as T;

            return null;
        }

        #endregion

        #region GetAllLayeredComponentsInChildren (Component)

        /// <summary>
        /// Gets all components attached to all layered children of origin component.
        /// </summary>
        /// <param name="component">Origin component.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all layered children.</returns>
        public static List<T> GetAllLayeredComponentsInChildrenOf<T>(Component component, LayerMask layerMask, bool includeInactive = true)
            where T : Object {
            if (!component || layerMask.value == 0) return null;
            List<T> layeredChildren = new();
            Component[] components = component.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (((1 << components[i].gameObject.layer) & layerMask) != 0)
                    layeredChildren.Add(components[i] as T);

            return layeredChildren;
        }

        #endregion

        #region IsLayer (Component)

        /// <summary>
        /// Checks if component is on the specified layer.
        /// </summary>
        /// <param name="component">Component whose layer to check.</param>
        /// <param name="layer">Layer name to check against.</param>
        public static bool IsLayerComponent(Component component, string layer) {
            LayerMask layerMask = LayerMask.GetMask(layer);

            if (layerMask.value == 0) return false;

            return (layerMask & (1 << component.gameObject.layer)) != 0;
        }

        /// <summary>
        /// Checks if component is on the specified layer.
        /// </summary>
        /// <param name="component">Component whose layer to check.</param>
        /// <param name="layerMask">LayerMask to check against.</param>
        public static bool IsLayerComponent(Component component, LayerMask layerMask) {
            if (layerMask.value == 0) return false;

            return (layerMask & (1 << component.gameObject.layer)) != 0;
        }

        #endregion

        #region SetLayer (Component)

        /// <summary>
        /// Set layer of component.
        /// </summary>
        /// <param name="component">Component whose layer to set.</param>
        /// <param name="layer">Layer to which to set component.</param>
        public static void SetLayerComponent(Component component, string layer) {
            LayerMask layerMask = LayerMask.GetMask(layer);

            if (layerMask.value == 0) return;
            component.gameObject.layer = layerMask;
        }

        /// <summary>
        /// Set layer recursively of component and children.
        /// </summary>
        /// <param name="component">Component whose layer and children's layers to set.</param>
        /// <param name="layer">Layer to which to set component and children.</param>
        public static void SetLayerRecursivelyComponent(Component component, string layer) {
            LayerMask layerMask = LayerMask.GetMask(layer);

            if (layerMask.value == 0) return;
            component.gameObject.layer = layerMask;
            Transform transform = component.transform;
            for (int i = 0; i < transform.childCount; i++) SetLayerRecursivelyComponent(transform.GetChild(i), layer);
        }

        /// <summary>
        /// Set layer of component.
        /// </summary>
        /// <param name="component">Component whose layer to set.</param>
        /// <param name="layerMask">LayerMask to which to set component.</param>
        public static void SetLayerComponent(Component component, LayerMask layerMask) {
            if (layerMask.value == 0) return;
            component.gameObject.layer = Mathf.RoundToInt(Mathf.Log(layerMask.value, 2));
        }

        /// <summary>
        /// Set layer recursively of component and children.
        /// </summary>
        /// <param name="component">Component whose layer and children's layers to set.</param>
        /// <param name="layerMask">LayerMask to which to set component and children.</param>
        public static void SetLayerRecursivelyComponent(Component component, LayerMask layerMask) {
            if (layerMask.value == 0) return;
            component.gameObject.layer = Mathf.RoundToInt(Mathf.Log(layerMask.value, 2));
            Transform transform = component.transform;
            for (int i = 0; i < transform.childCount; i++) SetLayerRecursivelyComponent(transform.GetChild(i), layerMask);
        }

        #endregion

        #region NameAfterType (Component)

        /// <summary>
        /// Renames the component's GameObject to the component's runtime type name.
        /// </summary>
        /// <typeparam name="T">The component type, inferred from the call site.</typeparam>
        /// <param name="component">The component whose GameObject is renamed. Safe to pass null or a destroyed object.</param>
        /// <returns>The same component, for chaining.</returns>
        public static T NameAfterTypeComponent<T>(T component) where T : Component {
            Component c = component;

            if (!c) return component;

            c.gameObject.name = c.GetType().Name;

            return component;
        }

        /// <summary>
        /// Renames the component's GameObject to its runtime type name plus a suffix read from the component.
        /// </summary>
        /// <typeparam name="T">The component type, inferred from the call site.</typeparam>
        /// <param name="component">The component whose GameObject is renamed. Safe to pass null or a destroyed object.</param>
        /// <param name="suffix">Selector for the value appended to the type name.</param>
        /// <param name="separator">Text placed between the type name and the suffix.</param>
        /// <returns>The same component, for chaining.</returns>
        public static T NameAfterTypeComponent<T>(T component, Func<T, object> suffix, string separator = "_")
            where T : Component {
            Component c = component;

            if (c == null) return component;

            c.gameObject.name = $"{c.GetType().Name}{separator}{suffix(component)}";

            return component;
        }

        #endregion

        #region InstantiateChild (GameObject)

        /// <summary>
        /// Instantiates a prefab as a child of the given gameObject with optional position and rotation overrides.
        /// </summary>
        /// <param name="parent">Parent of the instantiated prefab.</param>
        /// <param name="prefab">Prefab to instantiate.</param>
        /// <param name="position">World position. Defaults to the parent's position.</param>
        /// <param name="rotation">World rotation. Defaults to the parent's rotation.</param>
        /// <returns>Instantiated GameObject.</returns>
        public static GameObject InstantiateChild(GameObject parent, GameObject prefab, Vector3? position = null, Quaternion? rotation = null)
            => Object.Instantiate(prefab, position ?? parent.transform.position, rotation ?? parent.transform.rotation, parent.transform);

        /// <summary>
        /// Instantiates a UI prefab as a child and sets its <see cref="RectTransform.anchoredPosition"/>.
        /// </summary>
        /// <param name="parent">Parent of the instantiated prefab.</param>
        /// <param name="prefab">Prefab to instantiate.</param>
        /// <param name="anchoredPosition">Anchored position to apply to the RectTransform.</param>
        /// <returns>Instantiated GameObject.</returns>
        public static GameObject InstantiateChildGui(GameObject parent, GameObject prefab, Vector2 anchoredPosition) {
            GameObject go = InstantiateChild(parent, prefab);
            go.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;

            return go;
        }

        #endregion

        #region InstantiateEmpty (GameObject)

        /// <summary>
        /// Creates an empty GameObject with a given name, sets its parent.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <param name="name">Name of the GameObject.</param>
        /// <returns>The created GameObject.</returns>
        public static GameObject InstantiateEmpty(GameObject parent, string name = "GameObject")
            => InstantiateEmpty(parent, name, parent.transform.position, parent.transform.rotation);

        /// <summary>
        /// Creates an empty GameObject with a given name under the given gameObject and applies local position and rotation.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <param name="name">Name of the GameObject.</param>
        /// <param name="position">Local position relative to parent.</param>
        /// <param name="rotation">Local rotation relative to parent.</param>
        /// <returns>The created GameObject.</returns>
        public static GameObject InstantiateEmpty(GameObject parent, string name, Vector3 position, Quaternion rotation = default) {
            GameObject go = new(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.position = position;
            go.transform.rotation = rotation;

            return go;
        }

        #endregion

        #region AddComponentOnChildEmpty (GameObject)

        /// <summary>
        /// Creates a new empty child GameObject under the given gameObject and adds a component of type T to it.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <typeparam name="T">Component type to add.</typeparam>
        /// <returns>The newly added component.</returns>
        public static T AddComponentOnChildEmpty<T>(GameObject parent) where T : Component
            => InstantiateEmpty(parent, typeof(T).Name, parent.transform.position, parent.transform.rotation).AddComponent<T>();

        /// <summary>
        /// Creates an empty UI GameObject as a child and sets its <see cref="RectTransform.anchoredPosition"/>.
        /// </summary>
        /// <param name="parent">Parent of new GameObject.</param>
        /// <param name="name">Name of the GameObject.</param>
        /// <param name="anchoredPosition">Anchored position to apply to the RectTransform.</param>
        /// <returns>The created GameObject.</returns>
        public static GameObject InstantiateEmptyUI(GameObject parent, string name, Vector2 anchoredPosition) {
            GameObject go = InstantiateEmpty(parent, name);
            go.AddComponent<RectTransform>().anchoredPosition = anchoredPosition;

            return go;
        }

        #endregion

        #region AddConfiguredCollider (GameObject)

        /// <summary>
        /// Adds a collider on the given gameObject and configures it with the appropriate collider data.
        /// </summary>
        /// <param name="gameObject">GameObject to add the collider on.</param>
        /// <param name="colliderData">Collider data on how to configure the new collider.</param>
        /// <returns>The newly added collider.</returns>
        public static Collider AddConfiguredCollider(GameObject gameObject, ColliderData colliderData) {
            switch (colliderData.colliderType) {
                case ColliderType.Box: {
                    BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
                    boxCollider.isTrigger = colliderData.isTrigger;
                    boxCollider.center = colliderData.center;
                    boxCollider.size = colliderData.size;

                    return boxCollider;
                }

                case ColliderType.Sphere: {
                    SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
                    sphereCollider.isTrigger = colliderData.isTrigger;
                    sphereCollider.center = colliderData.center;
                    sphereCollider.radius = colliderData.radius;

                    return sphereCollider;
                }

                case ColliderType.Capsule: {
                    CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
                    capsuleCollider.isTrigger = colliderData.isTrigger;
                    capsuleCollider.center = colliderData.center;
                    capsuleCollider.radius = colliderData.radius;
                    capsuleCollider.height = colliderData.height;
                    capsuleCollider.direction = (int)colliderData.direction;

                    return capsuleCollider;
                }

                default: {
                    throw new ArgumentOutOfRangeException(nameof(colliderData.colliderType), colliderData.colliderType, "Unsupported collider type.");
                }
            }
        }

        #endregion

        #region GetOrAddComponent (GameObject)

        /// <summary>
        /// Tries to get component on gameObject, if the component does not exist it adds the component of the gameObject.
        /// </summary>
        /// <param name="gameObject">GameObject to ensure component on.</param>
        /// <typeparam name="T">Type of component to ensure on gameObject.</typeparam>
        /// <returns>Component to ensure on gameObject.</returns>
        public static T GetOrAddComponent<T>(GameObject gameObject) where T : Component {
            if (!gameObject.TryGetComponent(out T component)) component = gameObject.AddComponent<T>();

            return component;
        }

        #endregion

        #region GetForemostComponentInChildren (GameObject)

        /// <summary>
        /// Gets component attached to the foremost child of origin gameObject.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="gameObject">Origin gameObject.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost child component.</returns>
        public static T GetForemostComponentInChildrenOf<T>(GameObject gameObject, bool includeInactive = true) where T : Object {
            if (!gameObject) return null;
            T myComponent = gameObject.GetComponent<T>();
            Component[] components = gameObject.GetComponentsInChildren(typeof(T), includeInactive);

            return !IsNullOrEmpty(components) ? components[!myComponent ? 0 : 1] as T : null;
        }

        #endregion

        #region GetForemostComponent (GameObject)

        /// <summary>
        /// Gets component attached to the foremost child of origin gameObject.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="gameObject">Origin gameObject.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost child component.</returns>
        public static T GetForemostComponentIn<T>(GameObject gameObject, bool includeInactive = true) where T : Object
            => gameObject ? gameObject.GetComponentInChildren(typeof(T), includeInactive) as T : null;

        #endregion

        #region GetAllComponentsInChildren (GameObject)

        /// <summary>
        /// Gets all components attached to all children of origin gameObject.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="gameObject">Origin gameObject.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all child components.</returns>
        public static List<T> GetAllComponentsInChildrenOf<T>(GameObject gameObject, bool includeInactive = true) where T : Object {
            if (!gameObject) return null;
            List<T> allComponents = new();
            Component[] subComponents = gameObject.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < subComponents.Length; i++) {
                if (subComponents[i].gameObject == gameObject) continue;
                allComponents.Add(subComponents[i] as T);
            }

            return allComponents;
        }

        #endregion

        #region GetAllComponents (GameObject)

        /// <summary>
        /// Gets all components attached to origin component and all its children.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="gameObject">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all components.</returns>
        public static List<T> GetAllComponentsIn<T>(GameObject gameObject, bool includeInactive = true) where T : Object {
            if (!gameObject) return null;
            List<T> allComponents = new();
            Component[] subComponents = gameObject.GetComponentsInChildren(typeof(T), includeInactive);
            for (int i = 0; i < subComponents.Length; i++) allComponents.Add(subComponents[i] as T);

            return allComponents;
        }

        #endregion

        #region GetForemostComponentInParents (GameObject)

        /// <summary>
        /// Gets component attached to the foremost parent of origin gameObject.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="gameObject">Origin gameObject.</param>
        /// <param name="includeInactive">Include inactive parents.</param>
        /// <returns>Foremost parent component.</returns>
        public static T GetForemostComponentInParentsOf<T>(GameObject gameObject, bool includeInactive = true) where T : Object {
            if (!gameObject) return null;
            Transform parent = gameObject.transform.parent;

            while (parent) {
                T parentComponent = parent.GetComponent<T>();

                if (parentComponent && (parent.gameObject.activeSelf || includeInactive)) return parentComponent;
                parent = parent.parent;
            }

            return null;
        }

        #endregion

        #region GetAllComponentsInParents (GameObject)

        /// <summary>
        /// Gets component attached to the foremost parent of origin gameObject.
        /// </summary>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <param name="gameObject">Origin gameObject.</param>
        /// <param name="includeInactive">Include inactive parents.</param>
        /// <returns>List of all parent components.</returns>
        public static List<T> GetAllComponentsInParentsOf<T>(GameObject gameObject, bool includeInactive = true) {
            if (!gameObject) return null;
            List<T> allComponents = new();
            Transform parent = gameObject.transform.parent;

            while (parent) {
                T parentComponent = parent.GetComponent<T>();
                if (parentComponent != null && (parent.gameObject.activeSelf || includeInactive)) allComponents.Add(parentComponent);
                parent = parent.parent;
            }

            return allComponents;
        }

        #endregion

        #region GetDirectChildren (GameObject)

        /// <summary>
        /// Gets only the direct children of the origin component.
        /// </summary>
        /// <param name="gameObject">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all children.</returns>
        public static List<GameObject> GetDirectChildrenOf(GameObject gameObject, bool includeInactive = true) {
            if (!gameObject) return null;
            Transform transform = gameObject.transform;
            List<GameObject> children = new();

            for (int i = 0; i < transform.childCount; i++) {
                GameObject child = transform.GetChild(i).gameObject;
                if (child.activeSelf || includeInactive) children.Add(child);
            }

            return children;
        }

        #endregion

        #region GetAllChildren (GameObject)

        /// <summary>
        /// Gets all children, grandchildren and so on, from origin component.
        /// </summary>
        /// <param name="gameObject">Origin component.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all children.</returns>
        public static List<GameObject> GetAllChildrenOf(GameObject gameObject, bool includeInactive = true) {
            if (!gameObject) return null;

            Transform[] transforms = gameObject.GetComponentsInChildren<Transform>(includeInactive);
            List<GameObject> result = new(transforms.Length);

            for (int i = 0; i < transforms.Length; i++) {
                if (transforms[i] == gameObject.transform) continue;
                result.Add(transforms[i].gameObject);
            }

            return result;
        }

        #endregion

        #region GetForemostTaggedChild (GameObject)

        /// <summary>
        /// Gets the foremost child, grandchild and so on, by tag.
        /// </summary>
        /// <param name="gameObject">Origin object.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>The foremost tagged child, or null if none found.</returns>
        public static GameObject GetForemostTaggedChildOf(GameObject gameObject, string tag,
            bool includeInactive = true) {
            if (!gameObject) return null;
            List<GameObject> children = GetAllChildrenOf(gameObject, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (children[i].CompareTag(tag))
                    return children[i];

            return null;
        }

        #endregion

        #region GetAllTaggedChildren (GameObject)

        /// <summary>
        /// Gets all children, grandchildren and so on, by tag.
        /// </summary>
        /// <param name="gameObject">Origin component.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>A list of all tagged children.</returns>
        public static List<GameObject> GetAllTaggedChildrenOf(GameObject gameObject, string tag,
            bool includeInactive = true) {
            if (!gameObject) return null;
            List<GameObject> taggedChildren = new();
            List<GameObject> children = GetAllChildrenOf(gameObject, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (children[i].CompareTag(tag))
                    taggedChildren.Add(children[i]);

            return taggedChildren;
        }

        #endregion

        #region GetForemostLayeredChild (GameObject)

        /// <summary>
        /// Gets the foremost child, grandchild and so on, by layer.
        /// </summary>
        /// <param name="gameObject">Origin object.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>The foremost layered child, or null if none found.</returns>
        public static GameObject GetForemostLayeredChildOf(GameObject gameObject, LayerMask layerMask, bool includeInactive = true) {
            if (!gameObject || layerMask.value == 0) return null;
            List<GameObject> children = GetAllChildrenOf(gameObject, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (((1 << children[i].layer) & layerMask) != 0)
                    return children[i];

            return null;
        }

        #endregion

        #region GetAllLayeredChildren (GameObject)

        /// <summary>
        /// Gets all children, grandchildren and so on, by layer.
        /// </summary>
        /// <param name="gameObject">Origin component.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>A list of all layered children.</returns>
        public static List<GameObject> GetAllLayeredChildrenOf(GameObject gameObject, LayerMask layerMask, bool includeInactive = true) {
            if (!gameObject || layerMask.value == 0) return null;
            List<GameObject> layeredChildren = new();
            List<GameObject> children = GetAllChildrenOf(gameObject, includeInactive);

            for (int i = 0; i < children.Count; i++)
                if (((1 << children[i].layer) & layerMask) != 0)
                    layeredChildren.Add(children[i]);

            return layeredChildren;
        }

        #endregion

        #region GetForemostTaggedComponentInChildren (GameObject)

        /// <summary>
        /// Gets component attached to the foremost tagged child of origin object.
        /// </summary>
        /// <param name="gameObject">Origin object.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>Foremost tagged child component.</returns>
        public static T GetForemostTaggedComponentInChildrenOf<T>(GameObject gameObject, string tag, bool includeInactive = true)
            where T : Object {
            if (!gameObject) return null;
            Component[] components = gameObject.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (components[i].CompareTag(tag))
                    return components[i] as T;

            return null;
        }

        #endregion

        #region GetAllTaggedComponentsInChildren (GameObject)

        /// <summary>
        /// Gets all components attached to all tagged children of origin object.
        /// </summary>
        /// <param name="gameObject">Origin object.</param>
        /// <param name="tag">Target tag.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all tagged children.</returns>
        public static List<T> GetAllTaggedComponentsInChildrenOf<T>(GameObject gameObject, string tag, bool includeInactive = true)
            where T : Object {
            if (!gameObject) return null;
            List<T> taggedComponents = new();
            Component[] components = gameObject.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (components[i].CompareTag(tag))
                    taggedComponents.Add(components[i] as T);

            return taggedComponents;
        }

        #endregion

        #region GetForemostLayeredComponentInChildren (GameObject)

        /// <summary>
        /// Gets component attached to the foremost layered child of origin object.
        /// </summary>
        /// <param name="gameObject">Origin object.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>The foremost layered child, or null if none found.</returns>
        public static T GetForemostLayeredComponentInChildrenOf<T>(GameObject gameObject, LayerMask layerMask, bool includeInactive = true)
            where T : Object {
            if (!gameObject || layerMask.value == 0) return null;
            Component[] components = gameObject.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (((1 << components[i].gameObject.layer) & layerMask) != 0)
                    return components[i] as T;

            return null;
        }

        #endregion

        #region GetAllLayeredComponentsInChildren (GameObject)

        /// <summary>
        /// Gets all components attached to all layered children of origin object.
        /// </summary>
        /// <param name="gameObject">Origin object.</param>
        /// <param name="layerMask">Target layer mask.</param>
        /// <param name="includeInactive">Include inactive children.</param>
        /// <returns>List of all layered children.</returns>
        public static List<T> GetAllLayeredComponentsInChildrenOf<T>(GameObject gameObject, LayerMask layerMask, bool includeInactive = true)
            where T : Object {
            if (!gameObject || layerMask.value == 0) return null;
            List<T> layeredChildren = new();
            Component[] components = gameObject.GetComponentsInChildren(typeof(T), includeInactive);

            for (int i = 0; i < components.Length; i++)
                if (((1 << components[i].gameObject.layer) & layerMask) != 0)
                    layeredChildren.Add(components[i] as T);

            return layeredChildren;
        }

        #endregion

        #region IsLayer (GameObject)

        /// <summary>
        /// Checks if gameObject is on the specified layer.
        /// </summary>
        /// <param name="gameObject">GameObject whose layer to check.</param>
        /// <param name="layer">Layer name to check against.</param>
        public static bool IsLayer(GameObject gameObject, string layer) {
            LayerMask layerMask = LayerMask.GetMask(layer);

            if (layerMask.value == 0) return false;

            return (LayerMask.NameToLayer(layer) & (1 << gameObject.layer)) != 0;
        }

        /// <summary>
        /// Checks if gameObject is on the specified layer.
        /// </summary>
        /// <param name="gameObject">GameObject whose layer to check.</param>
        /// <param name="layerMask">LayerMask to check against.</param>
        public static bool IsLayer(GameObject gameObject, LayerMask layerMask) {
            if (layerMask.value == 0) return false;

            return (layerMask & (1 << gameObject.layer)) != 0;
        }

        #endregion

        #region SetLayer (GameObject)

        /// <summary>
        /// Set layer of gameObject.
        /// </summary>
        /// <param name="gameObject">GameObject whose layer to set.</param>
        /// <param name="layer">Layer to which to set gameObject.</param>
        public static void SetLayer(GameObject gameObject, string layer) {
            LayerMask layerMask = LayerMask.GetMask(layer);

            if (layerMask.value == 0) return;
            gameObject.layer = layerMask;
        }

        /// <summary>
        /// Set layer recursively of gameObject and children.
        /// </summary>
        /// <param name="gameObject">GameObject whose layer and children's layers to set.</param>
        /// <param name="layer">Layer to which to set gameObject and children.</param>
        public static void SetLayerRecursively(GameObject gameObject, string layer) {
            LayerMask layerMask = LayerMask.GetMask(layer);

            if (layerMask.value == 0) return;
            gameObject.layer = layerMask;
            Transform transform = gameObject.transform;
            for (int i = 0; i < transform.childCount; i++) SetLayerRecursively(transform.GetChild(i).gameObject, layer);
        }

        /// <summary>
        /// Set layer of gameObject.
        /// </summary>
        /// <param name="gameObject">GameObject whose layer to set.</param>
        /// <param name="layerMask">LayerMask to which to set gameObject.</param>
        public static void SetLayer(GameObject gameObject, LayerMask layerMask) {
            if (layerMask.value == 0) return;
            gameObject.layer = Mathf.RoundToInt(Mathf.Log(layerMask.value, 2));
        }

        /// <summary>
        /// Set layer recursively of gameObject and children.
        /// </summary>
        /// <param name="gameObject">GameObject whose layer and children's layers to set.</param>
        /// <param name="layerMask">LayerMask to which to set gameObject and children.</param>
        public static void SetLayerRecursively(GameObject gameObject, LayerMask layerMask) {
            if (layerMask.value == 0) return;
            gameObject.layer = Mathf.RoundToInt(Mathf.Log(layerMask.value, 2));
            Transform transform = gameObject.transform;
            for (int i = 0; i < transform.childCount; i++) SetLayerRecursively(transform.GetChild(i).gameObject, layerMask);
        }

        #endregion

        #region NameAfterType (GameObject)

        /// <summary>
        /// Renames the GameObject to the runtime type name of its <typeparamref name="T"/> component,
        /// falling back to <typeparamref name="T"/> itself when no such component is attached.
        /// </summary>
        /// <typeparam name="T">The component type to look up.</typeparam>
        /// <param name="go">The GameObject to rename. Safe to pass null or a destroyed object.</param>
        /// <returns>The same GameObject, for chaining.</returns>
        public static GameObject NameAfterType<T>(GameObject go) where T : Component {
            if (!go) return go;

            T component = go.GetComponent<T>();
            go.name = component ? component.GetType().Name : typeof(T).Name;

            return go;
        }

        /// <summary>
        /// Renames the GameObject to the runtime type name of its <typeparamref name="T"/> component
        /// plus a suffix read from that component, falling back to <typeparamref name="T"/> itself
        /// when no such component is attached.
        /// </summary>
        /// <typeparam name="T">The component type to look up.</typeparam>
        /// <param name="go">The GameObject to rename. Safe to pass null or a destroyed object.</param>
        /// <param name="suffix">Selector for the value appended to the type name. Skipped when the component is missing.</param>
        /// <param name="separator">Text placed between the type name and the suffix.</param>
        /// <returns>The same GameObject, for chaining.</returns>
        public static GameObject NameAfterType<T>(GameObject go, Func<T, object> suffix, string separator = "_")
            where T : Component {
            if (go == null) return go;

            T component = go.GetComponent<T>();

            go.name = component != null
                ? $"{component.GetType().Name}{separator}{suffix(component)}"
                : typeof(T).Name;

            return go;
        }

        #endregion

        #region SetOffset (RectTransform)

        /// <summary>
        /// Sets the "Left" offset value of the RectTransform using offsetMin.
        /// </summary>
        /// <param name="rectTransform">RectTransform whose "Left" offset value to set.</param>
        /// <param name="left">New "Left" offset value.</param>
        public static void SetLeft(RectTransform rectTransform, float left) => rectTransform.offsetMin = new Vector2(left, rectTransform.offsetMin.y);

        /// <summary>
        /// Sets the "Right" offset value of the RectTransform using offsetMax.
        /// </summary>
        /// <param name="rectTransform">RectTransform whose "Right" offset value to set.</param>
        /// <param name="right">New "Right" offset value.</param>
        public static void SetRight(RectTransform rectTransform, float right) => rectTransform.offsetMax = new Vector2(-right, rectTransform.offsetMax.y);

        /// <summary>
        /// Sets the "Top" offset value of the RectTransform using offsetMax.
        /// </summary>
        /// <param name="rectTransform">RectTransform whose "Top" offset value to set.</param>
        /// <param name="top">New "Top" offset value.</param>
        public static void SetTop(RectTransform rectTransform, float top) => rectTransform.offsetMax = new Vector2(rectTransform.offsetMax.x, -top);

        /// <summary>
        /// Sets the "Bottom" offset value of the RectTransform using offsetMin.
        /// </summary>
        /// <param name="rectTransform">RectTransform whose "Bottom" offset value to set.</param>
        /// <param name="bottom">New "Bottom" offset value.</param>
        public static void SetBottom(RectTransform rectTransform, float bottom) => rectTransform.offsetMin = new Vector2(rectTransform.offsetMin.x, bottom);

        #endregion

        #region ColliderType

        private static readonly Dictionary<ColliderType, Type> ColliderTypes = new() {
            { ColliderType.Sphere, typeof(SphereCollider) },
            { ColliderType.Box, typeof(BoxCollider) },
            { ColliderType.Capsule, typeof(CapsuleCollider) }
        };

        public static bool IsColliderType(Collider current, ColliderType colliderType) {
            if (!current) return false;

            return current.GetType() == ColliderTypes[colliderType];
        }

        public static Type GetColliderType(ColliderType colliderType) => ColliderTypes[colliderType];

        public static bool IsColliderType(Collider current, string colliderType) {
            if (!current) return false;

            return current.GetType() == ColliderTypes[Enum.Parse<ColliderType>(colliderType, true)];
        }

        public static Type GetColliderTypeFromString(string colliderType) => ColliderTypes[Enum.Parse<ColliderType>(colliderType, true)];

        [Serializable]
        public struct ColliderData {

            public ColliderType colliderType;
            public bool isTrigger;
            public Vector3 center;
            public Vector3 size;
            public float radius;
            public float height;
            public Axes direction;

        }

        private static bool IsColliderConfigured(Collider collider, ColliderData data) {
            switch (data.colliderType) {
                case ColliderType.Box: {
                    if (collider is not BoxCollider box) return false;

                    return box.center == data.center && box.size == data.size;
                }

                case ColliderType.Sphere: {
                    if (collider is not SphereCollider sphere) return false;

                    return sphere.center == data.center && Mathf.Approximately(sphere.radius, data.radius);
                }

                case ColliderType.Capsule: {
                    if (collider is not CapsuleCollider capsule) return false;

                    return capsule.center == data.center
                           && Mathf.Approximately(capsule.radius, data.radius)
                           && Mathf.Approximately(capsule.height, data.height)
                           && capsule.direction == (int)data.direction;
                }

                default: return false;
            }
        }

        public static bool IsColliderListConfigured(List<Collider> colliders, List<ColliderData> data) {
            if (colliders.Count != data.Count) return false;

            for (int i = 0; i < colliders.Count; i++)
                if (!IsColliderConfigured(colliders[i], data[i]))
                    return false;

            return true;
        }

        #endregion

        #region FormatMesh

        private static readonly HashSet<Mesh> BakedSmoothNormalMeshes = new();
        private static readonly Dictionary<(Mesh, int), Mesh> SubdividedMeshCache = new();

        /// <summary>
        /// Subdivides every triangle in a mesh by splitting each edge at its midpoint,
        /// turning each triangle into four. Repeats for the given number of iterations.
        /// Normals are recalculated after subdivision. Results are cached per source mesh.
        /// </summary>
        /// <param name="sourceMesh">Mesh to subdivide.</param>
        /// <param name="iterations">Number of subdivision passes. Each pass quadruples the triangle count.</param>
        /// <returns>A cached subdivided mesh.</returns>
        public static Mesh SubdivideMesh(Mesh sourceMesh, int iterations = 1) {
            if (!sourceMesh || iterations <= 0) return sourceMesh;

            (Mesh sourceMesh, int iterations) key = (sourceMesh, iterations);

            if (SubdividedMeshCache.TryGetValue(key, out Mesh cached) && cached) return cached;

            List<Vector3> positions = new(sourceMesh.vertices);
            List<int> triangles = new(sourceMesh.triangles);

            for (int iter = 0; iter < iterations; iter++) {
                Dictionary<long, int> midpointCache = new();
                List<int> newTriangles = new(triangles.Count * 4);

                for (int i = 0; i < triangles.Count; i += 3) {
                    int v0 = triangles[i];
                    int v1 = triangles[i + 1];
                    int v2 = triangles[i + 2];

                    int m01 = GetMidpoint(v0, v1, positions, midpointCache);
                    int m12 = GetMidpoint(v1, v2, positions, midpointCache);
                    int m20 = GetMidpoint(v2, v0, positions, midpointCache);

                    newTriangles.Add(v0);
                    newTriangles.Add(m01);
                    newTriangles.Add(m20);
                    newTriangles.Add(v1);
                    newTriangles.Add(m12);
                    newTriangles.Add(m01);
                    newTriangles.Add(v2);
                    newTriangles.Add(m20);
                    newTriangles.Add(m12);
                    newTriangles.Add(m01);
                    newTriangles.Add(m12);
                    newTriangles.Add(m20);
                }

                triangles = newTriangles;
            }

            Mesh mesh = new() {
                name = sourceMesh.name + "_Subdivided",
                indexFormat = positions.Count > 65000
                    ? UnityEngine.Rendering.IndexFormat.UInt32
                    : UnityEngine.Rendering.IndexFormat.UInt16
            };

            mesh.SetVertices(positions);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            SubdividedMeshCache[key] = mesh;

            return mesh;
        }

        /// <summary>
        /// Bakes smoothed normals into the tangent channel of a mesh.
        /// Vertices sharing the same position have their normals averaged so that
        /// inverted-hull outlines stay sealed at hard edges. Each mesh is only
        /// processed once per session.
        /// </summary>
        /// <param name="mesh">Mesh whose tangents will be overwritten with smoothed normals.</param>
        public static void BakeSmoothNormals(Mesh mesh) {
            if (!mesh) return;
            if (!BakedSmoothNormalMeshes.Add(mesh)) return;

            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int vertexCount = vertices.Length;

            Dictionary<Vector3, Vector3> averagedNormals = new(vertexCount);

            for (int i = 0; i < vertexCount; i++) {
                Vector3 key = RoundVertex(vertices[i]);

                if (averagedNormals.ContainsKey(key))
                    averagedNormals[key] += normals[i];
                else
                    averagedNormals[key] = normals[i];
            }

            Vector4[] tangents = new Vector4[vertexCount];

            for (int i = 0; i < vertexCount; i++) {
                Vector3 key = RoundVertex(vertices[i]);
                Vector3 smoothed = averagedNormals[key].normalized;
                tangents[i] = new Vector4(smoothed.x, smoothed.y, smoothed.z, 1f);
            }

            mesh.tangents = tangents;
        }

        private static Vector3 RoundVertex(Vector3 v) {
            const float precision = 1e4f;

            return new Vector3(
                Mathf.Round(v.x * precision) / precision,
                Mathf.Round(v.y * precision) / precision,
                Mathf.Round(v.z * precision) / precision
            );
        }

        private static int GetMidpoint(int a, int b, List<Vector3> positions, Dictionary<long, int> cache) {
            long key = Key(a, b);

            if (cache.TryGetValue(key, out int mid)) return mid;

            mid = positions.Count;
            positions.Add((positions[a] + positions[b]) * 0.5f);
            cache[key] = mid;

            return mid;
        }

        /// <summary>
        /// Decimates a mesh to the desired quality.
        /// </summary>
        /// <param name="sourceMesh">Mesh to decimate.</param>
        /// <param name="quality">Roughly the fraction of the original triangle count to keep.</param>
        /// <returns>Decimated mesh</returns>
        public static Mesh DecimateMesh(Mesh sourceMesh, float quality = 0.5f) {
            quality = Mathf.Clamp01(quality);

            Vector3[] srcPos = sourceMesh.vertices;
            Vector2[] srcUV = sourceMesh.uv;
            int[] srcTris = sourceMesh.triangles;
            bool hasUV = srcUV != null && srcUV.Length == srcPos.Length;

            int vCount = srcPos.Length;
            Vector3[] pos = (Vector3[])srcPos.Clone();
            Vector2[] uv = hasUV ? (Vector2[])srcUV.Clone() : new Vector2[vCount];

            int triCount = srcTris.Length / 3;
            int[][] tris = new int[triCount][];
            bool[] triDeleted = new bool[triCount];
            for (int i = 0; i < triCount; i++) tris[i] = new[] { srcTris[i * 3], srcTris[i * 3 + 1], srcTris[i * 3 + 2] };

            List<int>[] vertTris = new List<int>[vCount];
            for (int i = 0; i < vCount; i++) vertTris[i] = new List<int>();

            for (int t = 0; t < triCount; t++)
                foreach (int v in tris[t])
                    vertTris[v].Add(t);

            // Build per-vertex quadrics from adjacent face planes
            Quadric[] quadrics = new Quadric[vCount];

            for (int t = 0; t < triCount; t++) {
                int a = tris[t][0], b = tris[t][1], c = tris[t][2];
                Vector3 n = Vector3.Cross(pos[b] - pos[a], pos[c] - pos[a]);

                if (n.sqrMagnitude < 1e-12f) continue;
                n.Normalize();
                Quadric q = Quadric.FromPlane(n, pos[a]);
                quadrics[a] += q;
                quadrics[b] += q;
                quadrics[c] += q;
            }

            // Penalize border edges (used by exactly one triangle) so open meshes and UV seams don't collapse inward unchecked
            Dictionary<long, int> edgeFaceCount = new();

            for (int t = 0; t < triCount; t++) {
                int a = tris[t][0], b = tris[t][1], c = tris[t][2];
                CountEdge(edgeFaceCount, a, b);
                CountEdge(edgeFaceCount, b, c);
                CountEdge(edgeFaceCount, c, a);
            }

            for (int t = 0; t < triCount; t++) {
                int a = tris[t][0], b = tris[t][1], c = tris[t][2];
                Vector3 faceN = Vector3.Cross(pos[b] - pos[a], pos[c] - pos[a]).normalized;
                AddBorderPenalty(a, b, faceN, pos, quadrics, edgeFaceCount);
                AddBorderPenalty(b, c, faceN, pos, quadrics, edgeFaceCount);
                AddBorderPenalty(c, a, faceN, pos, quadrics, edgeFaceCount);
            }

            // Candidate edge set
            Dictionary<long, Edge> edges = new();
            HashSet<long>[] vertexEdges = new HashSet<long>[vCount];
            for (int i = 0; i < vCount; i++) vertexEdges[i] = new HashSet<long>();

            for (int t = 0; t < triCount; t++) {
                AddEdge(tris[t][0], tris[t][1]);
                AddEdge(tris[t][1], tris[t][2]);
                AddEdge(tris[t][2], tris[t][0]);
            }

            // Iterative edge collapse
            int targetTriCount = Mathf.Max(4, Mathf.RoundToInt(triCount * quality));
            int aliveTriCount = triCount;

            while (aliveTriCount > targetTriCount && edges.Count > 0) {
                Edge best = null;
                double bestCost = double.MaxValue;

                foreach (Edge e in edges.Values)
                    if (e.Cost < bestCost) {
                        bestCost = e.Cost;
                        best = e;
                    }

                if (best == null) break;

                int keep = best.V0;
                int remove = best.V1;

                pos[keep] = best.Target;
                quadrics[keep] += quadrics[remove];

                RemoveEdgesTouching(keep);
                RemoveEdgesTouching(remove);

                foreach (int t in vertTris[remove]) {
                    if (triDeleted[t]) continue;
                    int[] tri = tris[t];

                    for (int i = 0; i < 3; i++)
                        if (tri[i] == remove)
                            tri[i] = keep;

                    if (tri[0] == tri[1] || tri[1] == tri[2] || tri[2] == tri[0]) {
                        triDeleted[t] = true;
                        aliveTriCount--;
                    } else {
                        vertTris[keep].Add(t);
                    }
                }

                vertTris[remove].Clear();

                foreach (int t in vertTris[keep]) {
                    if (triDeleted[t]) continue;
                    AddEdge(tris[t][0], tris[t][1]);
                    AddEdge(tris[t][1], tris[t][2]);
                    AddEdge(tris[t][2], tris[t][0]);
                }
            }

            return BuildMesh(pos, uv, hasUV, tris, triDeleted, sourceMesh.name + "_LowPoly");

            void AddEdge(int a, int b) {
                if (a == b) return;
                long k = Key(a, b);

                if (edges.ContainsKey(k)) return;
                Edge e = new(a, b);
                ComputeCost(e, quadrics, pos);
                edges[k] = e;
                vertexEdges[a].Add(k);
                vertexEdges[b].Add(k);
            }

            void RemoveEdgesTouching(int v) {
                foreach (long k in vertexEdges[v])
                    if (edges.TryGetValue(k, out Edge e)) {
                        int other = e.V0 == v ? e.V1 : e.V0;
                        vertexEdges[other].Remove(k);
                        edges.Remove(k);
                    }

                vertexEdges[v].Clear();
            }
        }

        private static void CountEdge(Dictionary<long, int> counts, int a, int b) {
            long k = Key(a, b);
            counts.TryGetValue(k, out int c);
            counts[k] = c + 1;
        }

        private static void AddBorderPenalty(int a, int b, Vector3 faceNormal, Vector3[] pos, Quadric[] quadrics, Dictionary<long, int> edgeFaceCount) {
            long k = Key(a, b);

            if (edgeFaceCount[k] != 1) return; // not a border edge

            Vector3 edgeDir = pos[b] - pos[a];

            if (edgeDir.sqrMagnitude < 1e-12f) return;
            edgeDir.Normalize();
            Vector3 planeNormal = Vector3.Cross(edgeDir, faceNormal);

            if (planeNormal.sqrMagnitude < 1e-12f) return;
            planeNormal.Normalize();

            const double borderWeight = 100.0;
            Quadric q = Quadric.FromPlane(planeNormal, pos[a]) * borderWeight;
            quadrics[a] += q;
            quadrics[b] += q;
        }

        private static void ComputeCost(Edge e, Quadric[] quadrics, Vector3[] pos) {
            Quadric q = quadrics[e.V0] + quadrics[e.V1];
            Vector3 mid = (pos[e.V0] + pos[e.V1]) * 0.5f;

            double costA = q.Error(pos[e.V0]);
            double costB = q.Error(pos[e.V1]);
            double costM = q.Error(mid);

            if (costA <= costB && costA <= costM) {
                e.Cost = costA;
                e.Target = pos[e.V0];
            } else if (costB <= costA && costB <= costM) {
                e.Cost = costB;
                e.Target = pos[e.V1];
            } else {
                e.Cost = costM;
                e.Target = mid;
            }
        }

        private static long Key(int a, int b) => a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;

        private static Mesh BuildMesh(Vector3[] pos, Vector2[] uv, bool hasUV, int[][] tris, bool[] triDeleted, string name) {
            Dictionary<int, int> remap = new();
            List<Vector3> outPos = new();
            List<Vector2> outUV = new();
            List<int> outTris = new();

            for (int t = 0; t < tris.Length; t++) {
                if (triDeleted[t]) continue;

                for (int i = 0; i < 3; i++) {
                    int v = tris[t][i];

                    if (!remap.TryGetValue(v, out int newIndex)) {
                        newIndex = outPos.Count;
                        remap[v] = newIndex;
                        outPos.Add(pos[v]);
                        if (hasUV) outUV.Add(uv[v]);
                    }

                    outTris.Add(newIndex);
                }
            }

            Mesh mesh = new() {
                name = name,
                indexFormat = outPos.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16
            };

            mesh.SetVertices(outPos);
            if (hasUV) mesh.SetUVs(0, outUV);
            mesh.SetTriangles(outTris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            if (hasUV) mesh.RecalculateTangents();

            return mesh;
        }

        private class Edge {

            public readonly int V0;
            public readonly int V1;
            public double Cost;
            public Vector3 Target;

            public Edge(int a, int b) {
                V0 = a;
                V1 = b;
            }

        }

        private struct Quadric {

            private double _a11, _a12, _a13, _a14, _a22, _a23, _a24, _a33, _a34, _a44;

            public static Quadric FromPlane(Vector3 n, Vector3 p) {
                double a = n.x, b = n.y, c = n.z;
                double d = -(a * p.x + b * p.y + c * p.z);
                Quadric q;
                q._a11 = a * a;
                q._a12 = a * b;
                q._a13 = a * c;
                q._a14 = a * d;
                q._a22 = b * b;
                q._a23 = b * c;
                q._a24 = b * d;
                q._a33 = c * c;
                q._a34 = c * d;
                q._a44 = d * d;

                return q;
            }

            public static Quadric operator +(Quadric x, Quadric y) {
                Quadric r;
                r._a11 = x._a11 + y._a11;
                r._a12 = x._a12 + y._a12;
                r._a13 = x._a13 + y._a13;
                r._a14 = x._a14 + y._a14;
                r._a22 = x._a22 + y._a22;
                r._a23 = x._a23 + y._a23;
                r._a24 = x._a24 + y._a24;
                r._a33 = x._a33 + y._a33;
                r._a34 = x._a34 + y._a34;
                r._a44 = x._a44 + y._a44;

                return r;
            }

            public static Quadric operator *(Quadric q, double s) {
                Quadric r;
                r._a11 = q._a11 * s;
                r._a12 = q._a12 * s;
                r._a13 = q._a13 * s;
                r._a14 = q._a14 * s;
                r._a22 = q._a22 * s;
                r._a23 = q._a23 * s;
                r._a24 = q._a24 * s;
                r._a33 = q._a33 * s;
                r._a34 = q._a34 * s;
                r._a44 = q._a44 * s;

                return r;
            }

            public double Error(Vector3 v) {
                double x = v.x, y = v.y, z = v.z;

                return _a11 * x * x + 2 * _a12 * x * y + 2 * _a13 * x * z + 2 * _a14 * x
                       + _a22 * y * y + 2 * _a23 * y * z + 2 * _a24 * y
                       + _a33 * z * z + 2 * _a34 * z
                       + _a44;
            }

        }

        #endregion

        #region MaterialSurfaceType

        private static readonly int SurfaceType = Shader.PropertyToID("_Surface");

        public static bool IsSurfaceTypeOpaque(Material material) => GetSurfaceType(material) is > -0.5f and < 0.5f;

        public static bool IsSurfaceTypeTransparent(Material material) => GetSurfaceType(material) > 0.5f;

        public static float GetSurfaceType(Material material) => material && material.HasFloat(SurfaceType) ? material.GetFloat(SurfaceType) : -1;

        #endregion

        #region Add (Array)

        /// <summary>
        /// Adds an element to an array.
        /// </summary>
        /// <param name="array">Array to which to add.</param>
        /// <param name="addition">Addition to be added to the array.</param>
        /// <typeparam name="T">Type of array and addition.</typeparam>
        public static void AddToArray<T>(T[] array, T addition) {
            T[] newArray = new T[array.Length + 1];

            if (newArray == null) throw new ArgumentNullException(nameof(newArray));
            for (int i = 0; i <= array.Length; i++) newArray[i] = i < array.Length ? array[i] : addition;
        }

        #endregion

        #region Shuffle (Array)

        /// <summary>
        /// Shuffles the element order of the specified array.
        /// </summary>
        /// <param name="array">Array to shuffle.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        public static void ShuffleArray<T>(T[] array) {
            int count = array.Length;
            int last = count - 1;

            for (int i = 0; i < last; ++i) {
                int range = UnityEngine.Random.Range(i, count);

                // [FailsafeVersion]
                // T temp = types[i];
                // types[i] = types[range];
                // types[range] = temp;

                (array[i], array[range]) = (array[range], array[i]);
            }
        }

        #endregion

        #region Validate (Array)

        /// <summary>
        /// Validates whether the array is null or empty.
        /// </summary>
        /// <param name="array">Array to validate whether it is null or empty.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        /// <returns>Whether the array is null or empty.</returns>
        public static bool IsNullOrEmpty<T>(T[] array) => array == null || array.Length == 0;

        /// <summary>
        /// Validates whether the array contains null entries.
        /// </summary>
        /// <param name="array">Array to validate whether it contains null entries.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        /// <returns>Whether the array contains null entries.</returns>
        public static bool ContainsNullArray<T>(T[] array) {
            if (IsNullOrEmpty(array)) return true;

            for (int i = 0; i < array.Length; i++)
                if (array[i] == null)
                    return true;

            return false;
        }

        #endregion

        #region Activate (Array)

        /// <summary>
        /// Sets all the elements of an array active/inactive.
        /// </summary>
        /// <param name="components">Array of components to set active/inactive.</param>
        /// <param name="status">Whether to set the elements of the array active/inactive.</param>
        public static void SetActive(Component[] components, bool status) {
            for (int i = 0; i < components.Length; i++) components[i].gameObject.SetActive(status);
        }

        /// <summary>
        /// Sets all the elements of a array active/inactive.
        /// </summary>
        /// <param name="gameObjects">Array of component to set active/inactive.</param>
        /// <param name="status">Whether to set the elements of the array active/inactive.</param>
        public static void SetActive(GameObject[] gameObjects, bool status) {
            for (int i = 0; i < gameObjects.Length; i++) gameObjects[i].SetActive(status);
        }

        #endregion

        #region Remove (Array)

        /// <summary>
        /// Remove an item at a specific index.
        /// </summary>
        /// <param name="array">Array from which to remove the item.</param>
        /// <param name="index">Index of the item to remove.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        public static void RemoveAt<T>(T[] array, int index) {
            T[] newArray = new T[array.Length - 1];

            if (newArray == null) throw new ArgumentNullException(nameof(newArray));

            for (int i = 0; i < array.Length; i++)
                if (i != index)
                    newArray[i] = array[i];
        }

        /// <summary>
        /// Removes a range of elements from an array.
        /// </summary>
        /// <param name="array">Array of components from which to remove.</param>
        /// <param name="first">Index of the first element to be removed.</param>
        /// <param name="last">Index of the last element to be removed.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        public static void RemoveRangeArray<T>(T[] array, int first, int last) {
            for (int i = first; i < last; i++) RemoveAt(array, first);
        }

        /// <summary>
        /// Removes and destroys a range of elements from a array.
        /// </summary>
        /// <param name="array">Array of components from which to remove and destroy.</param>
        /// <param name="first">Index of the first element to be removed and destroyed.</param>
        /// <param name="last">Index of the last element to be removed and destroyed.</param>
        /// <param name="immediate">Whether to DestroyImmediate.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        public static void RemoveDestroyRangeArray<T>(T[] array, int first, int last, bool immediate = false) where T : Object {
            for (int i = first; i < last; i++) {
                T firstEntry = array[first];
                RemoveAt(array, first);

                if (!firstEntry) continue;

                if (immediate)
                    Object.DestroyImmediate(firstEntry);
                else
                    Object.Destroy(firstEntry);
            }
        }

        #endregion

        #region Convert (Array)

        /// <summary>
        /// Converts array to list.
        /// </summary>
        /// <param name="array">Array to convert to list.</param>
        /// <typeparam name="T">Type of array.</typeparam>
        /// <returns>List containing array entries.</returns>
        public static List<T> ToList<T>(T[] array) {
            List<T> transforms = new();
            for (int i = 0; i < array.Length; i++) transforms.Add(array[i]);

            return transforms;
        }

        /// <summary>
        /// Converts array of components to array of transforms.
        /// </summary>
        /// <param name="components">Array of components.</param>
        /// <returns>Array of transforms.</returns>
        public static Transform[] ToArrayOfTransforms(Component[] components) {
            Transform[] transforms = new Transform[components.Length];
            for (int i = 0; i < components.Length; i++) transforms[i] = components[i].transform;

            return transforms;
        }

        /// <summary>
        /// Converts array of gameObjects to array of transforms.
        /// </summary>
        /// <param name="gameObjects">Array of gameObjects.</param>
        /// <returns>Array of transforms.</returns>
        public static Transform[] ToArrayOfTransforms(GameObject[] gameObjects) {
            Transform[] transforms = new Transform[gameObjects.Length];
            for (int i = 0; i < gameObjects.Length; i++) transforms[i] = gameObjects[i].transform;

            return transforms;
        }

        /// <summary>
        /// Converts array of components to array of gameObjects.
        /// </summary>
        /// <param name="components">Array of components.</param>
        /// <returns>Array of gameObjects.</returns>
        public static GameObject[] ToArrayOfGameObjects(Component[] components) {
            GameObject[] gameObjects = new GameObject[components.Length];
            for (int i = 0; i < components.Length; i++) gameObjects[i] = components[i].gameObject;

            return gameObjects;
        }

        /// <summary>
        /// Converts array of transforms to array of gameObjects.
        /// </summary>
        /// <param name="transforms">Array of transforms.</param>
        /// <returns>Array of gameObjects.</returns>
        public static GameObject[] ToArrayOfGameObjects(Transform[] transforms) {
            GameObject[] gameObjects = new GameObject[transforms.Length];
            for (int i = 0; i < transforms.Length; i++) gameObjects[i] = transforms[i].gameObject;

            return gameObjects;
        }

        #endregion

        #region Shuffle (List)

        /// <summary>
        /// Shuffles the element order of the specified list.
        /// </summary>
        /// <param name="list">List to shuffle.</param>
        /// <typeparam name="T">Type of list.</typeparam>
        public static void Shuffle<T>(List<T> list) {
            int count = list.Count;
            int last = count - 1;

            for (int i = 0; i < last; ++i) {
                int range = UnityEngine.Random.Range(i, count);

                // [FailsafeVersion]
                // T temp = types[i];
                // types[i] = types[range];
                // types[range] = temp;

                (list[i], list[range]) = (list[range], list[i]);
            }
        }

        #endregion

        #region Validate (List)

        /// <summary>
        /// Validates whether the list is null or empty.
        /// </summary>
        /// <param name="list">List to validate whether it is null or empty.</param>
        /// <typeparam name="T">Type of list.</typeparam>
        /// <returns>Whether the list is null or empty.</returns>
        public static bool IsNullOrEmpty<T>(List<T> list) => list == null || list.Count == 0;

        /// <summary>
        /// Validates whether the list contains null entries.
        /// </summary>
        /// <param name="list">List to validate whether it contains null entries.</param>
        /// <typeparam name="T">Type of list.</typeparam>
        /// <returns>Whether the list contains null entries.</returns>
        public static bool ContainsNull<T>(List<T> list) {
            if (IsNullOrEmpty(list)) return true;

            for (int i = 0; i < list.Count; i++)
                if (list[i] == null)
                    return true;

            return false;
        }

        #endregion

        #region Activate (List)

        /// <summary>
        /// Sets all the elements of a list active/inactive.
        /// </summary>
        /// <param name="components">List of components to set active/inactive.</param>
        /// <param name="status">Whether to set the elements of the list active/inactive.</param>
        public static void SetActive(List<Component> components, bool status) {
            for (int i = 0; i < components.Count; i++) components[i].gameObject.SetActive(status);
        }

        /// <summary>
        /// Sets all the elements of a list active/inactive.
        /// </summary>
        /// <param name="gameObjects">List of component to set active/inactive.</param>
        /// <param name="status">Whether to set the elements of the list active/inactive.</param>
        public static void SetActive(List<GameObject> gameObjects, bool status) {
            for (int i = 0; i < gameObjects.Count; i++) gameObjects[i].SetActive(status);
        }

        #endregion

        #region Remove (List)

        /// <summary>
        /// Removes all null elements from the specified list.
        /// </summary>
        /// <param name="list">List to be cleaned of null elements.</param>
        /// <typeparam name="T">Type of list.</typeparam>
        public static void RemoveNulls<T>(List<T> list) {
            List<int> nullIndices = new();

            for (int i = 0; i < list.Count; i++)
                if (list[i] == null)
                    nullIndices.Add(i);

            for (int i = 0; i < nullIndices.Count; i++) list.RemoveAt(nullIndices[i]);
        }

        /// <summary>
        /// Removes a range of elements from a list.
        /// </summary>
        /// <param name="list">List of components from which to remove.</param>
        /// <param name="first">Index of the first element to be removed.</param>
        /// <param name="last">Index of the last element to be removed.</param>
        /// <typeparam name="T">Type of list.</typeparam>
        public static void RemoveRange<T>(List<T> list, int first, int last) {
            for (int i = first; i < last; i++) list.RemoveAt(first);
        }

        /// <summary>
        /// Removes and destroys a range of elements from a list.
        /// </summary>
        /// <param name="list">List of components from which to remove and destroy.</param>
        /// <param name="first">Index of the first element to be removed and destroyed.</param>
        /// <param name="last">Index of the last element to be removed and destroyed.</param>
        /// <param name="immediate">Whether to DestroyImmediate.</param>
        /// <typeparam name="T">Type of list.</typeparam>
        public static void RemoveDestroyRange<T>(List<T> list, int first, int last, bool immediate = false) where T : Object {
            for (int i = first; i < last; i++) {
                T firstEntry = list[first];
                list.RemoveAt(first);

                if (!firstEntry) continue;

                if (immediate)
                    Object.DestroyImmediate(firstEntry);
                else
                    Object.Destroy(firstEntry);
            }
        }

        #endregion

        #region Convert (List)

        /// <summary>
        /// Converts list of components to list of transforms.
        /// </summary>
        /// <param name="components">List of components.</param>
        /// <returns>List of transforms.</returns>
        public static List<Transform> ToListOfTransforms(List<Component> components) {
            List<Transform> transforms = new();
            for (int i = 0; i < components.Count; i++) transforms.Add(components[i].transform);

            return transforms;
        }

        /// <summary>
        /// Converts list of gameObjects to list of transforms.
        /// </summary>
        /// <param name="gameObjects">List of gameObjects.</param>
        /// <returns>List of transforms.</returns>
        public static List<Transform> ToListOfTransforms(List<GameObject> gameObjects) {
            List<Transform> transforms = new();
            for (int i = 0; i < gameObjects.Count; i++) transforms.Add(gameObjects[i].transform);

            return transforms;
        }

        /// <summary>
        /// Converts list of components to list of gameObjects.
        /// </summary>
        /// <param name="components">List of components.</param>
        /// <returns>List of gameObjects.</returns>
        public static List<GameObject> ToListOfGameObjects(List<Component> components) {
            List<GameObject> gameObjects = new();
            for (int i = 0; i < components.Count; i++) gameObjects.Add(components[i].gameObject);

            return gameObjects;
        }

        /// <summary>
        /// Converts list of transforms to list of gameObjects.
        /// </summary>
        /// <param name="transforms">List of transforms.</param>
        /// <returns>List of gameObjects.</returns>
        public static List<GameObject> ToListOfGameObjects(List<Transform> transforms) {
            List<GameObject> gameObjects = new();
            for (int i = 0; i < transforms.Count; i++) gameObjects.Add(transforms[i].gameObject);

            return gameObjects;
        }

        /// <summary>
        /// Converts a list of components to a list of components of type T from the same GameObjects.
        /// </summary>
        /// <param name="components">Source list of components.</param>
        /// <typeparam name="T">Component type to extract from GameObjects.</typeparam>
        /// <returns>List of components found on the same GameObjects.</returns>
        public static List<T> ToListOfComponents<T>(List<Component> components) where T : Component {
            List<T> result = new();

            for (int i = 0; i < components.Count; i++) {
                Component item = components[i];

                if (!item) continue;
                T comp = item.GetComponent<T>();
                if (comp) result.Add(comp);
            }

            return result;
        }

        /// <summary>
        /// Converts a list of GameObjects to a list of components of type T.
        /// </summary>
        /// <param name="gameObjects">Source list of GameObjects.</param>
        /// <typeparam name="T">Component type to extract.</typeparam>
        /// <returns>List of components found on the GameObjects.</returns>
        public static List<T> ToListOfComponents<T>(List<GameObject> gameObjects) where T : Component {
            List<T> result = new();

            for (int i = 0; i < gameObjects.Count; i++) {
                GameObject go = gameObjects[i];

                if (!go) continue;
                T comp = go.GetComponent<T>();
                if (comp) result.Add(comp);
            }

            return result;
        }

        #endregion

        #region Filter (List)

        /// <summary>
        /// Filters a list of Unity components by tag.
        /// </summary>
        /// <param name="list">Source list of components.</param>
        /// <param name="tag">Tag to match against GameObjects.</param>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <returns>New list containing only elements whose GameObject matches the tag.</returns>
        public static List<T> FilterForTag<T>(List<T> list, string tag) {
            List<T> result = new();

            for (int i = 0; i < list.Count; i++) {
                T item = list[i];

                if (item == null) continue;
                Component comp = item as Component;
                if (comp && comp.CompareTag(tag)) result.Add(item);
            }

            return result;
        }

        /// <summary>
        /// Filters a list of Unity components by layer name.
        /// </summary>
        /// <param name="list">Source list of components.</param>
        /// <param name="layerMask">Layer mask to match against GameObjects.</param>
        /// <typeparam name="T">Type of component.</typeparam>
        /// <returns>New list containing only elements whose GameObject is on the specified layer.</returns>
        public static List<T> FilterForLayer<T>(List<T> list, LayerMask layerMask) {
            if (layerMask.value == 0) return null;
            List<T> result = new();

            for (int i = 0; i < list.Count; i++) {
                T item = list[i];

                if (item == null) continue;
                Component comp = item as Component;
                if (comp && ((1 << comp.gameObject.layer) & layerMask) != 0) result.Add(item);
            }

            return result;
        }

        #endregion

        #region ToSprite (Texture2D)

        /// <summary>
        /// Converts a Texture2D to a Sprite using the Sprite.Create method.
        /// </summary>
        /// <param name="texture2D">Texture2D to be converted to Sprite.</param>
        /// <returns>Sprite created out of the Texture2D.</returns>
        public static Sprite ToSprite(Texture2D texture2D) => ToSprite(texture2D, new Vector2(0f, 0.5f));

        /// <summary>
        /// Converts a Texture2D to a Sprite using the Sprite.Create method.
        /// </summary>
        /// <param name="texture2D">Texture2D to be converted to Sprite.</param>
        /// <param name="pivot">Pivot of the Sprite.</param>
        /// <param name="pixelsPerUnit">Pixels per unit of the Sprite.</param>
        /// <returns>Sprite created out of the Texture2D.</returns>
        public static Sprite ToSprite(Texture2D texture2D, Vector2 pivot, float pixelsPerUnit = 100)
            => texture2D
                ? texture2D.width > 0 && texture2D.height > 0
                    ? Sprite.Create(texture2D, new Rect(0, 0, texture2D.width, texture2D.height), pivot, pixelsPerUnit)
                    : null
                : null;

        #endregion

        #region AddX/Y/Z (Vector)

        /// <summary>
        /// Adds a value to the X component of this Vector2.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="x">Value to add to the X component.</param>
        /// <returns>Vector2 with the X component increased by the given value.</returns>
        public static Vector2 AddX(Vector2 a, float x) => new(a.x + x, a.y);

        /// <summary>
        /// Adds a value to the Y component of this Vector2.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="y">Value to add to the Y component.</param>
        /// <returns>Vector2 with the Y component increased by the given value.</returns>
        public static Vector2 AddY(Vector2 a, float y) => new(a.x, a.y + y);

        /// <summary>
        /// Adds a value to the X component of this Vector3.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="x">Value to add to the X component.</param>
        /// <returns>Vector3 with the X component increased by the given value.</returns>
        public static Vector3 AddX(Vector3 a, float x) => new(a.x + x, a.y, a.z);

        /// <summary>
        /// Adds a value to the Y component of this Vector3.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="y">Value to add to the Y component.</param>
        /// <returns>Vector3 with the Y component increased by the given value.</returns>
        public static Vector3 AddY(Vector3 a, float y) => new(a.x, a.y + y, a.z);

        /// <summary>
        /// Adds a value to the Z component of this Vector3.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="z">Value to add to the Z component.</param>
        /// <returns>Vector3 with the Z component increased by the given value.</returns>
        public static Vector3 AddZ(Vector3 a, float z) => new(a.x, a.y, a.z + z);

        #endregion

        #region MultiplyX/Y/Z (Vector)

        /// <summary>
        /// Multiplies the X component of this Vector2 by a value.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="x">Value to multiply the X component by.</param>
        /// <returns>Vector2 with the X component multiplied by the given value.</returns>
        public static Vector2 MultiplyX(Vector2 a, float x) => new(a.x * x, a.y);

        /// <summary>
        /// Multiplies the Y component of this Vector2 by a value.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="y">Value to multiply the Y component by.</param>
        /// <returns>Vector2 with the Y component multiplied by the given value.</returns>
        public static Vector2 MultiplyY(Vector2 a, float y) => new(a.x, a.y * y);

        /// <summary>
        /// Multiplies the X component of this Vector3 by a value.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="x">Value to multiply the X component by.</param>
        /// <returns>Vector3 with the X component multiplied by the given value.</returns>
        public static Vector3 MultiplyX(Vector3 a, float x) => new(a.x * x, a.y, a.z);

        /// <summary>
        /// Multiplies the Y component of this Vector3 by a value.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="y">Value to multiply the Y component by.</param>
        /// <returns>Vector3 with the Y component multiplied by the given value.</returns>
        public static Vector3 MultiplyY(Vector3 a, float y) => new(a.x, a.y * y, a.z);

        /// <summary>
        /// Multiplies the Z component of this Vector3 by a value.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="z">Value to multiply the Z component by.</param>
        /// <returns>Vector3 with the Z component multiplied by the given value.</returns>
        public static Vector3 MultiplyZ(Vector3 a, float z) => new(a.x, a.y, a.z * z);

        #endregion

        #region AddWith (Vector)

        /// <summary>
        /// Adds another Vector2 to this Vector2 component-wise.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="b">Vector2 b.</param>
        /// <returns>Vector2 representing the component-wise addition of the two vectors.</returns>
        public static Vector2 AddWith(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);

        /// <summary>
        /// Adds another Vector3 to this Vector3 component-wise.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="b">Vector3 b.</param>
        /// <returns>Vector3 representing the component-wise addition of the two vectors.</returns>
        public static Vector3 AddWith(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);

        #endregion

        #region MultiplyWith (Vector)

        /// <summary>
        /// Multiplies this Vector2 by another component-wise (Hadamard product).
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="b">Vector2 b.</param>
        /// <returns>Vector2 representing the component-wise (Hadamard product) multiplication of the two vectors .</returns>
        public static Vector2 MultiplyWith(Vector2 a, Vector2 b) => new(a.x * b.x, a.y * b.y);

        /// <summary>
        /// Multiplies this Vector3 by another component-wise (Hadamard product).
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="b">Vector3 b.</param>
        /// <returns>Vector3 representing the component-wise (Hadamard product) multiplication of the two vectors .</returns>
        public static Vector3 MultiplyWith(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

        #endregion

        #region ReplaceX/Y/Z (Vector)

        /// <summary>
        /// Replaces the X component of this Vector2 with a value.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="x">Value to set the X component to.</param>
        /// <returns>Vector2 with the X component replaced by the given value.</returns>
        public static Vector2 ReplaceX(Vector2 a, float x) => new(x, a.y);

        /// <summary>
        /// Replaces the Y component of this Vector2 with a value.
        /// </summary>
        /// <param name="a">Vector2 a.</param>
        /// <param name="y">Value to set the Y component to.</param>
        /// <returns>Vector2 with the Y component replaced by the given value.</returns>
        public static Vector2 ReplaceY(Vector2 a, float y) => new(a.x, y);

        /// <summary>
        /// Replaces the X component of this Vector3 with a value.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="x">Value to set the X component to.</param>
        /// <returns>Vector3 with the X component replaced by the given value.</returns>
        public static Vector3 ReplaceX(Vector3 a, float x) => new(x, a.y, a.z);

        /// <summary>
        /// Replaces the Y component of this Vector3 with a value.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="y">Value to set the Y component to.</param>
        /// <returns>Vector3 with the Y component replaced by the given value.</returns>
        public static Vector3 ReplaceY(Vector3 a, float y) => new(a.x, y, a.z);

        /// <summary>
        /// Replaces the Z component of this Vector3 with a value.
        /// </summary>
        /// <param name="a">Vector3 a.</param>
        /// <param name="z">Value to set the Z component to.</param>
        /// <returns>Vector3 with the Z component replaced by the given value.</returns>
        public static Vector3 ReplaceZ(Vector3 a, float z) => new(a.x, a.y, z);

        #endregion

        #region Clamp (Vector)

        /// <summary>Scales a vector down so its largest-magnitude axis does not exceed <paramref name="max"/>, preserving the ratio between axes.</summary>
        /// <param name="vector">The vector to clamp.</param>
        /// <param name="max">The maximum allowed absolute value for any single axis. Defaults to 1.</param>
        /// <returns>Clamped vector, or the original vector unchanged if no axis exceeds <paramref name="max"/>.</returns>
        public static Vector3 Clamp(Vector3 vector, float max = 1f) {
            float maxComponent = Mathf.Max(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));

            return maxComponent > max ? vector * (max / maxComponent) : vector;
        }

        /// <summary>Scales a vector down so its largest-magnitude axis does not exceed <paramref name="max"/>, preserving the ratio between axes.</summary>
        /// <param name="vector">The vector to clamp.</param>
        /// <param name="max">The maximum allowed absolute value for any single axis. Defaults to 1.</param>
        /// <returns>Clamped vector, or the original vector unchanged if no axis exceeds <paramref name="max"/>.</returns>
        public static Vector2 Clamp(Vector2 vector, float max = 1f) {
            float maxComponent = Mathf.Max(Mathf.Abs(vector.x), Mathf.Abs(vector.y));

            return maxComponent > max ? vector * (max / maxComponent) : vector;
        }

        #endregion

        #region ToVector3 (Direction)

        /// <summary>Converts an <see cref="Direction"/> to its <see cref="Vector3"/> equivalent.</summary>
        /// <param name="direction">Direction to convert.</param>
        /// <returns>Corresponding <see cref="Vector3"/>.</returns>
        public static Vector3 ToVector3(Direction direction)
            => direction switch {
                Direction.Up => Vector3.up,
                Direction.Down => Vector3.down,
                Direction.Left => Vector3.left,
                Direction.Right => Vector3.right,
                Direction.Forward => Vector3.forward,
                Direction.Back => Vector3.back,
                _ => Vector3.zero
            };

        #endregion

        #region String

        /// <summary>
        /// Validates whether a string literal is null or empty.
        /// </summary>
        /// <param name="stringLiteral">String literal to validate whether it is null or empty.</param>
        /// <returns>Whether a string literal is null or empty.</returns>
        public static bool IsNullOrEmpty(string stringLiteral) => string.IsNullOrEmpty(stringLiteral);

        /// <summary>
        /// Validates whether a string literal is an integer number.
        /// </summary>
        /// <param name="stringLiteral">String literal to validate whether it is an integer number.</param>
        /// <returns>Whether a string literal is an integer number.</returns>
        public static bool IsAnIntegerNumber(string stringLiteral) => int.TryParse(stringLiteral, out _);

        /// <summary>
        /// Counts the appearances of a character in a string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal to be sifted for a character.</param>
        /// <param name="character">Character to count appearances of in the string literal.</param>
        /// <returns>Count of appearances of a character in the string literal.</returns>
        public static int Count(string stringLiteral, char character) {
            if (!stringLiteral.Contains(character)) return 0;
            int count = 0;

            foreach (char stringCharacter in stringLiteral)
                if (stringCharacter == character)
                    count++;

            return count;
        }

        /// <summary>
        /// Converts a string literal to an integer.
        /// </summary>
        /// <param name="stringLiteral">String literal to convert to integer.</param>
        /// <param name="integer">When this method returns, contains the 32-bit signed integer value equivalent
        /// of the number contained in the stringLiteral, if the conversion succeeded, or zero if the conversion failed.
        /// The conversion fails if the s parameter is null or Empty, is not of the correct format, or represents a
        /// number less than MinValue or greater than MaxValue. This parameter is passed uninitialized; any value
        /// originally supplied in integer will be overwritten.</param>
        /// <returns>Whether the stringLiteral was converted successfully</returns>
        public static bool ToInt(string stringLiteral, out int integer) => int.TryParse(stringLiteral, out integer);

        /// <summary>
        /// Replaces every instance of the existing string with the replacement string in a string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal in which to perform the replacement.</param>
        /// <param name="replacementString">String with which to replace the existing string</param>
        /// <param name="existingString">String to be replaced with the replacement string.</param>
        /// <returns>
        /// String literal with all instances of the existing string replaced by the replacement string.
        /// </returns>
        public static string ReplaceWith(string stringLiteral, string replacementString,
            string existingString = "_")
            => stringLiteral.Replace(existingString, replacementString);

        /// <summary>
        /// Replaces every instance of the existing string with the replacement integer in a string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal in which to perform the replacement.</param>
        /// <param name="replacementInteger">Integer with which to replace the existing string</param>
        /// <param name="existingString">String to be replaced with the replacement integer.</param>
        /// <returns>
        /// String literal with all instances of the existing string replaced by the replacement integer.
        /// </returns>
        public static string ReplaceWith(string stringLiteral, int replacementInteger,
            string existingString = "_")
            => stringLiteral.Replace(existingString, replacementInteger.ToString());

        /// <summary>
        /// Replaces every instance of the existing string with a new line in a string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal in which to perform the replacement.</param>
        /// <param name="existingString">String to be replaced with a new line.</param>
        /// <returns>
        /// String literal with all instances of the existing string replaced by a new line.
        /// </returns>
        public static string ReplaceWithNewLine(string stringLiteral, string existingString = "_")
            => stringLiteral.Replace(existingString, Environment.NewLine);

        /// <summary>
        /// Trys to parse the foremost of any integers present in the string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal from which to try to parse the foremost of any integers present.</param>
        /// <param name="integer">Foremost of any integers present in the string literal.</param>
        /// <returns>
        /// Whether the parsing of the foremost of any integers present in the string literal, was successful.
        /// </returns>
        public static bool TryParseForemostInteger(string stringLiteral, out int integer) {
            integer = 0;
            string currentNumber = "";

            foreach (char character in stringLiteral)
                if (IsNumberCharacter(character)) {
                    currentNumber += character;
                } else if (!string.IsNullOrEmpty(currentNumber)) {
                    if (int.TryParse(currentNumber, out integer)) return true;
                    currentNumber = "";
                }

            return !string.IsNullOrEmpty(currentNumber) && int.TryParse(currentNumber, out integer);
        }

        /// <summary>
        /// Trys to parse any integers present in the string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal from which to try to parse any present integers.</param>
        /// <param name="integers">Any integers present in the string literal.</param>
        /// <returns>
        /// Whether the parsing of any integers present in the string literal, was successful.
        /// </returns>
        public static bool TryParseAllIntegers(string stringLiteral, out List<int> integers) {
            integers = new List<int>();
            bool inNumber = false;
            string currentNumber = "";

            foreach (char character in stringLiteral)
                if (IsNumberCharacter(character)) {
                    inNumber = true;
                    currentNumber += character;
                } else if (inNumber) {
                    if (int.TryParse(currentNumber, out int parsedInteger)) integers.Add(parsedInteger);
                    currentNumber = "";
                    inNumber = false;
                }

            if (inNumber)
                if (int.TryParse(currentNumber, out int parsedInteger))
                    integers.Add(parsedInteger);

            return integers.Count > 0;
        }

        /// <summary>
        /// Generalises the foremost of any integers present in the string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal from which to generalise the foremost of any integers present.</param>
        /// <param name="generalizationString">String with which to generalise the foremost of any integers present.</param>
        /// <returns>String literal with the foremost of any integers present generalised.</returns>
        public static string GeneralizeForemostInteger(string stringLiteral, string generalizationString = "_") {
            string newStringLiteral = string.Empty;
            bool replacedNumber = false;

            foreach (char character in stringLiteral)
                if (IsNumberCharacter(character)) {
                    if (replacedNumber) continue;
                    newStringLiteral += generalizationString;
                    replacedNumber = true;
                } else {
                    newStringLiteral += character;
                }

            return newStringLiteral;
        }

        /// <summary>
        /// Generalises any integers present in the string literal.
        /// </summary>
        /// <param name="stringLiteral">String literal from which to generalise any integers present.</param>
        /// <param name="generalizationString">String with which to generalise any integers present.</param>
        /// <returns>String literal with any integers present generalised.</returns>
        public static string GeneralizeAllIntegers(string stringLiteral, string generalizationString = "_") {
            string newStringLiteral = string.Empty;
            bool inNumber = false;

            foreach (char character in stringLiteral)
                if (IsNumberCharacter(character)) {
                    if (inNumber) continue;
                    inNumber = true;
                    newStringLiteral += generalizationString;
                } else {
                    inNumber = false;
                    newStringLiteral += character;
                }

            return newStringLiteral;
        }

        #endregion

        #region Char

        /// <summary>
        /// Validates whether a character is a number character.
        /// </summary>
        /// <param name="character">Character to validate whether it is a number character.</param>
        /// <returns>Whether it is a number character.</returns>

        // [FailsafeVersion]
        // public static bool IsNumberCharacter(char character) => character == '-' || character >= '0' && character <= '9';
        public static bool IsNumberCharacter(char character) => character is '-' or >= '0' and <= '9';

        #endregion

        #region FormatNumber (Double)

        /// <summary>
        /// Formats big numbers to be compact with K, M, B, T suffixes.
        /// </summary>
        /// <param name="number">Number to format compact.</param>
        /// <param name="decimals">Decimal point accuracy.</param>
        /// <returns>Compacted big number with suffix if need be.</returns>
        public static string FormatNumber(double number, int decimals = 1) {
            Dictionary<double, string> suffixes = new() {
                { 1_000_000_000_000d, "T" },
                { 1_000_000_000d, "B" },
                { 1_000_000d, "M" },
                { 1_000d, "K" }
            };

            double sign = number < 0 ? -1 : 1;
            double abs = Math.Abs(number);

            double[] keys = { 1_000_000_000_000d, 1_000_000_000d, 1_000_000d, 1_000d };

            foreach (double key in keys) {
                if (!(abs >= key)) continue;
                double scaled = abs / key;
                string suffix = suffixes[key];

                string formatted = Math.Round(scaled, decimals).ToString(
                    decimals > 0 ? "0." + new string('#', decimals) : "0");

                return (sign < 0 ? "-" : "") + formatted + suffix;
            }

            return (sign * abs).ToString(
                decimals > 0 ? "0." + new string('#', decimals) : "0");
        }

        #endregion

        #region FormatTime (Double)

        /// <summary>
        /// Formats a raw time value representing seconds.
        /// </summary>
        /// <param name="rawTime">Raw time value representing seconds with decimals representing milliseconds.</param>
        /// <param name="formatIndex">Index of the time format.
        /// <br></br>· <b>00</b> (<b>dd:HH:mm:ss:SS</b>) Show full.
        /// <br></br>· <b>01</b> (dd><b>HH:mm:ss:SS</b>) Hide <b>days</b>, if none.
        /// <br></br>· <b>02</b> (dd:HH><b>mm:ss:SS</b>) Hide <b>hours</b> and greater, if none.
        /// <br></br>· <b>03</b> (dd:HH:mm><b>ss:SS</b>) Hide <b>minutes</b> and greater, if none.
        /// <br></br>· <b>04</b> (dd:HH:mm:ss><b>SS</b>) Hide <b>seconds</b> and greater, if none.
        /// <br></br>· <b>05</b> (<b>dd</b>^HH:mm:ss:SS) Round to <b>days</b>, hiding lesser.
        /// <br></br>· <b>06</b> (<b>dd:HH</b>^mm:ss:SS) Round to <b>hours</b>, hiding lesser.
        /// <br></br>· <b>07</b> (<b>dd:HH:mm</b>^ss:SS) Round to <b>minutes</b>, hiding lesser.
        /// <br></br>· <b>08</b> (<b>dd:HH:mm:ss</b>^SS) Round to <b>seconds</b>, hiding lesser.
        /// <br></br>· <b>09</b> (dd><b>HH:mm:ss</b>^SS) Hide <b>days</b>, if none and round to <b>seconds</b>, hiding lesser.
        /// <br></br>· <b>10</b> (dd><b>HH:mm</b>^ss:SS) Hide <b>days</b>, if none and round to <b>minutes</b>, hiding lesser.
        /// <br></br>· <b>11</b> (dd><b>HH</b>^mm:ss:SS) Hide <b>days</b>, if none and round to <b>hours</b>, hiding lesser.
        /// <br></br>· <b>12</b> (dd:HH><b>mm:ss</b>^SS) Hide <b>hours</b> and greater, if none and round to <b>seconds</b>, hiding lesser.
        /// <br></br>· <b>13</b> (dd:HH><b>mm</b>^ss:SS) Hide <b>hours</b> and greater, if none and round to <b>minutes</b>, hiding lesser.
        /// <br></br>· <b>14</b> (dd:HH:mm><b>ss</b>^SS) Hide <b>minutes</b> and greater, if none and round to <b>seconds</b>, hiding lesser.
        /// </param>
        /// <param name="divider">Symbol divider between time fragments ("dhms" or "DHMS" labels the time fragments).</param>
        /// <returns>Formated time string.</returns>
        public static string FormatTime(double rawTime, int formatIndex, string divider = ":") {
            TimeSpan rawTimeSpan = TimeSpan.FromSeconds(Math.Abs(rawTime));

            if (formatIndex < 0 || formatIndex > 14) formatIndex = 0;

            // Which unit (if any) the value is rounded to; everything smaller than it gets dropped.
            // 0 = none, 1 = days, 2 = hours, 3 = minutes, 4 = seconds
            int roundToUnit = formatIndex switch {
                5 => 1,
                6 or 11 => 2,
                7 or 10 or 13 => 3,
                8 or 9 or 12 or 14 => 4,
                _ => 0
            };

            // How many leading units (days, then hours, then minutes, then seconds) hide together
            // as a single block, and only while every unit in that block is zero.
            int hideLeadingUnits = formatIndex switch {
                1 or 9 or 10 or 11 => 1,
                2 or 12 or 13 => 2,
                3 or 14 => 3,
                4 => 4,
                _ => 0
            };

            rawTimeSpan = rawTimeSpan.Duration();

            // Rounding collapses the value to a whole multiple of the target unit before it's
            // broken down, which is what naturally makes everything smaller than it disappear.
            if (roundToUnit > 0) {
                double unitSeconds = roundToUnit switch {
                    1 => 86400d,
                    2 => 3600d,
                    3 => 60d,
                    _ => 1d
                };

                rawTimeSpan = TimeSpan.FromSeconds(Math.Round(rawTimeSpan.TotalSeconds / unitSeconds) * unitSeconds);
            }

            int days = rawTimeSpan.Days;
            int hours = rawTimeSpan.Hours;
            int minutes = rawTimeSpan.Minutes;
            int seconds = rawTimeSpan.Seconds;
            int milliSeconds = rawTimeSpan.Milliseconds;

            bool labelDivider = divider == "dhms" || divider == "DHMS";
            string daysAppendix = labelDivider ? divider[0].ToString() : divider;
            string hoursAppendix = labelDivider ? divider[1].ToString() : divider;
            string minutesAppendix = labelDivider ? divider[2].ToString() : divider;
            string secondsAppendix = labelDivider ? divider[3].ToString() : "";

            // Leading units hide together, cascading from days downward — hours only disappears
            // once days is zero too, minutes only once days and hours are zero, and so on.
            bool showDays = days > 0 || hideLeadingUnits < 1;
            bool showHours = hours > 0 || days > 0 || hideLeadingUnits < 2;
            bool showMinutes = minutes > 0 || hours > 0 || days > 0 || hideLeadingUnits < 3;
            bool showSeconds = seconds > 0 || minutes > 0 || hours > 0 || days > 0 || hideLeadingUnits < 4;

            // Rounding drops every unit smaller than the target outright, regardless of its value.
            bool dropHours = roundToUnit == 1;
            bool dropMinutes = roundToUnit is 1 or 2;
            bool dropSeconds = roundToUnit is 1 or 2 or 3;
            bool dropMilliseconds = roundToUnit > 0;

            bool showSecondsDigits = !dropSeconds && showSeconds;

            string dynamicTime =
                (showDays ? $"{days}{daysAppendix}" : string.Empty) +
                (!dropHours && showHours ? $"{hours:D2}{hoursAppendix}" : string.Empty) +
                (!dropMinutes && showMinutes ? $"{minutes:D2}{minutesAppendix}" : string.Empty) +
                (showSecondsDigits
                    ? $"{seconds:D2}" + (!dropMilliseconds && milliSeconds > 0
                        ? $"{secondsAppendix}{milliSeconds:D2}"
                        : string.Empty)

                    // formatIndex 04: seconds and everything above it are hidden as a block, but
                    // a leftover fractional part (e.g. rawTime = 0.35s) should still show as SS alone.
                    : !dropSeconds && !dropMilliseconds && milliSeconds > 0
                        ? $"{milliSeconds:D2}"
                        : string.Empty);

            return dynamicTime;
        }

        /// <summary>
        /// Converts a Unix time stamp to DateTime format.
        /// </summary>
        /// <param name="unixTimeStamp">Unix time stamp</param>
        /// <returns>Time in DateTime format.</returns>
        public static DateTime ToDateTime(double unixTimeStamp) {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();

            return dateTime;
        }

        #endregion

        #region ToVector2 (Float)

        /// <summary>
        /// Amplifies a float into a Vector2 where both x an y components are equal to that initial float value.
        /// </summary>
        /// <param name="value">Float to amplify to a Vector3.</param>
        /// <returns>Vector2 where both x an y components are equal to that initial float value.</returns>
        public static Vector2 ToVector2(float value) => new(value, value);

        #endregion

        #region ToVector2 (Vector3)

        /// <summary>Converts a <see cref="Vector3"/> to a <see cref="Vector2"/> using its x and y components.</summary>
        /// <param name="vector3">Vector3 to convert.</param>
        /// <returns>Corresponding <see cref="Vector2"/>.</returns>
        public static Vector2 ToVector2(Vector3 vector3) => new(vector3.x, vector3.y);

        #endregion

        #region ToVector3 (Float)

        /// <summary>
        /// Amplifies a float into a Vector3 where all x, y and z components are equal to that initial float value.
        /// </summary>
        /// <param name="value">Float to amplify to a Vector3.</param>
        /// <returns>Vector3 where all x, y and z components are equal to that initial float value.</returns>
        public static Vector3 ToVector3(float value) => new(value, value, value);

        #endregion

        #region ExponentDelay (Float)

        /// <summary>
        /// Evaluates a cumulative exponential delay for a given index, blending a linear floor with an exponentially decaying base delay.
        /// </summary>
        /// <param name="delay">Initial delay value before decay is applied.</param>
        /// <param name="index">Zero-based index of the item in the sequence.</param>
        /// <param name="decay">Exponential decay rate per index step (0–1). Lower values decay faster.</param>
        /// <param name="floor">Minimum linear delay added per index step.</param>
        /// <returns>Cumulative delay for the given index.</returns>
        public static float ExponentDelay(float delay, int index, float decay = 0.9f, float floor = 0.05f)
            => floor * index + (delay - floor) * (1f - Mathf.Pow(decay, index)) / (1f - decay);

        #endregion

        #region ToInt (Bool)

        /// <summary>
        /// Converts a boolean to an integer (false : 0, true : 1).
        /// </summary>
        /// <param name="boolean">Boolean to convert to integer.</param>
        /// <returns>Integer (false : 0, true : 1).</returns>
        public static int ToInt(bool boolean) => boolean ? 1 : 0;

        #endregion

    }

}