using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Efek layar bersama: transisi meleleh, angka melayang, serpihan pixel, banner, cut-in.
    public class Layar : MonoBehaviour
    {
        public static Layar I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; }
        Transform tirai; SpriteRenderer kilat; float kilatA; Color kilatC; readonly List<SpriteRenderer> tetes = new List<SpriteRenderer>(); readonly List<SpriteRenderer> ujung = new List<SpriteRenderer>();
        class Serpih { public Transform t; public MeshRenderer r; public Vector3 v; public float umur, awal, g, uk; }
        readonly List<Serpih> hidup = new List<Serpih>(); readonly Stack<Serpih> mati = new Stack<Serpih>(); Transform wadah;
        class Apung { public Transform t; public Teks x; public Vector3 dunia; public float u, d, kx, ky; public int k; }
        readonly List<Apung> apung = new List<Apung>();

        void Awake()
        {
            I = this; wadah = new GameObject("serpihan").transform; wadah.SetParent(transform, false); tirai = Ui.Grup("tirai");
            for (int i = 0; i < 24; i++) { var r = Ui.Kotak(tirai, i * 20, -2, 21, 0, i % 3 == 0 ? Warna.H(0x4A2826) : i % 3 == 1 ? Warna.Coklat : Warna.H(0x552F2B), 30000); tetes.Add(r); var u = Ui.Gbr_(Gbr.Bulat(10), tirai, i * 20, 0, 30000, r.color); ujung.Add(u); }
            tirai.gameObject.SetActive(false); kilat = Ui.Kotak(null, 0, 0, 480, 270, Color.clear, 29000);
        }

        // transisi khas: coklat kapal meleleh nutup layar
        public IEnumerator Tutup(float d = 0.55f) { Suara.Efek("leleh"); tirai.gameObject.SetActive(true); tirai.localPosition = Ui.P(0, 0); yield return Gerak.Jalan(d, t => Tinggi(t, true), true); }
        public IEnumerator Buka(float d = 0.5f) { yield return Gerak.Jalan(d, t => { tirai.localPosition = Ui.P(0, Gerak.MasukKubik(t) * 330f); }, true); tirai.gameObject.SetActive(false); }
        void Tinggi(float t, bool turun)
        {
            for (int i = 0; i < tetes.Count; i++) { float s = 0.35f + 0.65f * Mathf.Abs(Mathf.Sin(i * 2.4f)); float h = Mathf.Lerp(0, 300, Mathf.Clamp01(t * (1 + s * 0.9f) - (1 - s) * 0.35f)); Ui.Ukur(tetes[i], 21, h); Ui.Taruh(ujung[i], i * 20, h - 12); ujung[i].enabled = h > 4; }
        }
        public bool Tertutup { get { return tirai.gameObject.activeSelf; } }

        public void Kilat(Color c, float a = 0.7f) { kilatC = c; kilatA = a; }

        public void Muncrat(Vector3 p, int n, IList<Color32> w, float laju = 6f, float g = 14f, float uk = 0.16f, float umur = 0.7f)
        {
            for (int i = 0; i < n && hidup.Count < 420; i++)
            {
                Serpih s; if (mati.Count > 0) { s = mati.Pop(); s.t.gameObject.SetActive(true); } else { var o = new GameObject("s"); o.transform.SetParent(wadah, false); o.AddComponent<MeshFilter>().sharedMesh = Bangun.Satuan; s = new Serpih { t = o.transform, r = o.AddComponent<MeshRenderer>() }; s.r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
                Color32 c = w[Random.Range(0, w.Count)]; c.r = (byte)(c.r / 16 * 17); c.g = (byte)(c.g / 16 * 17); c.b = (byte)(c.b / 16 * 17); c.a = 255; s.r.sharedMaterial = Bangun.PolosNyala(c, 1.15f);
                float a = Random.Range(0, Mathf.PI * 2), l = laju * Random.Range(0.3f, 1f); s.v = new Vector3(Mathf.Cos(a) * l, Mathf.Sin(a) * l + laju * 0.35f, Random.Range(-1f, 0.6f)); s.t.position = p + new Vector3(Random.Range(-.3f, .3f), Random.Range(-.3f, .3f), -0.2f); s.umur = s.awal = umur * Random.Range(0.6f, 1.2f); s.g = g; s.uk = uk * Random.Range(0.6f, 1.4f); s.t.localScale = Vector3.one * s.uk; hidup.Add(s);
            }
        }

        public void Angka(string s, Vector3 dunia, Color c, int k = 2, float d = 0.95f)
        {
            var g = Ui.Grup("apung"); var x = Ui.Tulis(g, s, -s.Length * 3f * k, -4 * k, c, 21000, k); var a = new Apung { t = g, x = x, dunia = dunia, d = d, kx = Random.Range(-10f, 10f), k = k };
            int n = 0; float atas = 0; foreach (var b in apung) if (Vector3.Distance(b.dunia, dunia) < 1.6f && b.u < b.d * 0.75f) { n++; atas = Mathf.Min(atas, b.ky - b.k * 4.5f - k * 4.5f); } a.ky = atas; if (n > 0) a.kx = n % 2 == 0 ? 7 : -7; if (a.ky < -64) { a.ky += 64; a.kx += 30; } apung.Add(a); Taruh(a);
        }
        void Taruh(Apung a) { var p = Suasana.I.KeUi(a.dunia); float n = Mathf.Clamp01(a.u / a.d); float y = -Mathf.Sin(Mathf.Min(1, n * 1.6f) * Mathf.PI * 0.5f) * 24f; float lbr = a.x.lebar * a.k / 2f; a.t.localPosition = Ui.P(Mathf.Clamp(p.x + a.kx * n, lbr + 4, 476 - lbr), Mathf.Max(34, p.y + y + a.ky)); float s = a.u < 0.12f ? Mathf.Lerp(1.9f, 1f, a.u / 0.12f) : 1f; a.t.localScale = new Vector3(s, s, 1); }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = hidup.Count - 1; i >= 0; i--) { var s = hidup[i]; s.umur -= dt; if (s.umur <= 0) { s.t.gameObject.SetActive(false); mati.Push(s); hidup.RemoveAt(i); continue; } s.v.y -= s.g * dt; s.t.position += s.v * dt; float q = Mathf.Clamp01(s.umur / s.awal * 1.8f); s.t.localScale = Vector3.one * (s.uk * q); }
            for (int i = apung.Count - 1; i >= 0; i--) { var a = apung[i]; a.u += dt; if (a.u >= a.d) { Destroy(a.t.gameObject); apung.RemoveAt(i); continue; } Taruh(a); if (a.u > a.d * 0.75f) a.x.Alfa(1 - (a.u - a.d * 0.75f) / (a.d * 0.25f)); }
            if (kilatA > 0) { kilatA = Mathf.MoveTowards(kilatA, 0, Time.unscaledDeltaTime * 4f); kilat.color = Warna.A(kilatC, kilatA); }
        }

        // berhenti sekejap pas kena, dihitung waktu nyata
        public IEnumerator Beku(float d) { float s = Time.timeScale; Time.timeScale = 0.02f; yield return Gerak.Tunggu(d, true); Time.timeScale = s; }

        // cut-in miring: potret gede + nama jurus gaya surat ancaman
        public IEnumerator CutIn(string id, string nama, string teriak, Color w)
        {
            Suara.Efek("cutin"); var g = Ui.Grup("cutin"); Ui.Kotak(g, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0.72f), 22000);
            var pita = Ui.Grup("pita", g, 0, 62); Ui.Gbr_(Gbr.Poligon(480, 130, new[] { new Vector2(0, 34), new Vector2(480, 0), new Vector2(480, 96), new Vector2(0, 130) }, Warna.Krem, Warna.Krem, 0), pita, 0, 0, 22001); Ui.Gbr_(Gbr.Poligon(480, 130, new[] { new Vector2(0, 40), new Vector2(480, 6), new Vector2(480, 90), new Vector2(0, 124) }, w, w, 0), pita, 0, 0, 22002);
            var sin = Ui.Gbr_(Gbr.Potong("ui/pola_sinar", 0, 90, 480, 90), pita, 0, 20, 22003, Warna.A(Warna.Krem, 0.35f));
            bool pot = Gbr.Tex("ui/potret_" + id) != null; Transform p = Ui.Grup("potret", g, 480, 34); if (pot) { Ui.Gbr_(Gbr.Siluet("ui/potret_" + id, 144, 0), p, 7, 6, 22004, Warna.Tinta).transform.localScale = new Vector3(1.4f, 1.4f, 1); Ui.Gbr_(Gbr.Satu("ui/potret_" + id), p, 0, 0, 22005).transform.localScale = new Vector3(1.4f, 1.4f, 1); }
            var n = Teks.Ancaman(g, nama, 480, 156, 22010, nama.Length > 12 ? 2 : 3, Warna.Krem, Warna.Tinta, w); var t = Ui.Tulis(g, "\"" + teriak + "\"", 24, 200, Warna.Krem, 22012);
            Layar.I.Kilat(Warna.Krem, 0.6f);
            yield return Gerak.Jalan(0.22f, k => { float e = Gerak.KeluarKubik(k); pita.localPosition = Ui.P(-480 * (1 - e), 62); p.localPosition = Ui.P(480 - 214 * e, 24); n.localPosition = Ui.P(480 - 460 * e, 150 - 0 * e); }, true);
            yield return Gerak.Jalan(0.75f, k => { p.localPosition = Ui.P(266 - 14 * k, 24); n.localPosition = Ui.P(20 + 6 * k, 150); sin.transform.localPosition = Ui.P(-20 * k, 20); }, true);
            yield return Gerak.Jalan(0.14f, k => { g.localPosition = Ui.P(-520 * Gerak.MasukKubik(k), 0); }, true); Destroy(g.gameObject);
        }

        public IEnumerator Bab(string judul, string sub, Color w)
        {
            var g = Ui.Grup("bab"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Tinta, 24000); var pol = Ui.Pola("kartu", g, -64, -64, 640, 420, Warna.A(w, 0.16f), 24001);
            var pita = Ui.Gbr_(Gbr.Miring(420, 60, 26, w, w, 0), g, -460, 96, 24002); var j = Teks.Ancaman(g, judul, 500, 104, 24004, judul.Length > 14 ? 3 : 4, Warna.Krem, Warna.Tinta, Warna.Emas); var s = Ui.Tulis(g, sub, 70, 176, Warna.Krem, 24005); s.Tampil = 0; Suara.Efek("bab");
            yield return Gerak.Jalan(0.35f, t => { float e = Gerak.KeluarKubik(t); Ui.Taruh(pita, -460 + 490 * e, 96); j.localPosition = Ui.P(500 - 440 * e, 104); }, true);
            float w8 = 0; while (w8 < 2.4f && !(w8 > 0.6f && Tombol.Oke)) { w8 += Time.unscaledDeltaTime; s.Tampil = (int)(w8 * 40); pol.transform.localPosition = Ui.P(-64 + w8 * 12, -64 + w8 * 12); yield return null; }
            yield return Gerak.Jalan(0.25f, t => { g.localPosition = Ui.P(0, -280 * Gerak.MasukKubik(t)); }, true); Destroy(g.gameObject);
        }

        public IEnumerator Pita(string s, Color w, float d = 1.4f)
        {
            int l = Teks.Panjang(s) + 40; var g = Ui.Grup("pita", null, 480, 46); Ui.Gbr_(Gbr.Miring(l, 22, 10, Warna.Tinta, w, 2), g, 0, 0, 20500); Ui.Tulis(g, s, 24, 7, Warna.Krem, 20501);
            yield return Gerak.Jalan(0.2f, t => g.localPosition = Ui.P(Mathf.Lerp(480, 240 - l / 2f, Gerak.KeluarBack(t)), 46), true); yield return Gerak.Tunggu(d); yield return Gerak.Jalan(0.15f, t => g.localPosition = Ui.P(Mathf.Lerp(240 - l / 2f, -l - 20, t), 46), true); Destroy(g.gameObject);
        }
        public void PitaBiar(string s, Color w, float d = 1.4f) { StartCoroutine(Pita(s, w, d)); }

        // komentar ngambang ala siaran langsung
        static readonly string[] komen = { "bang itu jemurannya belum diangkat", "yang dari dek bawah absen", "kak spill hairdryernya", "numpang promo, ternak lele nol gravitasi", "min info loker", "silas yang sekarang kok beda ya", "bang di belakang lu", "yang baca ini semoga cicilannya lancar", "VESPER_official: cek DM ya kak", "rex, ibu kamu nyariin", "gue nonton dari kapsul. Tolong.", "ini gratis kan?", "skip iklan gimana caranya", "admin tolong hidupkan kembali suami saya", "gak ngerti tapi gue dukung" };
        public IEnumerator Komentar(int n)
        {
            for (int i = 0; i < n; i++) { StartCoroutine(SatuKomentar(komen[Random.Range(0, komen.Length)], Random.Range(44, 150))); yield return Gerak.Tunggu(0.16f, true); }
        }
        IEnumerator SatuKomentar(string s, float y) { var g = Ui.Grup("komen", null, 480, y); Ui.Tulis(g, s, 0, 0, Random.value < .3f ? Warna.Kuning : Warna.Krem, 21500); float l = s.Length * 6; yield return Gerak.Jalan(3.2f, t => g.localPosition = Ui.P(480 - (480 + l) * t, y), true); Destroy(g.gameObject); }
    }
}
