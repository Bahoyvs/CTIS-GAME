using System.Collections.Generic;
using CBuilding.Enemies;
using CBuilding.Heroes;
using Unity.Netcode;
using UnityEngine;

namespace CBuilding.VFX
{
    /// <summary>
    /// Kerem's passive, Chain Malfunction, on every client: the burst on each enemy that explodes (K16), a flick over his
    /// own head when a kill winds his cooldowns on (K17, only the player himself sees it) and the spirits: born, waiting
    /// beside their enemy, jumping, renewed, gone (K18-K21). Follows KeremPassiveController.SpiritStates and its events;
    /// never touches gameplay. The damage of a jump is dealt when it starts, the comet needs a moment to arrive.
    /// </summary>
    [RequireComponent(typeof(KeremPassiveController))]
    public class KeremPassiveVfx : MonoBehaviour
    {
        [Header("Explosion")]
        [Tooltip("Same burst, different seeds: one is picked each time, never the same twice in a row.")]
        [SerializeField] private PixelFxSprite[] burstFx = new PixelFxSprite[3];
        [Tooltip("Enemies killed in one chain explode this long after each other, up to Max Chain Delay.")]
        [SerializeField] private float chainStep = 0.04f;
        [SerializeField] private float maxChainDelay = 0.24f;
        [SerializeField] private PixelFxSprite rechargeFx;

        [Header("Spirits")]
        [SerializeField] private PixelFxSprite birthFx;
        [SerializeField] private PixelFxSprite idleFx;
        [SerializeField] private PixelFxSprite dashFx;
        [SerializeField] private PixelFxSprite hitFx;
        [SerializeField] private PixelFxSprite renewFx;
        [SerializeField] private PixelFxSprite fadeFx;
        [Tooltip("World units per second on screen; every jump takes between 0.12 and 0.3 s.")]
        [SerializeField] private float dashSpeed = 26f;

        private const float BurstBody = 1.24f;         // the burst is drawn for a body this tall...
        private const float BurstFloor = 36f / 64f;    // ...with its floor ring this far below its middle
        private const float Lift = 0.8f;               // towards the camera, clear of the floor and the enemy

        private const float RenewHold = 0.17f;         // the ring closes and flashes before it jumps on

        private enum Phase { Waiting, Birth, Idle, Dash }

        private class Wisp
        {
            public ushort Id;
            public byte Jumps, Renewals;
            public bool Jump, Renewed, Listed;
            public ulong NextHost;
            public Vector3 NextPoint;
            public ulong HostId;
            public BaseEnemy Host;
            public SpriteRenderer Body;
            public float Bottom, Top;
            public int Slot;          // its place round the enemy it is on
            public Phase Phase;
            public float Timer, Duration;
            public Vector3 At, From, Last;
            public PixelFxSprite Fx, Renew;
        }

        private readonly List<Wisp> _wisps = new();
        private readonly List<(float time, ulong id, Vector3 at)> _bursts = new();
        private KeremPassiveController _passive;
        private KeremVfx _kerem;
        private PixelFxSprite _recharge;
        private int _lastBurst;

        private void Awake()
        {
            _passive = GetComponent<KeremPassiveController>();
            _kerem = GetComponent<KeremVfx>();
        }

        private void OnEnable()
        {
            _passive.OnMalfunction += QueueBursts;
            _passive.OnRecharged += PlayRecharge;
        }

        private void OnDisable()
        {
            _passive.OnMalfunction -= QueueBursts;
            _passive.OnRecharged -= PlayRecharge;
            foreach (Wisp w in _wisps) DestroyArt(w);
            _wisps.Clear();
            _bursts.Clear();
        }

        // ---- Explosion and recharge ----

        private void QueueBursts(ulong[] ids, Vector3[] at)
        {
            for (int i = 0; i < ids.Length; i++) _bursts.Add((Time.time + Mathf.Min(i * chainStep, maxChainDelay), ids[i], at[i]));
        }

        private void PlayBurst(ulong id, Vector3 at)
        {
            Vector3 up = Up(), feet = at - up * (BurstBody / 2f);
            float scale = 1f;
            SpriteRenderer body = BodyOf(id, out _);
            if (body != null)
            {
                VfxBodies.DrawnExtent(body, out float bottom, out float top);
                feet = body.transform.position + up * bottom;
                scale = Mathf.Clamp((top - bottom) / BurstBody, 0.8f, 1.6f);
            }
            _lastBurst = (_lastBurst + Random.Range(1, burstFx.Length)) % burstFx.Length;
            PixelFxSprite fx = PixelFxSprite.Spawn(burstFx[_lastBurst], feet + up * (BurstFloor * scale), Vector3.zero);
            if (fx == null) return;
            fx.transform.localScale = Vector3.one * scale;
            VfxBodies.SetOrder(fx, 100);
            VfxBodies.LiftClear(fx);
            if (_kerem != null && _kerem.InUltimateMode) _kerem.Stamps.Drop(KeremStamps.Kind.Patch, feet); // K39
        }

        private void PlayRecharge()
        {
            if (!_passive.IsOwner || _recharge != null) return; // one at a time, however fast he kills
            SpriteRenderer body = VfxBodies.BodyOf(gameObject);
            if (body == null) return;
            VfxBodies.DrawnExtent(body, out _, out float top);
            _recharge = PixelFxSprite.Spawn(rechargeFx, VfxBodies.Lift(body.transform.position + Up() * (top + 0.24f), Lift), Vector3.zero);
            if (_recharge == null) return;
            VfxBodies.SetOrder(_recharge, 104);
            _recharge.transform.SetParent(transform, true);
        }

        // ---- Spirits ----

        private void LateUpdate()
        {
            if (!_passive.IsSpawned) return;

            for (int i = 0; i < _bursts.Count; i++)
            {
                if (Time.time < _bursts[i].time) continue;
                PlayBurst(_bursts[i].id, _bursts[i].at);
                _bursts.RemoveAt(i--);
            }

            ReadSpirits();
            foreach (Wisp w in _wisps) Move(w);
        }

        private void ReadSpirits()
        {
            foreach (Wisp w in _wisps) w.Listed = false;
            int born = 0;
            foreach (KeremPassiveController.SpiritState s in _passive.SpiritStates)
            {
                Wisp w = _wisps.Find(o => o.Id == s.Id);
                if (w == null) _wisps.Add(w = Add(s, ref born));
                w.Listed = true;
                if (w.Jumps != s.Jumps)
                {
                    w.Jumps = s.Jumps;
                    w.Jump = true;
                    w.NextHost = s.HostId;
                    w.NextPoint = s.To;
                }
                if (w.Renewals != s.Renewals)
                {
                    w.Renewals = s.Renewals;
                    w.Renewed = true;
                }
            }

            for (int i = _wisps.Count - 1; i >= 0; i--)
            {
                Wisp w = _wisps[i];
                if (w.Listed) continue;
                if (w.Phase != Phase.Waiting) Make(fadeFx, w.At, 103);
                DestroyArt(w);
                _wisps.RemoveAt(i);
            }
        }

        private Wisp Add(KeremPassiveController.SpiritState s, ref int born)
        {
            var w = new Wisp { Id = s.Id, Renewals = s.Renewals };
            if (s.Jumps > 1) // joined late: it has been around for a while
            {
                w.Jumps = s.Jumps;
                Ride(w, s.HostId);
                w.At = HasBody(w) ? Anchor(w) : s.To;
                w.Phase = Phase.Idle;
                w.Fx = Make(idleFx, w.At, 103);
                return w;
            }

            // Out of the corpse one after another, side by side, so four don't look like one.
            float side = (born % 2 == 0 ? -1f : 1f) * (0.16f + 0.26f * (born / 2));
            w.At = s.From + Right() * side + Up() * 0.3f;
            w.Timer = 0.12f + born * 0.06f; // let the burst go off first
            born++;
            return w;
        }

        private void Move(Wisp w)
        {
            w.Timer -= Time.deltaTime;
            switch (w.Phase)
            {
                case Phase.Waiting:
                    if (w.Timer > 0f) return;
                    w.Phase = Phase.Birth;
                    w.Fx = Make(birthFx, w.At, 103);
                    break;

                case Phase.Birth:
                    if (w.Fx != null) break; // the one-shot destroys itself, on the spot where the idle loop goes on
                    w.Phase = Phase.Idle;
                    w.Fx = Make(idleFx, w.At, 103);
                    break;

                case Phase.Idle:
                    if (w.Renewed) // seen on the wisp, so one renewed in mid-jump lands first
                    {
                        w.Renewed = false;
                        if (w.Renew != null) Destroy(w.Renew.gameObject);
                        w.Renew = Make(renewFx, w.At, 104);
                        w.Timer = RenewHold;
                    }
                    if (w.Jump && w.Timer <= 0f) { StartDash(w); break; }
                    if (HasBody(w))
                        w.At = Vector3.Lerp(w.At, Anchor(w), 1f - Mathf.Exp(-9f * Time.deltaTime));
                    break;

                case Phase.Dash:
                    Dash(w);
                    break;
            }
            if (w.Fx != null) w.Fx.transform.position = VfxBodies.Lift(w.At, Lift);
            if (w.Renew != null) w.Renew.transform.position = VfxBodies.Lift(w.At, Lift);
        }

        private void StartDash(Wisp w)
        {
            w.Jump = false;
            Ride(w, w.NextHost);
            w.Phase = Phase.Dash;
            w.From = w.Last = w.At;
            w.Duration = Mathf.Clamp(VfxBodies.ScreenLength(Target(w) - w.From) / dashSpeed, 0.12f, 0.3f);
            w.Timer = w.Duration;
            if (w.Fx != null) Destroy(w.Fx.gameObject);
            w.Fx = Make(dashFx, w.At, 103);
            if (w.Fx != null) w.Fx.SetDirection(Target(w) - w.From);
        }

        private void Dash(Wisp w)
        {
            Vector3 to = Target(w);
            float u = Mathf.Clamp01(1f - w.Timer / w.Duration), eased = u * u * (1.6f - 0.6f * u);
            float arc = Mathf.Sin(u * Mathf.PI) * Mathf.Min(0.35f, 0.12f * VfxBodies.ScreenLength(to - w.From));
            w.At = Vector3.Lerp(w.From, to, eased) + Up() * arc;
            if (w.Fx != null) w.Fx.SetDirection(w.At - w.Last);
            w.Last = w.At;
            if (u < 1f) return;

            PixelFxSprite hit = Make(hitFx, to, 102);
            if (hit != null) VfxBodies.LiftClear(hit);
            if (w.Fx != null) Destroy(w.Fx.gameObject);
            w.Fx = Make(idleFx, w.At, 103);
            if (w.Fx != null) w.Fx.Skip(w.Id * 0.37f); // several on one enemy don't bob in step
            w.Phase = Phase.Idle;
            w.Timer = 0f;
        }

        /// <summary>Sit on an enemy, in the first place round it that no other spirit has.</summary>
        private void Ride(Wisp w, ulong hostId)
        {
            w.HostId = hostId;
            w.Body = BodyOf(hostId, out w.Host);
            if (w.Body != null) VfxBodies.DrawnExtent(w.Body, out w.Bottom, out w.Top);
            w.Slot = 0;
            while (_wisps.Exists(o => o != w && o.Phase != Phase.Waiting && o.HostId == hostId && o.Slot == w.Slot)) w.Slot++;
        }

        /// <summary>Its enemy is still there, dead or alive, and is still the same one (pooled enemies are used again).</summary>
        private static bool HasBody(Wisp w) => w.Body != null && w.Host != null && w.Host.IsSpawned && w.Host.NetworkObjectId == w.HostId;

        private static Vector3 Target(Wisp w) => HasBody(w) ? w.Body.transform.position + Up() * ((w.Bottom + w.Top) / 2f) : w.NextPoint;

        /// <summary>Beside the head, right then left, further spirits below: the enemy itself stays in the clear.</summary>
        private static Vector3 Anchor(Wisp w)
        {
            int row = w.Slot / 2;
            bool right = w.Slot % 2 == 0;
            float tall = w.Top - w.Bottom, away = 0.32f * tall + 0.12f + (row % 2) * 0.2f;
            float down = 0.16f * tall + 0.27f * row + (right ? 0f : 0.1f);
            return w.Body.transform.position + Up() * (w.Top - down) + Right() * (right ? away : -away);
        }

        private SpriteRenderer BodyOf(ulong id, out BaseEnemy enemy)
        {
            enemy = null;
            if (_passive.NetworkManager == null || !_passive.NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(id, out NetworkObject no)) return null;
            return no.TryGetComponent(out enemy) ? VfxBodies.BodyOf(no.gameObject) : null;
        }

        private static PixelFxSprite Make(PixelFxSprite prefab, Vector3 at, int order)
        {
            PixelFxSprite fx = PixelFxSprite.Spawn(prefab, VfxBodies.Lift(at, Lift), Vector3.zero);
            VfxBodies.SetOrder(fx, order);
            return fx;
        }

        private static void DestroyArt(Wisp w)
        {
            if (w.Fx != null) Destroy(w.Fx.gameObject);
            if (w.Renew != null) Destroy(w.Renew.gameObject);
        }

        private static Vector3 Up() => Camera.main != null ? Camera.main.transform.up : Vector3.up;
        private static Vector3 Right() => Camera.main != null ? Camera.main.transform.right : Vector3.right;
    }
}
