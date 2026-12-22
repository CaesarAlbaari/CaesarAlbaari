using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Panel hero, menu perintah, dan layar menang.
    public partial class LayarTarung
    {
        class KartuHero
        {
            public Transform g; public SpriteRenderer panel, hp, hantu, sp, merah; public Teks hpT, spT; public List<SpriteRenderer> gas = new List<SpriteRenderer>(); public float hpTampil = -1, hantuV, spTampil, naik, goyang; public Petarung p; public bool nyala;
        }
        const int PanelW = 116;
        float PanelX(int i) { return 476 - (M.hero.Count - i) * PanelW + 2; }
        int breakN; static readonly Vector2[] Wajik = { new Vector2(6, 0), new Vector2(12, 6), new Vector2(6, 12), new Vector2(0, 6) };

        void BuatUi()
        {
            breakN = 0; ui = Ui.Grup("tarung"); Ui.Gbr_(Gbr.Satu("ui/bawah"), ui, 0, 186, 15500);
            urutG = Ui.Grup("urut", ui, 6, 5); Ui.Gbr_(Gbr.Miring(46, 13, 5, Warna.Krem, Warna.Krem, 0), urutG, 0, 0, 15600); Ui.Tulis(urutG, "GILIRAN", 5, 3, Warna.Tinta, 15601);
            meterG = Ui.Grup("meter", ui, 334, 5); Ui.Gbr_(Gbr.Miring(138, 15, -8, Warna.Tinta, Warna.Krem, 1), meterG, 0, 0, 15600); meterIsi = Ui.Kotak(meterG, 12, 11, 0, 3, Warna.Emas, 15601); meterT = Ui.Tulis(meterG, "METER CHAOS", 14, 2, Warna.Krem, 15602); Ui.Gbr_(Gbr.Miring(23, 24, 2, Warna.Tinta, Warna.Krem, 1), ui, 452, 23, 15600); Ui.Gbr_(Gbr.Satu("ui/gear"), ui, 454, 24, 15601);
            for (int i = 0; i < M.hero.Count; i++)
            {
                var h = M.hero[i]; var k = new KartuHero { p = h, g = Ui.Grup("panel", ui, PanelX(i), 290) }; k.panel = Ui.Gbr_(Gbr.Satu("ui/panel_" + h.id), k.g, 0, 0, 15510); k.merah = Ui.Gbr_(Gbr.Poligon(122, 64, new[] { new Vector2(14, 8), new Vector2(116, 2), new Vector2(108, 54), new Vector2(5, 57) }, Color.white, Color.white, 0), k.g, 0, 0, 15511, new Color(0, 0, 0, 0));
                var n = Ui.Grup("nama", k.g, 52, -4); n.localRotation = Quaternion.Euler(0, 0, 3); int l = h.nama.Length * 6 + 14; Ui.Gbr_(Gbr.Miring(l, 13, 4, Warna.Krem, Warna.Tinta, 1), n, 0, 0, 15514); Ui.Tulis(n, h.nama.ToUpperInvariant(), 8, 3, Warna.Tinta, 15515);
                Ui.Tulis(k.g, "HP", 61, 18, Warna.Abu2, 15514); k.hpT = Ui.Tulis(k.g, "", 74, 12, Warna.Krem, 15515, 2); Ui.Kotak(k.g, 58, 30, 50, 7, Warna.Abu, 15512); Ui.Kotak(k.g, 59, 31, 48, 5, Warna.Tinta, 15512); k.hantu = Ui.Kotak(k.g, 59, 31, 48, 5, Warna.Krem, 15513); k.hp = Ui.Kotak(k.g, 59, 31, 48, 5, Warna.Hijau, 15514);
                Ui.Tulis(k.g, "SP", 57, 40, Warna.Abu2, 15514); k.spT = Ui.Tulis(k.g, "", 71, 40, Warna.Toska, 15515); Ui.Kotak(k.g, 90, 42, 16, 4, Warna.Abu, 15512); k.sp = Ui.Kotak(k.g, 90, 42, 16, 4, Warna.Toska, 15514);
                for (int q = 0; q < 5; q++) k.gas.Add(Ui.Gbr_(Gbr.Poligon(13, 13, Wajik, Color.white, Warna.Tinta, 1), k.g, 46 + q * 12, 50 - q * 0.4f, 15516)); kartu[h] = k;
            }
        }

        void SegarkanPanel(float dt)
        {
            float t = Time.unscaledTime; foreach (var k in kartu.Values)
            {
                var p = k.p; int hp = LHp(p); if (k.hpTampil < 0) { k.hpTampil = k.hantuV = hp; k.spTampil = p.sp; } if (hp < k.hpTampil - 1 && k.goyang <= 0) k.goyang = 0.3f; k.goyang -= dt; k.hpTampil = Mathf.MoveTowards(k.hpTampil, hp, p.maxHp * dt * 3f); k.hantuV = k.goyang > 0 ? k.hantuV : Mathf.MoveTowards(k.hantuV, k.hpTampil, p.maxHp * dt * 0.5f); if (k.hantuV < k.hpTampil) k.hantuV = k.hpTampil; k.spTampil = Mathf.MoveTowards(k.spTampil, p.sp, p.maxSp * dt * 1.4f);
                float r = k.hpTampil / p.maxHp; Ui.Ukur(k.hp, 48 * r, 5); Ui.Ukur(k.hantu, 48 * k.hantuV / p.maxHp, 5); bool gawat = r < 0.35f; k.hp.color = gawat ? Warna.Koral : r < 0.6f ? Warna.Emas : Warna.Hijau; Ui.Ukur(k.sp, 16 * k.spTampil / p.maxSp, 4); k.hpT.Isi(((int)k.hpTampil).ToString(), hp <= 0 ? Warna.Abu : gawat ? Warna.Koral : Warna.Krem); k.spT.Isi(((int)k.spTampil).ToString(), Warna.Toska);
                bool ny = Giliran == p; if (ny != k.nyala) { k.nyala = ny; k.panel.sprite = Gbr.Satu("ui/panel_" + p.id + (ny ? "_on" : "")); } k.merah.color = hp <= 0 ? Warna.A(Warna.Tinta, 0.7f) : gawat ? Warna.A(Warna.Merah, 0.15f + 0.2f * Mathf.PingPong(t * 2.4f, 1)) : new Color(0, 0, 0, 0);
                int pakai = ny ? GasPilih + (GertakPilih ? 1 : 0) : 0; for (int q = 0; q < 5; q++) { bool kepake = q < p.gas && q >= p.gas - pakai; k.gas[q].color = kepake ? Color.Lerp(Warna.Koral, Warna.Krem, Mathf.PingPong(t * 5, 1)) : q < p.gas ? Warna.Emas : Warna.Ungu; Ui.Taruh(k.gas[q], 46 + q * 12, 50 - q * 0.4f - (kepake ? 4 : 0)); }
                k.naik = Mathf.Lerp(k.naik, ny ? 12 : 0, 1 - Mathf.Exp(-dt * 14)); int ix = M.hero.IndexOf(p); float gx = k.goyang > 0 ? Mathf.Sin(t * 70) * 4 * k.goyang / 0.3f : 0; var ke = Ui.P(PanelX(ix) + gx, 206 - k.naik + (ny ? Mathf.Sin(t * 3) : 0)); k.g.localPosition = Mode == "menang" ? k.g.localPosition : Vector3.Lerp(k.g.localPosition, ke, 1 - Mathf.Exp(-dt * 16));
            }
        }

        static readonly int[] simbol = { 0, 2, 1, 3, 1, 0, 2, 3 };
        // menu perintah nempel di samping hero yang lagi jalan
        IEnumerator MenuPerintah(Petarung h, List<string> o, int awal, System.Action<int> hasil)
        {
            Opsi = o; var g = Ui.Grup("menu", ui); int s = Mathf.Clamp(awal, 0, o.Count - 1), lalu = -1; var b = new List<Transform>(); float t = 0; var ph = Suasana.I.KeUi(ak[h].Tengah); float x0 = Mathf.Clamp(ph.x - 146, 60, 330), tinggi = o.Count * 16 + 12, y0 = Mathf.Clamp(ph.y - tinggi / 2 - 4, 44, 200 - tinggi); var kb = Ui.Gbr_(null, g, 6, 25, 16405); var ket = Ui.Tulis(g, "", 20, 30, Warna.Krem, 16410); for (int i = 0; i < o.Count; i++) b.Add(null); yield return null;
            while (true)
            {
                t += Time.unscaledDeltaTime; if (Tombol.Bawah) { s = (s + 1) % o.Count; Suara.Efek("geser"); } if (Tombol.Atas) { s = (s + o.Count - 1) % o.Count; Suara.Efek("geser"); } AturGas(h); bool klik = false; for (int i = 0; i < o.Count; i++) if (Tombol.Di(x0 - 10, y0 + i * 16 + (i > s ? 10 : 0), 130, i == s ? 26 : 16)) { if (s != i) { s = i; Suara.Efek("geser"); } klik = Tombol.Klik; break; }
                Kursor = s; if (s != lalu)
                {
                    lalu = s; for (int i = 0; i < o.Count; i++)
                    {
                        var l0 = b[i] != null ? b[i].localPosition : Ui.P(x0 + 60, y0 + i * 16); if (b[i] != null) Destroy(b[i].gameObject); bool p = i == s; var q = Ui.Grup("o", g); q.localPosition = l0; b[i] = q; int w = o[i].Length * (p ? 12 : 6) + (p ? 40 : 28); int si = simbol[i % 8];
                        if (p) { Ui.Gbr_(Gbr.Poligon(w + 8, 28, new[] { new Vector2(6, 4), new Vector2(w * .55f, 0), new Vector2(w + 8, 5), new Vector2(w, 27), new Vector2(w * .4f, 23), new Vector2(0, 28) }, Warna.Tinta, Warna.Tinta, 0), q, 3, 3, 16400); Ui.Gbr_(Gbr.Poligon(w + 8, 28, new[] { new Vector2(6, 4), new Vector2(w * .55f, 0), new Vector2(w + 8, 5), new Vector2(w, 27), new Vector2(w * .4f, 23), new Vector2(0, 28) }, o[i] == "AMUK MASSA" || o[i] == "OVERDRIVE" ? Warna.H(0xE98A3A) : Warna.Merah, Warna.Krem, 1), q, 0, 0, 16401); Ui.Tulis(q, o[i], 28, 7, Warna.Krem, 16403, 2); }
                        else Ui.Gbr_(Gbr.Miring(w, 14, 5, Warna.Tinta, Warna.Abu, 1), q, 0, 0, 16398); if (!p) Ui.Tulis(q, o[i], 20, 4, Warna.Krem, 16399);
                        var ic = Ui.Gbr_(Gbr.Potong("ui/pola_kartu", si % 2 * 32, si / 2 * 32, 32, 32), q, p ? 2 : 1, p ? 1 : -2, p ? 16403 : 16399, p ? Warna.Emas : i % 2 == 0 ? Warna.Koral : Warna.Abu2); float ks = p ? 0.8f : 0.55f; ic.transform.localScale = new Vector3(ks, ks, 1);
                    }
                    string k = Ket(o[s], h) + (o[s] == "SERANG" || o[s] == "SKILL" ? "  {k}Q E{/} Boost" : ""); kb.sprite = Gbr.Miring(Teks.Panjang(k) + 28, 17, 6, Warna.Tinta, h.dh.warna, 1); ket.Isi(k, Warna.Krem);
                }
                for (int i = 0; i < b.Count; i++) { float m = Mathf.Clamp01((t - i * 0.02f) / 0.14f), lk = -Mathf.Abs(i - s) * 1f; var ke = Ui.P(x0 + (i == s ? -10 : 4) + i * 3 + 70 * (1 - Gerak.KeluarBack(m)), y0 + i * 16 + (i > s ? 10 : 0)); b[i].localPosition = m < 1 ? ke : Vector3.Lerp(b[i].localPosition, ke, 0.5f); b[i].localRotation = Quaternion.Euler(0, 0, i == s ? 2.5f + Mathf.Sin(t * 4) * 0.8f : lk); }
                if ((Tombol.Oke || klik) && t > 0.1f) break; if (Tombol.Menu || Tombol.Klik && Tombol.Di(450, 21, 30, 30)) { Tombol.Habiskan(); g.gameObject.SetActive(false); Mode = "jeda"; yield return MenuUtama.Jeda(); Mode = "menu"; g.gameObject.SetActive(true); Tombol.Habiskan(); } yield return null;
            }
            Mode = ""; Tombol.Habiskan(); Suara.Efek("pilih"); Destroy(g.gameObject); hasil(s);
        }

        // ===== MENANG =====
        static readonly string[] judulMenang = { "KENA TIPU!", "CUAN!", "BUBAR!", "LICIN!" };
        static Transform[] JudulLepas(Transform g, string s, float x, float y, int k, int urut, Color a, Color b, Color c)
        {
            var l = new List<Transform>(); float px = x; int i = 0; foreach (var ch in s) { if (ch == ' ') { px += 5 * k; continue; } l.Add(Teks.Ancaman(g, "" + ch, px, y + (i % 2 == 0 ? 0 : k), urut + i * 2, k, i % 3 == 0 ? a : i % 3 == 1 ? b : c, i % 3 == 0 ? b : c, a, 11 + i * 5)); px += 7 * k + 1; i++; } return l.ToArray();
        }

        IEnumerator Kemenangan(DataTarung d)
        {
            Mode = "menang"; Giliran = null; int e = 0, kr = 0; var semua = new List<string>(); foreach (var g0 in d.gelombang) semua.AddRange(g0.Split(',')); foreach (var id in semua) { var m = AturanGame.I.Musuh(id.Trim()); e += m.exp; kr += m.kredit; } e = Mathf.RoundToInt(e * (1 + 0.12f * (Simpanan.D.level - 1))); int lv0 = Simpanan.D.level, exp0 = Simpanan.D.exp; var lama = new List<Petarung>(); foreach (var h in Simpanan.D.anggota) lama.Add(Simpanan.Hero(h)); bool naik = Simpanan.TambahExp(e); Simpanan.D.kredit += kr; Simpanan.D.menang++;
            float sisa = 0; foreach (var h in M.hero) sisa += (float)h.hp / h.maxHp; sisa /= M.hero.Count; int nilai = (sisa > 0.8f ? 2 : sisa > 0.5f ? 1 : 0) + (M.ronde <= (d.bos ? 8 : 4) ? 2 : M.ronde <= (d.bos ? 12 : 7) ? 1 : 0) + (M.jumlahGalat >= 4 ? 1 : 0); string rank = nilai >= 5 ? "S" : nilai >= 4 ? "A" : nilai >= 2 ? "B" : "C"; string[] ketR = { "KELAS KAKAP", "LICIN BANGET", "LUMAYAN RAPI", "NYARIS KETAUAN" };
            foreach (var h in M.hero) ak[h].paksa = h.Hidup ? 31 : 30; foreach (var l in label.Values) l.g.gameObject.SetActive(false); TutupBalon(); Suara.Musik("menang"); var hs = M.HeroHidup.Count > 0 ? M.HeroHidup[Random.Range(0, M.HeroHidup.Count)] : M.hero[0]; Color w = hs.dh.warna, wg = new Color(w.r * 0.5f, w.g * 0.4f, w.b * 0.5f);
            // kamera nyamperin yang menang bentar, terus layar kebelah
            Suasana.I.Arahkan(ak[hs].transform.position + new Vector3(0, 2.2f, 0), 6f); Suasana.I.Bingkai(22f, 12f); foreach (var k in kartu.Values) StartCoroutine(TurunPanel(k.g)); yield return Gerak.Tunggu(0.75f, true); ui.gameObject.SetActive(false);
            var g = Ui.Grup("menang"); var latar = Ui.Grup("latar", g); Ui.Kotak(latar, 0, 0, 480, 270, w, 20000); var sinar = Ui.Gbr_(Gbr.Satu("ui/pola_sinar"), latar, -50, -30, 20001, Warna.A(Warna.Krem, 0.55f)); sinar.transform.localScale = new Vector3(1.25f, 1.25f, 1); var kartuP = Ui.Pola("kartu", latar, -64, -64, 640, 420, Warna.A(wg, 0.35f), 20002); Ui.Gbr_(Gbr.Satu("ui/pola_titik"), latar, 0, 0, 20003, wg);
            Ui.Gbr_(Gbr.Poligon(480, 270, new[] { new Vector2(0, 0), new Vector2(150, 0), new Vector2(236, 270), new Vector2(0, 270) }, Warna.Tinta, Warna.Tinta, 0), latar, 0, 0, 20004); Ui.Gbr_(Gbr.Poligon(480, 270, new[] { new Vector2(152, 0), new Vector2(162, 0), new Vector2(256, 270), new Vector2(238, 270) }, Warna.Krem, Warna.Krem, 0), latar, 0, 0, 20005); var garis = Ui.Pola("garis", latar, -64, 0, 200, 270, Warna.A(Warna.Ungu, 0.6f), 20004); garis.sortingOrder = 20004;
            Suara.Efek("cutin"); Layar.I.Kilat(Warna.Krem, 1f); latar.localPosition = Ui.P(520, 0); yield return Gerak.Jalan(0.16f, t => latar.localPosition = Ui.P(520 * (1 - Gerak.KeluarKubik(t)), 0), true);
            // potret
            var pot = Ui.Grup("pot", g, 520, -6); const float ps = 1.72f; var s1 = Ui.Gbr_(Gbr.Siluet("ui/potret_" + hs.id, 144, 0), pot, 9, 7, 20010, Warna.Tinta); var s2 = Ui.Gbr_(Gbr.Siluet("ui/potret_" + hs.id, 144, 0), pot, -4, -3, 20011, Warna.Krem); var s3 = Ui.Gbr_(Gbr.Satu("ui/potret_" + hs.id), pot, 0, 0, 20012); s1.transform.localScale = s2.transform.localScale = s3.transform.localScale = new Vector3(ps, ps, 1);
            // bon
            var bon = Ui.Grup("bon", g, 18, -230); bon.localRotation = Quaternion.Euler(0, 0, 3); Ui.Gbr_(Gbr.Satu("ui/bon"), bon, 5, 6, 20020, new Color(0, 0, 0, 0.5f)); Ui.Gbr_(Gbr.Satu("ui/bon"), bon, 0, 0, 20021); Teks.Ancaman(bon, "BON TIPU", 24, 8, 20024, 2, Warna.Merah, Warna.Tinta, Warna.Emas); Ui.Tulis(bon, "--------------------", 18, 32, Warna.Abu, 20024); var baris = new List<Teks>(); for (int i = 0; i < 5; i++) baris.Add(Ui.Tulis(bon, "", 18, 44 + i * 13, Warna.Tinta, 20024)); Ui.Tulis(bon, "--------------------", 18, 110, Warna.Abu, 20024); string[] nm = { "EXP", "Kredit", "Ronde", "Salah tebak", "BREAK" }; int[] nl = { e, kr, M.ronde, M.jumlahGalat, breakN };
            StartCoroutine(Gerak.Jalan(0.3f, t => { if (pot != null) pot.localPosition = Ui.P(520 - 276 * Gerak.KeluarBack(t), -6); }, true)); int lk = -1; yield return Gerak.Jalan(0.5f, t => { int k = (int)(t * 9); if (k != lk) { lk = k; Suara.Efek("klik", 1.5f, 0.5f); } if (bon != null) bon.localPosition = Ui.P(18, -230 + 236 * k / 9f); }, true); if (bon != null) bon.localPosition = Ui.P(18, 6);
            // judul lepas satu-satu
            string jd = d.bos ? "TUMBANG!" : judulMenang[Random.Range(0, judulMenang.Length)]; int uk = jd.Length > 7 ? 4 : 5; float lj = 0; foreach (var ch in jd) lj += ch == ' ' ? 5 * uk : 7 * uk + 1; var hur = JudulLepas(g, jd, Mathf.Max(158, 466 - lj), uk == 4 ? 178 : 168, uk, 20040, Warna.Krem, Warna.Merah, Warna.Emas); foreach (var h in hur) h.gameObject.SetActive(false);
            var kata = Ui.Grup("kata", g, 176, 12); string kt = Teks.Bungkus(Simpanan.Saring(hs.dh.menang), 20); int kw = Teks.Panjang(kt) + 18, kh = kt.Split('\n').Length * 11 + 12; Ui.Gbr_(Gbr.Poligon(kw + 10, kh + 2, new[] { new Vector2(2, 2), new Vector2(kw, 0), new Vector2(kw - 1, kh * .5f), new Vector2(kw + 10, kh * .8f), new Vector2(kw - 3, kh * .8f), new Vector2(kw - 3, kh), new Vector2(0, kh - 2) }, Warna.Krem, Warna.Tinta, 1), kata, 0, 0, 20050); Ui.Tulis(kata, kt, 9, 7, Warna.Tinta, 20051); kata.gameObject.SetActive(false);
            // bar level
            var lv = Ui.Grup("lv", g, 0, 60); Ui.Gbr_(Gbr.Poligon(480, 48, new[] { new Vector2(0, 16), new Vector2(480, 0), new Vector2(480, 48), new Vector2(0, 48) }, Warna.Tinta, Warna.Tinta, 0), lv, 0, 222, 20060); Ui.Gbr_(Gbr.Poligon(480, 20, new[] { new Vector2(0, 16), new Vector2(480, 0), new Vector2(480, 3), new Vector2(0, 19) }, Warna.Emas, Warna.Emas, 0), lv, 0, 220, 20061); var lt = Ui.Tulis(lv, "LV " + lv0, 14, 246, Warna.Emas, 20062, 2); Ui.Gbr_(Gbr.Miring(300, 12, 5, Warna.Ungu, Warna.Krem, 1), lv, 74, 248, 20062); var isi = Ui.Kotak(lv, 80, 251, 0, 6, w, 20063); var et = Ui.Tulis(lv, "", 384, 250, Warna.Krem, 20062); int butuh0 = AturanGame.I.expPerLevel * lv0;
            float w8 = 0, ganti = 0; int keluarH = 0; bool capUdah = false, selesai = false; int lvT = lv0; float expT = exp0, sisaE = e; Transform cap = null; Teks[] st = null; bool cepat = false;
            while (true)
            {
                float dt = Time.unscaledDeltaTime * (cepat ? 4 : 1); w8 += dt; ganti += Time.unscaledDeltaTime; if (ganti > 0.11f) { ganti = 0; sinar.flipX = !sinar.flipX; Ui.Taruh(sinar, -50 + Random.Range(-3, 4), -30 + Random.Range(-2, 3)); } float jl = Time.unscaledTime; Ui.Taruh(kartuP, -64 + jl * 14 % 64, -64 + jl * 14 % 64); s3.transform.localPosition = Ui.P(0, Mathf.Sin(jl * 2.2f) * 1.6f);
                for (int i = 0; i < 5; i++) { float m = Mathf.Clamp01((w8 - i * 0.12f) / 0.35f); if (m > 0) baris[i].Isi(nm[i].PadRight(12) + ((i < 2 ? "+" : "") + (int)(nl[i] * m)).PadLeft(8), i < 2 ? Warna.Merah : Warna.Tinta); }
                if (keluarH < hur.Length && w8 > 0.25f + keluarH * 0.055f) { var h = hur[keluarH++]; h.gameObject.SetActive(true); StartCoroutine(Jatuh(h)); Suara.Efek("tok", 0.9f + keluarH * 0.05f, 0.7f); } if (!kata.gameObject.activeSelf && w8 > 0.9f) { kata.gameObject.SetActive(true); Suara.Efek("bicara", 1.1f); }
                if (!capUdah && w8 > 0.95f) { capUdah = true; cap = Ui.Grup("cap", bon, 72, 186); StartCoroutine(Cap(cap, rank, ketR[rank == "S" ? 0 : rank == "A" ? 1 : rank == "B" ? 2 : 3])); }
                lv.localPosition = Ui.P(0, 60 * (1 - Gerak.KeluarKubik((w8 - 0.4f) / 0.25f)));
                if (w8 > 0.9f && sisaE > 0) { float n = Mathf.Min(sisaE, Mathf.Max(12, e) * dt / 0.9f); sisaE -= n; expT += n; float bt = AturanGame.I.expPerLevel * lvT; if (expT >= bt - 0.01f && lvT < Simpanan.D.level) { expT -= bt; lvT++; Suara.Efek("naik_level"); Layar.I.Kilat(Warna.Kuning, 0.5f); lt.Isi("LV " + lvT, Warna.Kuning); if (st == null) st = TabelNaik(g, lama); } }
                float but = AturanGame.I.expPerLevel * lvT; Ui.Ukur(isi, 288 * Mathf.Clamp01(expT / but), 6); et.Isi((int)(expT + 0.01f) + "/" + (int)but + " EXP", Warna.Krem); if (sisaE <= 0 && w8 > 1.5f) selesai = true;
                if ((Tombol.Oke || Tombol.Klik || Tombol.Batal) && w8 > 0.3f) { Tombol.Habiskan(); if (selesai) break; cepat = true; } if (selesai && w8 > (naik ? 14 : 9)) break; yield return null;
            }
            Tombol.Habiskan(); Suara.Efek("pilih"); if (naik) foreach (var id in Simpanan.D.anggota) { int ix = System.Array.IndexOf(Simpanan.Urut, id); Simpanan.D.hp[ix] = Simpanan.D.sp[ix] = -1; }
            Suara.Efek("ayun"); yield return Gerak.Jalan(0.16f, t => g.localPosition = Ui.P(-520 * Gerak.MasukKubik(t), 0), true); Destroy(g.gameObject);
        }
        IEnumerator TurunPanel(Transform p) { var a = p.localPosition; yield return Gerak.Jalan(0.25f, t => { if (p != null) p.localPosition = a + new Vector3(0, -90f / Gbr.PPU * Gerak.MasukKubik(t), 0); }, true); }
        IEnumerator Jatuh(Transform h) { yield return Gerak.Jalan(0.12f, t => { if (h == null) return; float s = 1 + 1.6f * (1 - t); h.localScale = new Vector3(s, s, 1); }, true); if (h != null) h.localScale = Vector3.one; }
        IEnumerator Cap(Transform c, string rank, string ket)
        {
            var a = Ui.Gbr_(Gbr.Satu("ui/cap_lunas"), c, -54, -21, 20030); Ui.Tulis(c, rank, 30, -66, rank == "S" ? Warna.Merah : rank == "A" ? Warna.H(0xB25A2C) : Warna.Ungu, 20031, 5); Ui.Tulis(c, "NILAI", -52, -60, Warna.Tinta, 20031); Ui.Tulis(c, ket.Replace(' ', '\n'), -52, -48, Warna.Merah, 20031); c.localRotation = Quaternion.Euler(0, 0, 3);
            Ui.Taruh(a, -54, -21); yield return Gerak.Jalan(0.11f, t => { if (c == null) return; float s = 1 + 1.5f * (1 - t); c.localScale = new Vector3(s, s, 1); }, true); if (c != null) c.localScale = Vector3.one; Suara.Efek("pukul_keras"); Suasana.I.Goyang(1.5f); Layar.I.Kilat(Warna.Merah, 0.25f);
        }
        // yang nambah pas naik level, per orang
        Teks[] TabelNaik(Transform g, List<Petarung> lama)
        {
            var l = new List<Teks>(); var q = Ui.Grup("naik", g, 184, 56); Teks.Ancaman(q, "NAIK LEVEL", 0, -10, 20076, 2, Warna.Emas, Warna.Krem, Warna.Merah); for (int i = 0; i < lama.Count; i++) { var a = lama[i]; var b = Simpanan.Hero(a.id); float y = 14 + i * 21; Ui.Gbr_(Gbr.Miring(132, 18, 6, Warna.Tinta, a.dh.warna, 1), q, i * 4, y, 20070); l.Add(Ui.Tulis(q, "{k}" + a.nama.PadRight(6) + "{/}HP+" + (b.maxHp - a.maxHp) + " ATK+" + (b.atk - a.atk), 12 + i * 4, y + 6, Warna.Krem, 20071)); }
            StartCoroutine(Gerak.Jalan(0.22f, t => { if (q != null) q.localPosition = Ui.P(184 + 300 * (1 - Gerak.KeluarBack(t)), 56); }, true)); return l.ToArray();
        }
    }
}
