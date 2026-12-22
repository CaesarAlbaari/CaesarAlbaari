using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Jalan-jalan di kapal: cuma satu orang yang jalan, bisa diganti lewat menu Hero.
    public class Jelajah : MonoBehaviour
    {
        public static Jelajah I; public Aktor Pemain; public Vector3 Pos; public int Lantai = 2; public Dek DekKini; public bool KameraBebas; public bool Jalan_;
        Transform hud, ajakan; Teks ajakTeks; SpriteRenderer ajakBg; Teks namaDek, tujuanT, kreditT; SpriteRenderer tujuanBg, tujuanGaris; string tujuanLama = ""; float tujuanTik, tujuanTinggi; Transform hudKiri; Dek dekLama; float lindung, debu; Transform seruan; float dekT; public Titik Dekat; public MusuhPeta DekatMusuh; 
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; }
        void Awake() { I = this; }

        public void Mulai(bool baru)
        {
            var d = Simpanan.D; if (Pemain == null) { Pemain = Aktor.Buat("tokoh/" + d.pemimpin, Kapal.I.transform, Vector3.zero); Pemain.name = "Pemain"; } else GantiPemimpin(d.pemimpin);
            if (baru) { Lantai = 2; Pos = new Vector3(14, 0, 14); } else { Lantai = d.lantai; Pos = new Vector3(d.x, 0, d.z); } Kapal.I.Segarkan(); Pasang(true); if (hud == null) BuatHud(); hud.gameObject.SetActive(true); SegarkanTujuan();
        }
        public void Berhenti() { if (hud != null) hud.gameObject.SetActive(false); if (Pemain != null) Pemain.gameObject.SetActive(false); }
        public void GantiPemimpin(string id) { Simpanan.D.pemimpin = id; if (Pemain != null) { Pemain.gameObject.SetActive(true); Pemain.Pasang("tokoh/" + id); } }
        public void CatatPosisi() { var d = Simpanan.D; d.x = Pos.x; d.z = Pos.z; d.lantai = Lantai; }

        public void Pindah(string dek, float x, float z) { var d = Kapal.I.dek.Find(q => q.id == dek); Lantai = d.lantaiKe; Pos = new Vector3(d.x + x, 0, z); Pasang(true); }
        void Pasang(bool lompat)
        {
            float a, b; DekKini = Kapal.I.DekDi(Pos.x, Lantai); Kapal.I.Batas(Lantai, Pos.x, out a, out b); Pos.x = Mathf.Clamp(Pos.x, a + 0.7f, b - 0.7f); Pos.z = Mathf.Clamp(Pos.z, 0.2f, Kapal.Dalam - 1.2f); Pemain.transform.position = new Vector3(Pos.x, DekKini.Y, Pos.z);
            if (DekKini != dekLama || lompat) { dekLama = DekKini; Simpanan.Set("ke_" + DekKini.id); Suasana.I.Cahaya(DekKini.matahari, DekKini.kuat, DekKini.sekitar, DekKini.kabut); if (!Naskah.Jalan_ || lompat) Suara.Musik(DekKini.musik); dekT = 0; if (namaDek != null) namaDek.Isi(DekKini.nama.ToUpperInvariant(), Warna.Tinta); }
            Kapal.I.Tampilkan(Pos.x, Lantai); if (lompat) Suasana.I.Lompat(TitikKamera()); else if (!KameraBebas) Suasana.I.Arahkan(TitikKamera(), 5f);
        }
        public Vector3 TitikKamera()
        {
            float a, b; Kapal.I.Batas(Lantai, Pos.x, out a, out b); float lb = Mathf.Min(17f, (b - a) / 2 - 0.1f); return new Vector3(Mathf.Clamp(Pos.x, a + lb, b - lb), -Lantai * Kapal.TinggiLantai + 2f, Mathf.Clamp(Pos.z + 2.5f, 12.5f, 17f));
        }

        void BuatHud()
        {
            hud = Ui.Grup("hud"); hudKiri = Ui.Grup("kiri", hud, 6, 6); Ui.Gbr_(Gbr.Miring(150, 16, 8, Warna.Emas, Warna.Tinta, 1), hudKiri, 0, 0, 15000); namaDek = Ui.Tulis(hudKiri, DekKini.nama.ToUpperInvariant(), 14, 5, Warna.Tinta, 15001); tujuanBg = Ui.Gbr_(null, hudKiri, 0, 20, 14990); tujuanGaris = Ui.Gbr_(null, hudKiri, 0, 20, 14991); tujuanT = Ui.Tulis(hudKiri, "", 13, 25, Warna.Krem, 15001); tujuanLama = "";
            Ui.Gbr_(Gbr.Miring(84, 16, -8, Warna.Tinta, Warna.Emas, 1), hud, 322, 6, 15000); kreditT = Ui.Tulis(hud, "", 336, 11, Warna.Kuning, 15001); gearBg = TombolSudut(454, "ui/gear", "C", out gearG); petaBg = TombolSudut(426, "ui/ikon_peta", "M", out petaG);
            ajakan = Ui.Grup("ajakan", hud); ajakBg = Ui.Gbr_(null, ajakan, 0, 0, 15010); ajakTeks = Ui.Tulis(ajakan, "", 10, 5, Warna.Krem, 15011); ajakan.gameObject.SetActive(false);
        }
        // tombol pengaturan dan peta di sudut layar, bisa diklik atau disentuh
        SpriteRenderer gearBg, petaBg, gearG, petaG; bool sorotGear, sorotPeta;
        SpriteRenderer TombolSudut(float x, string g, string tuts, out SpriteRenderer ikon) { var b = Ui.Gbr_(Gbr.Miring(23, 24, 2, Warna.Tinta, Warna.Krem, 1), hud, x - 2, 3, 15000); ikon = Ui.Gbr_(Gbr.Satu(g), hud, x, 4, 15002); Ui.Tulis(hud, tuts, x + 8, 28, Warna.Emas, 15002); return b; }
        public static bool DiGear { get { return Tombol.Di(452, 0, 28, 38); } }
        public static bool DiPeta { get { return Tombol.Di(424, 0, 28, 38); } }
        public float HudBawah { get { return 22 + tujuanTinggi; } }
        public float HudLebar { get { return tujuanT != null ? tujuanT.lebar + 30 : 0; } }
        void Sorot() { bool a = DiGear, b = DiPeta; if (a != sorotGear) { sorotGear = a; gearBg.sprite = Gbr.Miring(23, 24, 2, a ? Warna.Merah : Warna.Tinta, a ? Warna.Emas : Warna.Krem, 1); } if (b != sorotPeta) { sorotPeta = b; petaBg.sprite = Gbr.Miring(23, 24, 2, b ? Warna.Merah : Warna.Tinta, b ? Warna.Emas : Warna.Krem, 1); } }
        void Update() { Misi.Perbarui(Time.unscaledDeltaTime); }

        public void SegarkanTujuan()
        {
            if (tujuanT == null) return; kreditT.Isi(Simpanan.D.kredit + " KREDIT", Warna.Kuning); var m = Misi.Kini(); string s = m.judul.Length == 0 ? "" : Teks.Bungkus("{k}" + (m.samping ? "SAMPINGAN" : "MISI") + "{/} " + m.judul, 38) + (m.dek != null ? "\n{b}" + Misi.Arah(m) + "{/}" : m.id == "utama" ? "" : "\n{a}Liat menu MISI{/}"); if (s == tujuanLama) return; tujuanLama = s; tujuanT.Isi(s, Warna.Krem);
            bool ada = s.Length > 0; tujuanBg.enabled = tujuanGaris.enabled = ada; if (!ada) { tujuanTinggi = 0; return; } int w = Teks.Panjang(s) + 24, h = s.Split('\n').Length * 11 + 8; tujuanTinggi = h; tujuanBg.sprite = Gbr.Miring(w, h, -4, Warna.A(Warna.Tinta, 0.82f), Warna.A(Warna.Tinta, 0.82f), 0); tujuanGaris.sprite = Gbr.Miring(4, h, -4, m.samping ? Warna.Toska : Warna.Merah, Warna.Merah, 0);
        }

        void Ajak(string s, Vector3 dunia)
        {
            if (s == null) { ajakan.gameObject.SetActive(false); return; }
            ajakan.gameObject.SetActive(true); string f = "{k}Z{/} " + s; int w = Teks.Panjang(f) + 18; ajakBg.sprite = Gbr.Miring(w, 17, 6, Warna.Tinta, Warna.Koral, 1); ajakTeks.Isi(f, Warna.Krem); var p = Suasana.I.KeUi(dunia); ajakan.localPosition = Ui.P(Mathf.Round(p.x - w / 2f), Mathf.Round(p.y - 22 + Mathf.Sin(Time.unscaledTime * 5) * 1.5f));
        }

        public IEnumerator Jalan()
        {
            Jalan_ = true;
            while (Jalan_)
            {
                yield return null; float dt = Time.deltaTime; if (Naskah.Jalan_ || Percakapan.Aktif) continue; Simpanan.D.waktu += dt; lindung -= dt; dekT += dt; SegarkanTujuanKredit(); Sorot(); tujuanTik -= dt; if (tujuanTik < 0) { tujuanTik = 0.25f; SegarkanTujuan(); }
                if (Tombol.Klik && DiGear) Tombol.Menu = true; else if (Tombol.Klik && DiPeta) Tombol.Peta = true; bool diHud = DiGear || DiPeta || Tombol.Di(0, 0, 200, 26 + tujuanTinggi); if (Tombol.Klik && !DiGear && !DiPeta && diHud) { Tombol.Habiskan(); Pemain.jalan = false; Ajak(null, Vector3.zero); yield return MenuUtama.Buka(1); continue; }
                // gerak
                var a = Tombol.Arah; if (Tombol.PakaiMouse && Tombol.TahanKlik && Dekat == null && !diHud) { var q = Suasana.I.KeUi(Pemain.transform.position + Vector3.up); var v = Tombol.Kursor - q; if (v.magnitude > 14) { a = new Vector2(v.x, -v.y * 1.6f).normalized; } }
                bool gerak = a.sqrMagnitude > 0.02f; Pemain.jalan = gerak; if (!gerak) Pemain.laju = 1f; if (gerak)
                {
                    float l = Tombol.Lari ? 13f : 8.5f; Pos += new Vector3(a.x, 0, a.y) * l * dt; Pos = Kapal.I.Geser(Pos, Lantai); Pemain.Hadap(a.x, a.y); Pemain.laju = Tombol.Lari ? 1.45f : 1f; Pasang(false);
                    debu -= dt; if (debu < 0) { debu = Tombol.Lari ? 0.2f : 0.32f; Suara.Efek("langkah", Random.Range(0.85f, 1.15f), 0.35f); if (Tombol.Lari) Layar.I.Muncrat(Pemain.transform.position + Vector3.up * 0.1f, 3, new List<Color32> { Warna.Abu2, Warna.Krem }, 1.6f, 4f, 0.13f, 0.35f); }
                }
                CariDekat(); GerakMusuh(dt); if (tarungBaru != null) { var m = tarungBaru; tarungBaru = null; yield return Bentrok(m, 0); continue; }
                if (DekatMusuh != null) Ajak("TIPU DULU", DekatMusuh.aktor.Kepala); else if (Dekat != null) Ajak(Dekat.label, Dekat.aktor != null ? Dekat.aktor.Kepala : Dekat.pos + Vector3.up * (Dekat.jenis == "lift" ? 6.6f : 3.6f)); else Ajak(null, Vector3.zero);
                if (Tombol.Oke || (Tombol.Klik && (Dekat != null || DekatMusuh != null) && Tombol.PakaiMouse && KenaAjak()))
                {
                    if (DekatMusuh != null) { var m = DekatMusuh; Tombol.Habiskan(); Ajak(null, Vector3.zero); Pemain.jalan = false; int h = 0; Naskah.Jalan_ = true; yield return Tipu.Kilat(m.aktor.aset.Substring(6), x => h = x); Naskah.Jalan_ = false; if (h != 0) yield return Bentrok(m, h); else lindung = 1f; continue; }
                    if (Dekat != null) { var t = Dekat; Tombol.Habiskan(); Ajak(null, Vector3.zero); Pemain.jalan = false; yield return Pakai(t); continue; }
                }
                if (Tombol.Menu || Tombol.Batal) { Tombol.Habiskan(); Pemain.jalan = false; Ajak(null, Vector3.zero); yield return MenuUtama.Buka(); continue; }
                if (Tombol.Peta) { Tombol.Habiskan(); Pemain.jalan = false; Ajak(null, Vector3.zero); yield return PetaKapal.Buka(); }
            }
        }
        bool KenaAjak() { var p = Suasana.I.KeUi(Dekat != null && DekatMusuh == null ? (Dekat.aktor != null ? Dekat.aktor.Tengah : Dekat.pos + Vector3.up * 2) : DekatMusuh.aktor.Tengah); return Vector2.Distance(p, Tombol.Kursor) < 46; }
        int kreditLama = -1; void SegarkanTujuanKredit() { if (kreditLama != Simpanan.D.kredit) { kreditLama = Simpanan.D.kredit; SegarkanTujuan(); } }

        void CariDekat()
        {
            Dekat = null; float m = 99; var p = Pemain.transform.position; foreach (var t in Kapal.I.titik) { if (t.dek.lantaiKe != Lantai || t.jenis == "hias" || !t.Aktif) continue; float d = Vector3.Distance(new Vector3(p.x, t.pos.y, p.z), t.pos); if (d < t.jangkau && d < m) { m = d; Dekat = t; } }
            DekatMusuh = null; if (lindung > 0) return; m = 5.2f; foreach (var q in Kapal.I.musuh) { if (q.dek.lantaiKe != Lantai || !q.aktor.gameObject.activeInHierarchy || AturanGame.I.Tarung(q.tarung).bos) continue; float d = Vector3.Distance(p, q.aktor.transform.position); if (d < m) { m = d; DekatMusuh = q; } } if (DekatMusuh != null && Dekat != null && Vector3.Distance(p, Dekat.pos) < 1.8f) DekatMusuh = null;
        }
        MusuhPeta tarungBaru;
        void GerakMusuh(float dt)
        {
            var p = Pemain.transform.position; foreach (var m in Kapal.I.musuh)
            {
                if (m.dek.lantaiKe != Lantai || !m.aktor.gameObject.activeInHierarchy) continue; var q = m.aktor.transform.position; float d = Vector3.Distance(p, q); bool bos = AturanGame.I.Tarung(m.tarung).bos; if (d < 1.7f && lindung <= 0) { tarungBaru = m; return; } if (bos) continue;
                m.t += dt; Vector3 ke; bool lihat = d < 7.5f && lindung <= 0 && Vector3.Distance(p, m.asal) < 13f; if (lihat && !m.kejar) { m.kejar = true; Layar.I.Angka("!", m.aktor.Kepala, Warna.Koral, 2, 0.8f); Suara.Efek("emo"); } if (!lihat) m.kejar = false;
                ke = m.kejar ? p : m.asal + new Vector3(Mathf.Sin(m.t * 0.5f + m.arah) * 4f, 0, Mathf.Cos(m.t * 0.37f + m.arah) * 2.2f); var v = ke - q; if (v.magnitude > 0.2f) { float l = m.kejar ? 5.2f : 1.8f; var n = q + v.normalized * l * dt; n = Kapal.I.Geser(n, Lantai, 0.5f); n.z = Mathf.Clamp(n.z, 1, 24); m.aktor.transform.position = n; m.aktor.Hadap(v.x, v.z); }
            }
        }

        IEnumerator Bentrok(MusuhPeta m, int tipu)
        {
            Ajak(null, Vector3.zero); Pemain.jalan = false; bool menang = false; hud.gameObject.SetActive(false); string l = "sebelum_" + m.tarung; if (Naskah.I.Ada(l) && !Simpanan.Ada(l)) { Simpanan.Set(l); yield return Naskah.I.Jalan(l); }
            yield return LayarTarung.I.Mulai(m.tarung, x => menang = x, tipu, m.aktor.gameObject);
            while (!menang) { bool ulang = false; yield return MenuUtama.LayarKalah(x => ulang = x); if (!ulang) { Permainan.I.KeJudul(); yield break; } Simpanan.Pulih(); yield return LayarTarung.I.Mulai(m.tarung, x => menang = x, 0, m.aktor.gameObject); }
            Simpanan.Set(m.bendera); Kapal.I.Segarkan(); lindung = 2f; hud.gameObject.SetActive(true); Suara.Musik(DekKini.musik); l = "sesudah_" + m.tarung; if (Naskah.I.Ada(l) && !Simpanan.Ada(l)) { Simpanan.Set(l); yield return Naskah.I.Jalan(l); Kapal.I.Segarkan(); }
        }

        public IEnumerator Pakai(Titik t)
        {
            if (t.aktor != null && t.id != "kucing") { float dx = Pos.x - t.pos.x, dz = Pos.z - t.pos.z; t.aktor.Hadap(dx, dz * 0.7f); if (t.aktor.arah == 'b') t.aktor.arah = 'd'; Pemain.Hadap(-dx, -dz); }
            switch (t.jenis)
            {
                case "orang": case "benda": yield return Naskah.I.Jalan(t.naskah); Kapal.I.Segarkan(); SegarkanTujuan(); break;
                case "barang": { Simpanan.Set("ambil_" + t.id); Simpanan.Beri(t.id, 1); Layar.I.Muncrat(t.pos + Vector3.up, 14, Gbr.WarnaDari("barang/" + t.id, 8), 4f); Kapal.I.Segarkan(); var b = AturanGame.I.Barang(t.id); yield return MenuUtama.LayarDapat(b); if (Naskah.I.Ada("koleksi_" + Simpanan.Koleksi)) yield return Naskah.I.Jalan("koleksi_" + Simpanan.Koleksi); Misi.CekSamping(); break; }
                case "lift": yield return Lift(t); break;
                case "tangga": yield return Naik(t.pos.x, t.id == "atas" ? Lantai - 1 : Lantai + 1, 2.2f); break;
            }
        }
        IEnumerator Lift(Titik t)
        {
            var l = new List<Titik>(); foreach (var q in Kapal.I.titik) if (q.jenis == "lift" && q.id == t.id) l.Add(q); l.Sort((x, y) => x.dek.lantaiKe.CompareTo(y.dek.lantaiKe)); var o = new List<string>(); int kini = 0, mau = Misi.LantaiLift(Misi.Kini()), pas = -1; for (int i = 0; i < l.Count; i++) { o.Add("Lt." + (5 - l[i].dek.lantaiKe) + "  " + l[i].dek.nama + (l[i] == t ? "  {k}(di sini){/}" : l[i].dek.lantaiKe == mau ? "  {r}! misi{/}" : "")); if (l[i] == t) kini = i; if (l[i].dek.lantaiKe == mau) pas = i; } if (pas >= 0) kini = pas;
            int h = -1; yield return Percakapan.I.Pilih("Lift. Bunyinya jangan didengerin.", o, x => h = x, kini, true); if (h < 0 || l[h] == t) yield break; yield return Naik(l[h].pos.x, l[h].dek.lantaiKe, 2.6f);
        }
        // naik turun tanpa loading: kamera ikut nembus lambung kapal
        IEnumerator Naik(float x, int ke, float d)
        {
            Naskah.Jalan_ = true; int dari = Lantai; Suara.Efek("lift"); var a = Pemain.transform.position; Pemain.Sembunyi(true); var ka = Suasana.I.Fokus; Lantai = ke; Pos = new Vector3(x, 0, Kapal.Dalam - 3.4f); DekKini = Kapal.I.DekDi(x, ke); var kb = TitikKamera(); Suasana.I.Cahaya(DekKini.matahari, DekKini.kuat, DekKini.sekitar, DekKini.kabut); int n = Mathf.Abs(ke - dari);
            yield return Gerak.Jalan(Mathf.Max(0.9f, d * 0.45f * n), t => { float e = Mathf.SmoothStep(0, 1, t); var f = Vector3.Lerp(ka, kb, e); int lt = Mathf.RoundToInt(-(f.y - 2f) / Kapal.TinggiLantai); Kapal.I.Tampilkan(f.x, Mathf.Clamp(lt, 0, 4), Mathf.Clamp(lt + (-(f.y - 2f) / Kapal.TinggiLantai > lt ? 1 : -1), 0, 4)); Suasana.I.Arahkan(f, 60f); });
            Suara.Efek("ding"); Pemain.Sembunyi(false); Pasang(false); Suara.Musik(DekKini.musik); Naskah.Jalan_ = false; lindung = 1f;
        }
        public IEnumerator Teleport(Dek d, float x, float z, Transform buang = null) { yield return Layar.I.Tutup(0.4f); if (buang != null) Destroy(buang.gameObject); Lantai = d.lantaiKe; Pos = Kapal.I.Geser(new Vector3(d.x + x, 0, z), Lantai); Pasang(true); lindung = 1.5f; yield return Layar.I.Buka(0.35f); }
        public void Lindungi(float d) { lindung = d; }
        public void HudTampil(bool b) { if (hud != null) hud.gameObject.SetActive(b); }
    }
}
