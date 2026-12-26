using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Where things are on a billboarded sprite body, for placing pixel effects: its feet, centre and
    /// head, read from the sprite's own bounds so it works for any size of enemy or boss.
    /// </summary>
    public static class VfxBodies
    {
        /// <summary>A unit's body sprite: the hero's "Sprite" child, else the first SpriteRenderer under it.</summary>
        public static SpriteRenderer BodyOf(GameObject go)
        {
            if (go == null) return null;
            var t = go.transform.Find("Sprite");
            if (t != null && t.TryGetComponent(out SpriteRenderer r)) return r;
            return go.GetComponentInChildren<SpriteRenderer>();
        }

        /// <summary>The bottom of the body's sprite (its feet), or the object's position.</summary>
        public static Vector3 Feet(SpriteRenderer body, Transform fallback)
        {
            if (body == null || body.sprite == null) return fallback != null ? fallback.position : Vector3.zero;
            return body.transform.position + body.transform.up * (body.sprite.bounds.min.y * body.transform.lossyScale.y);
        }

        /// <summary>The top of the body's sprite (its head).</summary>
        public static Vector3 Top(SpriteRenderer body, Transform fallback)
        {
            if (body == null || body.sprite == null) return (fallback != null ? fallback.position : Vector3.zero) + Vector3.up;
            return body.transform.position + body.transform.up * (body.sprite.bounds.max.y * body.transform.lossyScale.y);
        }

        /// <summary>The middle of the body's sprite.</summary>
        public static Vector3 Centre(SpriteRenderer body, Transform fallback) => (Feet(body, fallback) + Top(body, fallback)) * 0.5f;

        /// <summary>The body's sprite height in world units.</summary>
        public static float Height(SpriteRenderer body)
            => body != null && body.sprite != null ? body.sprite.bounds.size.y * body.transform.lossyScale.y : 1f;

        /// <summary>
        /// The drawn part of the body, without the empty space round it in the sprite's cell: bottom and top
        /// from its origin along the screen's up, in world units.
        /// </summary>
        public static void DrawnExtent(SpriteRenderer body, out float bottom, out float top)
        {
            bottom = -0.5f; top = 0.5f;
            if (body == null || body.sprite == null) return;
            bottom = float.MaxValue; top = float.MinValue;
            foreach (Vector2 v in body.sprite.vertices) { bottom = Mathf.Min(bottom, v.y); top = Mathf.Max(top, v.y); }
            bottom *= body.transform.lossyScale.y;
            top *= body.transform.lossyScale.y;
        }

        /// <summary>From the object's position to where its drawn feet touch the floor, on screen.</summary>
        public static Vector3 ToDrawnFeet(SpriteRenderer body, Transform root)
        {
            if (body == null || body.sprite == null) return Vector3.zero;
            DrawnExtent(body, out float bottom, out _);
            return body.transform.position + body.transform.up * bottom - root.position;
        }

        /// <summary>Pull a point towards the camera so a camera-facing ground quad isn't cut by the floor.</summary>
        public static Vector3 Lift(Vector3 p, float amount)
        {
            var cam = Camera.main;
            return cam != null ? p - cam.transform.forward * amount : p;
        }

        /// <summary>Lift an effect as far as its art reaches below its pivot (at its current scale), so a big ground effect never sinks into the floor.</summary>
        public static void LiftClear(PixelFxSprite fx)
        {
            if (fx == null || !fx.TryGetComponent(out SpriteRenderer r) || r.sprite == null) return;
            fx.transform.position = Lift(fx.transform.position, Mathf.Max(0f, -r.sprite.bounds.min.y * fx.transform.lossyScale.y));
        }

        /// <summary>On-screen length of a world-space segment (for sizing tiled beams).</summary>
        public static float ScreenLength(Vector3 d)
        {
            var cam = Camera.main;
            if (cam == null) return d.magnitude;
            float x = Vector3.Dot(d, cam.transform.right), y = Vector3.Dot(d, cam.transform.up);
            return Mathf.Sqrt(x * x + y * y);
        }

        /// <summary>Size a tiled (FullRect) beam to run from its position along d.</summary>
        public static void StretchTiled(PixelFxSprite fx, Vector3 d)
        {
            if (fx == null) return;
            fx.SetDirection(d);
            if (fx.TryGetComponent(out SpriteRenderer r)) r.size = new Vector2(ScreenLength(d) / Mathf.Max(0.0001f, fx.transform.lossyScale.x), r.size.y);
        }

        public static void SetOrder(Component fx, int order)
        {
            if (fx != null && fx.TryGetComponent(out SpriteRenderer r)) r.sortingOrder = order;
        }
    }
}
