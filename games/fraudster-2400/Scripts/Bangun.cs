using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Fraudster
{
    // Bahan dan bentuk 3D: dinding, lantai, kotak, papan berdiri. 16 piksel = 1 meter dunia.
    public static class Bangun
    {
        static Material dasarLit, dasarNyala, dasarTembus; static readonly Dictionary<string, Material> simpan = new Dictionary<string, Material>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { dasarLit = dasarNyala = dasarTembus = null; simpan.Clear(); }

        static Material Ambil(string aset, string shader) { var m = Resources.Load<Material>("Fraudster/Data/" + aset); if (m == null) { m = new Material(Shader.Find(shader)); if (aset != "Tembus") { m.SetFloat("_AlphaClip", 1); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cutoff", 0.5f); m.SetFloat("_Cull", 0); m.SetFloat("_Smoothness", 0); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); } } return m; }
        public static Material Lit { get { if (dasarLit == null) dasarLit = Ambil("Dunia", "Universal Render Pipeline/Lit"); return dasarLit; } }
        public static Material Nyala { get { if (dasarNyala == null) dasarNyala = Ambil("Nyala", "Universal Render Pipeline/Unlit"); return dasarNyala; } }
        public static Material Tembus { get { if (dasarTembus == null) { dasarTembus = Ambil("Tembus", "Sprites/Default"); if (dasarTembus.renderQueue < 3000) dasarTembus.renderQueue = 3000; } return dasarTembus; } }

        public static Material Bahan(string gbr, bool nyala = false)
        {
            string k = gbr + (nyala ? "#n" : ""); Material m; if (simpan.TryGetValue(k, out m) && m != null) return m;
            m = new Material(nyala ? Nyala : Lit) { name = k, mainTexture = Gbr.Tex(gbr) }; if (nyala) m.SetColor("_BaseColor", new Color(1.25f, 1.25f, 1.25f, 1)); simpan[k] = m; return m;
        }

        public static Mesh Kuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, float u0, float v0, float u1, float v1)
        {
            // a kiri bawah, b kanan bawah, c kiri atas, d kanan atas
            var m = new Mesh { name = "kuad" }; m.vertices = new[] { a, b, c, d }; m.uv = new[] { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u0, v1), new Vector2(u1, v1) }; m.normals = new[] { n, n, n, n }; m.triangles = new[] { 0, 2, 1, 2, 3, 1 }; m.RecalculateBounds(); return m;
        }
        public static MeshRenderer Taruh(string nama, Transform induk, Mesh m, Material mat, bool bayang = true)
        {
            var g = new GameObject(nama); g.transform.SetParent(induk, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = bayang ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off; r.receiveShadows = true; return r;
        }
        static readonly Vector3 Depan = new Vector3(0, 0.32f, -0.947f);

        // sepotong gambar jadi dinding tegak. px = koordinat piksel dari kiri atas gambar
        public static void Dinding(Transform induk, string gbr, float px0, float px1, float pyAtas, float pyBawah, float z, float geserX = 0, bool nyalaJuga = true)
        {
            var t = Gbr.Tex(gbr); float w = t.width, h = t.height; float x0 = px0 / 16f + geserX, x1 = px1 / 16f + geserX, y1 = (pyBawah - pyAtas) / 16f;
            float dasarY = 0;
            var m = Kuad(new Vector3(x0, dasarY, z), new Vector3(x1, dasarY, z), new Vector3(x0, y1, z), new Vector3(x1, y1, z), Depan, px0 / w, 1 - pyBawah / h, px1 / w, 1 - pyAtas / h);
            Taruh("dinding", induk, m, Bahan(gbr));
            if (nyalaJuga)
            {
                var n = gbr.Replace("_tengah", "_nyala"); var m2 = Kuad(new Vector3(x0, dasarY, z - 0.03f), new Vector3(x1, dasarY, z - 0.03f), new Vector3(x0, y1, z - 0.03f), new Vector3(x1, y1, z - 0.03f), Depan, px0 / w, 1 - pyBawah / h, px1 / w, 1 - pyAtas / h);
                Taruh("nyala", induk, m2, Bahan(n, true), false);
            }
        }

        public static MeshRenderer Lantai(Transform induk, string gbr, float x, float z, float w, float d, float y, float skala = 8f)
        {
            var m = Kuad(new Vector3(x, y, z), new Vector3(x + w, y, z), new Vector3(x, y, z + d), new Vector3(x + w, y, z + d), Vector3.up, x / skala, z / skala, (x + w) / skala, (z + d) / skala);
            return Taruh("lantai", induk, m, Bahan(gbr), false);
        }
        public static MeshRenderer Tempelan(Transform induk, string gbr, float cx, float cz, float w, float d, float y = 0.02f)
        {
            var m = Kuad(new Vector3(cx - w / 2, y, cz - d / 2), new Vector3(cx + w / 2, y, cz - d / 2), new Vector3(cx - w / 2, y, cz + d / 2), new Vector3(cx + w / 2, y, cz + d / 2), Vector3.up, 0, 0, 1, 1);
            return Taruh("tempelan", induk, m, Bahan(gbr), false);
        }

        // potongan dinding yang maju ke depan jadi bangunan: muka, dua sisi, dan atap
        public static void Gedung(Transform induk, string gbr, float px0, float px1, float pyAtas, float dalam, float zBelakang, Color warnaAtap, float pyAtap)
        {
            var t = Gbr.Tex(gbr); float w = t.width, h = t.height; float z = zBelakang - dalam, x0 = px0 / 16f, x1 = px1 / 16f, y1 = (180 - pyAtas) / 16f;
            Dinding(induk, gbr, px0, px1, pyAtas, 180, z);
            y1 = (180 - pyAtap) / 16f; float v0 = 1 - 180 / h, v1 = 1 - pyAtap / h, ul = (px0 + 9.5f) / w, ur = (px1 - 9.5f) / w; float xi0 = x0 + 0.5f, xi1 = x1 - 0.5f;
            Taruh("sisi", induk, Kuad(new Vector3(xi0, 0, zBelakang), new Vector3(xi0, 0, z), new Vector3(xi0, y1, zBelakang), new Vector3(xi0, y1, z), Vector3.right * -1, ul, v0, ul + 0.2f / w, v1), Bahan(gbr));
            Taruh("sisi", induk, Kuad(new Vector3(xi1, 0, z), new Vector3(xi1, 0, zBelakang), new Vector3(xi1, y1, z), new Vector3(xi1, y1, zBelakang), Vector3.right, ur, v0, ur + 0.2f / w, v1), Bahan(gbr));
            var ma = Polos(warnaAtap); Taruh("atap", induk, Kuad(new Vector3(xi0, y1 - 0.15f, z + 0.1f), new Vector3(xi1, y1 - 0.15f, z + 0.1f), new Vector3(xi0, y1 + 0.6f, zBelakang), new Vector3(xi1, y1 + 0.6f, zBelakang), new Vector3(0, 0.95f, -0.3f), 0, 0, 1, 1), ma);
        }
        public static Material Polos(Color c)
        {
            Color32 q = c; string k = "polos" + q.r + "," + q.g + "," + q.b; Material m; if (simpan.TryGetValue(k, out m) && m != null) return m; m = new Material(Lit) { name = k }; m.SetColor("_BaseColor", c); m.mainTexture = Gbr.Putih.texture; simpan[k] = m; return m;
        }
        public static Material PolosNyala(Color c, float kuat = 1.4f)
        {
            Color32 q = c; string k = "nyala" + q.r + "," + q.g + "," + q.b; Material m; if (simpan.TryGetValue(k, out m) && m != null) return m; m = new Material(Nyala) { name = k }; m.SetColor("_BaseColor", new Color(c.r * kuat, c.g * kuat, c.b * kuat, 1)); m.mainTexture = Gbr.Putih.texture; simpan[k] = m; return m;
        }

        public static void Kotak(Transform induk, string gbr, float x, float z, float s, float y = 0)
        {
            float a = x - s / 2, b = x + s / 2, c = z - s / 2, d = z + s / 2, t = y + s; var m = Bahan(gbr); 
            Taruh("kotak", induk, Kuad(new Vector3(a, y, c), new Vector3(b, y, c), new Vector3(a, t, c), new Vector3(b, t, c), Depan, 0, 0, 1, 1), m);
            Taruh("kotak", induk, Kuad(new Vector3(a, t, c), new Vector3(b, t, c), new Vector3(a, t, d), new Vector3(b, t, d), Vector3.up, 0, 0, 1, 1), m);
            Taruh("kotak", induk, Kuad(new Vector3(a, y, d), new Vector3(a, y, c), new Vector3(a, t, d), new Vector3(a, t, c), Vector3.right * -1, 0, 0, 1, 1), m);
            Taruh("kotak", induk, Kuad(new Vector3(b, y, c), new Vector3(b, y, d), new Vector3(b, t, c), new Vector3(b, t, d), Vector3.right, 0, 0, 1, 1), m);
        }
        public static void Balok(Transform induk, Material m, float x0, float x1, float y0, float y1, float z0, float z1)
        {
            Taruh("balok", induk, Kuad(new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), Depan, 0, 0, 1, 1), m);
            Taruh("balok", induk, Kuad(new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), Vector3.up, 0, 0, 1, 1), m);
            Taruh("balok", induk, Kuad(new Vector3(x0, y0, z1), new Vector3(x0, y0, z0), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), Vector3.right * -1, 0, 0, 1, 1), m);
            Taruh("balok", induk, Kuad(new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), Vector3.right, 0, 0, 1, 1), m);
        }

        public const float Tegak = 1.12f;     // ganti rugi karena kamera miring, biar piksel tetep kotak
        // papan berdiri: props dan tokoh. Poros di tengah bawah.
        public static MeshRenderer Berdiri(Transform induk, string gbr, float x, float y, float z, bool balik = false, float skala = 1f, int bingkai = 1)
        {
            var t = Gbr.Tex(gbr); if (t == null) { Debug.LogWarning("Gambar gak ketemu: " + gbr); return null; }
            float w = t.width / 16f / bingkai * skala, h = t.height / 16f * skala * Tegak;
            var m = Kuad(new Vector3(-w / 2, 0, 0), new Vector3(w / 2, 0, 0), new Vector3(-w / 2, h, 0), new Vector3(w / 2, h, 0), Depan, balik ? 1 : 0, 0, balik ? 0 : 1, 1);
            var r = Taruh(gbr, induk, m, Bahan(gbr)); r.transform.localPosition = new Vector3(x, y, z); return r;
        }
        static Mesh _satu;
        public static Mesh Satuan { get { if (_satu == null) _satu = Kuad(new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0), Vector3.back, 0, 0, 1, 1); return _satu; } }
    }
}
