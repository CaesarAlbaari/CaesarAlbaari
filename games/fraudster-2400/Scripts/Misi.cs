using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Fraudster
{
    public class DataMisi { public string id = "", judul = "", ket = "", dek, gbr, utas; public float x; public bool bon, samping; public string maju = ""; }

    // Semua soal misi: kartu "MISI BARU", tanda seru di dunia, petunjuk arah, dan daftar misi buat menu.
    // Baris di naskah: @tujuan Judul | dek x | penjelasan | gambar | nama temen (kalo ceritanya punya dia)
    public static class Misi
    {
        public static bool Penunjuk = true; public static readonly string[] Bon = { "kenji", "boris", "nova" };
        static readonly DataMisi[] awal =
        {
            new DataMisi { id = "kenji", judul = "Ketemu Kenji", dek = "jemaat", x = 39, ket = "Dia duduk di ujung kanan ruang tunggu Pos Jemaat. Samperin, terus ajak ngobrol.", gbr = "tokoh/kenji", utas = "kenji" },
            new DataMisi { id = "boris", judul = "Ketemu Boris", dek = "pasar", x = 38, ket = "Badannya paling gede di Pasar Grubb. Lagi dijual, jadi gampang nyarinya.", gbr = "tokoh/boris", utas = "boris" },
            new DataMisi { id = "nova", judul = "Ketemu Nova", dek = "liang", x = 31, ket = "Penembak di markas Kaum Sisa, Liang Merah. Di depan ada yang jaga.", gbr = "tokoh/nova", utas = "nova" },
        };
        static string antri, lama, otomatis = "", kunci; static DataMisi simpan; static Transform g; static SpriteRenderer seru, bawah, samping, bg; static Teks tx; static float t; static string txLama = "";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { antri = lama = kunci = null; otomatis = ""; simpan = null; g = null; Penunjuk = PlayerPrefs.GetInt("fr_tunjuk", 1) == 1; }

        static float F(string s) { return float.Parse(s, CultureInfo.InvariantCulture); }
        public static string Lt(int l) { return "Lt." + (5 - l); }
        static Dek D(string id) { return Kapal.I.dek.Find(q => q.id == id); }

        public static DataMisi Urai(string v)
        {
            var m = new DataMisi { id = "utama" }; if (string.IsNullOrEmpty(v)) return m; var p = v.Split('|'); m.judul = p[0].Trim(); if (p.Length > 1) { var q = p[1].Trim().Split(' '); if (q[0] == "bon") m.bon = true; else if (q.Length > 1) { m.dek = q[0]; m.x = F(q[1]); } }
            if (p.Length == 1 && MasaBon) m.bon = true; if (p.Length > 2) m.ket = p[2].Trim().Replace("[jujur]", Simpanan.D.jujur.ToString()); if (p.Length > 3 && p[3].Trim().Length > 0) m.gbr = p[3].Trim(); if (p.Length > 4) m.utas = p[4].Trim(); return m;
        }
        public static bool Beres(string id) { return Simpanan.Ada("bab_" + id); }
        public static bool MasaBon { get { return Simpanan.Ada("prolog_beres") && !Simpanan.Ada("semua_kumpul"); } }
        // langkah terakhir buat ketemu satu temen
        public static DataMisi Orang(string id)
        {
            foreach (var s in Simpanan.D.utas) if (s.StartsWith(id + "=")) { var m = Urai(s.Substring(id.Length + 1)); m.id = id; return m; }
            return System.Array.Find(awal, q => q.id == id);
        }
        public static DataMisi Utama { get { return Urai(Simpanan.D.tujuan); } }

        // misi yang lagi ditunjuk panah
        public static DataMisi Kini()
        {
            var d = Simpanan.D; string k = d.tujuan + "#" + d.lacak + "#" + d.bendera.Count + "#" + d.jujur + "#" + d.utas.Count; if (k == kunci && simpan != null && !(simpan.samping && simpan.id == "kumis")) return simpan; kunci = k; simpan = null;
            if (d.lacak.Length > 0) { if (System.Array.IndexOf(Bon, d.lacak) >= 0) { if (MasaBon && !Beres(d.lacak)) simpan = Orang(d.lacak); } else simpan = Samping().Find(q => q.id == d.lacak && q.maju != "BERES"); if (simpan == null) d.lacak = ""; }
            if (simpan == null) { simpan = Utama; if (simpan.bon) { if (otomatis.Length == 0 || Beres(otomatis)) { otomatis = ""; float n = 1e9f; foreach (var b in Bon) if (!Beres(b)) { var o = Orang(b); float j = Jarak(o); if (j < n) { n = j; otomatis = b; } } } if (otomatis.Length > 0) simpan = Orang(otomatis); } } return simpan;
        }

        // ===== misi sampingan =====
        static DataMisi S(string id, string judul, string ket, string gbr, string dek, float x, string maju) { return new DataMisi { id = id, judul = judul, ket = ket, gbr = gbr, dek = dek, x = x, maju = maju, samping = true }; }
        public static List<DataMisi> Samping()
        {
            var l = new List<DataMisi>(); var d = Simpanan.D; if (!Simpanan.Ada("prolog_beres")) return l; int kumis = d.bendera.FindAll(z => z.StartsWith("kumis_")).Count;
            if (kumis > 0) { string pd = null; float px = 0; if (kumis < 8) { float n = 1e9f; foreach (var q in Kapal.I.titik) if (q.naskah != null && q.naskah.StartsWith("poster_") && q.Aktif && !Kapal.Terkunci(q.dek)) { float j = JarakKe(q.pos.x, q.dek.lantaiKe); if (j < n) { n = j; pd = q.dek.id; px = q.pos.x - q.dek.x; } } } l.Add(S("kumis", "Kumisin poster Vesper", "Ada 8 poster Vesper di kapal. Samperin, terus kasih kumis. Hadiahnya lumayan.", "props/poster", pd, px, kumis >= 8 ? "BERES" : kumis + "/8")); }
            if (Simpanan.Ada("lucien_x")) l.Add(S("lucien", "Perang Salon", "Kalahin Lucien di lomba cukur. Pencet Z pas jarumnya di kotak hijau. Hadiahnya helm.", "tokoh/lucien", "distrik", 45.5f, Simpanan.Ada("lucien_temen") ? "BERES" : ""));
            if (Simpanan.Ada("marge_x")) l.Add(S("marge", "Bayarin kopi Theo", "Kumpulin 45 kredit, terus bayar ke Marge di Distrik Nol. Theo ninggal jaminan gede di situ.", "tokoh/marge", "distrik", 31, Simpanan.Ada("suit_nova_punggung") || Simpanan.Ada("utang_kopi") && !Simpanan.Anggota("nova") ? "BERES" : Mathf.Min(45, d.kredit) + "/45"));
            if (Simpanan.Ada("rex_x")) l.Add(S("rex", "Collab bareng Rex", "Bikin Vesper salah tebak 3 kali pas tarung, terus ajak Kenji ketemu Rex di Atap Kapal.", "tokoh/rex", "atap", 24, Simpanan.Ada("rex_temen") ? "BERES" : Mathf.Min(3, d.galat) + "/3"));
            if (Simpanan.Ada("dermaga_buka") && Simpanan.Anggota("kenji")) l.Add(S("ibu", "Nyokapnya Kenji", "Nyokap Kenji ada di salah satu kapsul di Bahtera Cahaya. Temuin dulu.", "tokoh/ibu", "bahtera", 16, Simpanan.Ada("ibu_x") ? "BERES" : ""));
            l.Add(S("suit", "Lengkapin suit", "Tiap suit punya 4 bagian yang nyebar di kapal. Petunjuknya ada di menu SUIT.", "tokoh/" + d.pemimpin, null, 0, Suit.Total >= 16 ? "BERES" : Suit.Total + "/16"));
            l.Add(S("sampah", "Koleksi sampah", "Ada 13 barang gak guna nyebar di kapal. Peta ngasih tau dek mana yang masih ada isinya.", "barang/sandal", null, 0, Simpanan.Koleksi >= 13 ? "BERES" : Simpanan.Koleksi + "/13"));
            if (d.jujur > 0) l.Add(S("jujur", "Belajar jujur", "Kadang ada pilihan buat ngomong apa adanya. Kalo Silas sering jujur, akhir ceritanya bisa beda.", "tokoh/silas", null, 0, d.jujur >= 9 ? "BERES" : d.jujur + "/9")); return l;
        }

        // ===== rute =====
        static float LiftDi(string id, int lt) { foreach (var q in Kapal.I.titik) if (q.jenis == "lift" && q.id == id && q.dek.lantaiKe == lt) return q.pos.x; return -1; }
        static float TanggaDi(int lt) { foreach (var q in Kapal.I.titik) if (q.jenis == "tangga" && q.dek.lantaiKe == lt) return q.pos.x; return -1; }
        static float JarakKe(float x, int lt) { string s; Vector3 p; return Hitung(x, lt, out p, out s); }
        static float Jarak(DataMisi m) { if (m.dek == null) return 1e8f; var d = D(m.dek); return JarakKe(d.x + m.x, d.lantaiKe); }
        // balikin jarak total, titik berikutnya, dan cara ke sana
        static float Hitung(float x, int lt, out Vector3 titik, out string cara)
        {
            cara = ""; float px = Jelajah.I.Pos.x; int l = Jelajah.I.Lantai; titik = new Vector3(x, -l * Kapal.TinggiLantai, 12); if (l == lt) return Mathf.Abs(px - x);
            if (l == 0 || lt == 0 && l == 1) { float tx = TanggaDi(l); titik = new Vector3(tx, titik.y, Kapal.Dalam - 1.5f); cara = "TANGGA " + (l == 0 ? "turun" : "naik"); return Mathf.Abs(px - tx) + 20 + Mathf.Abs(tx - x) + Mathf.Abs(l - lt) * 8; }
            int ke = lt == 0 ? 1 : lt; float tj = lt == 0 ? TanggaDi(1) : x, n = 1e9f; foreach (var id in new[] { "A", "B" }) { float a = LiftDi(id, l), b = LiftDi(id, ke); if (a < 0 || b < 0) continue; float j = Mathf.Abs(px - a) + Mathf.Abs(b - tj) + Mathf.Abs(l - ke) * 4; if (j < n) { n = j; titik = new Vector3(a, titik.y, Kapal.Dalam - 1.6f); cara = "LIFT " + (ke < l ? "naik" : "turun") + " ke " + Lt(ke); } } return n;
        }
        public static int LantaiLift(DataMisi m) { if (m == null || m.dek == null) return -1; int l = D(m.dek).lantaiKe; return l == 0 ? 1 : l; }

        // posisi persis orang atau benda yang dituju
        static Vector3 Sasaran(DataMisi m, Dek d)
        {
            float x = d.x + m.x; Vector3 p = new Vector3(x, d.Y + 4.2f, 12); if (m.gbr != null && m.gbr.StartsWith("musuh/")) foreach (var q in Kapal.I.musuh) if (q.dek == d && q.aktor.aset == m.gbr && q.aktor.gameObject.activeSelf) return q.aktor.Kepala;
            float n = 3f; foreach (var q in Kapal.I.titik) if (q.dek == d && q.Aktif && (q.jenis == "orang" || q.jenis == "benda") && Mathf.Abs(q.pos.x - x) < n) { n = Mathf.Abs(q.pos.x - x); p = q.aktor != null ? q.aktor.Kepala : q.pos + Vector3.up * 3.6f; } return p;
        }
        public static string Arah(DataMisi m)
        {
            if (m == null || m.dek == null) return ""; var d = D(m.dek); Vector3 p; string c; Hitung(d.x + m.x, d.lantaiKe, out p, out c); float dx = p.x - Jelajah.I.Pos.x; int j = Mathf.RoundToInt(Mathf.Abs(dx)); string a = j < 3 ? "di sini" : j + " m ke " + (dx > 0 ? "kanan" : "kiri"); if (c.Length > 0) return c + ", " + a; return j < 3 ? "Udah deket. Cari tanda !" : "Jalan " + a;
        }
        public static string Tempat(DataMisi m) { if (m == null || m.dek == null) return "Di seluruh kapal"; var d = D(m.dek); return d.nama + ", " + Lt(d.lantaiKe); }

        // ===== tanda di layar, dipanggil tiap frame =====
        public static void Perbarui(float dt)
        {
            if (Ui.Akar == null || Jelajah.I == null || Jelajah.I.Pemain == null) return; if (g == null) { g = Ui.Grup("penunjuk"); seru = Ui.Gbr_(Gbr.Satu("ui/tanda"), g, 0, 0, 14900); bawah = Ui.Gbr_(Gbr.Satu("ui/panah"), g, 0, 0, 14900); samping = Ui.Gbr_(Gbr.Satu("ui/panah_kanan"), g, 0, 0, 14900); bg = Ui.Gbr_(null, g, 0, 0, 14898); tx = Ui.Tulis(g, "", 0, 0, Warna.Krem, 14899); g.gameObject.SetActive(false); txLama = ""; }
            bool on = Penunjuk && Permainan.Layar_ == "main" && !Naskah.Jalan_ && !Percakapan.Aktif && !MenuUtama.Terbuka && !LayarTarung.I.Aktif && !Panduan.Aktif && !Layar.I.Tertutup; var m = on ? Kini() : null; if (m == null || m.dek == null) on = false; if (g.gameObject.activeSelf != on) g.gameObject.SetActive(on); if (!on) return;
            t += dt; var d = D(m.dek); Vector3 p; string c; Hitung(d.x + m.x, d.lantaiKe, out p, out c); bool sini = c.Length == 0; Vector3 w = sini ? Sasaran(m, d) : p + Vector3.up * 6.8f; var u = Suasana.I.KeUi(w); float gy = Mathf.Round(Mathf.Sin(t * 5) * 3); bool kiri = u.x < 22, kanan = u.x > 458; float atas = u.x < Jelajah.I.HudLebar + 40 ? Jelajah.I.HudBawah + 46 : 74; float y = Mathf.Clamp(u.y, atas, 212); string s;
            seru.enabled = sini && !kiri && !kanan; bawah.enabled = !sini && !kiri && !kanan; samping.enabled = kiri || kanan; int jr = Mathf.RoundToInt(Mathf.Abs(w.x - Jelajah.I.Pos.x));
            if (kiri || kanan) { samping.flipX = kiri; float gx = Mathf.Round(Mathf.Sin(t * 5) * 3); y = Mathf.Clamp(u.y, 90, 170); Ui.Taruh(samping, kiri ? 6 + gx : 448 + gx, y); s = jr + " m"; Letak(s, kiri ? 8 : 472 - s.Length * 6, y + 24); }
            else if (sini) { Ui.Taruh(seru, u.x - 12, y - 32 + gy); Letak("", 0, 0); }
            else { Ui.Taruh(bawah, u.x - 11, y - 28 + gy); s = c.StartsWith("TANGGA") ? (c.EndsWith("naik") ? "NAIK" : "TURUN") : (c.Contains("naik") ? "NAIK " : "TURUN ") + c.Substring(c.Length - 4); Letak(s, u.x - s.Length * 3, y - 42); }
        }
        static void Letak(string s, float x, float y) { x = Mathf.Clamp(Mathf.Round(x), 6, 474 - s.Length * 6); y = Mathf.Round(y); bg.enabled = s.Length > 0; if (s != txLama) { txLama = s; tx.Isi(s, Warna.Krem); if (s.Length > 0) bg.sprite = Gbr.Miring(s.Length * 6 + 10, 14, 3, Warna.Tinta, Warna.Emas, 1); } Ui.Taruh(tx, x, y); Ui.Taruh(bg, x - 7, y - 3); }

        // ===== ganti misi =====
        public static void Ganti(string v)
        {
            var d = Simpanan.D; var a = Urai(d.tujuan); var b = Urai(v); d.tujuan = v; if (!string.IsNullOrEmpty(b.utas)) { d.utas.RemoveAll(q => q.StartsWith(b.utas + "=")); d.utas.Add(b.utas + "=" + v); } d.lacak = ""; otomatis = ""; kunci = null; if (a.judul != b.judul) { if (lama == null) lama = a.judul; antri = v; }
        }
        public static bool AdaKartu { get { return antri != null; } }
        public static IEnumerator Kartu()
        {
            if (antri == null) yield break; string v = antri, l = lama; antri = lama = null; var m = Urai(v); yield return Tampil(m, l); foreach (var s in Samping()) Simpanan.Set("smp_" + s.id);
        }
        // potongan gambar tempat + orangnya
        public static void Cuplik(Transform p, DataMisi m, float x, float y, int urut, Color tepi)
        {
            Ui.Kotak(p, x - 2, y - 2, 160, 72, tepi, urut); if (m.dek != null) Ui.Gbr_(Gbr.Satu("ui/cuplik_" + m.dek), p, x, y, urut + 1); else { Ui.Kotak(p, x, y, 156, 68, Warna.Ungu, urut + 1); Ui.Pola("titik", p, x, y, 156, 68, Warna.A(Warna.Lila, 0.5f), urut + 2); }
            if (m.bon) for (int i = 0; i < 3; i++) { int w, h; var o = Gbr.Orang("tokoh/" + Bon[i], false, out w, out h); Ui.Gbr_(o, p, x - 4 + i * 54, y - 6, urut + 4, Beres(Bon[i]) ? Warna.Abu : Color.white); }
            if (m.gbr == null) return; if (m.gbr.StartsWith("tokoh/") || m.gbr.StartsWith("musuh/")) { int w, h; var s = Gbr.Orang(m.gbr, false, out w, out h); float k = h > 68 && m.gbr.StartsWith("musuh/") ? 0.5f : 1; var b = Ui.Gbr_(Gbr.Orang(m.gbr, true, out w, out h), p, x + 78 - w * k / 2 + 2, y + 68 - h * k + 2, urut + 3, Warna.Tinta); var r = Ui.Gbr_(s, p, x + 78 - w * k / 2, y + 68 - h * k, urut + 4); r.transform.localScale = b.transform.localScale = new Vector3(k, k, 1); }
            else { var tt = Gbr.Tex(m.gbr); Ui.Gbr_(Gbr.Satu(m.gbr), p, x + 78 - tt.width / 2f, y + 34 - tt.height / 2f, urut + 4); }
        }
        static IEnumerator Tampil(DataMisi m, string beres)
        {
            Panduan.Aktif = true; Panduan.Minta = "oke"; float ts = Time.timeScale; var p = Ui.Grup("kartu misi"); var gl = Ui.Kotak(p, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0f), 18500); if (!string.IsNullOrEmpty(beres)) yield return Selesai(p, beres); Suara.Efek("bab");
            var k = Ui.Grup("k", p, 0, 0); int W = 392, H = m.bon ? 176 : 146; float x0 = 44, y0 = (270 - H) / 2f + 4; Ui.Gbr_(Gbr.Poligon(W, H, new[] { new Vector2(10, 4), new Vector2(W, 0), new Vector2(W - 8, H - 4), new Vector2(0, H) }, Warna.Merah, Warna.Merah, 0), k, x0 + 6, y0 + 6, 18501); Ui.Gbr_(Gbr.Poligon(W, H, new[] { new Vector2(10, 4), new Vector2(W, 0), new Vector2(W - 8, H - 4), new Vector2(0, H) }, Warna.Tinta, Warna.Emas, 2), k, x0, y0, 18502);
            Teks.Ancaman(k, "MISI BARU", x0 + 14, y0 - 12, 18520, 3, Warna.Krem, Warna.Merah, Warna.Emas);
            if (m.bon)
            {
                Ui.Tulis(k, m.judul, x0 + 20, y0 + 26, Warna.Emas, 18510, 1); Ui.Tulis(k, Teks.Bungkus(m.ket, 58), x0 + 20, y0 + 39, Warna.Krem, 18510); for (int i = 0; i < 3; i++) { var o = Orang(Bon[i]); bool ok = Beres(Bon[i]); float x = x0 + 18 + i * 120, y = y0 + 66; var c = (Color)AturanGame.I.Hero(Bon[i]).warna; Ui.Gbr_(Gbr.Miring(108, 84, 6, ok ? Warna.Ungu : c, Warna.Krem, 1), k, x, y, 18503); int w, h; Ui.Gbr_(Gbr.Potong("tokoh/" + Bon[i], 20, 6, 40, 40), k, x + 36, y + 3, 18505, ok ? Warna.Abu2 : Color.white); Ui.Kotak(k, x + 4, y + 43, 102, 37, Warna.Tinta, 18506); Ui.Tulis(k, "{k}" + Bon[i].ToUpperInvariant() + "{/}" + (ok ? " {g}BERES{/}" : ""), x + 9, y + 47, Warna.Krem, 18510); var td = D(o.dek); Ui.Tulis(k, td.nama + "\n{b}" + Lt(td.lantaiKe) + "{/}", x + 9, y + 58, Warna.Krem, 18510); }
                Ui.Tulis(k, "Ikutin tanda {r}!{/} sama panah kuning.", x0 + 20, y0 + 158, Warna.Abu2, 18510);
            }
            else
            {
                Cuplik(k, m, x0 + 18, y0 + 28, 18503, Warna.Krem); var j = Ui.Tulis(k, Teks.Bungkus(m.judul, 16), x0 + 188, y0 + 22, Warna.Emas, 18510, 2); int br = Teks.Bungkus(m.judul, 16).Split('\n').Length; Ui.Tulis(k, Teks.Bungkus(m.ket, 32), x0 + 188, y0 + 24 + br * 22, Warna.Krem, 18510); string ar = Arah(m); Ui.Tulis(k, "{k}DI MANA{/} " + Tempat(m) + (ar.Length > 0 ? "\n{k}KE SANA{/} " + ar : ""), x0 + 18, y0 + 110, Warna.Toska, 18510);
            }
            Ui.Tulis(k, "{k}Z{/} gas", x0 + W - 60, y0 + H - 18, Warna.Krem, 18510); float q = 0; yield return null;
            while (q < 0.3f || !(Tombol.Oke || Tombol.Klik || Tombol.Batal)) { q += Time.unscaledDeltaTime; float e = Gerak.KeluarBack(q / 0.3f); gl.color = Warna.A(Warna.Tinta, Mathf.Min(0.6f, q * 3)); k.localPosition = Ui.P(-480 * (1 - e), 30 * (1 - e)); k.localRotation = Quaternion.Euler(0, 0, 6 * (1 - e)); yield return null; }
            Tombol.Habiskan(); Suara.Efek("pilih"); yield return Gerak.Jalan(0.14f, z => { k.localPosition = Ui.P(500 * Gerak.MasukKubik(z), 0); gl.color = Warna.A(Warna.Tinta, 0.6f * (1 - z)); }, true); Object.Destroy(p.gameObject); Panduan.Aktif = false; Panduan.Minta = "";
        }
        static IEnumerator Selesai(Transform p, string s)
        {
            Suara.Efek("dapat"); int l = Mathf.Max(150, s.Length * 6 + 56); var k = Ui.Grup("beres", p, -400, 112); Ui.Gbr_(Gbr.Miring(l, 40, 14, Warna.Hijau, Warna.Tinta, 2), k, 0, 0, 18510); Ui.Tulis(k, "MISI BERES", 22, 6, Warna.Tinta, 18511, 2); Ui.Tulis(k, s, 20, 26, Warna.Tinta, 18511);
            float x = 240 - l / 2f; yield return Gerak.Jalan(0.18f, z => k.localPosition = Ui.P(Mathf.Lerp(-400, x, Gerak.KeluarKubik(z)), 112), true); float w = 0; while (w < 0.8f && !Tombol.Oke && !Tombol.Klik) { w += Time.unscaledDeltaTime; yield return null; } Tombol.Habiskan(); yield return Gerak.Jalan(0.14f, z => k.localPosition = Ui.P(Mathf.Lerp(x, 500, Gerak.MasukKubik(z)), 112), true); Object.Destroy(k.gameObject);
        }
        // kasih tau kalo ada misi sampingan baru kebuka atau baru kelar
        public static void CekSamping()
        {
            if (!Simpanan.Ada("prolog_beres")) return; foreach (var s in Samping()) { string a = "smp_" + s.id, b = "smpb_" + s.id; if (!Simpanan.Ada(a)) { Simpanan.Set(a); if (s.maju != "BERES") Layar.I.PitaBiar("Misi sampingan: " + s.judul, Warna.Toska, 1.8f); return; } if (s.maju == "BERES" && !Simpanan.Ada(b)) { Simpanan.Set(b); Layar.I.PitaBiar("Beres: " + s.judul, Warna.Hijau, 1.8f); return; } }
        }
    }
}
