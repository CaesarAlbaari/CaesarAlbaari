using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Warna palet, pemuat gambar, dan pabrik objek. Semua gambar diambil dari Resources/Fraudster/Gambar.
    public static class Warna
    {
        public static Color H(int v, float a = 1f) { return new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f, a); }
        public static readonly Color Tinta = H(0x1E1430), Ungu = H(0x3B2A55), Abu = H(0x6B5A7E), Abu2 = H(0xA496B0), Krem = H(0xFFF6E9), Merah = H(0xC23A52), Koral = H(0xF46A5E), Kuning = H(0xFFEA7A), Emas = H(0xFFC247), Oranye = H(0xE98A3A), Hijau = H(0x8FD16A), Toska = H(0x5CCBD6), Biru = H(0x2F8FB8), Lila = H(0x9B7BE0), Lila2 = H(0xCDB8FF), Vio = H(0x2E2260), Vio2 = H(0x4A3A8C), Marun = H(0x7A2442), Coklat = H(0x3A1F2B);
        public static Color Hex(string s) { return H(System.Convert.ToInt32(s, 16)); }
        public static Color A(Color c, float a) { c.a = a; return c; }
        public static Color TipeW(Tipe t)
        {
            switch (t) { case Tipe.Tebas: return Koral; case Tipe.Setrum: return Toska; case Tipe.Hantam: return Oranye; case Tipe.Tembak: return Hijau; default: return Kuning; }
        }
    }

    public static class Gbr
    {
        public const float PPU = 16f;
        static readonly Dictionary<string, Texture2D> tex = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite[]> lembar = new Dictionary<string, Sprite[]>();
        static readonly Dictionary<string, Sprite> buatan = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { tex.Clear(); lembar.Clear(); buatan.Clear(); }

        public static Texture2D Tex(string nama)
        {
            Texture2D t;
            if (tex.TryGetValue(nama, out t) && t != null) return t;
            t = Resources.Load<Texture2D>("Fraudster/Gambar/" + nama);
            if (t != null) { t.filterMode = FilterMode.Point; t.wrapMode = nama.StartsWith("lantai/") || nama.StartsWith("ui/pola_") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; }
            tex[nama] = t;
            return t;
        }

        public static Sprite[] Lembar(string nama, int w)
        {
            Sprite[] s; string k = nama + w;
            if (lembar.TryGetValue(k, out s) && s.Length > 0 && s[0] != null) return s;
            var t = Tex(nama); int n = t.width / w; s = new Sprite[n];
            for (int i = 0; i < n; i++) s[i] = Sprite.Create(t, new Rect(i * w, 0, w, t.height), new Vector2(0, 1), PPU, 0, SpriteMeshType.FullRect);
            lembar[k] = s; return s;
        }

        public static Sprite Satu(string nama) { var t = Tex(nama); return t == null ? null : Lembar(nama, t.width)[0]; }

        // potongan dari satu gambar, koordinat dari kiri atas
        public static Sprite Potong(string nama, int x, int y, int w, int h)
        {
            string k = nama + "|" + x + "," + y + "," + w + "," + h; Sprite s;
            if (buatan.TryGetValue(k, out s) && s != null) return s;
            var t = Tex(nama); s = Sprite.Create(t, new Rect(x, t.height - y - h, w, h), new Vector2(0, 1), PPU, 0, SpriteMeshType.FullRect);
            buatan[k] = s; return s;
        }

        // potongan tokoh berdiri menghadap depan, buat dialog dan menu
        public static Sprite Orang(string gbr, bool siluet, out int w, out int h)
        {
            var t = Tex(gbr); if (t.width == Aktor.SelW * 16) { w = 56; h = 76; string n = gbr; if (siluet) return SiluetKotak(gbr, 12, 0, w, h); return Potong(gbr, 12, 0, w, h); }
            w = t.width / 2; h = t.height; return siluet ? SiluetKotak(gbr, 0, 0, w, h) : Potong(gbr, 0, 0, w, h);
        }
        static Sprite SiluetKotak(string nama, int x0, int y0, int w, int h)
        {
            string k = "sk" + nama; Sprite s; if (buatan.TryGetValue(k, out s) && s != null) return s; var t = Tex(nama); if (!t.isReadable) return Potong(nama, x0, y0, w, h); var a = t.GetPixels32(); var p = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) p[y * w + x] = a[(t.height - y0 - h + y) * t.width + x0 + x].a > 127 ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0); return DariPiksel(k, w, h, p);
        }

        static Sprite DariPiksel(string k, int w, int h, Color32[] p, bool ulang = false)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = ulang ? TextureWrapMode.Repeat : TextureWrapMode.Clamp, name = k };
            t.SetPixels32(p); t.Apply();
            var s = Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0, 1), PPU, 0, SpriteMeshType.FullRect);
            buatan[k] = s; return s;
        }

        public static Sprite Putih
        {
            get
            {
                Sprite s; if (buatan.TryGetValue("putih", out s) && s != null) return s;
                var p = new Color32[16]; for (int i = 0; i < 16; i++) p[i] = new Color32(255, 255, 255, 255);
                return DariPiksel("putih", 4, 4, p);
            }
        }

        // jajar genjang / poligon pixel dengan garis tepi, buat panel miring
        public static Sprite Poligon(int w, int h, Vector2[] ttk, Color isi, Color tepi, int tebal)
        {
            var kb = new System.Text.StringBuilder(); kb.Append("poli").Append(w).Append('x').Append(h).Append(((Color32)isi).r).Append(((Color32)isi).g).Append(((Color32)isi).b).Append(((Color32)isi).a).Append(((Color32)tepi).r).Append(((Color32)tepi).g).Append(((Color32)tepi).b).Append('t').Append(tebal);
            foreach (var q in ttk) kb.Append((int)q.x).Append(',').Append((int)q.y).Append(';');
            string k = kb.ToString(); Sprite s; if (buatan.TryGetValue(k, out s) && s != null) return s;
            var p = new Color32[w * h]; Color32 ci = isi, ct = tepi;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float X = x + 0.5f, Y = y + 0.5f; bool dlm = false; float jarak = 999;
                    for (int i = 0, j = ttk.Length - 1; i < ttk.Length; j = i++)
                    {
                        Vector2 a = ttk[i], b = ttk[j];
                        if ((a.y > Y) != (b.y > Y) && X < (b.x - a.x) * (Y - a.y) / (b.y - a.y) + a.x) dlm = !dlm;
                        if (tebal > 0)
                        {
                            float dx = b.x - a.x, dy = b.y - a.y, l = dx * dx + dy * dy; float t = l < 1e-4f ? 0 : Mathf.Clamp01(((X - a.x) * dx + (Y - a.y) * dy) / l);
                            float ex = a.x + dx * t - X, ey = a.y + dy * t - Y; jarak = Mathf.Min(jarak, Mathf.Sqrt(ex * ex + ey * ey));
                        }
                    }
                    if (dlm) p[(h - 1 - y) * w + x] = jarak < tebal ? ct : ci;
                }
            return DariPiksel(k, w, h, p);
        }

        public static Sprite Miring(int w, int h, int geser, Color isi, Color tepi, int tebal = 1)
        {
            int g = Mathf.Abs(geser);
            var t = geser >= 0 ? new[] { new Vector2(g, 0), new Vector2(w + g, 0), new Vector2(w, h), new Vector2(0, h) } : new[] { new Vector2(0, 0), new Vector2(w, 0), new Vector2(w + g, h), new Vector2(g, h) };
            return Poligon(w + g, h, t, isi, tepi, tebal);
        }

        public static Sprite Bulat(int r)
        {
            string k = "bulat" + r; Sprite s; if (buatan.TryGetValue(k, out s) && s != null) return s;
            int w = r * 2; var p = new Color32[w * w];
            for (int y = 0; y < w; y++) for (int x = 0; x < w; x++) { float dx = x + .5f - r, dy = y + .5f - r; if (dx * dx + dy * dy < r * r) p[y * w + x] = new Color32(255, 255, 255, 255); }
            return DariPiksel(k, w, w, p);
        }

        // siluet warna polos dari gambar (buat bayangan potret, kilat putih)
        public static Sprite Siluet(string nama, int w, int i)
        {
            string k = "sil" + nama + i; Sprite s; if (buatan.TryGetValue(k, out s) && s != null) return s;
            var t = Tex(nama); if (!t.isReadable) return Lembar(nama, w)[i];
            var a = t.GetPixels32(); int h = t.height; var p = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var c = a[y * t.width + i * w + x]; p[y * w + x] = c.a > 127 ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0); }
            return DariPiksel(k, w, h, p);
        }

        public static List<Color32> WarnaDari(string nama, int banyak)
        {
            var l = new List<Color32>(); var t = Tex(nama); if (t == null || !t.isReadable) { l.Add(Warna.Krem); return l; }
            var a = t.GetPixels32(); int c = 0;
            while (l.Count < banyak && c++ < banyak * 30) { var q = a[Random.Range(0, a.Length)]; if (q.a > 127) l.Add(q); }
            if (l.Count == 0) l.Add(Warna.Krem);
            return l;
        }
    }

    // UI digambar di kanvas 480x270 lewat kamera sendiri, asal koordinat di kiri atas
    public static class Ui
    {
        public const int W = 480, H = 270, Lapis = 5;
        public static Transform Akar;
        static Material _mat;
        public static Material Mat
        {
            get { if (_mat == null) { _mat = Resources.Load<Material>("Fraudster/Data/UI"); if (_mat == null) _mat = new Material(Shader.Find("Sprites/Default")); } return _mat; }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { Akar = null; _mat = null; }

        public static Vector3 P(float x, float y) { return new Vector3(x / Gbr.PPU, -y / Gbr.PPU, 0); }

        public static Transform Grup(string nama, Transform induk = null, float x = 0, float y = 0)
        {
            var g = new GameObject(nama) { layer = Lapis }; g.transform.SetParent(induk ?? Akar, false); g.transform.localPosition = P(x, y); return g.transform;
        }
        public static SpriteRenderer Gbr_(Sprite s, Transform induk, float x, float y, int urut, Color? c = null)
        {
            var g = new GameObject(s != null ? s.name : "gbr") { layer = Lapis }; g.transform.SetParent(induk ?? Akar, false); g.transform.localPosition = P(x, y);
            var r = g.AddComponent<SpriteRenderer>(); r.sprite = s; r.sharedMaterial = Mat; r.sortingOrder = urut; if (c.HasValue) r.color = c.Value; return r;
        }
        public static SpriteRenderer Kotak(Transform induk, float x, float y, float w, float h, Color c, int urut)
        {
            var r = Gbr_(Gbr.Putih, induk, x, y, urut, c); Ukur(r, w, h); return r;
        }
        public static void Ukur(SpriteRenderer r, float w, float h) { r.transform.localScale = new Vector3(Mathf.Max(0, w) / 4f, Mathf.Max(0, h) / 4f, 1); }
        public static void Taruh(Component r, float x, float y) { r.transform.localPosition = P(x, y); }

        // pola berulang yang jalan terus (titik, garis, kartu, catur)
        public static SpriteRenderer Pola(string nama, Transform induk, float x, float y, float w, float h, Color c, int urut)
        {
            var r = Gbr_(Gbr.Satu("ui/pola_" + nama), induk, x, y, urut, c); r.drawMode = SpriteDrawMode.Tiled; r.size = new Vector2(w / Gbr.PPU, h / Gbr.PPU); return r;
        }
        public static Teks Tulis(Transform induk, string s, float x, float y, Color c, int urut, int k = 1)
        {
            var g = Grup("teks", induk, x, y); var t = g.gameObject.AddComponent<Teks>(); t.urut = urut; g.localScale = new Vector3(k, k, 1); t.Isi(s, c); return t;
        }
        public static void Buang(Component c) { if (c != null) Object.Destroy(c.gameObject); }
    }

    public static class Gerak
    {
        public static float KeluarBack(float t) { t = Mathf.Clamp01(t) - 1; return 1 + 2.7f * t * t * t + 1.7f * t * t; }
        public static float KeluarKubik(float t) { t = 1 - Mathf.Clamp01(t); return 1 - t * t * t; }
        public static float MasukKubik(float t) { t = Mathf.Clamp01(t); return t * t * t; }
        public static System.Collections.IEnumerator Jalan(float d, System.Action<float> f, bool nyata = false)
        {
            for (float t = 0; t < 1f; t += (nyata ? Time.unscaledDeltaTime : Time.deltaTime) / d) { f(t); yield return null; }
            f(1f);
        }
        public static System.Collections.IEnumerator Tunggu(float d, bool nyata = false)
        {
            for (float t = 0; t < d; t += nyata ? Time.unscaledDeltaTime : Time.deltaTime) yield return null;
        }
    }
}
