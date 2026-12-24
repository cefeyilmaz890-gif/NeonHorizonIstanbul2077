using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Yerdeki ganimet: kademe renginde ışık sütunu, "[E]" ipucu, havuz. Nesne en çok Max kez üretilir, sonra hep yeniden kullanılır.</summary>
    public class NHLootWorld : MonoBehaviour
    {
        public const int Max = 48; private const float Reach = 1.9f, See = 75f, Life = 420f;
        private class Drop { public GameObject g; public MeshFilter f; public MeshRenderer r; public NHLootItem i; public Vector3 p; public float t; public bool fresh; }
        private static NHLootWorld me; private readonly List<Drop> pool = new List<Drop>(Max); private readonly Mesh[] mesh = new Mesh[8 * NHLoot.Tiers]; private readonly Material[][] mats = new Material[8 * NHLoot.Tiers][];
        private Drop near; private int nearN; private string prompt = ""; private int scan; private float spin; private NHLootItem fullToast; public NHPlayer player;
        private static readonly NHCol[] tierCol = { NHCol.LightGrey, NHCol.Lime, NHCol.Blue, NHCol.Violet, NHCol.Amber };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetStatics() => me = null;
        private void Awake() => me = this;
        private void OnDestroy() { foreach (Mesh m in mesh) if (m != null) Destroy(m); if (me == this) me = null; }

        // ------------------------------------------------------------ DIŞARIYA AÇIK
        /// <summary>Eşyayı noktanın altındaki zemine bırakır. fresh: oyuncunun kendi bıraktığı değil, yeni ganimet (silahın yanında bir şarjör verir).</summary>
        public static void Put(NHLootItem i, Vector3 p, bool fresh = true)
        {
            if (me == null || i == null || i.n <= 0) return; Drop d = me.Free(); d.i = i; d.fresh = fresh; d.t = Life; if (Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, 7f, ~(1 << 2), QueryTriggerInteraction.Ignore)) p.y = h.point.y; else p.y = Mathf.Max(NHWorld.SurfaceY(p.x, p.z), 0); d.p = p;
            int k = (int)i.def.cat * NHLoot.Tiers + i.tier; if (me.mesh[k] == null) me.Build(k, i.def.cat, i.tier); d.f.sharedMesh = me.mesh[k]; d.r.sharedMaterials = me.mats[k]; d.g.transform.position = p; d.g.SetActive(true);
        }
        /// <summary>Bir yerin ganimetini çevreye saçar (sandık, çöp, bagaj, baskın sonrası...). Dönen: düşen parça sayısı; 0 = boş çıktı.</summary>
        public static int Scatter(NHLootSource s, Vector3 p, int rolls = 1, float radius = .7f)
        {
            int n = 0; for (int k = 0; k < rolls; k++) { NHLootItem i = NHLoot.TryRoll(ref NHLootSystem.Rng, s, NHLootSystem.Luck, NHLootSystem.Zorluk); if (i == null) continue; Put(i, p + Around(radius)); n++; } return n;
        }
        public static Vector3 Around(float r) { float a = NHLootSystem.Rng.Range(0, 6.283f), q = r * Mathf.Sqrt(NHLootSystem.Rng.Value); return new Vector3(Mathf.Cos(a) * q, 0, Mathf.Sin(a) * q); }
        /// <summary>Erişilebilir ganimet varsa ipucunu verir. Çanta doluysa E tuşunu kapmaz, bir kez uyarır.</summary>
        public static bool Near(Vector3 p, out string s)
        {
            s = ""; if (me == null) return false; Drop b = null; float bd = Reach * Reach; foreach (Drop d in me.pool) { if (d.i == null) continue; Vector3 q = d.p - p; if (q.y > 1.6f || q.y < -1.6f) continue; float l = q.x * q.x + q.z * q.z; if (l < bd) { bd = l; b = d; } }
            if (b == null) { me.near = null; me.fullToast = null; return false; }
            if (!NHLootSystem.CanTake(b.i)) { me.near = null; if (me.fullToast != b.i) { me.fullToast = b.i; NHHud.Toast("Çanta dolu: " + b.i.Name + " yerde kaldı"); } return false; }
            if (me.near != b || me.nearN != b.i.n || me.prompt.Length == 0) { me.near = b; me.nearN = b.i.n; me.prompt = b.i.def.cat == NHLootCat.Nakit ? "[E] Al: " + NHSave.TL(b.i.n) : "[E] Al: " + b.i.Name + (b.i.n > 1 ? " x" + b.i.n : "") + "  ·  " + NHLoot.TierName[b.i.tier]; }
            s = me.prompt; return true;
        }
        /// <summary>Near'ın son gösterdiği ganimeti alır.</summary>
        public static void Take() { Drop d = me == null ? null : me.near; if (d == null || d.i == null) return; int left = NHLootSystem.Collect(d.i, d.fresh); if (d.fresh) NHGelisim.Kazan(NHDal.Teknik, 2); if (left <= 0) me.Hide(d); else { d.i.n = left; d.fresh = false; } me.near = null; }
        public static void Clear() { if (me != null) foreach (Drop d in me.pool) me.Hide(d); }

        // ------------------------------------------------------------ HAVUZ
        private void Hide(Drop d) { d.i = null; d.g.SetActive(false); if (near == d) near = null; }
        private Drop Free()
        {
            foreach (Drop d in pool) if (d.i == null) return d;
            if (pool.Count < Max) { GameObject g = new GameObject("Ganimet") { layer = 2 }; g.transform.SetParent(transform, false); Drop d = new Drop { g = g, f = g.AddComponent<MeshFilter>(), r = g.AddComponent<MeshRenderer>() }; d.r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; pool.Add(d); return d; }
            Drop w = pool[0]; foreach (Drop d in pool) if (d.i.tier < w.i.tier || d.i.tier == w.i.tier && d.t < w.t) w = d; if (near == w) near = null; return w;   // havuz dolu: en değersiz ve en eski
        }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Drop");
        public void Tick(float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (dt <= 0 || pool.Count == 0) return; spin = (spin + dt * 40) % 360; Quaternion q = Quaternion.Euler(0, spin, 0); Vector3 c = player.WorldPos; float s2 = See * See;
            for (int k = 0; k < pool.Count; k++) { Drop d = pool[k]; if (d.i == null) continue; if (d.g.activeSelf) d.g.transform.localRotation = q; if ((k + scan) % 16 != 0) continue; d.t -= dt * 16; float l = (d.p - c).sqrMagnitude; if (d.t <= 0 || l > 260 * 260) { Hide(d); continue; } bool on = l < s2; if (on != d.g.activeSelf) d.g.SetActive(on); }
            scan = (scan + 1) & 15;
        }

        // ------------------------------------------------------------ MODEL
        private void Build(int k, NHLootCat c, int tier)
        {
            NHMeshBuilder b = new NHMeshBuilder(); NHCol n = tierCol[tier]; const float y = .32f; void B(float x, float yy, float z, float w, float h, float d, NHCol col, NHMat m = NHMat.Solid) => b.Box(m, new Vector3(x, y + yy, z), new Vector3(w, h, d), col, true);
            switch (c)
            {
                case NHLootCat.Silah: b.Set(Matrix4x4.TRS(new Vector3(0, y, -.15f), Quaternion.identity, Vector3.one * 1.15f)); GunShape(b, 2, n); b.Reset(); break;
                case NHLootCat.Mermi: B(0, 0, 0, .3f, .18f, .2f, NHCol.P14); B(0, .1f, 0, .31f, .03f, .21f, NHCol.DarkGrey); B(0, 0, 0, .305f, .05f, .205f, n, NHMat.Neon); break;
                case NHLootCat.Saglik: B(0, 0, 0, .3f, .22f, .14f, NHCol.White); B(0, 0, 0, .16f, .05f, .15f, NHCol.Red, NHMat.Neon); B(0, 0, 0, .05f, .16f, .15f, NHCol.Red, NHMat.Neon); break;
                case NHLootCat.Yiyecek: b.Cylinder(NHMat.Solid, new Vector3(0, y - .1f, 0), .08f, .12f, .2f, 10, NHCol.Cream); b.Cylinder(NHMat.Neon, new Vector3(0, y + .1f, 0), .125f, .125f, .02f, 10, n); break;
                case NHLootCat.Giyim: B(0, 0, 0, .34f, .1f, .26f, NHCol.Denim); B(0, .08f, 0, .3f, .06f, .24f, NHCol.Jacket); B(0, .03f, 0, .345f, .02f, .265f, n, NHMat.Neon); break;
                case NHLootCat.Parca: b.Cylinder(NHMat.Paint, new Vector3(0, y - .06f, 0), .13f, .13f, .1f, 8, NHCol.Chrome); b.Cylinder(NHMat.Neon, new Vector3(0, y + .04f, 0), .06f, .06f, .03f, 8, n); break;
                case NHLootCat.Nakit: B(0, -.02f, 0, .26f, .05f, .13f, NHCol.Leaf2); B(.02f, .03f, .01f, .26f, .05f, .13f, NHCol.Leaf2); B(0, 0, 0, .05f, .12f, .14f, NHCol.Cream); break;
                default: B(0, 0, 0, .26f, .2f, .22f, NHCol.WoodDark); B(0, .11f, 0, .1f, .02f, .225f, n, NHMat.Neon); break;
            }
            Color32 g = NHLoot.TierColor[tier]; float hgt = 2f + tier * 1.1f, w0 = .1f + tier * .035f; Vector3 up = Vector3.up * hgt; for (int s = 0; s < 2; s++) { Vector3 e = (s == 0 ? Vector3.right : Vector3.forward) * w0; b.GlowQuad(-e, up - e, up + e, e, 2, g); b.GlowQuad(e, up + e, up - e, -e, 2, g); }
            b.GroundGlow(new Vector3(0, .04f, 0), .55f + tier * .12f, g); mesh[k] = b.ToMesh("Ganimet_" + k, out mats[k]);
        }
        /// <summary>Basit silah gövdesi, namlu +z. 0 tabanca, 1 kısa otomatik, 2 tüfek, 3 pompalı.</summary>
        public static void GunShape(NHMeshBuilder b, int kind, NHCol neon)
        {
            void B(float x, float y, float z, float w, float h, float d, NHCol c, NHMat m = NHMat.Paint) => b.Box(m, new Vector3(x, y, z), new Vector3(w, h, d), c, true);
            B(0, -.09f, -.01f, .035f, .14f, .055f, NHCol.DarkGrey, NHMat.Solid); if (kind == 0) { B(0, .01f, .07f, .036f, .055f, .21f, NHCol.Black); B(.0185f, .02f, .08f, .005f, .012f, .12f, neon, NHMat.Neon); return; }
            float l = kind == 1 ? .32f : .46f; B(0, .01f, .15f, .05f, .09f, l, kind == 3 ? NHCol.Black : NHCol.DarkGrey); B(0, .02f, .15f + l * .5f + .12f, .024f, .024f, kind == 1 ? .14f : .3f, NHCol.Lead); B(0, -.01f, -.17f, .04f, .09f, .2f, kind == 3 ? NHCol.Wood : NHCol.Black, NHMat.Solid); if (kind == 3) B(0, -.035f, .36f, .05f, .045f, .2f, NHCol.Wood, NHMat.Solid); else B(0, -.13f, .16f, .032f, .19f, .05f, NHCol.Black); B(.027f, .02f, .15f, .005f, .012f, l * .7f, neon, NHMat.Neon);
        }
    }
}
