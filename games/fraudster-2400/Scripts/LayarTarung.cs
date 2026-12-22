using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Tampilan pertarungan: langsung di tempat, kamera turun dan maju. Logikanya di MesinTarung.
    public partial class LayarTarung : MonoBehaviour
    {
        public static int Lembek; static string idKalah; public static LayarTarung I; public MesinTarung M; public bool Aktif; public string Mode = ""; public int Kursor; public List<string> Opsi; public Petarung Bidik; public List<DataJurus> DaftarSkill; public Petarung Giliran; public List<Kat> Tebakan; public int GasPilih; public bool GertakPilih;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; Lembek = 0; idKalah = null; }
        void Awake() { I = this; }

        readonly Dictionary<Petarung, Aktor> ak = new Dictionary<Petarung, Aktor>(); readonly Dictionary<Petarung, Vector3> rumah = new Dictionary<Petarung, Vector3>(); readonly Dictionary<Petarung, KartuHero> kartu = new Dictionary<Petarung, KartuHero>(); readonly Dictionary<Petarung, int> lihatHp = new Dictionary<Petarung, int>(), lihatShield = new Dictionary<Petarung, int>(); int LHp(Petarung p) { int v; return lihatHp.TryGetValue(p, out v) ? v : p.hp; } int LSh(Petarung p) { int v; return lihatShield.TryGetValue(p, out v) ? v : p.tameng; }
        void Kunci() { foreach (var p in ak.Keys) { lihatHp[p] = p.hp; lihatShield[p] = p.tameng; } }
        readonly Dictionary<Petarung, LabelMusuh> label = new Dictionary<Petarung, LabelMusuh>();
        Transform ui, urutG, meterG, balon; readonly List<Transform> urutIsi = new List<Transform>(); SpriteRenderer meterIsi; Teks meterT; Vector3 pusat; Transform panggung; Light lampuPukul; float lampuSisa; int galatAwal, tipKe; string labelLalu = "";
        class LabelMusuh { public Transform g; public SpriteRenderer hp, hpBg, shield; public Teks sh, nama; public List<SpriteRenderer> tBg = new List<SpriteRenderer>(); public List<Teks> tT = new List<Teks>(); public Petarung p; public float hpTampil = 1; public Transform siap; }
        static readonly Vector3[] posH = { new Vector3(5.6f, 0, -2.2f), new Vector3(8.4f, 0, 0.4f), new Vector3(11.4f, 0, -1.6f), new Vector3(13.6f, 0, 1.2f) };

        // ===== alur utama =====
        public IEnumerator Mulai(string id, System.Action<bool> hasil, int tipu = 0, GameObject dariPeta = null)
        {
            var at = AturanGame.I; var data = at.Tarung(id); if (data == null) { Debug.LogWarning("Tarung gak ada: " + id); hasil(true); yield break; } Aktif = true; bool luar = !Naskah.Jalan_; Naskah.Jalan_ = true; string musikLama = Suara.MusikSekarang; float laju0 = Time.timeScale;
            Suara.Efek("tabrak"); Suara.Musik(data.musik); Jelajah.I.HudTampil(false); Layar.I.Kilat(Warna.Krem, 0.9f); Suasana.I.Kejut(1f);
            // arena di sekitar pemain
            float a, b; Kapal.I.Batas(Jelajah.I.Lantai, Jelajah.I.Pos.x, out a, out b); pusat = new Vector3(Mathf.Clamp(Jelajah.I.Pos.x, a + 17f, b - 17f), Jelajah.I.DekKini.Y, 11.5f); if (b - a < 34f) pusat.x = (a + b) / 2; Kapal.I.Bersihkan(pusat, 19f, 4.6f); Jelajah.I.Pemain.gameObject.SetActive(false); Naskah.I.Umpet(true); panggung = new GameObject("panggung").transform; panggung.SetParent(transform, false);
            tipKe = 0; M = new MesinTarung(at, Random.Range(1, 999999)) { data = data }; foreach (var h in Simpanan.D.anggota) M.hero.Add(Simpanan.Hero(h)); foreach (var h in M.hero) if (h.hp <= 0) h.hp = 1; M.Sesuaikan(Simpanan.D.level); if (idKalah != id) { idKalah = id; Lembek = 0; } M.Lembek(Lembek); M.resonansiAda = Simpanan.Ada("overdrive"); M.PasangGelombang(0); M.Tipuan(tipu);
            Suasana.I.Mode(true); Suasana.I.Arahkan(pusat + new Vector3(1f, 1.4f, 0), 5f); BuatUi(); PasangHero(); PasangMusuh(); Kunci(); galatAwal = Simpanan.D.galat;
            yield return Gerak.Tunggu(0.25f); if (data.bos) yield return KartuBuronan(data); else yield return Gerak.Tunggu(0.35f); { var hs = M.hero[Random.Range(0, M.hero.Count)]; yield return Omong(hs, hs.dh.mulai, 1.1f); }
            if (tipu < 0) { var kk = new List<Kejadian>(); foreach (var m in M.MusuhHidup) kk.AddRange(M.AksiMusuh(m)); yield return Mainkan(kk); }
            bool menang = false;
            while (true)
            {
                Time.timeScale = Simpanan.LajuTarung; yield return Mainkan(M.MulaiRonde());
                while (!M.Menang && !M.Kalah)
                {
                    SegarkanUrutan(); var p = M.Berikutnya(); if (p == null) break; Giliran = p; SegarkanUrutan();
                    if (p.hero && p.ngantuk > 0) { yield return Mainkan(M.LewatTidur(p)); continue; }
                    if (p.hero) yield return GiliranHero(p); else { yield return Gerak.Tunggu(0.18f); yield return Mainkan(M.AksiMusuh(p)); }
                    yield return Gerak.Tunggu(0.12f);
                }
                if (!M.Menang && !M.Kalah) yield return Mainkan(M.AkhirRonde());
                if (M.Kalah) break;
                if (M.Menang) { if (M.gelombang + 1 < data.gelombang.Length) { yield return Gelombang(M.gelombang + 1); continue; } menang = true; break; }
            }
            if (menang) Lembek = 0; Giliran = null; Simpanan.D.galat += M.jumlahGalat;
            if (menang) { foreach (var h in M.hero) { if (h.hp <= 0) h.hp = Mathf.RoundToInt(h.maxHp * 0.2f); h.hp = Mathf.Min(h.maxHp, h.hp + Mathf.RoundToInt(h.maxHp * 0.25f)); h.sp = Mathf.Min(h.maxSp, h.sp + Mathf.RoundToInt(h.maxSp * 0.3f)); Simpanan.CatatHero(h); } if (dariPeta != null) dariPeta.SetActive(false); yield return Kemenangan(data); }
            else { Suara.Musik(""); Suara.Efek("kalah"); Suasana.I.Abu(-90); yield return Gerak.Tunggu(1f, true); Suasana.I.Abu(0); }
            Time.timeScale = 1f; yield return Layar.I.Tutup(0.4f); Bongkar(); Suasana.I.Mode(false); Jelajah.I.Pemain.gameObject.SetActive(true); Naskah.I.Umpet(false); Kapal.I.Balikin(); Jelajah.I.Pindah(Jelajah.I.DekKini.id, Jelajah.I.Pos.x - Jelajah.I.DekKini.x, Jelajah.I.Pos.z); if (luar) Naskah.Jalan_ = false; Suara.Musik(menang ? musikLama : ""); Aktif = false; hasil(menang); yield return Layar.I.Buka(0.4f); Jelajah.I.HudTampil(!Naskah.Jalan_);
        }

        void Bongkar() { foreach (var x in ak.Values) if (x != null) Destroy(x.gameObject); ak.Clear(); lihatHp.Clear(); lihatShield.Clear(); rumah.Clear(); kartu.Clear(); label.Clear(); if (ui != null) Destroy(ui.gameObject); if (panggung != null) Destroy(panggung.gameObject); urutIsi.Clear(); balon = null; Mode = ""; }

        void PasangHero()
        {
            int i = 0; foreach (var h in M.hero) { var p = pusat + posH[M.hero.Count == 1 ? 1 : i]; var k = Aktor.Buat("tokoh/" + h.aset, panggung, p); k.tarung = true; k.arah = 's'; k.balik = true; ak[h] = k; rumah[h] = p; i++; StartCoroutine(Masuk(k, p, 8f)); }
        }
        void PasangMusuh()
        {
            foreach (var l in label.Values) Destroy(l.g.gameObject); label.Clear(); int n = M.musuh.Count;
            for (int i = 0; i < n; i++)
            {
                var m = M.musuh[i]; Vector3 d = n == 1 ? new Vector3(m.dm.aksi > 1 ? -8f : -7f, 0, 0.4f) : n == 2 ? new Vector3(i == 0 ? -5.6f : -10f, 0, i == 0 ? 1.4f : -1.4f) : new Vector3(-4.6f - i * 3.6f, 0, i == 1 ? 2.2f : -1.2f + i * 0.5f); var p = pusat + d; var k = Aktor.Buat("musuh/" + m.aset, panggung, p); k.balik = false; ak[m] = k; rumah[m] = p; StartCoroutine(Masuk(k, p, -9f));
                var l = new LabelMusuh { p = m, g = Ui.Grup("label", ui) }; l.hpBg = Ui.Kotak(l.g, -1, 0, 44, 5, Warna.Tinta, 16000); l.hp = Ui.Kotak(l.g, 0, 1, 42, 3, Warna.Koral, 16001); l.shield = Ui.Gbr_(Gbr.Poligon(15, 17, new[] { new Vector2(0, 0), new Vector2(15, 0), new Vector2(15, 10), new Vector2(7.5f, 17), new Vector2(0, 10) }, Color.white, Warna.Tinta, 1), l.g, -19, -5, 16002, Warna.Biru); l.sh = Ui.Tulis(l.g, "", -14, -2, Warna.Krem, 16003);
                for (int q = 0; q < m.lemah.Length; q++) { l.tBg.Add(Ui.Gbr_(Gbr.Poligon(11, 11, new[] { new Vector2(0, 0), new Vector2(11, 0), new Vector2(11, 11), new Vector2(0, 11) }, Color.white, Warna.Tinta, 1), l.g, q * 13, 7, 16002)); l.tT.Add(Ui.Tulis(l.g, "?", 3 + q * 13, 9, Warna.Krem, 16003)); }
                l.nama = Ui.Tulis(l.g, m.nama, 0, 0, Warna.Krem, 16003); l.nama.gameObject.SetActive(false); label[m] = l;
            }
        }
        IEnumerator Masuk(Aktor k, Vector3 p, float dx) { yield return Gerak.Jalan(0.4f, t => { if (k != null) k.transform.position = p + new Vector3(dx * (1 - Gerak.KeluarKubik(t)), 0, 0); }); }

        IEnumerator Gelombang(int g)
        {
            M.PulihAntarGelombang(); foreach (var h in M.hero) { if (ak[h].paksa == 30) ak[h].paksa = -1; } yield return Layar.I.Pita("BELUM KELAR. ADA YANG DATENG.", Warna.Koral, 0.8f); foreach (var m in new List<Petarung>(ak.Keys)) if (!m.hero) { Destroy(ak[m].gameObject); ak.Remove(m); }
            M.PasangGelombang(g); PasangMusuh(); Kunci(); Suara.Efek("tabrak"); Suasana.I.Goyang(2f); yield return Gerak.Tunggu(0.5f); if (M.data.bos) yield return KartuBuronan(M.data);
        }

        IEnumerator KartuBuronan(DataTarung d)
        {
            var m = M.musuh.Find(x => x.dm.aksi > 1); if (m == null) yield break; Suara.Efek("bab"); var g = Ui.Grup("buron"); Ui.Kotak(g, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0.6f), 23000); var k = Ui.Grup("kartu", g, 168, -240); k.localRotation = Quaternion.Euler(0, 0, 5); Ui.Kotak(k, 0, 0, 144, 184, Warna.H(0xFFD3A8), 23001); Ui.Kotak(k, 6, 6, 132, 172, Warna.H(0xE8A87C), 23002);
            Teks.Ancaman(k, "BURON", 26, 10, 23005, 2, Warna.Tinta, Warna.Merah, Warna.Krem); int w, h; var sp = Gbr.Orang("musuh/" + m.aset, false, out w, out h); float s = Mathf.Min(96f / w, 78f / h); Ui.Kotak(k, 18, 36, 108, 84, Warna.H(0x8A4B3C), 23003); Ui.Gbr_(sp, k, 72 - w * s / 2, 118 - h * s, 23004).transform.localScale = new Vector3(s, s, 1); Ui.Tulis(k, m.nama.ToUpperInvariant(), 72 - m.nama.Length * 3, 126, Warna.Tinta, 23005); var t = Teks.Bungkus("Dosa: " + d.kejahatan, 20); Ui.Tulis(k, t, 12, 140, Warna.Marun, 23005);
            yield return Gerak.Jalan(0.25f, x => { k.localPosition = Ui.P(168, Mathf.Lerp(-240, 40, Gerak.KeluarBack(x))); }, true); Suara.Efek("tok"); float w8 = 0; while (w8 < 2f && !((Tombol.Oke || Tombol.Klik) && w8 > 0.4f)) { w8 += Time.unscaledDeltaTime; yield return null; } Tombol.Habiskan(); yield return Gerak.Jalan(0.16f, x => { g.localPosition = Ui.P(-500 * Gerak.MasukKubik(x), 0); }, true); Destroy(g.gameObject);
        }

        // ===== UI =====
        void Update()
        {
            if (!Aktif || ui == null) return; float dt = Time.unscaledDeltaTime;
            SegarkanPanel(dt);
            foreach (var l in label.Values)
            {
                bool h = LHp(l.p) > 0 && ak.ContainsKey(l.p) && ak[l.p] != null; if (l.g.gameObject.activeSelf != h) l.g.gameObject.SetActive(h); if (!h) continue; var q = Suasana.I.KeUi(ak[l.p].transform.position); l.g.localPosition = Ui.P(Mathf.Round(q.x - 18), Mathf.Round(Mathf.Min(q.y + 5, 176))); l.hpTampil = Mathf.MoveTowards(l.hpTampil, (float)LHp(l.p) / l.p.maxHp, dt * 1.6f); Ui.Ukur(l.hp, 42 * l.hpTampil, 3); bool jb = M.LagiJebol(l.p) && LSh(l.p) <= 0; l.shield.color = jb ? Warna.Koral : Warna.Biru; string t = jb ? "!" : LSh(l.p).ToString(); l.sh.Isi(t, Warna.Krem);
                for (int i = 0; i < l.tT.Count; i++) { l.tBg[i].color = l.p.ketauan[i] ? Warna.TipeW(l.p.lemah[i]) : Warna.Abu; l.tT[i].Isi(l.p.ketauan[i] ? HurufTipe(l.p.lemah[i]) : "?", l.p.ketauan[i] ? Warna.Tinta : Warna.Krem); }
            }
            Ui.Ukur(meterIsi, 118 * M.meter / 100f, 3); meterIsi.color = M.meter >= 100 ? Color.Lerp(Warna.Kuning, Warna.Koral, Mathf.PingPong(Time.unscaledTime * 4, 1)) : Warna.Emas; meterT.Isi(M.meter >= 100 ? "{k}{!}SIAP NGAMUK!{/}" : "METER CHAOS " + M.meter, Warna.Krem);
            if (balon != null && Giliran != null && ak.ContainsKey(Giliran)) { var q = Suasana.I.KeUi(ak[Giliran].Kepala); balon.localPosition = Ui.P(Mathf.Round(Mathf.Clamp(q.x - 50, 4, 370)), Mathf.Round(Mathf.Max(26, q.y - 32 + Mathf.Sin(Time.unscaledTime * 3) * 1.2f))); }
            if (lampuSisa > 0) { lampuSisa -= Time.deltaTime; if (lampuPukul != null) { lampuPukul.intensity = 30f * Mathf.Clamp01(lampuSisa / 0.25f); if (lampuSisa <= 0) lampuPukul.enabled = false; } }
        }
        public static string HurufTipe(Tipe t) { return t == Tipe.Tebas ? "T" : t == Tipe.Setrum ? "S" : t == Tipe.Hantam ? "H" : t == Tipe.Tembak ? "P" : "C"; }
        public static string NamaTipe(Tipe t) { return t == Tipe.Tebas ? "Tebas" : t == Tipe.Setrum ? "Setrum" : t == Tipe.Hantam ? "Hantam" : t == Tipe.Tembak ? "Peluru" : "Cahaya"; }

        void SegarkanUrutan()
        {
            foreach (var t in urutIsi) Destroy(t.gameObject); urutIsi.Clear(); var l = new List<Petarung>(); if (Giliran != null && Giliran.Hidup) l.Add(Giliran); l.AddRange(M.urutan); int kini = l.Count; foreach (var p in M.urutanDepan) l.Add(p); float x = 54;
            for (int i = 0; i < l.Count && x < 312; i++)
            {
                if (i == kini) { var s = Ui.Grup("s", urutG, x + 2, 0); Ui.Tulis(s, ">", 0, 6, Warna.Emas, 15601); urutIsi.Add(s); x += 10; } var p = l[i]; if (!p.Hidup) continue; var g = Ui.Grup("u", urutG, x, i == 0 ? 0 : 2); bool besar = i == 0; int u = besar ? 22 : 17; Color w = p.hero ? (Color)p.dh.warna : Warna.Lila; Ui.Gbr_(Gbr.Miring(u, u, 3, i < kini ? w : Warna.A(w, 1) * 0.55f + new Color(0, 0, 0, 0.45f), Warna.Tinta, 1), g, 0, 0, 15600);
                Sprite m; if (p.hero) m = Gbr.Potong("tokoh/" + p.aset, 28, 12, 24, 22); else { var tx = Gbr.Tex("musuh/" + p.aset); int w0 = tx.width / 2; m = Gbr.Potong("musuh/" + p.aset, w0 / 2 - 12, w0 > 60 ? 14 : 8, 24, 22); } var r = Ui.Gbr_(m, g, 3, 1, 15601); float k = (u - 3) / 24f; r.transform.localScale = new Vector3(k, k, 1); urutIsi.Add(g); x += u + 4;
            }
        }

        // ===== giliran hero =====
        IEnumerator GiliranHero(Petarung h)
        {
            Tebakan = M.Tebak(h); GasPilih = 0; GertakPilih = false; Suara.Efek("giliran"); StartCoroutine(Maju(h)); BalonTebak(); int s = 0; if (M.data.id == "latihan") { yield return Panduan.Tip(tipKe++); if (tipKe == 1) yield return Panduan.Tip(tipKe++); }
            while (true)
            {
                // menu perintah
                var o = new List<string> { "SERANG", "SKILL", "BERTAHAN", "ITEM", "GERTAK" }; if (M.meter >= 100) o.Add("AMUK MASSA"); if (M.resonansiAda && !M.resonansiDipakai) o.Add("OVERDRIVE"); bool rex = Simpanan.Ada("rex_teman"), luc = Simpanan.Ada("lucien_teman"); if (!M.panggilanDipakai && (rex || luc)) o.Add("PANGGIL");
                Mode = "menu"; int pil = -1; yield return MenuPerintah(h, o, s, x => pil = x); s = pil; string c = o[pil];
                if (c == "GERTAK") { if (h.gas - GasPilih < 1 && !GertakPilih) { Suara.Efek("batal"); Layar.I.PitaBiar("Boost-nya abis. Gertak butuh 1.", Warna.Koral, 0.7f); } else { GertakPilih = !GertakPilih; Suara.Efek("pilih"); BalonTebak(); } continue; }
                if (c == "AMUK MASSA") { TutupBalon(); yield return Mainkan(M.Amuk()); if (M.Menang) yield break; BalonTebak(); s = 0; continue; }
                if (c == "OVERDRIVE") { TutupBalon(); yield return Mainkan(M.NyalainArmor()); Tebakan = M.Tebak(h); BalonTebak(); s = 0; continue; }
                if (c == "PANGGIL") { string siapa = rex ? "rex" : "lucien"; if (rex && luc) { int z = 0; yield return Percakapan.I.Pilih("Panggil siapa?", new List<string> { "Rex: Meter Chaos +30", "Lucien: semua Boost +1" }, x => z = x, 0, true); if (z < 0) continue; siapa = z == 0 ? "rex" : "lucien"; } TutupBalon(); yield return Mainkan(M.Panggil(siapa)); BalonTebak(); s = 0; continue; }
                var p = new Perintah { gertak = GertakPilih };
                if (c == "SERANG") { p.kat = Kat.Serang; p.gas = GasPilih; Petarung t = null; yield return PilihMusuh(h, p, x => t = x); if (t == null) continue; p.target = t; }
                else if (c == "SKILL")
                {
                    if (M.dilarang == Kat.Jurus) { Suara.Efek("batal"); yield return Layar.I.Pita("Pasal 7: SKILL lagi dilarang.", Warna.Koral, 0.7f); continue; }
                    DataJurus j = null; yield return PilihSkill(h, x => j = x); if (j == null) continue; p.kat = Kat.Jurus; p.jurus = j; p.gas = BolehGas(j) ? GasPilih : 0;
                    if (j.sasaran == Sasaran.Satu) { Petarung t = null; yield return PilihMusuh(h, p, x => t = x); if (t == null) continue; p.target = t; } else if (j.sasaran == Sasaran.Teman) { Petarung t = null; yield return PilihTeman(x => t = x, false); if (t == null) continue; p.target = t; } else p.target = h;
                }
                else if (c == "BERTAHAN") { if (M.dilarang == Kat.Bertahan) { Suara.Efek("batal"); yield return Layar.I.Pita("Pasal 7: BERTAHAN lagi dilarang.", Warna.Koral, 0.7f); continue; } p.kat = Kat.Bertahan; }
                else { DataBarang b = null; yield return PilihBarang(x => b = x); if (b == null) continue; Petarung t = null; yield return PilihTeman(x => t = x, b.efek == "bangun"); if (t == null) continue; p.kat = Kat.Barang; p.barang = b; p.target = t; p.gertak = false; Simpanan.Beri(b.id, -1); }
                if (p.kat == Kat.Barang || p.kat == Kat.Bertahan) p.gas = 0; if (p.gertak && h.gas - p.gas - (p.jurus != null ? p.jurus.gas : 0) < 1) p.gertak = false;
                TutupBalon(); Mode = ""; GasPilih = 0; GertakPilih = false; yield return Mainkan(M.AksiHero(h, p, Tebakan)); if (h.Hidup) yield return Mundur(h); yield break;
            }
        }
        public static bool BolehGas(DataJurus j) { return !j.pamungkas && (j.serangan || j.id == "minum"); }
        IEnumerator Maju(Petarung h) { var k = ak[h]; var a = rumah[h]; yield return Gerak.Jalan(0.16f, t => { if (k != null) k.transform.position = a + new Vector3(-1.5f * Gerak.KeluarKubik(t), 0, -0.2f * t); }); }
        IEnumerator Mundur(Petarung h) { var k = ak[h]; var a = k.transform.position; var b = rumah[h]; yield return Gerak.Jalan(0.14f, t => { if (k != null) k.transform.position = Vector3.Lerp(a, b, t); }); }

        void TutupBalon() { if (balon != null) Destroy(balon.gameObject); balon = null; }
        static string NamaKat(Kat k) { return k == Kat.Serang ? "SERANG" : k == Kat.Jurus ? "SKILL" : "BERTAHAN"; }
        void BalonTebak()
        {
            TutupBalon(); if (Giliran == null) return; var l = new List<string>(); foreach (var k in Tebakan) l.Add(NamaKat(k)); string s = GertakPilih ? "GERTAK NYALA" : string.Join(" / ", l.ToArray()); balon = Ui.Grup("balon", ui, 0, 0); int w = Mathf.Max(96, s.Length * 6 + 16); Color c = GertakPilih ? Warna.Koral : Warna.Lila2; Ui.Gbr_(Gbr.Poligon(w, 31, new[] { new Vector2(3, 0), new Vector2(w, 2), new Vector2(w - 3, 24), new Vector2(56, 23), new Vector2(50, 31), new Vector2(46, 23), new Vector2(0, 22) }, c, Warna.Tinta, 1), balon, 0, 0, 16100); Ui.Tulis(balon, GertakPilih ? "BODO AMAT:" : "VESPER NEBAK:", 7, 4, Warna.Ungu, 16101); Ui.Tulis(balon, s, 7, 14, Warna.Tinta, 16101);
        }

        string Ket(string o, Petarung h)
        {
            switch (o) { case "SERANG": return "Serangan " + NamaTipe(h.dh.tipe) + ". Tiap Boost nambah 1 pukulan."; case "SKILL": return "Pake SP. Banyak yang kena kelemahan."; case "BERTAHAN": return "Damage setengah, SP +12."; case "ITEM": return "Pake barang. Vesper gak nebak ini."; case "GERTAK": return "Bayar 1 Boost, damage x1,4, bodo amat sama tebakan."; case "AMUK MASSA": return "Semua maju. Shield musuh -3."; case "OVERDRIVE": return "3 ronde: damage +30%, tapi Vesper nebak dua."; case "PANGGIL": return "Bantuan temen. Sekali per pertarungan."; } return "";
        }
        void AturGas(Petarung h) { int maks = Mathf.Min(3, h.gas - (GertakPilih ? 1 : 0)); if (Tombol.Tambah || (Tombol.Kanan && Mode == "menu")) { if (GasPilih < maks) { GasPilih++; Suara.Efek("boost", 1 + GasPilih * 0.15f); ak[h].Kilat(Warna.Emas, 0.12f); Layar.I.Muncrat(ak[h].Tengah, 8 + GasPilih * 6, new List<Color32> { Warna.Emas, Warna.Kuning }, 5f, -3f); } else Suara.Efek("batal"); } if (Tombol.Kurang || (Tombol.Kiri && Mode == "menu")) { if (GasPilih > 0) { GasPilih--; Suara.Efek("geser"); } } }

        IEnumerator PilihSkill(Petarung h, System.Action<DataJurus> hasil)
        {
            Mode = "skill"; var js = new List<DataJurus>(); foreach (var id in h.dh.jurus) { var j = AturanGame.I.Jurus(id); if (!j.pamungkas || Simpanan.D.pamungkas.Contains(h.id)) js.Add(j); } DaftarSkill = js;
            var g = Ui.Grup("skill", ui); int s = 0, lalu = -1; var bg = new List<SpriteRenderer>(); var tx = new List<Teks>(); float y0 = 184 - js.Count * 18; const float X = 150; for (int i = 0; i < js.Count; i++) { bg.Add(Ui.Gbr_(null, g, X, y0 + i * 18, 16450)); tx.Add(Ui.Tulis(g, "", X + 14, y0 + 4 + i * 18, Warna.Krem, 16452)); var j = js[i]; Ui.Gbr_(Gbr.Poligon(11, 11, new[] { new Vector2(0, 0), new Vector2(11, 0), new Vector2(11, 11), new Vector2(0, 11) }, j.serangan ? Warna.TipeW(j.tipe) : Warna.Krem, Warna.Tinta, 1), g, X + 176, y0 + 2 + i * 18, 16453); Ui.Tulis(g, j.serangan ? HurufTipe(j.tipe) : "+", X + 179, y0 + 4 + i * 18, Warna.Tinta, 16454); } var kb = Ui.Gbr_(Gbr.Miring(300, 26, 8, Warna.Tinta, h.dh.warna, 1), g, 6, 24, 16450); var ket = Ui.Tulis(g, "", 22, 28, Warna.Krem, 16452); yield return null;
            while (true)
            {
                if (Tombol.Bawah) { s = (s + 1) % js.Count; Suara.Efek("geser"); } if (Tombol.Atas) { s = (s + js.Count - 1) % js.Count; Suara.Efek("geser"); } AturGas(h); bool klik = false; for (int i = 0; i < js.Count; i++) if (Tombol.Di(X, y0 + i * 18, 210, 18)) { if (s != i) { s = i; } klik = Tombol.Klik; }
                Kursor = s; if (s != lalu) { lalu = s; for (int i = 0; i < js.Count; i++) { bool p = i == s, ok = M.Bisa(h, js[i]); bg[i].sprite = Gbr.Miring(204, 16, 6, p ? (js[i].pamungkas ? Warna.Marun : Warna.Merah) : Warna.Tinta, p ? Warna.Emas : Warna.Abu, p ? 2 : 1); string b = M.Biaya(h, js[i]) + " SP" + (js[i].gas > 0 ? " 3B" : ""); tx[i].Isi(js[i].nama.PadRight(20).Substring(0, 20) + " " + b.PadLeft(js[i].gas > 0 ? 6 : 5).Replace(" 3B", ""), ok ? (p ? Warna.Krem : Warna.Abu2) : Warna.Abu); } var q = js[s]; ket.Isi(Teks.Bungkus("{k}" + M.Biaya(h, q) + " SP" + (q.gas > 0 ? " + 3 Boost" : "") + "{/} " + q.keterangan, 46), Warna.Krem); }
                if (Tombol.Batal) { Suara.Efek("batal"); s = -1; break; } if (Tombol.Oke || klik) { if (M.Bisa(h, js[s])) break; Suara.Efek("batal"); Layar.I.PitaBiar(h.gas < js[s].gas ? "Boost kurang. Butuh 3." : "SP gak cukup.", Warna.Koral, 0.6f); Tombol.Habiskan(); } yield return null;
            }
            Tombol.Habiskan(); Destroy(g.gameObject); if (s >= 0) Suara.Efek("pilih"); hasil(s < 0 ? null : js[s]);
        }

        IEnumerator PilihMusuh(Petarung h, Perintah p, System.Action<Petarung> hasil)
        {
            Mode = "target"; var l = M.MusuhHidup; l.Sort((x, y) => rumah[x].x.CompareTo(rumah[y].x)); int s = l.Count - 1; var g = Ui.Grup("bidik", ui); var pn = Ui.Tulis(g, "", 0, 0, Warna.Krem, 16200); var sp = Ui.Gbr_(null, g, 0, 0, 16199); int lalu = -1, gLalu = -1; yield return null;
            while (true)
            {
                if (Tombol.Kanan || Tombol.Atas) { s = (s + 1) % l.Count; Suara.Efek("geser"); } if (Tombol.Kiri || Tombol.Bawah) { s = (s + l.Count - 1) % l.Count; Suara.Efek("geser"); } AturGas(h); if (p.kat == Kat.Serang || BolehGas(p.jurus)) p.gas = GasPilih; bool klik = false; if (Tombol.PakaiMouse) for (int i = 0; i < l.Count; i++) { var c = Suasana.I.KeUi(ak[l[i]].Tengah); if (Mathf.Abs(c.x - Tombol.Kursor.x) < 28 && Mathf.Abs(c.y - Tombol.Kursor.y) < 40) { if (s != i) s = i; klik = Tombol.Klik; } }
                var t = l[s]; Bidik = t; if (s != lalu || gLalu != p.gas) { lalu = s; gLalu = p.gas; string d = p.jurus != null && !p.jurus.serangan ? t.nama : t.nama + "  {k}~" + M.PerkiraanDamage(h, t, p, Tebakan) + "{/}"; int w = Teks.Panjang(d) + 18; sp.sprite = Gbr.Miring(w, 15, 5, Warna.Tinta, Warna.Koral, 1); pn.Isi(d, Warna.Krem); }
                var q = Suasana.I.KeUi(ak[t].Kepala); float x0 = Mathf.Clamp(q.x - Teks.Panjang(pn.Mentah) / 2f - 9, 2, 300), y0 = Mathf.Max(30, q.y - 20 + Mathf.PingPong(Time.unscaledTime * 12, 3)); Ui.Taruh(sp, x0, y0); Ui.Taruh(pn, x0 + 10, y0 + 4); if (Time.frameCount % 14 == 0) ak[t].Kilat(Warna.A(Warna.Koral, 1) * 0.35f, 0.08f);
                if (Tombol.Batal) { Suara.Efek("batal"); t = null; s = -1; break; } if (Tombol.Oke || klik) break; yield return null;
            }
            Tombol.Habiskan(); Destroy(g.gameObject); if (s >= 0) Suara.Efek("pilih"); hasil(s < 0 ? null : l[s]);
        }
        IEnumerator PilihTeman(System.Action<Petarung> hasil, bool mati)
        {
            Mode = "teman"; int s = M.hero.FindIndex(x => mati ? !x.Hidup : x.Hidup); if (s < 0) s = 0; var pn = Ui.Tulis(ui, "{k}v{/}", 0, 0, Warna.Emas, 16200, 2); yield return null;
            while (true)
            {
                if (Tombol.Kanan || Tombol.Bawah) { s = (s + 1) % M.hero.Count; Suara.Efek("geser"); } if (Tombol.Kiri || Tombol.Atas) { s = (s + M.hero.Count - 1) % M.hero.Count; Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < M.hero.Count; i++) if (Tombol.Di(PanelX(i), 204, 110, 64)) { s = i; klik = Tombol.Klik; }
                Kursor = s; Ui.Taruh(pn, PanelX(s) + 50, 186 + Mathf.PingPong(Time.unscaledTime * 16, 4)); if (Tombol.Batal) { s = -1; break; } if (Tombol.Oke || klik) { if (M.hero[s].Hidup != mati) break; Suara.Efek("batal"); Tombol.Habiskan(); } yield return null;
            }
            Tombol.Habiskan(); Ui.Buang(pn); hasil(s < 0 ? null : M.hero[s]);
        }
        IEnumerator PilihBarang(System.Action<DataBarang> hasil)
        {
            Mode = "item"; var l = new List<DataBarang>(); var o = new List<string>(); foreach (var b in AturanGame.I.barang) if (!string.IsNullOrEmpty(b.efek) && Simpanan.Punya(b.id) > 0) { l.Add(b); o.Add(b.nama + " x" + Simpanan.Punya(b.id)); } if (l.Count == 0) { Suara.Efek("batal"); yield return Layar.I.Pita("Tas kosong. Isinya cuma harapan.", Warna.Koral, 0.7f); hasil(null); yield break; }
            int h = -1; yield return Percakapan.I.Pilih("Pake apa?", o, x => h = x, 0, true); hasil(h < 0 ? null : l[h]);
        }

        // ===== mainin kejadian =====
        IEnumerator Mainkan(List<Kejadian> l)
        {
            Kejadian aksi = null; for (int i = 0; i < l.Count; i++)
            {
                var k = l[i];
                switch (k.jenis)
                {
                    case Jenis.Aksi: aksi = k; labelLalu = ""; yield return AnimasiAksi(k); break;
                    case Jenis.Kena: lihatHp[k.target] = Mathf.Max(0, LHp(k.target) - k.nilai); if (k.lemah) lihatShield[k.target] = Mathf.Max(0, LSh(k.target) - 1); yield return Kena(k, aksi); if (!k.bareng) yield return Gerak.Tunggu(0.13f); else if (i + 1 >= l.Count || l[i + 1].jenis != Jenis.Kena) { bool lagi = false; for (int q = i + 1; q < l.Count && q < i + 4; q++) if (l[q].jenis == Jenis.Kena) lagi = true; yield return Gerak.Tunggu(lagi ? 0.05f : 0.3f); } break;
                    case Jenis.Sembuh: lihatHp[k.target] = Mathf.Min(k.target.maxHp, LHp(k.target) + k.nilai); Suara.Efek("sembuh"); Layar.I.Angka("+" + k.nilai, ak[k.target].Tengah, Warna.Hijau); Layar.I.Muncrat(ak[k.target].transform.position + Vector3.up * 0.4f, 16, new List<Color32> { Warna.Hijau, Warna.H(0xD9F28C) }, 3f, -5f); ak[k.target].Kilat(Warna.Hijau * 0.6f, 0.15f); if (!k.bareng) yield return Gerak.Tunggu(0.35f); break;
                    case Jenis.IsiSp: Suara.Efek("sembuh", 1.3f); Layar.I.Angka("+" + k.nilai + " SP", ak[k.target].Tengah, Warna.Toska); yield return Gerak.Tunggu(0.3f); break;
                    case Jenis.IsiGas: Suara.Efek("boost"); Layar.I.Angka("+" + k.nilai + " BOOST", ak[k.target].Kepala, Warna.Emas, 1); Layar.I.Muncrat(ak[k.target].Tengah, 10, new List<Color32> { Warna.Emas, Warna.Kuning }, 4f, -3f); yield return Gerak.Tunggu(k.bareng ? 0.08f : 0.25f); break;
                    case Jenis.Jebol: lihatShield[k.target] = 0; yield return Break(k.target); break;
                    case Jenis.Pulih: Layar.I.Angka("SHIELD BALIK", ak[k.siapa].Kepala, Warna.Toska, 1); ak[k.siapa].miringZ = 0; ak[k.siapa].Warnai(Color.white); ak[k.siapa].beku = false; yield return Gerak.Tunggu(0.2f); break;
                    case Jenis.Tumbang: lihatHp[k.target] = 0; yield return Tumbang(k.target, k.bareng); break;
                    case Jenis.Bangun: ak[k.target].paksa = -1; ak[k.target].Kilat(Warna.Krem, 0.3f); Layar.I.Angka("BANGUN!", ak[k.target].Kepala, Warna.Kuning, 1); break;
                    case Jenis.Status: Layar.I.Angka(k.teks, ak[k.target].Kepala, k.target.hero ? Warna.Koral : Warna.Lila2, 1, 1.2f); Suara.Efek("status"); yield return Gerak.Tunggu(k.bareng ? 0.06f : 0.35f); break;
                    case Jenis.Utang: Layar.I.PitaBiar(k.teks, Warna.Koral, 1f); yield return Gerak.Tunggu(0.6f); break;
                    case Jenis.Pelan: yield return Layar.I.Pita(k.teks, Warna.Lila2, 1.4f); break;
                    case Jenis.Omong: yield return Omong(k.siapa, k.teks, 1.15f); break;
                    case Jenis.Kelemahan: Layar.I.Angka("KEBACA", ak[k.target].Kepala, Warna.Kuning, 1); Suara.Efek("status"); yield return Gerak.Tunggu(k.bareng ? 0.1f : 0.3f); break;
                    case Jenis.Lewat: Layar.I.Angka("Zzz", ak[k.siapa].Kepala, Warna.Lila2, 2, 1f); yield return Gerak.Tunggu(0.7f); break;
                }
            }
            Kunci(); SegarkanUrutan();
        }

        IEnumerator Omong(Petarung p, string s, float d)
        {
            if (!ak.ContainsKey(p)) yield break; s = Teks.Bungkus(Simpanan.Saring(s), 30); int w = Teks.Panjang(s) + 16, h = s.Split('\n').Length * 11 + 9; var g = Ui.Grup("omong"); Ui.Gbr_(Gbr.Poligon(w, h + 8, new[] { new Vector2(2, 0), new Vector2(w, 2), new Vector2(w - 2, h), new Vector2(w / 2f + 6, h), new Vector2(w / 2f, h + 8), new Vector2(w / 2f - 4, h), new Vector2(0, h - 2) }, Warna.Krem, Warna.Tinta, 1), g, 0, 0, 17000); var t = Ui.Tulis(g, s, 8, 5, Warna.Tinta, 17001); t.Tampil = 0; float w8 = 0; float lama = d + s.Length * 0.018f; Suara.Efek("bicara", p.hero ? 1.1f : 0.8f);
            while (w8 < lama && !((Tombol.Oke || Tombol.Klik) && w8 > 0.25f)) { w8 += Time.unscaledDeltaTime; t.Tampil = (int)(w8 * 70); var q = Suasana.I.KeUi(ak[p].Kepala); g.localPosition = Ui.P(Mathf.Clamp(q.x - w / 2f, 3, 477 - w), Mathf.Max(24, q.y - h - 8)); yield return null; } Tombol.Habiskan(); Destroy(g.gameObject);
        }

        IEnumerator Kena(Kejadian k, Kejadian aksi)
        {
            var t = ak[k.target]; bool hero = k.target.hero; Color w = hero ? Warna.Koral : k.galat ? Warna.Kuning : k.ketebak ? Warna.Abu2 : Warna.Krem; var warna = Gbr.WarnaDari(hero ? "tokoh/" + k.target.aset : "musuh/" + k.target.aset, 8); if (!hero) { warna.Add(Warna.TipeW(k.tipe)); warna.Add(Warna.TipeW(k.tipe)); }
            int kuat = k.nilai > 600 ? 3 : k.nilai > 250 ? 2 : 1; Layar.I.Angka(k.nilai.ToString(), t.Tengah + Vector3.up * 0.8f, w, kuat >= 3 ? 3 : 2); if (!hero && !k.bareng || !hero && k.galat) { string s = k.jebol ? "" : k.lemah ? "LEMAH!" : ""; if (k.galat && aksi != null && aksi.aksi != "amuk") s = "SALAH TEBAK!"; else if (k.ketebak) s = "KETEBAK..."; if (s != "" && s != labelLalu) { labelLalu = s; Layar.I.Angka(s, t.Kepala + Vector3.up * 0.9f, k.ketebak ? Warna.Abu2 : k.galat ? Warna.Emas : Warna.TipeW(k.tipe), 1, 1.1f); } }
            Suara.Efek(hero ? "kena" : kuat >= 3 ? "ledak" : k.lemah ? "pukul_keras" : "pukul", Random.Range(0.92f, 1.08f)); if (k.galat && !hero) { Suara.Efek("galat", 1f, 0.6f); Suasana.I.Kejut(0.6f); } Layar.I.Muncrat(t.Tengah, 10 + kuat * 7, warna, 6f + kuat * 2.5f); Suasana.I.Goyang(0.5f + kuat * 0.7f + (hero ? 0.4f : 0)); t.Kilat(Warna.Krem, 0.08f); LampuDi(t.Tengah, hero ? Warna.Koral : Warna.TipeW(k.tipe)); StartCoroutine(Pental(t, hero ? 1f : -1f, kuat, k.target)); if (!k.bareng) yield return Layar.I.Beku(0.03f + kuat * 0.02f);
        }
        void LampuDi(Vector3 p, Color c) { if (lampuPukul == null) { lampuPukul = Kapal.Lampu(transform, 0, 0, 0, 12f, c, 0); } lampuPukul.enabled = true; lampuPukul.transform.position = p + new Vector3(0, 1.5f, -2.5f); lampuPukul.color = c; lampuSisa = 0.25f; }
        IEnumerator Pental(Aktor t, float a, int kuat, Petarung p) { if (p.hero && p.Hidup) t.paksa = 29; yield return Gerak.Jalan(0.2f, x => { if (t == null) return; float e = Mathf.Sin(x * Mathf.PI); t.geser = new Vector3(a * e * 0.3f * kuat, 0, 0); if (!p.hero) { t.skalaX = 1 + e * 0.1f; t.skalaY = 1 - e * 0.08f; } }); if (t == null) yield break; t.geser = Vector3.zero; t.skalaX = t.skalaY = 1; if (p.hero && t.paksa == 29) t.paksa = p.Hidup ? -1 : 30; }

        IEnumerator Break(Petarung m)
        {
            breakN++; var k = ak[m]; Suara.Efek("break"); Suara.Bisu(true); Layar.I.Kilat(Warna.Krem, 0.85f); Suasana.I.Kejut(1f); k.Kilat(Warna.Krem, 0.5f); var g = Teks.Ancaman(null, "BREAK!", 0, 0, 21900, 5, Warna.Kuning, Warna.Merah, Warna.Krem); var q = Suasana.I.KeUi(k.Tengah); float w = 6 * 36; Layar.I.Muncrat(k.Tengah, 46, new List<Color32> { Warna.Toska, Warna.Biru, Warna.Krem, Warna.H(0xB8F0E0) }, 11f, 16f, 0.24f, 1f); float ts = Time.timeScale; Time.timeScale = 0.05f;
            yield return Gerak.Jalan(0.42f, t => { float s = 1 + 1.2f * Mathf.Max(0, 1 - t * 5); g.localScale = new Vector3(s, s, 1); g.localPosition = Ui.P(Mathf.Clamp(q.x - w / 2 * s, 4, 260), q.y - 50 * s); }, true); Time.timeScale = ts; Suara.Bisu(false); Suasana.I.Goyang(3f); k.miringZ = -9f; k.beku = true; k.Warnai(new Color(0.62f, 0.6f, 0.75f)); yield return Gerak.Tunggu(0.18f); Destroy(g.gameObject);
        }
        IEnumerator Tumbang(Petarung p, bool bareng)
        {
            var k = ak[p]; if (p.hero) { Suara.Efek("tumbang"); k.paksa = 30; Layar.I.Muncrat(k.transform.position + Vector3.up * 0.3f, 14, new List<Color32> { Warna.Abu2, Warna.Krem }, 3f); yield return Omong(p, p.dh.tumbang, 0.9f); yield break; }
            Suara.Efek("ledak"); k.beku = true; bool bos = p.dm.aksi > 1; if (bos) { Suara.Musik(""); for (int i = 0; i < 6; i++) { Layar.I.Muncrat(k.Tengah + new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0), 22, Gbr.WarnaDari("musuh/" + p.aset, 14), 9f, 10f, 0.24f, 1f); k.Kilat(Warna.Krem, 0.1f); Suasana.I.Goyang(2.4f); Suara.Efek("ledak", 0.8f + i * 0.06f); yield return Gerak.Tunggu(0.2f); } Layar.I.Kilat(Warna.Krem, 1f); }
            Layar.I.Muncrat(k.Tengah, bos ? 90 : 44, Gbr.WarnaDari("musuh/" + p.aset, 24), 9f, 15f, 0.22f, 1.1f); k.Sembunyi(true); if (!bareng) yield return Gerak.Tunggu(0.35f);
        }

        // ===== animasi tiap aksi =====
        IEnumerator AnimasiAksi(Kejadian k)
        {
            var p = k.siapa; var a = ak[p]; bool hero = p.hero; var t = k.target != null && ak.ContainsKey(k.target) ? ak[k.target] : null; var j = AturanGame.I.Jurus(k.aksi); Vector3 a0 = a.transform.position; string judul = k.teks;
            if (hero && j != null) { if (j.pamungkas) yield return Layar.I.CutIn(p.id, j.nama, j.teriak, p.dh.warna); else { Layar.I.PitaBiar(j.nama, p.dh.warna, 0.7f); } } else if (!hero && k.aksi != "ngetem") Layar.I.PitaBiar(judul, Warna.Lila2, 0.6f);
            var semua = k.semua ?? new List<Petarung>(); var emas = new List<Color32> { Warna.Emas, Warna.Kuning, Warna.Krem };
            switch (k.aksi)
            {
                case "serang": case "potong": case "ketok":
                    { bool jauh = p.id == "nova" || p.id == "kenji"; if (hero && !(jauh && k.aksi == "serang")) { yield return Dekati(a, t, hero); yield return Ancang(a, k.aksi == "ketok" ? 0.32f : 0.14f); a.paksa = 27; Tebasan(t, Warna.TipeW(k.tipe), k.aksi == "ketok"); StartCoroutine(PulangNanti(a, a0, 0.45f)); } else { yield return Ancang(a, 0.12f); a.paksa = 27; yield return Peluru(a.Tengah + new Vector3(-1.4f, 0.2f, 0), t.Tengah, Warna.TipeW(k.tipe), p.id == "nova" ? 60f : 34f, p.id == "kenji"); StartCoroutine(PulangNanti(a, a0, 0.4f)); } break; }
                case "botak": { yield return Gerak.Tunggu(0.05f); a.paksa = 27; var tg = t.transform.position; a.transform.position = tg + new Vector3(2.4f, 0, -0.6f); Suara.Efek("cutin"); for (int i = 0; i < 7; i++) { Tebasan(t, i % 2 == 0 ? Warna.Koral : Warna.Krem, false); Suara.Efek("tebas", 0.9f + i * 0.08f); a.transform.position = tg + new Vector3(i % 2 == 0 ? -2.4f : 2.4f, 0, -0.6f); a.balik = i % 2 != 0; yield return Gerak.Tunggu(0.06f); } a.balik = true; a.transform.position = tg + new Vector3(3f, 0, -0.6f); a.paksa = 31; yield return Kertas(t); yield return Gerak.Tunggu(0.3f); StartCoroutine(PulangNanti(a, a0, 0.6f)); break; }
                case "keramas": { a.paksa = 28; var g = Ui.Grup("baca"); var q = Suasana.I.KeUi(t.Tengah); for (int i = 0; i < 3; i++) Ui.Gbr_(Gbr.Poligon(60, 60, Lingkar(30, 29 - i * 7), new Color(0, 0, 0, 0), Warna.Kuning, 2), g, q.x - 30, q.y - 30, 21000); Suara.Efek("status"); yield return Gerak.Jalan(0.5f, x => { float s = 2.2f - 1.2f * Gerak.KeluarKubik(x); g.localScale = new Vector3(s, s, 1); g.localPosition = Ui.P(q.x * (1 - s), q.y * (1 - s)); }); Destroy(g.gameObject); a.paksa = -1; break; }
                case "tatapan": { a.paksa = 28; yield return Kertas(t); Suara.Efek("koin"); a.paksa = -1; break; }
                case "password": { a.paksa = 28; Suara.Efek("setrum"); foreach (var m in semua) StartCoroutine(Jendela(ak[m], 4)); yield return Gerak.Tunggu(0.55f); foreach (var m in semua) Petir(ak[m]); a.paksa = -1; break; }
                case "format": { a.paksa = 28; var b = Ui.Kotak(null, 0, 0, 480, 270, Warna.H(0x2F8FB8), 19900); Ui.Tulis(b.transform.parent, "", 0, 0, Warna.Krem, 19901); var tt = Ui.Tulis(null, ":(\nMusuh lu ngalamin masalah dan harus direstart.\n\nProgres: 100%", 60, 90, Warna.Krem, 19902); Suara.Efek("setrum", 0.6f); yield return Gerak.Tunggu(0.75f, true); Ui.Buang(b); Ui.Buang(tt); foreach (var m in semua) { Petir(ak[m]); Layar.I.Muncrat(ak[m].Tengah, 20, new List<Color32> { Warna.Toska, Warna.Krem }, 9f); } a.paksa = -1; break; }
                case "hotspot": { a.paksa = 28; Suara.Efek("boost"); yield return Peluru(a.Tengah, t.Tengah, Warna.Toska, 16f, true); a.paksa = -1; break; }
                case "otp": { a.paksa = 28; var q = Suasana.I.KeUi(t.Kepala); var tt = Ui.Tulis(null, "59", q.x - 16, q.y - 30, Warna.Toska, 21000, 3); for (int i = 59; i > 40; i -= 3) { tt.Isi(i.ToString(), Warna.Toska); Suara.Efek("klik", 1.4f, 0.4f); yield return Gerak.Tunggu(0.05f); } tt.Isi("59", Warna.Koral); Suara.Efek("batal"); yield return Gerak.Tunggu(0.25f); Ui.Buang(tt); a.paksa = -1; break; }
                case "gerobak": { yield return Ancang(a, 0.15f); a.paksa = 27; var g = Bangun.Berdiri(panggung, "props/gerobak", 0, 0, 0); g.transform.position = pusat + new Vector3(20, 0, -0.3f); Suara.Efek("tabrak", 0.8f); yield return Gerak.Jalan(0.5f, x => { g.transform.position = pusat + new Vector3(Mathf.Lerp(20, -5, x * x), Mathf.Abs(Mathf.Sin(x * 22)) * 0.4f, -0.3f); if (Time.frameCount % 2 == 0) Layar.I.Muncrat(g.transform.position + new Vector3(2.5f, 0.2f, 0), 3, new List<Color32> { Warna.Abu2, Warna.Oranye }, 3f); }); StartCoroutine(Lempar(g.gameObject)); a.paksa = -1; break; }
                case "pasang": { a.paksa = 31; Suara.Efek("tok"); Suasana.I.Goyang(1.4f); var s = Bangun.Taruh("perisai", panggung, Bangun.Satuan, Bangun.PolosNyala(Warna.Emas, 1f), false); s.transform.position = a.Tengah + new Vector3(-1.6f, 0, -0.2f); yield return Gerak.Jalan(0.35f, x => s.transform.localScale = new Vector3(0.2f, 5f * Gerak.KeluarBack(x), 1)); Destroy(s.gameObject); a.paksa = -1; break; }
                case "timbangan": { a.paksa = 31; var g = new GameObject("timbang"); g.transform.SetParent(panggung, false); Bangun.Balok(g.transform, Bangun.Polos(Warna.Emas), -8, 2, 0, 3.4f, -1.4f, 1.4f); Bangun.Balok(g.transform, Bangun.Polos(Warna.Ungu), -4.6f, -1.4f, 0.7f, 2.7f, -1.5f, -1.3f); Suara.Efek("lift", 0.6f); yield return Gerak.Jalan(0.55f, x => g.transform.position = pusat + new Vector3(-4f, 24 * (1 - x * x), 0)); Suasana.I.Goyang(4f); Suara.Efek("ledak", 0.7f); Layar.I.Kilat(Warna.Kuning, 0.7f); var q = Suasana.I.KeUi(g.transform.position + new Vector3(-3, 1.7f, -1.6f)); var tt = Ui.Tulis(null, "MURAH", q.x - 15, q.y - 3, Warna.Koral, 21000); Layar.I.Muncrat(pusat + new Vector3(-7, 0.4f, -1.5f), 50, new List<Color32> { Warna.Abu2, Warna.Krem, Warna.Oranye }, 9f); StartCoroutine(BuangNanti(g, tt, 0.9f)); a.paksa = -1; break; }
                case "kelilipan": { yield return Ancang(a, 0.1f); a.paksa = 27; for (int i = 0; i < 2; i++) { Layar.I.Kilat(Warna.Kuning, 0.35f); LampuDi(t.Tengah, Warna.Kuning); Suara.Efek("setrum", 1.6f); yield return Peluru(a.Tengah + new Vector3(-1.4f, 0.2f, 0), t.Kepala + Vector3.down, Warna.Kuning, 70f, false); } StartCoroutine(PulangNanti(a, a0, 0.3f)); break; }
                case "minum": { a.paksa = 28; Suara.Efek("glek"); var g = Bangun.Berdiri(panggung, "barang/galon", 0, 0, 0, false, 1.4f); g.transform.position = pusat + new Vector3(8.5f, 6.5f, -1f); yield return Gerak.Jalan(0.6f, x => { g.transform.localRotation = Quaternion.Euler(0, 0, 140 * Mathf.Sin(x * Mathf.PI)); if (Time.frameCount % 2 == 0) Layar.I.Muncrat(g.transform.position + new Vector3(Random.Range(-3f, 4f), 0, 0), 4, new List<Color32> { Warna.Toska, Warna.H(0xB8F0E0) }, 3f, 22f, 0.16f, 0.8f); }); Destroy(g.gameObject); a.paksa = -1; break; }
                case "sebentar": { yield return Ancang(a, 0.1f); a.paksa = 27; yield return Peluru(a.Tengah, t.Tengah, Warna.Koral, 22f, true); Suara.Efek("klik"); a.paksa = -1; break; }
                case "meledak": { Suara.Efek("ledak"); Layar.I.Kilat(Warna.Oranye, 0.5f); Layar.I.Muncrat(t.Tengah, 40, new List<Color32> { Warna.Oranye, Warna.Kuning, Warna.Koral }, 11f); Suasana.I.Goyang(2f); yield return Gerak.Tunggu(0.1f); break; }
                case "lampu": { a.paksa = 28; var g0 = Suasana.I.kekuatanBloom; Suasana.I.Cahaya(Warna.Vio, 0.1f, Warna.Vio * 0.5f, Warna.Tinta); Suara.Efek("ding", 0.5f); yield return Gerak.Tunggu(0.4f); Suara.Efek("setrum", 0.5f); Suasana.I.kekuatanBloom = 3f; for (int i = 0; i < 5; i++) { Layar.I.Kilat(Warna.Kuning, 0.95f); foreach (var m in semua) Layar.I.Muncrat(ak[m].Tengah, 8, emas, 12f, 0f); yield return Gerak.Tunggu(0.09f); } Suasana.I.kekuatanBloom = g0; var dk = Jelajah.I.DekKini; Suasana.I.Cahaya(dk.matahari, dk.kuat, dk.sekitar, dk.kabut); a.paksa = -1; break; }
                case "bertahan": { Suara.Efek("bertahan"); a.Kilat(Warna.Toska * 0.6f, 0.2f); Layar.I.Angka(k.galat ? "SALAH TEBAK!" : "BERTAHAN", a.Kepala, k.galat ? Warna.Emas : Warna.Toska, 1); yield return Gerak.Tunggu(0.3f); break; }
                case "barang": { a.paksa = 31; Suara.Efek("glek"); yield return Gerak.Tunggu(0.35f); a.paksa = -1; break; }
                case "amuk": yield return Amukan(semua); break;
                case "resonansi": { foreach (var h in M.HeroHidup) { ak[h].paksa = 31; ak[h].Kilat(h.dh.warna, 0.5f); Layar.I.Muncrat(ak[h].transform.position, 30, new List<Color32> { h.dh.warna, Warna.Krem }, 7f, -8f, 0.2f, 1f); } Suara.Efek("naik_level"); Suasana.I.Kejut(1f); Layar.I.Kilat(Warna.Kuning, 0.6f); yield return Layar.I.Pita("OVERDRIVE: suit nyala penuh, 3 ronde", Warna.Emas, 1f); foreach (var h in M.HeroHidup) ak[h].paksa = -1; break; }
                case "panggil_rex": yield return Tamu("rex", "GAES! KITA LIVE!", true); break;
                case "panggil_lucien": yield return Tamu("lucien", "Rambut kalian. Ya ampun. Diem.", false); break;
                // musuh
                case "seruduk": case "nyontek": { yield return Gerak.Jalan(0.14f, x => a.geser = new Vector3(-0.8f * x, 0, 0)); var ke = t.transform.position + new Vector3(-2.4f - a.lebar * 0.3f, 0, 0.1f); Suara.Efek("ayun"); yield return Gerak.Jalan(0.16f, x => { a.geser = Vector3.zero; a.transform.position = Vector3.Lerp(a0, ke, x * x); }); StartCoroutine(PulangNanti(a, a0, 0.3f)); break; }
                case "rem_blong": { Suara.Efek("tabrak"); yield return Gerak.Jalan(0.5f, x => { a.geser = new Vector3(-3f * x + Random.Range(-.15f, .15f), 0, 0); if (Time.frameCount % 3 == 0) Layar.I.Muncrat(a.transform.position + new Vector3(-4, 1, 0), 4, new List<Color32> { Warna.Abu2 }, 4f); }); yield return Gerak.Jalan(0.22f, x => { a.geser = Vector3.zero; a.transform.position = Vector3.Lerp(a0 + Vector3.left * 3, pusat + new Vector3(12, 0, 0), x * x); }); Suasana.I.Goyang(4f); StartCoroutine(PulangNanti(a, a0, 0.5f)); break; }
                case "ngetem": { a.beku = false; for (int i = 0; i < 6; i++) { a.geser = new Vector3(0, i % 2 * 0.12f, 0); Layar.I.Muncrat(a.transform.position + new Vector3(-a.lebar * .4f, 1f, 0), 5, new List<Color32> { Warna.Abu2, Warna.Krem }, 2.4f, -2f); Suara.Efek("klik", 0.4f); yield return Gerak.Tunggu(0.09f); } a.geser = Vector3.zero; break; }
                case "sinar": case "tembak": case "siram": { Color c = k.aksi == "siram" ? Warna.Toska : k.aksi == "tembak" ? Warna.Koral : Warna.Lila2; yield return Gerak.Jalan(0.16f, x => { a.skalaY = 1 + 0.1f * x; a.skalaX = 1 - 0.06f * x; }); a.skalaX = a.skalaY = 1; Suara.Efek(k.aksi == "siram" ? "glek" : "setrum", 0.8f); yield return Peluru(a.Tengah + new Vector3(a.lebar * 0.3f, 0.4f, 0), t.Tengah, c, 32f, k.aksi != "tembak"); break; }
                case "sembuh": { Suara.Efek("sembuh"); a.Kilat(Warna.Hijau * 0.5f, 0.2f); yield return Gerak.Tunggu(0.25f); break; }
                case "syarat": case "bunga": case "kontak": { Suara.Efek("status"); yield return Kertas(ak[k.target != null && ak.ContainsKey(k.target) ? k.target : M.hero[0]]); break; }
                default: // serangan area musuh
                    { Suara.Efek("lift", 0.7f); yield return Gerak.Jalan(0.4f, x => { a.geser = new Vector3(Random.Range(-.1f, .1f), 0.8f * x, 0); if (Time.frameCount % 2 == 0) Layar.I.Muncrat(a.Tengah, 3, Gbr.WarnaDari("musuh/" + p.aset, 5), 7f, -4f); }); a.geser = Vector3.zero; Layar.I.Kilat(k.aksi == "panas" ? Warna.Oranye : k.aksi == "tagihan" ? Warna.Koral : Warna.Lila2, 0.7f); Suasana.I.Goyang(3f); Suara.Efek("ledak", 0.8f); foreach (var m in semua) Layar.I.Muncrat(ak[m].Tengah + Vector3.up * 3, 10, new List<Color32> { k.aksi == "panas" ? Warna.Oranye : Warna.Lila2, Warna.Krem }, 6f, 26f); break; }
            }
        }

        static Vector2[] Lingkar(float c, float r) { var v = new Vector2[20]; for (int i = 0; i < 20; i++) v[i] = new Vector2(c + r * Mathf.Cos(i * Mathf.PI / 10), c + r * Mathf.Sin(i * Mathf.PI / 10)); return v; }
        IEnumerator Dekati(Aktor a, Aktor t, bool hero) { var a0 = a.transform.position; var ke = t.transform.position + new Vector3(2.2f + t.lebar * 0.34f, 0, -0.4f); a.tarung = false; a.jalan = true; a.laju = 2.2f; Suara.Efek("ayun", 1.3f, 0.5f); yield return Gerak.Jalan(0.17f, x => a.transform.position = Vector3.Lerp(a0, ke, Gerak.KeluarKubik(x))); a.jalan = false; a.tarung = true; a.laju = 1f; }
        IEnumerator Ancang(Aktor a, float d) { a.paksa = 26; yield return Gerak.Tunggu(d); Suara.Efek("ayun"); }
        IEnumerator PulangNanti(Aktor a, Vector3 ke, float d) { yield return Gerak.Tunggu(d); if (a == null) yield break; if (a.paksa != 30) a.paksa = -1; var a0 = a.transform.position; yield return Gerak.Jalan(0.18f, x => { if (a != null) a.transform.position = Vector3.Lerp(a0, ke, x); }); }
        void Tebasan(Aktor t, Color c, bool berat) { StartCoroutine(TebasanG(t.Tengah, c, berat)); Suara.Efek("tebas", Random.Range(0.9f, 1.15f)); }
        IEnumerator TebasanG(Vector3 p, Color c, bool berat)
        {
            var g = new GameObject("tebas"); g.transform.SetParent(panggung, false); g.transform.position = p + new Vector3(0, 0, -1f); g.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-50f, 50f)); var r1 = Bangun.Taruh("a", g.transform, Bangun.Satuan, Bangun.PolosNyala(Warna.Krem, 1.6f), false); var r2 = Bangun.Taruh("b", g.transform, Bangun.Satuan, Bangun.PolosNyala(c, 1.5f), false); r2.transform.localPosition = new Vector3(0.1f, -0.12f, 0.05f);
            yield return Gerak.Jalan(0.16f, x => { float l = (berat ? 7f : 5.2f) * Gerak.KeluarKubik(x), h = 0.34f * (1 - x) * (berat ? 2f : 1); r1.transform.localScale = new Vector3(l, h, 1); r2.transform.localScale = new Vector3(l * 1.1f, h * 1.8f, 1); }); Destroy(g);
        }
        IEnumerator Peluru(Vector3 a, Vector3 b, Color c, float laju, bool lengkung)
        {
            var r = Bangun.Taruh("peluru", panggung, Bangun.Satuan, Bangun.PolosNyala(c, 1.8f), false); a.z -= 0.5f; b.z -= 0.5f; float d = Mathf.Max(0.05f, Vector3.Distance(a, b) / laju); var w = new List<Color32> { c, Warna.Krem }; Suara.Efek("tembak", 1f, 0.7f);
            yield return Gerak.Jalan(d, x => { var p = Vector3.Lerp(a, b, x); if (lengkung) p.y += Mathf.Sin(x * Mathf.PI) * 1.8f; r.transform.position = p; r.transform.localScale = lengkung ? new Vector3(0.5f, 0.5f, 1) : new Vector3(1.8f, 0.2f, 1); r.transform.localRotation = Quaternion.Euler(0, 0, lengkung ? x * 720 : 0); Layar.I.Muncrat(p, 1, w, 1f, 0f, 0.18f, 0.3f); }); Destroy(r.gameObject);
        }
        void Petir(Aktor t) { StartCoroutine(PetirG(t.transform.position)); }
        IEnumerator PetirG(Vector3 p) { var l = new List<MeshRenderer>(); float x = p.x; Suara.Efek("setrum"); for (int i = 0; i < 7; i++) { var r = Bangun.Taruh("petir", panggung, Bangun.Satuan, Bangun.PolosNyala(i % 2 == 0 ? Warna.Krem : Warna.Toska, 1.9f), false); float n = Random.Range(-0.7f, 0.7f); r.transform.position = new Vector3(x + n / 2, p.y + 9.5f - i * 1.4f, p.z - 1); r.transform.localScale = new Vector3(0.28f, 1.7f, 1); r.transform.localRotation = Quaternion.Euler(0, 0, n * 30); x += n; l.Add(r); } LampuDi(p + Vector3.up * 2, Warna.Toska); yield return Gerak.Tunggu(0.14f); foreach (var r in l) Destroy(r.gameObject); }
        IEnumerator Jendela(Aktor t, int n) { var g = Ui.Grup("jendela"); for (int i = 0; i < n; i++) { var q = Suasana.I.KeUi(t.Tengah); float x = q.x - 34 + i * 7, y = q.y - 26 + i * 8; Ui.Kotak(g, x - 1, y - 1, 66, 30, Warna.Tinta, 21000 + i * 4); Ui.Kotak(g, x, y, 64, 28, Warna.Krem, 21001 + i * 4); Ui.Kotak(g, x, y, 64, 8, Warna.Merah, 21002 + i * 4); Ui.Tulis(g, "PASSWORD\nSALAH", x + 6, y + 8, Warna.Merah, 21003 + i * 4); Suara.Efek("batal", 1 + i * 0.1f, 0.6f); yield return Gerak.Tunggu(0.1f); } yield return Gerak.Tunggu(0.25f); Destroy(g.gameObject); }
        IEnumerator Kertas(Aktor t) { var g = Ui.Grup("kertas"); var l = new List<Transform>(); for (int i = 0; i < 7; i++) { var k = Ui.Grup("k", g); Ui.Kotak(k, -10, -13, 20, 26, Warna.Krem, 21000 + i); for (int q = 0; q < 4; q++) Ui.Kotak(k, -7, -9 + q * 5, q == 3 ? 8 : 14, 1, q == 3 ? Warna.Merah : Warna.Abu2, 21001 + i); l.Add(k); } var c = Suasana.I.KeUi(t.Tengah); Suara.Efek("kartu"); yield return Gerak.Jalan(0.5f, x => { for (int i = 0; i < 7; i++) { float a = i * 0.9f + x * 5; float r = 90 * (1 - Gerak.KeluarKubik(x)) + 8; l[i].localPosition = Ui.P(c.x + Mathf.Cos(a) * r, c.y + Mathf.Sin(a) * r * 0.7f); l[i].localRotation = Quaternion.Euler(0, 0, a * 60); } }); Suara.Efek("tok"); yield return Gerak.Tunggu(0.12f); Destroy(g.gameObject); }
        IEnumerator Lempar(GameObject g) { var a = g.transform.position; yield return Gerak.Jalan(0.6f, x => { g.transform.position = a + new Vector3(-12 * x, 9 * Mathf.Sin(x * 2.4f), 0); g.transform.localRotation = Quaternion.Euler(0, 0, 500 * x); }); Destroy(g); }
        IEnumerator BuangNanti(GameObject g, Teks t, float d) { yield return Gerak.Tunggu(d); if (g != null) Destroy(g); Ui.Buang(t); }
        IEnumerator Tamu(string id, string s, bool rex)
        {
            var k = Aktor.Buat("tokoh/" + id, panggung, pusat + new Vector3(22, 0, -3.4f)); k.arah = 's'; k.balik = true; k.jalan = true; k.laju = 1.6f; yield return Gerak.Jalan(0.5f, x => k.transform.position = pusat + new Vector3(Mathf.Lerp(22, 3.4f, x), 0, -3.4f)); k.jalan = false; k.arah = 'd'; Suara.Efek("ding"); if (rex) StartCoroutine(Layar.I.Komentar(12)); yield return Layar.I.Pita(s, rex ? Warna.Lila2 : Warna.H(0xFFA88A), 1f); if (!rex) foreach (var h in M.HeroHidup) Layar.I.Muncrat(ak[h].Kepala, 12, new List<Color32> { Warna.H(0xFFA88A), Warna.Krem }, 4f); k.arah = 's'; k.balik = false; k.jalan = true; StartCoroutine(Pergi(k));
        }
        IEnumerator Pergi(Aktor k) { var a = k.transform.position; yield return Gerak.Jalan(0.7f, x => { if (k != null) k.transform.position = a + new Vector3(19 * x, 0, 0); }); if (k != null) Destroy(k.gameObject); }
        IEnumerator Amukan(List<Petarung> semua)
        {
            Suara.Efek("cutin"); Suara.Efek("naik_level"); var g = Ui.Grup("amuk"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Merah, 22000); var sn = Ui.Gbr_(Gbr.Satu("ui/pola_sinar"), g, 0, 0, 22001, Warna.Tinta); var l = M.HeroHidup; var pt = new List<Transform>(); for (int i = 0; i < l.Count; i++) { var p = Ui.Grup("p", g, 480, 60 + (i % 2) * 14); Ui.Gbr_(Gbr.Siluet("ui/potret_" + l[i].id, 144, 0), p, 4, 4, 22002 + i * 2, l[i].dh.warna); Ui.Gbr_(Gbr.Satu("ui/potret_" + l[i].id), p, 0, 0, 22003 + i * 2); pt.Add(p); } var j = Teks.Ancaman(g, "AMUK MASSA", 40, 14, 22040, 5, Warna.Kuning, Warna.Krem, Warna.Tinta); StartCoroutine(Layar.I.Komentar(16)); Suasana.I.Goyang(3f);
            yield return Gerak.Jalan(0.9f, x => { for (int i = 0; i < pt.Count; i++) { float m = Gerak.KeluarKubik((x - i * 0.08f) * 4f); pt[i].localPosition = Ui.P(Mathf.Lerp(480, 240 + (i - pt.Count / 2f) * 112 - x * 10, m), 100 + (i % 2) * 14); } sn.color = Warna.A(Warna.Tinta, 0.6f + 0.4f * Mathf.Sin(x * 60)); }, true); Destroy(g.gameObject); Layar.I.Kilat(Warna.Krem, 1f);
            for (int i = 0; i < 12; i++) { var m = semua[i % semua.Count]; var h = l[i % l.Count]; Tebasan(ak[m], h.dh.warna, i % 3 == 0); Layar.I.Muncrat(ak[m].Tengah, 12, new List<Color32> { h.dh.warna, Warna.Krem }, 11f); Suasana.I.Goyang(2.2f); Suara.Efek(i % 2 == 0 ? "pukul" : "pukul_keras", 0.9f + i * 0.03f); ak[h].paksa = 27; ak[h].transform.position = ak[m].transform.position + new Vector3(Random.Range(-3f, 3f), 0, -1f); yield return Gerak.Tunggu(0.065f); } foreach (var h in l) { ak[h].paksa = -1; ak[h].transform.position = rumah[h]; }
        }
    }
}
