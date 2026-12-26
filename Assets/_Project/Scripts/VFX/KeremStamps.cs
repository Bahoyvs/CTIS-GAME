using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CBuilding.VFX
{
    /// <summary>
    /// The many small pieces Kerem's trails are made of: the orb's smoke (K23) and, in Ultimate Mode, dabs of burning floor
    /// (K39) under his bolts, his orb, the thread and his explosions. Laid along a path they read as one trail at any angle,
    /// without turning the pixels. There can be hundreds at once, so each drawing is one mesh instead of a GameObject per dab.
    /// On the hero; the pieces themselves stay in the world. Cosmetic only.
    /// </summary>
    public class KeremStamps : MonoBehaviour
    {
        public enum Kind { Smoke, Thin, Medium, Patch }

        [Serializable]
        private class Sheet
        {
            [Tooltip("Different drawings of the same piece, so a trail doesn't repeat itself.")]
            public Variant[] textures = Array.Empty<Variant>();
            [Tooltip("World units between two pieces of a trail.")]
            [Min(0.05f)] public float spacing = 0.25f;
            [Tooltip("World units a piece of a trail may lie off it, so it isn't a string of beads.")]
            [Min(0f)] public float scatter;
            public int sortingOrder = -1;
        }

        [Serializable]
        private class Variant { public Sprite[] frames = Array.Empty<Sprite>(); }

        /// <summary>One piece. Keep it to put out a held one.</summary>
        public class Dab
        {
            internal Vector3 At;
            internal float Age, Life;
            internal int Phase;

            /// <summary>Burn low and go out from now on.</summary>
            public void Release() => Life = Mathf.Min(Life, Mathf.Max(Age, In / Fps) + Out / Fps);
        }

        private class Batch
        {
            public readonly List<Dab> Dabs = new();
            public Sprite[] Frames;
            public bool Burns;
            public GameObject Go;
            public Mesh Mesh;
            public Material Material;
            public readonly List<Vector3> Verts = new();
            public readonly List<Vector2> Uvs = new();
            public readonly List<Color32> Colors = new();
            public readonly List<int> Tris = new();
        }

        [Tooltip("In the order of Kind.")]
        [SerializeField] private Sheet[] sheets = new Sheet[4];
        [Tooltip("The sprite material the other effects use.")]
        [SerializeField] private Material material;
        [Tooltip("Towards the camera, so the floor doesn't cut them.")]
        [SerializeField] private float lift = 0.35f;

        // Tools/KeremArt/fx/_trace.js: the fire catches, loops, and cools
        private const float Fps = 30f;
        private const int In = 6, Loop = 24, Out = 15;
        public const float BurnSeconds = (In + Loop + Out) / Fps;

        private readonly Batch[][] _batches = new Batch[4][];

        private void OnDisable()
        {
            for (int i = 0; i < _batches.Length; i++)
            {
                if (_batches[i] == null) continue;
                foreach (Batch b in _batches[i]) { Destroy(b.Go); Destroy(b.Mesh); Destroy(b.Material); }
                _batches[i] = null;
            }
        }

        /// <summary>One piece. seconds: how long a burning one lives, infinity to hold it until Release (smoke has its own length).</summary>
        public Dab Drop(Kind kind, Vector3 at, float seconds = BurnSeconds)
        {
            Sheet sheet = sheets[(int)kind];
            if (!isActiveAndEnabled || sheet == null || sheet.textures.Length == 0) return null;
            Batch[] all = _batches[(int)kind] ??= Array.ConvertAll(sheet.textures, v => Build(kind, sheet, v.frames));
            Batch b = all[Random.Range(0, all.Length)];
            var dab = new Dab
            {
                At = VfxBodies.Lift(at, lift), Phase = Random.Range(0, Loop),
                Life = b.Burns ? seconds : b.Frames.Length / Fps,
            };
            b.Dabs.Add(dab);
            return dab;
        }

        /// <summary>Continue a trail from `last` to `now` with evenly spaced pieces; `last` moves along. Null starts one.</summary>
        public void Along(Kind kind, ref Vector3? last, Vector3 now, float seconds = BurnSeconds)
        {
            if (last == null) { last = now; Drop(kind, now, seconds); return; }
            float step = sheets[(int)kind].spacing, left = (now - last.Value).magnitude;
            Vector3 dir = (now - last.Value).normalized;
            for (int i = 0; left >= step && i < 200; i++, left -= step)
            {
                last += dir * step;
                Vector3 off = Random.insideUnitSphere * sheets[(int)kind].scatter;
                if (kind != Kind.Smoke) off.y = 0f;
                Drop(kind, last.Value + off, seconds);
            }
        }

        private Batch Build(Kind kind, Sheet sheet, Sprite[] frames)
        {
            var b = new Batch { Go = new GameObject("Kerem " + kind + " trail"), Mesh = new Mesh { name = "Kerem trail" }, Material = new Material(material), Frames = frames, Burns = kind != Kind.Smoke };
            b.Mesh.MarkDynamic();
            b.Material.mainTexture = frames[0].texture;
            b.Go.AddComponent<MeshFilter>().sharedMesh = b.Mesh;
            var r = b.Go.AddComponent<MeshRenderer>();
            r.sharedMaterial = b.Material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.sortingOrder = sheet.sortingOrder;
            return b;
        }

        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 right = cam.transform.right, up = cam.transform.up;
            foreach (Batch[] kind in _batches) if (kind != null) foreach (Batch b in kind) Draw(b, right, up);
        }

        private static void Draw(Batch b, Vector3 right, Vector3 up)
        {
            bool had = b.Verts.Count > 0;
            b.Verts.Clear(); b.Uvs.Clear(); b.Colors.Clear(); b.Tris.Clear();
            float w = b.Frames[0].texture.width, h = b.Frames[0].texture.height;
            int kept = 0;
            for (int i = 0; i < b.Dabs.Count; i++)
            {
                Dab d = b.Dabs[i];
                int f = b.Burns ? BurnFrame(d) : Mathf.FloorToInt(d.Age * Fps);
                d.Age += Time.deltaTime;
                if (f >= b.Frames.Length) continue; // gone
                b.Dabs[kept++] = d;

                Sprite s = b.Frames[f];
                Rect r = s.rect;
                Vector2 pivot = s.pivot;
                float ppu = s.pixelsPerUnit;
                Vector3 o = d.At - right * (pivot.x / ppu) - up * (pivot.y / ppu), x = right * (r.width / ppu), y = up * (r.height / ppu);
                int v = b.Verts.Count;
                b.Verts.Add(o); b.Verts.Add(o + y); b.Verts.Add(o + x + y); b.Verts.Add(o + x);
                b.Uvs.Add(new Vector2(r.xMin / w, r.yMin / h)); b.Uvs.Add(new Vector2(r.xMin / w, r.yMax / h));
                b.Uvs.Add(new Vector2(r.xMax / w, r.yMax / h)); b.Uvs.Add(new Vector2(r.xMax / w, r.yMin / h));
                for (int k = 0; k < 4; k++) b.Colors.Add(Color.white);
                b.Tris.Add(v); b.Tris.Add(v + 1); b.Tris.Add(v + 2); b.Tris.Add(v); b.Tris.Add(v + 2); b.Tris.Add(v + 3);
            }
            b.Dabs.RemoveRange(kept, b.Dabs.Count - kept);
            if (b.Verts.Count == 0 && !had) return;

            b.Mesh.Clear();
            b.Mesh.indexFormat = b.Verts.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            b.Mesh.SetVertices(b.Verts); b.Mesh.SetUVs(0, b.Uvs); b.Mesh.SetColors(b.Colors); b.Mesh.SetTriangles(b.Tris, 0);
        }

        private static int BurnFrame(Dab d)
        {
            float outAt = d.Life - Out / Fps;
            int f = Mathf.FloorToInt(d.Age * Fps);
            if (d.Age >= outAt) return In + Loop + Mathf.FloorToInt((d.Age - outAt) * Fps);
            return f < In ? f : In + (f - In + d.Phase) % Loop;
        }
    }
}
