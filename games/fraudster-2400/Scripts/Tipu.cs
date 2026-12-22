using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Duel ngibul. Baca orangnya, pilih kartu bohong yang pas sama omongannya. Isinya di Data/tipu.txt.
    public class Tipu : MonoBehaviour
    {
        public class Ucapan { public string teks; public List<string> pas = new List<string>(), lumayan = new List<string>(); public Dictionary<string, string> balas = new Dictionary<string, string>(); }
        public class Korban { public string id, nama, gbr; public List<string> detail = new List<string>(); public List<Ucapan> ucapan = new List<Ucapan>(); public string menang, kalah; public int butuh = 4; }
        public static readonly string[] Kartu = { "akrab", "penting", "sedih", "buru", "diam", "jujur" };
        static readonly string[] namaK = { "SOK AKRAB", "SOK PENTING", "JUAL SEDIH", "BURU-BURU", "DIEM AJA", "SETENGAH JUJUR" };
        static readonly string[] ket = { "Kayak temen lama.", "Lu orang gede.", "Bikin gak tega.", "Jangan dikasih mikir.", "Biar dia yang ngisi.", "Aman, tapi kebuka." };
        static readonly int[] lambang = { 1, 0, 2, 3, 0, 1 };
        public static bool Aktif; public static Korban Kini; public static int Giliran, Kursor = -1;
        static Dictionary<string, Korban> semua; static readonly Dictionary<string, string[]> umum = new Dictionary<string, string[]>
        {
            { "akrab", new[] { "Eh, lu yang waktu itu kan? Gila, gak berubah.", "Santai, ini gue. Gue yang itu." } }, { "penting", new[] { "Lu tau gue siapa? Bagus. Jangan sampe tau.", "Gue dikirim dari atas. Atas mana, bukan level lu." } }, { "sedih", new[] { "Ibu gue sakit. Bapak gue juga. Kucing gue saksinya.", "Gue belum makan sejak... pokoknya sejak." } },
            { "buru", new[] { "Lima detik lagi harganya naik. Empat.", "Gak ada waktu, tanda tangan dulu, baca belakangan." } }, { "diam", new[] { "...", "(natap doang)" } }, { "jujur", new[] { "Oke. Gue emang mau lewat. Alasannya jelek, tapi asli.", "Sebagian yang gue omongin barusan bener. Tebak yang mana." } }
        };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { semua = null; Aktif = false; Kini = null; }

        public static Dictionary<string, Korban> Semua
        {
            get
            {
                if (semua != null) return semua; semua = new Dictionary<string, Korban>(); var t = Resources.Load<TextAsset>("Fraudster/Data/tipu"); Korban k = null; Ucapan u = null;
                foreach (var m in t.text.Split('\n'))
                {
                    var s = m.Trim(); if (s.Length == 0 || s[0] == '#') continue; if (s.StartsWith("==")) { k = new Korban { id = s.Substring(2).Trim() }; semua[k.id] = k; continue; }
                    if (s[0] == '>') { int q = s.IndexOf(':'); u.balas[s.Substring(1, q - 1).Trim()] = s.Substring(q + 1).Trim(); continue; }
                    int i = s.IndexOf(' '); string c = s.Substring(0, i), v = s.Substring(i + 1).Trim();
                    if (c == "nama") k.nama = v; else if (c == "gbr") k.gbr = v; else if (c == "detail") k.detail.Add(v); else if (c == "menang") k.menang = v; else if (c == "kalah") k.kalah = v; else if (c == "butuh") k.butuh = int.Parse(v);
                    else if (c == "kata") { int q = v.IndexOf(':'); u = new Ucapan { teks = v.Substring(q + 1).Trim() }; var h = v.Substring(0, q).Split('/'); foreach (var z in h[0].Split(',')) u.pas.Add(z.Trim()); if (h.Length > 1) foreach (var z in h[1].Split(',')) u.lumayan.Add(z.Trim()); k.ucapan.Add(u); }
                }
                return semua;
            }
        }

        static Transform KartuUi(Transform p, int i, bool pilih, bool dipakai, int urut)
        {
            var g = Ui.Grup("kartu", p); Color isi = dipakai ? Warna.Abu : pilih ? Warna.Krem : Warna.H(0xDCD3DE); Ui.Gbr_(Gbr.Poligon(66, 84, new[] { new Vector2(3, 0), new Vector2(66, 2), new Vector2(63, 84), new Vector2(0, 82) }, isi, pilih ? Warna.Merah : Warna.Tinta, pilih ? 3 : 1), g, 0, 0, urut);
            bool merah = lambang[i] < 2; var l = Ui.Gbr_(Gbr.Potong("ui/pola_kartu", lambang[i] % 2 * 32, lambang[i] / 2 * 32, 32, 32), g, 17, 22, urut + 1, dipakai ? Warna.Ungu : merah ? Warna.Merah : Warna.Tinta); l.name = "lambang";
            var b = Teks.Bungkus(namaK[i], 9).Split('\n'); for (int q = 0; q < b.Length; q++) Ui.Tulis(g, b[q], 33 - b[q].Length * 3, 7 + q * 9, Warna.Tinta, urut + 2); var c = Teks.Bungkus(ket[i], 10).Split('\n'); for (int q = 0; q < c.Length; q++) Ui.Tulis(g, c[q], 33 - c[q].Length * 3, 55 + q * 9, Warna.Ungu, urut + 2); return g;
        }

        public static IEnumerator Main_(string id, System.Action<bool> hasil)
        {
            var k = Semua[id]; Aktif = true; Kini = k; Percakapan.I.Tutup(); string mus = Suara.MusikSekarang; Suara.Musik("tipu"); int percaya = 0, curiga = 0; string lalu = ""; int jujurN = 0;
            var g = Ui.Grup("tipu"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Marun, 19000); var pol = Ui.Pola("kartu", g, -64, -64, 640, 420, Warna.A(Warna.Merah, 0.55f), 19001); var tit = Ui.Gbr_(Gbr.Satu("ui/pola_titik"), g, 0, 0, 19002, Warna.A(Warna.Tinta, 0.75f));
            Ui.Gbr_(Gbr.Poligon(300, 270, new[] { new Vector2(120, 0), new Vector2(300, 0), new Vector2(300, 270), new Vector2(0, 270) }, Warna.Tinta, Warna.Emas, 2), g, 180, 0, 19003);
            int lw, lh; var os = Gbr.Orang(k.gbr, false, out lw, out lh); float sk = lw <= 56 ? 2.6f : 1.8f; var o = Ui.Grup("korban", g, 372 - lw * sk / 2, 190 - lh * sk); Ui.Gbr_(Gbr.Orang(k.gbr, true, out lw, out lh), o, 4, 4, 19004, Warna.Merah).transform.localScale = new Vector3(sk, sk, 1); var og = Ui.Gbr_(os, o, 0, 0, 19005); og.transform.localScale = new Vector3(sk, sk, 1);
            Ui.Gbr_(Gbr.Siluet("ui/potret_silas", 144, 0), g, -10, 34, 19005, Warna.Koral); Ui.Gbr_(Gbr.Satu("ui/potret_silas"), g, -16, 30, 19006);
            Teks.Ancaman(g, "TIPU", 8, 6, 19010, 3, Warna.Krem, Warna.Tinta, Warna.Merah); Ui.Tulis(g, k.nama, 470 - k.nama.Length * 6, 8, Warna.Emas, 19010);
            // meter
            Ui.Tulis(g, "PERCAYA", 132, 10, Warna.Hijau, 19010); Ui.Tulis(g, "CURIGA", 132, 24, Warna.Koral, 19010); var mp = new List<SpriteRenderer>(); var mc = new List<SpriteRenderer>(); for (int i = 0; i < k.butuh; i++) mp.Add(Ui.Gbr_(Gbr.Miring(12, 8, 4, Color.white, Warna.Tinta, 1), g, 180 + i * 14, 9, 19010)); for (int i = 0; i < 3; i++) mc.Add(Ui.Gbr_(Gbr.Miring(12, 8, 4, Color.white, Warna.Tinta, 1), g, 180 + i * 14, 23, 19010));
            System.Action meter = () => { for (int i = 0; i < mp.Count; i++) mp[i].color = i < percaya ? Warna.Hijau : Warna.Ungu; for (int i = 0; i < 3; i++) mc[i].color = i < curiga ? Warna.Koral : Warna.Ungu; }; meter();
            // detail yang kebaca
            var dt = Ui.Grup("detail", g, 132, 40); float dy = 0; Ui.Tulis(dt, "KEBACA:", 0, 0, Warna.Emas, 19010); foreach (var d in k.detail) { var b = Teks.Bungkus(d, 24); dy += 11; Ui.Tulis(dt, b, 0, dy, Warna.Krem, 19010); dy += (b.Split('\n').Length - 1) * 11 + 2; }
            var bal = Ui.Grup("balon", g, 0, 0); SpriteRenderer bg = null; Teks bt = null; System.Action<string, bool> balon = (s, silas) => { if (bg != null) Object.Destroy(bg.gameObject); if (bt != null) Object.Destroy(bt.gameObject); s = Teks.Bungkus(Simpanan.Saring(s), 36); int w = Teks.Panjang(s) + 18, h = s.Split('\n').Length * 11 + 12; float x = silas ? 70 : 470 - w, y = silas ? 150 - h : 146 - h / 2; bg = Ui.Gbr_(Gbr.Poligon(w, h, new[] { new Vector2(3, 0), new Vector2(w, 3), new Vector2(w - 3, h), new Vector2(0, h - 3) }, silas ? Warna.Koral : Warna.Krem, Warna.Tinta, 1), bal, x, y, 19020); bt = Ui.Tulis(bal, s, x + 9, y + 7, Warna.Tinta, 19021); bt.Tampil = 0; };
            float jalan = 0; System.Func<float, IEnumerator> tik = null; tik = d => TungguTik(d, () => { jalan += Time.unscaledDeltaTime; pol.transform.localPosition = Ui.P(-64 + jalan * 10 % 64, -64 + jalan * 10 % 64); if (bt != null) bt.Tampil += 1 + (int)(Time.unscaledDeltaTime * 60); });
            Suara.Efek("cutin"); yield return Gerak.Jalan(0.2f, t => g.localPosition = Ui.P(480 * (1 - Gerak.KeluarKubik(t)), 0), true);
            int giliran = 0; var acak = new List<Ucapan>(k.ucapan);
            while (percaya < k.butuh && curiga < 3)
            {
                var u = acak[giliran % acak.Count]; Giliran = giliran % acak.Count; giliran++; balon(u.teks, false); Suara.Efek("bicara", 1.2f); yield return tik(0.25f);
                int s = 0; int gambar = -1; var tangan = new List<Transform>(); float t0 = 0;
                while (true)
                {
                    if (Tombol.Kanan) { s = (s + 1) % 6; Suara.Efek("geser"); } if (Tombol.Kiri) { s = (s + 5) % 6; Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < 6; i++) if (Tombol.Di(24 + i * 73, 190, 70, 80)) { s = i; klik = Tombol.Klik; }
                    Kursor = s; if (gambar != s) { gambar = s; foreach (var q in tangan) Object.Destroy(q.gameObject); tangan.Clear(); for (int i = 0; i < 6; i++) tangan.Add(KartuUi(g, i, i == s, Kartu[i] == lalu, 19030 + (i == s ? 20 : i * 3))); }
                    t0 += Time.unscaledDeltaTime; for (int i = 0; i < 6; i++) { float m = Gerak.KeluarBack((t0 - i * 0.03f) / 0.2f); tangan[i].localPosition = Ui.P(24 + i * 73, 280 - (280 - (i == s ? 176 : 192)) * Mathf.Max(0, m)); tangan[i].localRotation = Quaternion.Euler(0, 0, (2.5f - i) * 2.2f + (i == s ? 2 : 0)); }
                    yield return tik(0); if ((Tombol.Oke || klik) && t0 > 0.2f) break;
                }
                Kursor = -1; Tombol.Habiskan(); string kr = Kartu[s]; Suara.Efek("kartu"); string bl; if (!u.balas.TryGetValue(kr, out bl)) bl = umum[kr][Random.Range(0, 2)];
                balon(bl, true); foreach (var q in tangan) Object.Destroy(q.gameObject); yield return tik(0.4f); float w8 = 0; while (w8 < 1.5f && !(Tombol.Oke || Tombol.Klik)) { w8 += Time.unscaledDeltaTime; yield return tik(0); } Tombol.Habiskan();
                bool ulang = kr == lalu; int hsl = ulang && kr != "diam" && !(k.id == "vesper" && kr == "jujur") ? -1 : u.pas.Contains(kr) ? 2 : u.lumayan.Contains(kr) || (kr == "jujur" && jujurN < 2) ? 1 : -1; if (kr == "jujur") { jujurN++; } lalu = kr;
                if (hsl > 0) { percaya = Mathf.Min(k.butuh, percaya + hsl); Layar.I.Kilat(Warna.Hijau, 0.25f); Suara.Efek(hsl == 2 ? "galat" : "pilih"); PitaKecil(g, hsl == 2 ? "KENA BANGET" : "MASUK DIKIT", Warna.Hijau); }
                else { curiga++; Suasana.I.Goyang(0.5f); Layar.I.Kilat(Warna.Merah, 0.35f); Suara.Efek("ketebak"); PitaKecil(g, ulang && !u.pas.Contains(kr) ? "TADI UDAH BILANG GITU" : "DIA NAIKIN ALIS", Warna.Koral); og.transform.localPosition = Ui.P(6, 0); }
                meter(); yield return tik(0.75f); og.transform.localPosition = Ui.P(0, 0);
            }
            bool ok = percaya >= k.butuh; balon(ok ? k.menang : k.kalah, false); yield return tik(0.3f); if (ok) Suara.Efek("menang_kecil"); var j = Teks.Ancaman(g, ok ? "KETIPU" : "KETAUAN", 90, 196, 19060, 5, ok ? Warna.Emas : Warna.Koral, Warna.Krem, Warna.Tinta); float wt = 0; while (wt < 3f && !((Tombol.Oke || Tombol.Klik) && wt > 0.5f)) { wt += Time.unscaledDeltaTime; float z = 1 + 0.8f * Mathf.Max(0, 1 - wt / 0.12f); j.localScale = new Vector3(z, z, 1); yield return tik(0); }
            Tombol.Habiskan(); if (jujurN > 0 && ok) Simpanan.D.jujur++; if (ok) Simpanan.Set("tipu_" + id);
            yield return Gerak.Jalan(0.18f, t => g.localPosition = Ui.P(-500 * Gerak.MasukKubik(t), 0), true); Object.Destroy(g.gameObject); Aktif = false; Suara.Musik(mus); hasil(ok);
        }
        static IEnumerator TungguTik(float d, System.Action f) { float t = 0; do { f(); t += Time.unscaledDeltaTime; yield return null; } while (t < d); }
        static void PitaKecil(Transform g, string s, Color w) { var p = Ui.Grup("pk", g, 150, 132); int l = s.Length * 6 + 24; Ui.Gbr_(Gbr.Miring(l, 16, 6, w, Warna.Tinta, 1), p, 0, 0, 19050); Ui.Tulis(p, s, 14, 5, Warna.Tinta, 19051); Object.Destroy(p.gameObject, 0.8f); }

        // versi kilat buat musuh di peta: satu tebakan, tiga kartu. 1 ketipu, -1 ketauan, 0 batal
        static readonly string[,] cepat = { { "drone", "Kak, tolong tunjukkan antreannya.", "penting" }, { "pendeta", "Kamu kelihatan lelah. Mau brosur?", "sedih" }, { "satpam", "Parkir di sini bayar.", "buru" }, { "gema", "Kompornya... udah mati belum ya...", "akrab" }, { "kipas", "NOMOR BERAPA? JAWAB!", "diam" }, { "toilet", "Nilai dulu sebelum lewat.", "buru" } };
        public static IEnumerator Kilat(string musuhId, System.Action<int> hasil)
        {
            string kata = "Siapa di sana?", benar = "penting"; for (int i = 0; i < cepat.GetLength(0); i++) if (cepat[i, 0] == musuhId) { kata = cepat[i, 1]; benar = cepat[i, 2]; }
            var pil = new List<int> { System.Array.IndexOf(Kartu, benar) }; while (pil.Count < 3) { int q = Random.Range(0, 5); if (!pil.Contains(q)) pil.Add(q); } for (int i = 0; i < 3; i++) { int j = Random.Range(0, 3); var z = pil[i]; pil[i] = pil[j]; pil[j] = z; }
            var o = new List<string>(); foreach (var q in pil) o.Add(namaK[q]); int h = -1; yield return Percakapan.I.Pilih("\"" + kata + "\"", o, x => h = x, 0, true); if (h < 0) { hasil(0); yield break; } bool ok = Kartu[pil[h]] == benar; Suara.Efek(ok ? "galat" : "ketebak"); Layar.I.PitaBiar(ok ? "KETIPU! Shield turun, kelemahan kebuka, Boost +1" : "KETAUAN! Mereka jalan duluan", ok ? Warna.Hijau : Warna.Koral, 1.2f); hasil(ok ? 1 : -1);
        }
    }
}
