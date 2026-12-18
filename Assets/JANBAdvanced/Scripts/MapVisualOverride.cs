using System.Collections.Generic;
using UnityEngine;

namespace Starlight
{
    // Keep the original gameplay hierarchy intact. forceRenderingOff is
    // transient, so turning off the replacement root restores the old view.
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class MapVisualOverride : MonoBehaviour
    {
        [SerializeField, HideInInspector] Transform environment;
        readonly List<Renderer> hidden = new();

        public void Bind(Transform source)
        {
            Restore();
            environment = source;
            if (isActiveAndEnabled) HideScenery();
        }

        void OnEnable() => HideScenery();
        void OnDisable() => Restore();

        void HideScenery()
        {
            if (!environment || environment.gameObject.scene != gameObject.scene) return;
            foreach (var item in environment.GetComponentsInChildren<Renderer>(true))
            {
                if (item.forceRenderingOff || item.GetComponentInParent<Landmark>(true)) continue;
                if (!(item is MeshRenderer || item is SkinnedMeshRenderer)) continue;
                item.forceRenderingOff = true;
                hidden.Add(item);
            }
        }

        void Restore()
        {
            foreach (var item in hidden)
                if (item) item.forceRenderingOff = false;
            hidden.Clear();
        }
    }
}
