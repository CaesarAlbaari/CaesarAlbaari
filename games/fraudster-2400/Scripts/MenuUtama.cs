using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Menu jeda gaya poster ribut: potongan miring, kartu remi, huruf surat ancaman. Warnanya ikut hero yang lagi jalan.
    public class MenuUtama : MonoBehaviour
    {
        public static bool Terbuka; static MenuUtama I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; Terbuka = false; }
        void Awake() { I = this; }

        class Latar { public Transform g; public SpriteRenderer a, b, pola; public string id; public Transform pot; public float t; }
        static Color Gelap(Color c) { return new Color(c.r * 0.45f, c.g * 0.38f, c.b * 0.45f); }

        static Latar BuatLatar(string id, bool potret, int urut = 25000)
        {
            var w = (Color)AturanGame.I.Hero(id).warna; var l = new Latar { g = Ui.Grup("menu"), id = id }; Ui.Kotak(l.g, 0, 0, 480, 270, Warna.Tinta, urut); l.a = Ui.Gbr_(Gbr.Poligon(480, 270, new[] { new Vector2(150, 0), new Vector2(480, 0), new Vector2(480, 270), new Vector2(270, 270) }, Color.white, Color.white, 0), l.g, 0, 0, urut + 1, w); l.pola = Ui.Pola("kartu", l.g, 0, 0, 0, 0, Warna.A(Gelap(w), 0.35f), urut + 2);
            l.pola.size = new Vector2(400f / 16, 340f / 16); l.b = Ui.Gbr_(Gbr.Satu("ui/pola_titik"), l.g, 480, 0, urut + 3, Warna.A(Warna.Tinta, 0.8f)); l.b.flipX = true; Ui.Taruh(l.b, 0, 0); Ui.Gbr_(Gbr.Poligon(480, 270, new[] { new Vector2(140, 0), new Vector2(152, 0), new Vector2(272, 270), new Vector2(256, 270) }, Warna.Krem, Warna.Krem, 0), l.g, 0, 0, urut + 4);
            if (potret) { l.pot = Ui.Grup("pot", l.g, 480, 30); Ui.Gbr_(Gbr.Siluet("ui/potret_" + id, 144, 0), l.pot, 8, 7, urut + 5, Warna.Tinta).transform.localScale = new Vector3(1.6f, 1.6f, 1); Ui.Gbr_(Gbr.Satu("ui/potret_" + id), l.pot, 0, 0, urut + 6).transform.localScale = new Vector3(1.6f, 1.6f, 1); } return l;
        }
        static void Hidup(Latar l) { l.t += Time.unscaledDeltaTime; Ui.Taruh(l.pola, 150 - l.t * 9 % 64, -64 + l.t * 9 % 64); if (l.pot != null) l.pot.localPosition = Ui.P(480 - 226 * Gerak.KeluarKubik(l.t / 0.25f), 22 + Mathf.Sin(l.t * 1.6f) * 1.5f); }

        static IEnumerator Miring(Transform g, bool masuk) { yield return Gerak.Jalan(0.16f, t => { float e = masuk ? 1 - Gerak.KeluarKubik(t) : Gerak.MasukKubik(t); if (g != null) { g.localPosition = Ui.P(-500 * e, 60 * e); g.localRotation = Quaternion.Euler(0, 0, 8 * e); } }, true); }

        public static IEnumerator Buka()
        {
            Terbuka = true; Naskah.Jalan_ = true; Time.timeScale = 0; Suara.Efek("menu"); int s = 0; string[] o = { "HERO", "SUIT", "ITEM", "PETA", "OPSI", "SIMPAN", "JUDUL" }; string[] ket = { "Liat stat, ganti yang jalan.", "Bagian suit dan petunjuknya.", "Isi tas dan koleksi sampah.", "Peta kapal, bisa langsung pindah.", "Suara, teks, sensor.", "Catat posisi sekarang.", "Balik ke layar judul." }; bool keluar = false, judul = false;
            var l = BuatLatar(Simpanan.D.pemimpin, true); yield return Miring(l.g, true);
            while (!keluar)
            {
                var g = Ui.Grup("isi", l.g); Teks.Ancaman(g, "MENU", 14, 12, 25020, 4, Warna.Krem, (Color)AturanGame.I.Hero(l.id).warna, Warna.Emas); var b = new List<Transform>(); var bg = new List<SpriteRenderer>(); var tx = new List<Teks>(); for (int i = 0; i < o.Length; i++) { var q = Ui.Grup("o", g, -160, 70 + i * 22); b.Add(q); bg.Add(Ui.Gbr_(null, q, 0, 0, 25010 + i)); tx.Add(Ui.Tulis(q, o[i], 16, 4, Warna.Krem, 25020 + i, 2)); } var kt = Ui.Tulis(g, "", 22, 234, Warna.Krem, 25030); var d = Simpanan.D; Ui.Tulis(g, "{k}" + d.kredit + "{/} KREDIT   LV {k}" + d.level + "{/}   " + (int)(d.waktu / 3600) + "j " + (int)(d.waktu / 60 % 60) + "m   SUIT {k}" + Suit.Total + "{/}/16", 22, 252, Warna.Abu2, 25030);
                int lalu = -1; float t = 0; bool pilih = false; yield return null;
                while (true)
                {
                    t += Time.unscaledDeltaTime; Hidup(l); if (Tombol.Bawah) { s = (s + 1) % o.Length; Suara.Efek("geser"); } if (Tombol.Atas) { s = (s + o.Length - 1) % o.Length; Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < o.Length; i++) if (Tombol.Di(6, 70 + i * 22, 150, 21)) { if (s != i) { s = i; Suara.Efek("geser"); } klik = Tombol.Klik; }
                    if (s != lalu) { lalu = s; for (int i = 0; i < o.Length; i++) { bool p = i == s; int w = o[i].Length * 12 + 26; bg[i].sprite = p ? Gbr.Poligon(w + 14, 24, new[] { new Vector2(6, 2), new Vector2(w * 0.6f, 0), new Vector2(w + 14, 4), new Vector2(w + 4, 22), new Vector2(w * 0.4f, 20), new Vector2(0, 24) }, Warna.Merah, Warna.Krem, 1) : null; tx[i].Isi(o[i], p ? Warna.Krem : Warna.Abu2); } kt.Isi(ket[s], Warna.Krem); }
                    for (int i = 0; i < b.Count; i++) { float m = Gerak.KeluarKubik((t - i * 0.03f) / 0.16f); var ke = Ui.P(-160 + (166 + i * 6 + (i == s ? 10 : 0)) * m, 68 + i * 22); b[i].localPosition = m < 1 ? ke : Vector3.Lerp(b[i].localPosition, ke, 0.4f); b[i].localRotation = Quaternion.Euler(0, 0, i == s ? 3 : 0); }
                    if (Tombol.Batal || Tombol.Menu) { keluar = true; Suara.Efek("batal"); break; } if ((Tombol.Oke || klik) && t > 0.1f) { pilih = true; break; } yield return null;
                }
                Tombol.Habiskan(); Object.Destroy(g.gameObject); if (!pilih) break; Suara.Efek("pilih"); l.pot.gameObject.SetActive(false);
                if (s == 0) { yield return HalHero(l); if (l.id != Simpanan.D.pemimpin) { Object.Destroy(l.g.gameObject); l = BuatLatar(Simpanan.D.pemimpin, true); } }
                else if (s == 1) yield return HalSuit(l); else if (s == 2) yield return HalItem(l); else if (s == 3) { l.g.gameObject.SetActive(false); bool pindah = false; yield return PetaKapal.Buka(x => pindah = x); if (pindah) { keluar = true; break; } l.g.gameObject.SetActive(true); } else if (s == 4) yield return HalOpsi(l.g); else if (s == 5) { Jelajah.I.CatatPosisi(); Simpanan.Simpan(); Suara.Efek("dapat"); Layar.I.StartCoroutine(PitaNyata("Kesimpen. Aman, gak bakal diunggah Vesper.")); }
                else { int h = 1; yield return Percakapan.I.Pilih("Yang belum disimpen ilang loh.", new List<string> { "Balik ke judul", "Gak jadi" }, x => h = x, 1, true); if (h == 0) { judul = keluar = true; } }
                if (l.pot != null) { l.pot.gameObject.SetActive(true); l.t = 0; }
            }
            yield return Miring(l.g, false); Object.Destroy(l.g.gameObject); Time.timeScale = 1; Naskah.Jalan_ = false; Terbuka = false; if (judul) Permainan.I.KeJudul();
        }
        static IEnumerator PitaNyata(string s) { int l = Teks.Panjang(s) + 40; var g = Ui.Grup("pita", null, 480, 46); Ui.Gbr_(Gbr.Miring(l, 22, 10, Warna.Tinta, Warna.Hijau, 2), g, 0, 0, 27500); Ui.Tulis(g, s, 24, 7, Warna.Krem, 27501); yield return Gerak.Jalan(0.2f, t => g.localPosition = Ui.P(Mathf.Lerp(480, 240 - l / 2f, Gerak.KeluarBack(t)), 46), true); yield return Gerak.Tunggu(1f, true); Object.Destroy(g.gameObject); }

        static void Bar(Transform g, float x, float y, float w, float isi, Color c, int u) { Ui.Kotak(g, x, y, w, 5, Warna.Tinta, u); Ui.Kotak(g, x + 1, y + 1, (w - 2) * Mathf.Clamp01(isi), 3, c, u + 1); }

        static IEnumerator HalHero(Latar l)
        {
            int s = Mathf.Max(0, Simpanan.D.anggota.IndexOf(Simpanan.D.pemimpin)); int lalu = -1; Transform g = null; float t = 0; yield return null;
            while (true)
            {
                var a = Simpanan.D.anggota; if (Tombol.Bawah || Tombol.Kanan) { s = (s + 1) % a.Count; Suara.Efek("geser"); } if (Tombol.Atas || Tombol.Kiri) { s = (s + a.Count - 1) % a.Count; Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < a.Count; i++) if (Tombol.Di(6, 62 + i * 34, 130, 32)) { s = i; klik = Tombol.Klik; }
                if (s != lalu)
                {
                    lalu = s; t = 0; if (g != null) Object.Destroy(g.gameObject); g = Ui.Grup("hero", l.g); var p = Simpanan.Hero(a[s]); var w = (Color)p.dh.warna; l.a.color = w; l.pola.color = Warna.A(Gelap(w), 0.35f); Teks.Ancaman(g, "HERO", 14, 12, 25020, 4, Warna.Krem, w, Warna.Emas);
                    for (int i = 0; i < a.Count; i++) { var h = AturanGame.I.Hero(a[i]); bool z = i == s; Ui.Gbr_(Gbr.Miring(z ? 128 : 112, 28, 8, z ? Warna.Merah : Warna.Ungu, z ? Warna.Krem : Warna.Abu, z ? 2 : 1), g, 6 + i * 6, 62 + i * 34, 25010); Ui.Gbr_(Gbr.Potong("tokoh/" + a[i], 28, 12, 24, 22), g, 16 + i * 6, 65 + i * 34, 25011); Ui.Tulis(g, h.nama.ToUpperInvariant(), 46 + i * 6, 70 + i * 34, z ? Warna.Krem : Warna.Abu2, 25012); if (a[i] == Simpanan.D.pemimpin) Ui.Tulis(g, "JALAN", 90 + i * 6, 70 + i * 34, Warna.Emas, 25012); }
                    var pt = Ui.Grup("pt", g, 300, 6); Ui.Gbr_(Gbr.Siluet("ui/potret_" + a[s], 144, 0), pt, 5, 5, 25005, Warna.Tinta); Ui.Gbr_(Gbr.Satu("ui/potret_" + a[s]), pt, 0, 0, 25006);
                    Ui.Gbr_(Gbr.Poligon(262, 112, new[] { new Vector2(20, 0), new Vector2(262, 0), new Vector2(262, 112), new Vector2(0, 112) }, Warna.Tinta, w, 2), g, 214, 152, 25012); int x = 240, y = 158; Ui.Tulis(g, "{k}" + p.nama.ToUpperInvariant() + "{/}  LV " + Simpanan.D.level + "   suit: {k}" + Suit.OtakSuit(a[s]).nama + "{/}", x, y, Warna.Krem, 25014); Ui.Tulis(g, "HP " + p.hp + "/" + p.maxHp, x, y + 13, Warna.Krem, 25014); Bar(g, x + 76, y + 14, 60, (float)p.hp / p.maxHp, Warna.Hijau, 25014); Ui.Tulis(g, "SP " + p.sp + "/" + p.maxSp, x, y + 24, Warna.Krem, 25014); Bar(g, x + 76, y + 25, 60, (float)p.sp / p.maxSp, Warna.Toska, 25014); Ui.Tulis(g, "ATK " + p.atk + "  DEF " + p.def + "  SPD " + p.spd, x, y + 35, Warna.Krem, 25014);
                    int n = 0; foreach (var id in p.dh.jurus) { var j = AturanGame.I.Jurus(id); bool ada = !j.pamungkas || Simpanan.D.pamungkas.Contains(a[s]); Ui.Tulis(g, ada ? j.nama : "??? (kebuka abis ceritanya kelar)", x - 8, y + 47 + n * 11, ada ? (j.pamungkas ? Warna.Emas : Warna.Krem) : Warna.Abu, 25014); if (ada) Ui.Tulis(g, j.sp + " SP", x + 176, y + 47 + n * 11, Warna.Toska, 25014); n++; } Ui.Tulis(g, "{k}Z{/} jadiin yang jalan   {k}X{/} balik", x - 14, y + 94, Warna.Abu2, 25014);
                }
                t += Time.unscaledDeltaTime; Hidup(l); if (Tombol.Batal || Tombol.Menu) break; if (Tombol.Oke || klik) { Tombol.Habiskan(); Jelajah.I.GantiPemimpin(a[s]); Suara.Efek("dapat"); lalu = -1; Layar.I.Kilat(Warna.Krem, 0.4f); } yield return null;
            }
            Tombol.Habiskan(); Suara.Efek("batal"); Object.Destroy(g.gameObject); var w0 = (Color)AturanGame.I.Hero(l.id).warna; l.a.color = w0; l.pola.color = Warna.A(Gelap(w0), 0.35f);
        }

        // gambar tokoh plus suit-nya, digedein
        static void Boneka(Transform g, string id, float x, float y, float k, int u, float gelapin = 1)
        {
            var s = Ui.Gbr_(Gbr.Potong("tokoh/" + id, 0, 0, 80, 78), g, x, y, u); s.transform.localScale = new Vector3(k, k, 1); int n = 1; foreach (var b in Suit.Bagian) { bool ada = Suit.Punya(id, b); var r = Ui.Gbr_(Gbr.Potong("tokoh/" + id + "_" + b, 0, 0, 80, 78), g, x, y, u + n++, ada ? Color.white : new Color(0.05f, 0.03f, 0.1f, 0.45f)); r.transform.localScale = new Vector3(k, k, 1); }
        }

        static IEnumerator HalSuit(Latar l)
        {
            int h = Mathf.Max(0, Simpanan.D.anggota.IndexOf(Simpanan.D.pemimpin)), b = 0; int lalu = -1; Transform g = null; yield return null;
            while (true)
            {
                var a = Simpanan.D.anggota; if (Tombol.Kanan || Tombol.Tambah) { h = (h + 1) % a.Count; Suara.Efek("geser"); } if (Tombol.Kiri || Tombol.Kurang) { h = (h + a.Count - 1) % a.Count; Suara.Efek("geser"); } if (Tombol.Bawah) { b = (b + 1) % 4; Suara.Efek("geser"); } if (Tombol.Atas) { b = (b + 3) % 4; Suara.Efek("geser"); } for (int i = 0; i < 4; i++) if (Tombol.Di(14, 74 + i * 25, 190, 24)) b = i;
                if (h * 10 + b != lalu)
                {
                    lalu = h * 10 + b; if (g != null) Object.Destroy(g.gameObject); g = Ui.Grup("suit", l.g); string id = a[h]; var ai = Suit.OtakSuit(id); var w = (Color)AturanGame.I.Hero(id).warna; l.a.color = w; l.pola.color = Warna.A(Gelap(w), 0.35f); Teks.Ancaman(g, ai.nama, 14, 10, 25020, 4, Warna.Krem, w, Warna.Emas); Ui.Gbr_(Gbr.Miring(262, 14, 5, Warna.Tinta, w, 1), g, 8, 53, 25013); Ui.Tulis(g, "Suit " + AturanGame.I.Hero(id).nama + ". " + Teks.Bungkus(ai.sifat, 28).Split('\n')[0], 16, 56, Warna.Abu2, 25014);
                    for (int i = 0; i < 4; i++) { bool ada = Suit.Punya(id, Suit.Bagian[i]), z = i == b; var inf = Suit.Data(id, Suit.Bagian[i]); Ui.Gbr_(Gbr.Miring(z ? 220 : 212, 21, 6, z ? Warna.Merah : Warna.Ungu, z ? Warna.Krem : Warna.Abu, z ? 2 : 1), g, 10 + i * 5, 74 + i * 25, 25010); Ui.Tulis(g, Suit.NamaB(Suit.Bagian[i]).PadRight(9) + (ada ? inf.nama : "???"), 22 + i * 5, 81 + i * 25, ada ? Warna.Krem : Warna.Abu2, 25012); }
                    var f = Suit.Data(id, Suit.Bagian[b]); bool pun = Suit.Punya(id, Suit.Bagian[b]); Ui.Gbr_(Gbr.Poligon(330, 60, new[] { new Vector2(0, 6), new Vector2(330, 0), new Vector2(318, 56), new Vector2(6, 60) }, Warna.Tinta, w, 2), g, 8, 186, 25030); Ui.Tulis(g, pun ? "{k}UDAH DAPET{/}" : "{r}PETUNJUK{/}", 24, 197, Warna.Krem, 25031); Ui.Tulis(g, Teks.Bungkus(pun ? f.ket : f.petunjuk, 48), 24, 210, Warna.Krem, 25031);
                    int jm = Suit.Jumlah(id); var sj = AturanGame.I.Senjata(id); int tk = Suit.Tingkat(jm); Ui.Tulis(g, "{k}" + sj.nama[tk] + "{/}\n" + Teks.Bungkus(tk < 2 ? (tk == 0 ? "2 bagian: " : "4 bagian: ") + sj.keterangan[tk + 1] : sj.keterangan[2], 54), 24, 247, Warna.Abu2, 25031); Boneka(g, id, 256, 4, 2.6f, 25005);
                }
                Hidup(l); if (Tombol.Batal || Tombol.Menu) break; yield return null;
            }
            Tombol.Habiskan(); Suara.Efek("batal"); Object.Destroy(g.gameObject); var w0 = (Color)AturanGame.I.Hero(l.id).warna; l.a.color = w0; l.pola.color = Warna.A(Gelap(w0), 0.35f);
        }

        static IEnumerator HalItem(Latar l)
        {
            int s = 0, lalu = -1; Transform g = null; var li = new List<DataBarang>(); System.Action isi = () => { li.Clear(); foreach (var b in AturanGame.I.barang) if (Simpanan.Punya(b.id) > 0) li.Add(b); }; isi(); yield return null;
            while (true)
            {
                int n = Mathf.Max(1, li.Count); if (Tombol.Kanan) { s = (s + 1) % n; Suara.Efek("geser"); } if (Tombol.Kiri) { s = (s + n - 1) % n; Suara.Efek("geser"); } if (Tombol.Bawah) { s = Mathf.Min(n - 1, s + 6); Suara.Efek("geser"); } if (Tombol.Atas) { s = Mathf.Max(0, s - 6); Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < li.Count; i++) if (Tombol.Di(20 + i % 6 * 42, 60 + i / 6 * 42, 40, 40)) { s = i; klik = Tombol.Klik; }
                if (s != lalu)
                {
                    lalu = s; if (g != null) Object.Destroy(g.gameObject); g = Ui.Grup("item", l.g); Teks.Ancaman(g, "TAS", 14, 12, 25020, 4, Warna.Krem, Warna.Koral, Warna.Emas); Ui.Tulis(g, "Koleksi sampah: {k}" + Simpanan.Koleksi + "{/}/13", 130, 30, Warna.Krem, 25020); for (int i = 0; i < li.Count; i++) { bool z = i == s; float x = 20 + i % 6 * 42, y = 60 + i / 6 * 42; Ui.Gbr_(Gbr.Poligon(40, 40, new[] { new Vector2(3, 0), new Vector2(40, 2), new Vector2(37, 40), new Vector2(0, 38) }, z ? Warna.Krem : Warna.Ungu, z ? Warna.Merah : Warna.Abu, z ? 3 : 1), g, x, y, 25010); Ui.Gbr_(Gbr.Satu("barang/" + li[i].id), g, x + 4, y + 3, 25011); int jm = Simpanan.Punya(li[i].id); if (jm > 1) Ui.Tulis(g, "x" + jm, x + 24, y + 30, z ? Warna.Merah : Warna.Emas, 25012); }
                    Ui.Gbr_(Gbr.Poligon(300, 58, new[] { new Vector2(0, 4), new Vector2(300, 0), new Vector2(290, 54), new Vector2(6, 58) }, Warna.Tinta, Warna.Emas, 2), g, 10, 204, 25030); if (li.Count > 0) { var q = li[s]; Ui.Tulis(g, "{k}" + q.nama.ToUpperInvariant() + "{/}" + (!string.IsNullOrEmpty(q.efek) ? "   {k}Z{/} pake" : ""), 24, 214, Warna.Krem, 25031); Ui.Tulis(g, Teks.Bungkus(q.keterangan, 44), 24, 228, Warna.Krem, 25031); var br = Ui.Gbr_(Gbr.Satu("barang/" + q.id), g, 338, 70, 25006); br.transform.localScale = new Vector3(4, 4, 1); } else Ui.Tulis(g, "Kosong. Kayak janji pemerintah kapal.", 24, 224, Warna.Krem, 25031);
                }
                Hidup(l); if (Tombol.Batal || Tombol.Menu) break;
                if ((Tombol.Oke || klik) && li.Count > 0 && !string.IsNullOrEmpty(li[s].efek) && li[s].efek != "gas" && li[s].efek != "bangun")
                {
                    Tombol.Habiskan(); var o = new List<string>(); foreach (var id in Simpanan.D.anggota) { var p = Simpanan.Hero(id); o.Add(p.nama + "  HP " + p.hp + "/" + p.maxHp + "  SP " + p.sp + "/" + p.maxSp); } int h = -1; g.gameObject.SetActive(false); yield return Percakapan.I.PilihDiMenu("Kasih siapa?", o, x => h = x); g.gameObject.SetActive(true); if (h >= 0) { var p = Simpanan.Hero(Simpanan.D.anggota[h]); if (li[s].efek == "hp") p.hp = Mathf.Min(p.maxHp, p.hp + li[s].nilai); else p.sp = Mathf.Min(p.maxSp, p.sp + li[s].nilai); Simpanan.CatatHero(p); Simpanan.Beri(li[s].id, -1); Suara.Efek("sembuh"); isi(); s = Mathf.Clamp(s, 0, Mathf.Max(0, li.Count - 1)); } lalu = -1;
                }
                yield return null;
            }
            Tombol.Habiskan(); Suara.Efek("batal"); Object.Destroy(g.gameObject);
        }

        public static IEnumerator HalOpsi(Transform induk)
        {
            var g = Ui.Grup("opsi", induk); Ui.Gbr_(Gbr.Poligon(350, 200, new[] { new Vector2(10, 0), new Vector2(350, 8), new Vector2(338, 200), new Vector2(0, 190) }, Warna.Tinta, Warna.Krem, 2), g, 40, 40, 26100); Teks.Ancaman(g, "OPSI", 60, 26, 26120, 3, Warna.Krem, Warna.Merah, Warna.Emas); int s = 0; string[] o = { "Musik", "Efek suara", "Laju teks", "Laju tarung", "Goyangan layar", "Sensor umpatan", "Layar penuh", "Daftar tombol" }; var tx = new List<Teks>(); for (int i = 0; i < o.Length; i++) tx.Add(Ui.Tulis(g, "", 70, 70 + i * 17, Warna.Krem, 26110)); Ui.Tulis(g, "{k}< >{/} ganti   {k}X{/} balik", 70, 214, Warna.Abu2, 26110); yield return null;
            while (true)
            {
                if (Tombol.Bawah) { s = (s + 1) % o.Length; Suara.Efek("geser"); } if (Tombol.Atas) { s = (s + o.Length - 1) % o.Length; Suara.Efek("geser"); } int d = Tombol.Kanan || Tombol.Oke ? 1 : Tombol.Kiri ? -1 : 0; for (int i = 0; i < o.Length; i++) if (Tombol.Di(60, 66 + i * 17, 300, 16)) { s = i; if (Tombol.Klik) d = 1; }
                if (d != 0)
                {
                    if (s == 0) Suara.VolMusik = Putar(Suara.VolMusik, d, 0.1f, 0, 1); else if (s == 1) Suara.VolEfek = Putar(Suara.VolEfek, d, 0.1f, 0, 1); else if (s == 2) Simpanan.LajuTeks = Putar(Simpanan.LajuTeks, d, 0.5f, 0.5f, 3); else if (s == 3) Simpanan.LajuTarung = Putar(Simpanan.LajuTarung, d, 0.25f, 1, 2); else if (s == 4) Simpanan.Goyang = !Simpanan.Goyang; else if (s == 5) Simpanan.Sensor = !Simpanan.Sensor; else if (s == 7) { Tombol.Habiskan(); g.gameObject.SetActive(false); yield return Panduan.Rangkuman("{k}Z{/} balik"); g.gameObject.SetActive(true); } else { bool p = !Screen.fullScreen; Screen.fullScreen = p; } Suara.Efek("klik"); Simpanan.SimpanOpsi();
                }
                for (int i = 0; i < o.Length; i++) { string v = i == 0 ? Balok(Suara.VolMusik) : i == 1 ? Balok(Suara.VolEfek) : i == 2 ? "x" + Simpanan.LajuTeks.ToString("0.0") : i == 3 ? "x" + Simpanan.LajuTarung.ToString("0.00") : i == 4 ? (Simpanan.Goyang ? "nyala" : "mati") : i == 5 ? (Simpanan.Sensor ? "nyala (jadi MEONG)" : "mati") : i == 7 ? "liat" : Screen.fullScreen ? "ya" : "nggak"; tx[i].Isi((i == s ? "{k}> " : "  ") + o[i].PadRight(16) + (i == s ? "{/}" : "") + v, i == s ? Warna.Krem : Warna.Abu2); }
                if (Tombol.Batal || Tombol.Menu) break; yield return null;
            }
            Tombol.Habiskan(); Suara.Efek("batal"); Object.Destroy(g.gameObject);
        }
        static float Putar(float v, int d, float l, float a, float b) { v = Mathf.Round((v + d * l) / l) * l; return v > b + 0.001f ? a : v < a - 0.001f ? b : v; }
        static string Balok(float v) { int n = Mathf.RoundToInt(v * 10); return "[" + new string('#', n) + new string('-', 10 - n) + "]"; }

        // ===== layar momen =====
        public static IEnumerator LayarGabung(string id)
        {
            var h = AturanGame.I.Hero(id); var ai = Suit.OtakSuit(id); var l = BuatLatar(id, true, 24000); Suara.Efek("bab"); Layar.I.Kilat(Warna.Krem, 0.8f); var j = Teks.Ancaman(l.g, h.nama.ToUpperInvariant(), 16, 40, 24020, 6, Warna.Krem, h.warna, Warna.Emas); Ui.Tulis(l.g, "IKUT KOMPLOTAN", 22, 118, Warna.Emas, 24020, 2); var t = Ui.Tulis(l.g, Teks.Bungkus("Suit: {k}" + ai.nama + "{/}. " + ai.sifat, 30), 22, 150, Warna.Krem, 24020); var t2 = Ui.Tulis(l.g, Teks.Bungkus("\"" + ai.kenal + "\"", 32), 22, 196, Warna.Abu2, 24020); float w = 0;
            while (w < 9f && !((Tombol.Oke || Tombol.Klik) && w > 0.7f)) { w += Time.unscaledDeltaTime; Hidup(l); t2.Tampil = (int)(w * 40); float z = 1 + Mathf.Max(0, 0.5f - w * 4); j.localScale = new Vector3(z, z, 1); yield return null; } Tombol.Habiskan(); yield return Miring(l.g, false); Object.Destroy(l.g.gameObject);
        }
        public static IEnumerator LayarSuit(string id, string bagian)
        {
            var h = AturanGame.I.Hero(id); var f = Suit.Data(id, bagian); int jm = Suit.Jumlah(id); var sj = AturanGame.I.Senjata(id); var l = BuatLatar(id, false, 24000); Suara.Efek("naik_level"); Layar.I.Kilat(Warna.Krem, 0.9f); Boneka(l.g, id, 246, 12, 3f, 24006); Teks.Ancaman(l.g, "SUIT NAIK", 14, 22, 24020, 4, Warna.Krem, h.warna, Warna.Emas); Ui.Tulis(l.g, f.nama.ToUpperInvariant(), 20, 80, Warna.Emas, 24020, f.nama.Length > 16 ? 1 : 2); Ui.Tulis(l.g, Teks.Bungkus(f.ket, 32), 20, 106, Warna.Krem, 24020); Ui.Tulis(l.g, "Bagian {k}" + jm + "{/}/4    ATK dan HP naik", 20, 142, Warna.Krem, 24020); if (jm == 2 || jm == 4) Ui.Tulis(l.g, Teks.Bungkus("{k}" + sj.nama[Suit.Tingkat(jm)] + "{/}: " + sj.keterangan[Suit.Tingkat(jm)], 34), 20, 160, Warna.Krem, 24020); string[] kt = { "ALIBI: Bagian terpasang. Saya makin jujur. Maaf.", "PATCH: Terpasang. Maaf lama. Maaf cepet.", "TONNE: Tambah 3 kilo. Pantes.", "FLARE: Sistem membaik. Regu tetap satu." }; Ui.Tulis(l.g, Teks.Bungkus(kt[System.Array.IndexOf(Simpanan.Urut, id)], 36), 20, 220, Warna.Abu2, 24020); float w = 0;
            while (w < 9f && !((Tombol.Oke || Tombol.Klik) && w > 0.7f)) { w += Time.unscaledDeltaTime; Hidup(l); if (Random.value < 0.2f) { } yield return null; } Tombol.Habiskan(); yield return Miring(l.g, false); Object.Destroy(l.g.gameObject);
        }
        public static IEnumerator LayarDapat(DataBarang b)
        {
            Naskah.Jalan_ = true; Suara.Efek("dapat"); var g = Ui.Grup("dapat"); Ui.Kotak(g, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0.55f), 24000); Ui.Gbr_(Gbr.Poligon(480, 110, new[] { new Vector2(0, 16), new Vector2(480, 0), new Vector2(480, 96), new Vector2(0, 110) }, Warna.Emas, Warna.Krem, 3), g, 0, 74, 24001); Ui.Gbr_(Gbr.Satu("ui/pola_ledak"), g, 60, 82, 24002, Warna.Krem).transform.localScale = new Vector3(1.1f, 1.3f, 1); var i = Ui.Gbr_(Gbr.Satu("barang/" + b.id), g, 80, 92, 24003); i.transform.localScale = new Vector3(2, 2, 1); Ui.Tulis(g, "SAMPAH NO. " + Simpanan.Koleksi, 184, 94, Warna.Marun, 24003); Ui.Tulis(g, b.nama.ToUpperInvariant(), 184, 106, Warna.Tinta, 24003, 2); Ui.Tulis(g, Teks.Bungkus(b.keterangan, 44), 184, 132, Warna.Tinta, 24003); float w = 0; while (w < 6f && !((Tombol.Oke || Tombol.Klik) && w > 0.4f)) { w += Time.unscaledDeltaTime; Ui.Taruh(i, 80, 92 + Mathf.Sin(w * 4) * 3); yield return null; } Tombol.Habiskan(); Object.Destroy(g.gameObject); Naskah.Jalan_ = false;
        }
        static readonly string[] kalah = { "Lu mati. Cicilan tetap jalan.", "Vesper udah nebak ini dari tadi. Malu dikit gak sih.", "Jiwa lu udah diunggah. Yang di sini tinggal ampas.", "Kalah itu biasa. Kalah sama toilet, itu baru cerita.", "Tenang, pemakaman ditanggung. Bunganya 2%.", "Theo bakal sedih. Terus dia bakal nanya USB-nya mana." };
        public static IEnumerator LayarKalah(System.Action<bool> hasil)
        {
            var g = Ui.Grup("kalah"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Tinta, 26000); Ui.Gbr_(Gbr.Satu("ui/pola_titik"), g, 0, 0, 26001, Warna.A(Warna.Marun, 0.8f)); Teks.Ancaman(g, "TAMAT?", 60, 14, 26004, 7, Warna.Krem, Warna.Merah, Warna.Abu); Ui.Tulis(g, kalah[Random.Range(0, kalah.Length)], 66, 92, Warna.Krem, 26004); int h = 0; yield return Percakapan.I.PilihDiMenu("", new List<string> { "Coba lagi (HP penuh)", "Coba lagi, musuhnya dilemesin", "Nyerah, balik ke judul" }, x => h = x); Object.Destroy(g.gameObject); if (h == 1) LayarTarung.Lembek++; hasil(h == 0 || h == 1);
        }
    }
}
