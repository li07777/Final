using UnityEngine;

namespace Starlight
{
    // Each placement's outer transform describes its footprint in metres.
    // Only adjust the intermediate pivot, never the linked FBX or its rig.
    public sealed class DistrictLayout : MonoBehaviour
    {
        readonly System.Collections.Generic.List<(Transform cargo, float origin, float direction)> shipments = new();

        void Awake()
        {
            foreach (Transform room in transform)
                foreach (Transform slot in room)
                    if (slot.childCount == 1 && slot.GetChild(0).name == "Model pivot")
                    {
                        Fit(slot.GetChild(0));
                        if (room.name == "Assembly" && slot.name == "box-large")
                            shipments.Add((slot, slot.localPosition.z, slot.localPosition.x < 20 ? 1 : -1));
                    }
            enabled = shipments.Count > 0;
        }

        void Update()
        {
            // The existing two 18 metre lanes run in opposite directions.
            foreach (var (cargo, origin, direction) in shipments)
            {
                var p = cargo.localPosition;
                float distance = Mathf.Repeat(origin - 7.5f + direction * Time.time * 1.25f, 18);
                p.z = 7.5f + distance;
                p.y = 1.28f - .58f * Mathf.Clamp01(1 - Mathf.Min(distance, 18 - distance));
                cargo.localPosition = p;
            }
        }

        public static bool Fit(Transform pivot)
        {
            var meshes = pivot.GetComponentsInChildren<Renderer>(true);
            var bounds = new Bounds();
            bool found = false;
            foreach (var mesh in meshes)
            {
                if (!(mesh is MeshRenderer || mesh is SkinnedMeshRenderer)) continue;
                // Skin bounds may be in the root bone's space. Using the renderer
                // matrix for these FBXs applies their unit conversion twice.
                bool skinned = mesh is SkinnedMeshRenderer;
                var source = skinned ? mesh.bounds : mesh.localBounds;
                var matrix = pivot.worldToLocalMatrix;
                if (!skinned) matrix *= mesh.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var sign = new Vector3((i&1)==0 ? -1 : 1, (i&2)==0 ? -1 : 1, (i&4)==0 ? -1 : 1);
                    var point = matrix.MultiplyPoint3x4(source.center + Vector3.Scale(sign, source.extents));
                    if (!found) bounds = new Bounds(point, Vector3.zero);
                    else bounds.Encapsulate(point);
                    found = true;
                }
            }
            var s = bounds.size;
            if (!found || Mathf.Min(s.x, Mathf.Min(s.y,s.z)) < .000001f) return false;
            pivot.localScale = new Vector3(1/s.x, 1/s.y, 1/s.z);
            pivot.localPosition = -Vector3.Scale(pivot.localScale, bounds.center);
            return true;
        }
    }
}
