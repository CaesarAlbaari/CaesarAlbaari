using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    public class Pembicara { public string nama, gbr; public Color warna; public float nada; public bool potret; }

    // Kotak dialog, pilihan, dan narasi.
    public class Percakapan : MonoBehaviour
    {
        public static Percakapan I; public static bool Aktif; public static bool AdaPilihan; public static int JumlahPilihan, Kursor; public static List<string> TeksPilihan; public static string Tanya;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; Aktif = AdaPilihan = false; }
        static readonly Dictionary<string, Pembicara> orang = new Dictionary<string, Pembicara>();
        Transform g, pot, namaG; Teks isi, panah; string potretLama, namaLama; SpriteRenderer kotak;

        public static bool Kenal(string s) { int p = s.IndexOf('('); if (p > 0) s = s.Substring(0, p); return orang.ContainsKey(s.Trim()); }
        static void D(string k, string nama, string gbr, int w, float nada, bool p = false) { orang[k] = new Pembicara { nama = nama, gbr = gbr, warna = Warna.H(w), nada = nada, potret = p }; }
        void Awake()
        {
            I = this;
            D("SILAS", "SILAS", "silas", 0xF46A5E, 1f, true); D("KENJI", "KENJI", "kenji", 0x5CCBD6, 1.25f, true); D("BORIS", "BORIS", "boris", 0xE98A3A, 0.62f, true); D("NOVA", "NOVA", "nova", 0x8FD16A, 1.45f, true);
            D("THEO", "THEO", "tokoh/theo", 0xFFEA7A, 1.15f); D("ALDOUS", "PROF. ALDOUS", "tokoh/aldous", 0xC17657, 0.7f); D("VESPER", "LORD VESPER", "tokoh/vesper", 0x9B7BE0, 1.6f); D("POP", "BIG POP", "tokoh/pop", 0xFFC247, 0.8f); D("REX", "REX", "tokoh/rex", 0xCDB8FF, 1.35f); D("LUCIEN", "LUCIEN", "tokoh/lucien", 0xFFA88A, 1.1f);
            D("MARGE", "MARGE", "tokoh/marge", 0xDCD3DE, 0.9f); D("PENJAGA", "PENJAGA MALAM", "tokoh/penjaga", 0x3C9A5F, 0.6f); D("PIP", "PIP", "tokoh/pip", 0xFFC247, 1.8f); D("WARGA", "WARGA", "tokoh/warga_b", 0x8FD16A, 1f); D("IBUIBU", "WARGA", "tokoh/warga_a", 0xCDB8FF, 1.3f); D("BOTAK", "WARGA BOTAK", "tokoh/warga_c", 0xDCD3DE, 0.75f);
            D("JEMAAT", "JEMAAT", "tokoh/jemaat", 0xCDB8FF, 1.2f); D("JEMAAT2", "JEMAAT", "tokoh/jemaat_b", 0xCDB8FF, 0.95f); D("PENDETA", "PENDETA BESAR", "musuh/pendeta_besar", 0x9B7BE0, 0.85f); D("GRUBB", "PEDAGANG GRUBB", "tokoh/grubb", 0x8FD16A, 1.5f); D("LELANG", "JURU LELANG", "tokoh/grubb_b", 0xF46A5E, 1.7f); D("SATPAM", "SATPAM GRUBB", "musuh/satpam", 0x2F8FB8, 1.3f); D("MINIBUS", "MINIBUS", "musuh/minibus", 0x8FD16A, 0.45f);
            D("SISA", "KAUM SISA", "tokoh/sisa", 0xC23A52, 0.8f); D("SISA2", "KAUM SISA", "tokoh/sisa_b", 0xC23A52, 1.2f); D("KOMANDAN", "KOMANDAN SISA", "musuh/komandan", 0xC23A52, 0.5f); D("DRONE", "DRONE VESPER", "musuh/drone", 0x9B7BE0, 2f); D("GEMA", "GEMA", "musuh/gema", 0xB25A2C, 0.55f); D("IBU", "IBU KENJI", "tokoh/ibu", 0xB8F0E0, 1.2f); D("ELARA", "ELARA", "tokoh/elara", 0xCDB8FF, 1.4f); D("KUCING", "KUCING", "tokoh/kucing", 0xE98A3A, 2.1f); D("TOILET", "TOILET", "musuh/toilet", 0x5CCBD6, 0.65f); D("KIPAS", "KIPAS", "musuh/kipas", 0xF46A5E, 1.4f); D("ALIBI", "ALIBI", null, 0xFFEA7A, 1.9f); D("PATCH", "PATCH", null, 0x5CCBD6, 2.1f); D("TONNE", "TONNE", null, 0xFFC247, 0.5f); D("FLARE", "FLARE", null, 0x8FD16A, 1.7f); D("SIARAN", "SIARAN RESMI DISTRIK NOL", null, 0xFFC247, 0.7f); D("SURAT", "PESAN", null, 0x5CCBD6, 1.3f); D("SISTEM", "SISTEM", null, 0xA496B0, 1f);
        }

        void Pastikan()
        {
            if (g != null) return; g = Ui.Grup("dialog"); Ui.Gbr_(Gbr.Poligon(480, 86, new[] { new Vector2(0, 22), new Vector2(480, 4), new Vector2(480, 86), new Vector2(0, 86) }, Warna.Tinta, Warna.Tinta, 0), g, 0, 186, 18002);
            Ui.Pola("titik", g, 0, 0, 480, 270, Warna.A(Warna.Ungu, 0.0f), 18001); kotak = Ui.Gbr_(Gbr.Poligon(480, 26, new[] { new Vector2(0, 19), new Vector2(480, 1), new Vector2(480, 4), new Vector2(0, 22) }, Color.white, Color.white, 0), g, 0, 186, 18003);
            isi = Ui.Tulis(g, "", 134, 214, Warna.Krem, 18010); panah = Ui.Tulis(g, "{k}>{/}", 458, 254, Warna.Emas, 18010); StartCoroutine(Masuk(g));
        }
        IEnumerator Masuk(Transform t) { yield return Gerak.Jalan(0.16f, k => { if (t != null) t.localPosition = Ui.P(0, 90 * (1 - Gerak.KeluarKubik(k))); }, true); }

        public void Tutup() { if (g != null) Destroy(g.gameObject); g = null; pot = null; namaG = null; potretLama = namaLama = null; Aktif = false; }

        public IEnumerator Kata(string kunci, string ekspresi, string teks)
        {
            Pembicara o; if (!orang.TryGetValue(kunci, out o)) o = new Pembicara { nama = kunci, warna = Warna.Krem, nada = 1 };
            Aktif = true; Pastikan(); panah.gameObject.SetActive(false); teks = Simpanan.Saring(teks); kotak.color = o.warna;
            string pk = o.gbr ?? ""; if (pk != potretLama)
            {
                potretLama = pk; if (pot != null) Destroy(pot.gameObject); pot = null;
                if (o.gbr != null)
                {
                    pot = Ui.Grup("potret", g, 0, 0); SpriteRenderer a, b; float x, y;
                    if (o.potret) { b = Ui.Gbr_(Gbr.Siluet("ui/potret_" + o.gbr, 144, 0), pot, 4, 4, 18000, o.warna); a = Ui.Gbr_(Gbr.Satu("ui/potret_" + o.gbr), pot, 0, 0, 18001); x = -10; y = 90; }
                    else { int w, h; var su = Gbr.Orang(o.gbr, false, out w, out h); b = Ui.Gbr_(Gbr.Orang(o.gbr, true, out w, out h), pot, 3, 3, 18000, o.warna); bool utuh = o.gbr.StartsWith("musuh/") || o.gbr == "tokoh/kucing"; float k = w <= 56 ? 2.6f : 1.6f; if (utuh) { k = 3; while (k > 0.5f && (h * k > 156 || w * k > 176)) k -= 0.5f; } a = Ui.Gbr_(su, pot, 0, 0, 18001); a.transform.localScale = b.transform.localScale = new Vector3(k, k, 1); x = 62 - w * k / 2; y = utuh ? 205 - h * k : Mathf.Max(70, 268 - h * k); if (utuh && x < 6) x = 6; }
                    var p0 = pot; StartCoroutine(Gerak.Jalan(0.14f, t => { if (p0 != null) p0.localPosition = Ui.P(x - 60 * (1 - Gerak.KeluarKubik(t)), y); }, true));
                }
            }
            if (o.nama != namaLama) { namaLama = o.nama; if (namaG != null) Destroy(namaG.gameObject); namaG = Ui.Grup("nama", g, o.gbr != null ? 128 : 20, o.gbr != null ? 190 : 194); int l = o.nama.Length * 6 + 16; Ui.Gbr_(Gbr.Miring(l, 15, 5, o.warna, Warna.Tinta, 1), namaG, 0, 0, 18005); Ui.Tulis(namaG, o.nama, 10, 4, Warna.Tinta, 18006); }
            int maks = o.gbr != null ? 53 : 71; Ui.Taruh(isi, o.gbr != null ? 134 : 28, 213);
            bool goyang = ekspresi == "teriak"; if (goyang) { Suasana.I.Goyang(1.2f); Suara.Efek("tok"); }
            isi.Isi(Teks.Bungkus(teks, maks), Warna.Krem); isi.Tampil = 0; yield return null;
            float lj = (ekspresi == "pelan" ? 16f : ekspresi == "datar" ? 34f : 52f) * Simpanan.LajuTeks; float n = 0; int bunyi = 0; var polos = Teks.Polos(isi.Mentah).Replace(" ", "").Replace("\n", "");
            while (n < isi.Jumlah)
            {
                float d = Time.unscaledDeltaTime; int i = Mathf.Clamp((int)n, 0, polos.Length - 1); float rem = polos.Length > 0 && n > 1 && (polos[Mathf.Max(0, i - 1)] == '.' || polos[Mathf.Max(0, i - 1)] == ',' || polos[Mathf.Max(0, i - 1)] == '?') ? 0.16f : 1f; n += lj * rem * d * (Tombol.TahanOke ? 3f : 1f); isi.Tampil = (int)n; if ((int)n / 3 > bunyi) { bunyi = (int)n / 3; Suara.Efek("bicara", o.nada * Random.Range(0.94f, 1.06f), 0.45f); }
                if (Tombol.Oke || Tombol.Klik || Tombol.Batal) { n = isi.Jumlah; Tombol.Habiskan(); }
                yield return null;
            }
            isi.Tampil = 9999; panah.gameObject.SetActive(true); yield return null; float t0 = 0;
            while (!(Tombol.Oke || Tombol.Klik || Tombol.Batal)) { t0 += Time.unscaledDeltaTime; Ui.Taruh(panah, 458 + Mathf.PingPong(t0 * 10, 4), 254); yield return null; }
            Tombol.Habiskan(); Suara.Efek("klik", 1f, 0.5f);
        }

        public IEnumerator PilihDiMenu(string tanya, List<string> opsi, System.Action<int> hasil) { yield return Pilih(tanya, opsi, hasil, 0, true, 9000); }
        // papan pilihan gaya miring; hasil: indeks
        public IEnumerator Pilih(string tanya, List<string> opsi, System.Action<int> hasil, int awal = 0, bool bisaBatal = false, int naik = 0)
        {
            Aktif = AdaPilihan = true; JumlahPilihan = opsi.Count; TeksPilihan = opsi; Tanya = tanya; var p = Ui.Grup("pilihan"); int lebar = 120; foreach (var o in opsi) lebar = Mathf.Max(lebar, Teks.Panjang(o) + 44); lebar = Mathf.Min(lebar, 440); float x0 = 480 - lebar - 10, y0 = 172 - opsi.Count * 24; if (g == null) y0 = 150 - opsi.Count * 12;
            Ui.Kotak(p, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0.35f), 18020 + naik); if (!string.IsNullOrEmpty(tanya)) { int l = Teks.Panjang(tanya) + 24; Ui.Gbr_(Gbr.Miring(l, 17, 6, Warna.Krem, Warna.Krem, 0), p, 480 - l - 20, y0 - 24, 18030 + naik); Ui.Tulis(p, tanya, 480 - l - 6, y0 - 19, Warna.Tinta, 18031 + naik); }
            var brs = new List<Transform>(); var bg = new List<SpriteRenderer>(); var tx = new List<Teks>();
            for (int i = 0; i < opsi.Count; i++) { var b = Ui.Grup("o", p, x0, y0 + i * 24); brs.Add(b); bg.Add(Ui.Gbr_(Gbr.Miring(lebar, 20, 8, Warna.Tinta, Warna.Krem, 1), b, 0, 0, 18032 + naik)); tx.Add(Ui.Tulis(b, Simpanan.Saring(opsi[i]), 22, 6, Warna.Krem, 18034 + naik)); }
            int s = awal; int lalu = -1; float t = 0; yield return null;
            while (true)
            {
                t += Time.unscaledDeltaTime; if (Tombol.Bawah) { s = (s + 1) % opsi.Count; Suara.Efek("geser"); } if (Tombol.Atas) { s = (s + opsi.Count - 1) % opsi.Count; Suara.Efek("geser"); }
                bool klik = false; for (int i = 0; i < opsi.Count; i++) if (Tombol.Di(x0, y0 + i * 24, lebar, 22)) { if (s != i) { s = i; Suara.Efek("geser"); } klik = Tombol.Klik; }
                Kursor = s; if (s != lalu) { lalu = s; for (int i = 0; i < opsi.Count; i++) { bg[i].sprite = Gbr.Miring(lebar, 20, 8, i == s ? Warna.Merah : Warna.Tinta, i == s ? Warna.Emas : Warna.Abu, i == s ? 2 : 1); tx[i].Isi(Simpanan.Saring(opsi[i]), i == s ? Warna.Krem : Warna.Abu2); } }
                for (int i = 0; i < brs.Count; i++) { float masuk = Mathf.Clamp01((t - i * 0.04f) / 0.15f); float tx0 = x0 + (1 - Gerak.KeluarKubik(masuk)) * 200 - (i == s ? 10 : 0); var q = brs[i].localPosition; brs[i].localPosition = Vector3.Lerp(q, Ui.P(tx0, y0 + i * 24), masuk < 1 ? 1 : 0.4f); }
                if ((Tombol.Oke || klik) && t > 0.15f) break; if (bisaBatal && Tombol.Batal) { s = -1; break; }
                yield return null;
            }
            Tombol.Habiskan(); Suara.Efek(s < 0 ? "batal" : "pilih"); Destroy(p.gameObject); AdaPilihan = false; if (g == null) Aktif = false; hasil(s);
        }

        // Siaran: teks gede di tengah layar gelap
        public IEnumerator Narasi(string s, float tahan = 0)
        {
            Aktif = true; var p = Ui.Grup("narasi"); var bg = Ui.Kotak(p, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0), 18040); s = Teks.Bungkus(Simpanan.Saring(s), 58); int br = s.Split('\n').Length; var t = Ui.Tulis(p, s, 240 - Teks.Panjang(s) / 2f, 130 - br * 5.5f, Warna.Krem, 18041); t.Tampil = 0; yield return null; float n = 0;
            while (n < t.Jumlah) { n += Time.unscaledDeltaTime * 34f * Simpanan.LajuTeks; bg.color = Warna.A(Warna.Tinta, Mathf.Min(0.82f, n / 12f)); t.Tampil = (int)n; if (Tombol.Oke || Tombol.Klik) { n = t.Jumlah; Tombol.Habiskan(); } yield return null; }
            bg.color = Warna.A(Warna.Tinta, 0.82f); t.Tampil = 9999; yield return null; float w = 0; while (!(Tombol.Oke || Tombol.Klik) && (tahan <= 0 || w < tahan)) { w += Time.unscaledDeltaTime; yield return null; }
            Tombol.Habiskan(); Destroy(p.gameObject); if (g == null) Aktif = false;
        }
    }
}
