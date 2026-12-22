using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Logika combat murni, tanpa gambar. Layarnya ada di LayarTarung.
    public class Petarung
    {
        public string id, nama, aset;
        public bool hero;
        public DataHero dh; public DataMusuh dm;
        public int hp, maxHp, sp, maxSp, atk, def, spd;
        public int tameng, maxTameng, gas;
        public bool pakaiGas, bertahan, pasang;
        public int jebolSampai = -1;
        public int loyo;                    // sisa ronde ATK turun
        public int ngantuk;                 // hero lewat giliran
        public bool siap;                   // lagi ngumpulin serangan gede
        public int hitung;
        public int tingkatSenjata;
        public Kat terakhir = Kat.Serang;
        public Tipe[] lemah = new Tipe[0];
        public bool[] ketauan = new bool[0];
        public bool Hidup { get { return hp > 0; } }
    }

    public enum Jenis { Ronde, Aksi, Kena, Sembuh, IsiSp, IsiGas, Tameng, Jebol, Pulih, Tumbang, Bangun, Status, Omong, Meter, Kelemahan, Lewat, Utang, Pelan }

    public class Kejadian
    {
        public Jenis jenis;
        public Petarung siapa, target;
        public int nilai;
        public string teks, aksi;
        public bool lemah, galat, ketebak, bareng, jebol;
        public Tipe tipe;
        public List<Petarung> semua;
    }

    public class Perintah
    {
        public Kat kat;
        public DataJurus jurus;
        public DataBarang barang;
        public Petarung target;
        public int gas;
        public bool gertak;
    }

    public class MesinTarung
    {
        public readonly AturanGame a;
        public readonly List<Petarung> hero = new List<Petarung>();
        public readonly List<Petarung> musuh = new List<Petarung>();
        public List<Petarung> urutan = new List<Petarung>();
        public List<Petarung> urutanDepan = new List<Petarung>();
        public int ronde, meter, resonansi, jumlahGalat, utang;
        public bool resonansiAda, resonansiDipakai, panggilanDipakai;
        public Kat? dilarang;               // Syarat & Ketentuan
        public DataTarung data;
        public int gelombang;
        public string aksiHeroTerakhir = "potong", namaAksiTerakhir = "Potong Dikit Aja";
        readonly System.Random rnd;
        readonly List<KeyValuePair<Perintah, KeyValuePair<Petarung, float>>> bom = new List<KeyValuePair<Perintah, KeyValuePair<Petarung, float>>>();

        public MesinTarung(AturanGame aturan, int seed) { a = aturan; rnd = new System.Random(seed); }

        float Acak(float x, float y) { return x + (float)rnd.NextDouble() * (y - x); }
        T Pilih<T>(IList<T> l) { return l[rnd.Next(l.Count)]; }

        public static Petarung BuatHero(AturanGame a, string id, int level, int bagian)
        {
            var d = a.Hero(id); float l = level - 1;
            float ks = 1 + a.suitAtk * bagian;
            var p = new Petarung { id = id, nama = d.nama, aset = id, hero = true, dh = d, tingkatSenjata = Suit.Tingkat(bagian) };
            p.maxHp = Mathf.RoundToInt(d.hp * (1 + a.hpPerLevel * l) * (1 + a.suitHp * bagian)); p.maxSp = d.sp + Mathf.RoundToInt(a.spPerLevel * l);
            p.atk = Mathf.RoundToInt(d.atk * (1 + a.atkPerLevel * l) * ks); p.def = Mathf.RoundToInt(d.def + a.defPerLevel * l); p.spd = d.spd;
            p.hp = p.maxHp; p.sp = p.maxSp; p.gas = 1;
            return p;
        }

        // dunia terbuka: musuh nyesuain jumlah tim dan level, jadi urutan main bebas
        public float SkalaHp = 1f, SkalaAtk = 1f;
        public void Lembek(int kalah) { float k = Mathf.Pow(0.86f, Mathf.Min(kalah, 6)); SkalaHp *= k; SkalaAtk *= k; }
        public void Sesuaikan(int level)
        {
            int n = Mathf.Clamp(hero.Count, 1, 4); SkalaHp = a.skalaHpTim[n - 1] * (1 + a.skalaHpLevel * (level - 1)); SkalaAtk = a.skalaAtkTim[n - 1] * (1 + a.skalaAtkLevel * (level - 1));
        }

        public void PasangGelombang(int g)
        {
            gelombang = g; musuh.Clear(); bom.Clear(); dilarang = null;
            foreach (var id in data.gelombang[g].Split(','))
            {
                var d = a.Musuh(id.Trim());
                var p = new Petarung { id = d.id, nama = d.nama, aset = d.aset, dm = d };
                p.maxHp = p.hp = Mathf.RoundToInt(d.hp * data.kaliHp * SkalaHp); p.atk = Mathf.RoundToInt(d.atk * data.kaliAtk * SkalaAtk);
                p.def = d.def; p.spd = d.spd; p.tameng = p.maxTameng = d.tameng; p.lemah = d.lemah; p.ketauan = new bool[d.lemah.Length];
                musuh.Add(p);
            }
            if (musuh.Count > 1)
                for (int i = 0; i < musuh.Count; i++)
                {
                    int sama = musuh.FindAll(m => m.id == musuh[i].id).Count;
                    if (sama > 1) musuh[i].nama = musuh[i].dm.nama + " " + (char)('A' + musuh.GetRange(0, i).FindAll(m => m.id == musuh[i].id).Count);
                }
            urutanDepan.Clear();
        }

        // hasil nipu sebelum tarung: 1 = musuh ketipu, -1 = ketauan
        public void Tipuan(int h)
        {
            if (h > 0) { foreach (var m in musuh) { m.tameng = Mathf.Max(1, m.tameng - 1); for (int i = 0; i < m.ketauan.Length; i++) m.ketauan[i] = true; } foreach (var x in hero) x.gas = Mathf.Min(5, x.gas + 1); }
            else if (h < 0) foreach (var x in hero) x.gas = 0;
        }

        public void PulihAntarGelombang()
        {
            foreach (var h in hero)
            {
                h.hp = Mathf.Min(h.maxHp, h.hp + Mathf.RoundToInt(h.maxHp * a.pulihAntarGelombang));
                h.sp = Mathf.Min(h.maxSp, h.sp + Mathf.RoundToInt(h.maxSp * a.pulihAntarGelombang));
                h.bertahan = h.pasang = false; h.ngantuk = 0;
            }
        }

        public bool Menang { get { return musuh.TrueForAll(m => !m.Hidup); } }
        public bool Kalah { get { return hero.TrueForAll(h => !h.Hidup); } }
        public List<Petarung> HeroHidup { get { return hero.FindAll(h => h.Hidup); } }
        public List<Petarung> MusuhHidup { get { return musuh.FindAll(h => h.Hidup); } }
        public bool LagiJebol(Petarung m) { return m.jebolSampai >= ronde; }

        List<Petarung> Urutkan()
        {
            var l = new List<KeyValuePair<float, Petarung>>();
            foreach (var h in hero) if (h.Hidup) l.Add(new KeyValuePair<float, Petarung>(h.spd + Acak(0, 4), h));
            foreach (var m in musuh) if (m.Hidup)
                    for (int i = 0; i < m.dm.aksi; i++) l.Add(new KeyValuePair<float, Petarung>(m.spd * (i == 0 ? 1f : 0.45f) + Acak(0, 4), m));
            l.Sort((x, y) => y.Key.CompareTo(x.Key));
            return l.ConvertAll(x => x.Value);
        }

        public List<Kejadian> MulaiRonde()
        {
            var k = new List<Kejadian>();
            ronde++;
            k.Add(new Kejadian { jenis = Jenis.Ronde, nilai = ronde });
            if (resonansi > 0) resonansi--;
            foreach (var h in hero)
            {
                if (!h.Hidup) continue;
                h.sp = Mathf.Min(h.maxSp, h.sp + 4);
                if (!h.pakaiGas) h.gas = Mathf.Min(5, h.gas + 1);
                h.pakaiGas = false;
            }
            foreach (var m in musuh)
            {
                if (!m.Hidup) continue;
                if (m.jebolSampai >= 0 && m.jebolSampai < ronde)
                {
                    m.jebolSampai = -1; m.tameng = m.maxTameng;
                    k.Add(new Kejadian { jenis = Jenis.Pulih, siapa = m, nilai = m.tameng });
                }
                if (m.loyo > 0) m.loyo--;
            }
            urutan = urutanDepan.Count > 0 ? urutanDepan.FindAll(p => p.Hidup) : Urutkan();
            foreach (var h in hero) if (h.Hidup && !urutan.Contains(h)) urutan.Add(h);
            urutan.RemoveAll(p => !p.hero && LagiJebol(p));
            urutanDepan = Urutkan();
            if (data != null && dilarang.HasValue) dilarangSisa--;
            if (dilarangSisa <= 0) dilarang = null;
            return k;
        }
        int dilarangSisa;

        public Petarung Berikutnya()
        {
            while (urutan.Count > 0)
            {
                var p = urutan[0]; urutan.RemoveAt(0);
                if (!p.Hidup || (!p.hero && LagiJebol(p))) continue;
                if (p.hero) { p.bertahan = false; p.pasang = false; }
                return p;
            }
            return null;
        }

        // ---------- Tebakan Vesper ----------
        public List<Kat> Tebak(Petarung h)
        {
            var l = new List<Kat>();
            Kat utama = h.terakhir;
            bool cukup = false;
            foreach (var id in h.dh.jurus) { var j = a.Jurus(id); if (j.serangan && !j.pamungkas && h.sp >= Biaya(h, j)) cukup = true; }
            if (h.hp < h.maxHp * 0.35f) utama = Kat.Bertahan;
            else if (h.id == "nova" && h.sp >= 16 && hero.Exists(x => x.hp < x.maxHp * 0.5f)) utama = Kat.Jurus;
            else if (cukup && musuh.Exists(m => m.Hidup && LagiJebol(m))) utama = Kat.Jurus;
            l.Add(utama);
            if (resonansi > 0)
            {
                var sisa = new List<Kat> { Kat.Serang, Kat.Jurus, Kat.Bertahan }; sisa.Remove(utama);
                l.Add(Pilih(sisa));
            }
            return l;
        }

        public int Biaya(Petarung h, DataJurus j)
        {
            return j.id == "password" && h.tingkatSenjata >= 1 ? j.sp - 4 : j.sp;
        }

        public bool Bisa(Petarung h, DataJurus j) { return h.sp >= Biaya(h, j) && h.gas >= j.gas && dilarang != Kat.Jurus; }

        // ---------- Aksi hero ----------
        public List<Kejadian> AksiHero(Petarung h, Perintah p, List<Kat> tebakan)
        {
            var k = new List<Kejadian>();
            float kt = 1f; bool galat = false, ketebak = false;
            int g = p.gas;
            if (p.kat != Kat.Barang)
            {
                if (p.gertak) { kt = a.kaliGertak; h.gas--; h.pakaiGas = true; TambahMeter(a.meterGertak, k); }
                else if (tebakan.Contains(p.kat)) { kt = a.kaliKetebak; ketebak = true; }
                else
                {
                    kt = a.kaliGalat; galat = true; jumlahGalat++; TambahMeter(a.meterGalat, k);
                    // bakat Silas: tiap berhasil ngibulin tebakan, temen yang Gas-nya paling seret kebagian
                    if (h.id == "silas") { Petarung t = null; foreach (var x in HeroHidup) if (x != h && x.gas < 5 && (t == null || x.gas < t.gas)) t = x; if (t != null) { t.gas++; k.Add(new Kejadian { jenis = Jenis.IsiGas, target = t, nilai = 1, bareng = true }); } }
                }
                h.terakhir = p.kat;
            }
            if (g > 0) { h.gas -= g; h.pakaiGas = true; }
            float kr = resonansi > 0 ? a.kaliResonansi : 1f;

            if (p.kat == Kat.Bertahan)
            {
                h.bertahan = true; h.sp = Mathf.Min(h.maxSp, h.sp + 12);
                k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = h, aksi = "bertahan", teks = "Bertahan", galat = galat, ketebak = ketebak });
                if (galat && h.gas < 5) { h.gas++; k.Add(new Kejadian { jenis = Jenis.IsiGas, target = h, nilai = 1 }); }
                return k;
            }
            if (p.kat == Kat.Barang)
            {
                k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = h, aksi = "barang", teks = p.barang.nama, target = p.target });
                PakaiBarang(p.barang, p.target, k);
                return k;
            }
            if (p.kat == Kat.Serang)
            {
                k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = h, aksi = "serang", teks = "Serang", target = p.target, tipe = h.dh.tipe, galat = galat, ketebak = ketebak });
                for (int i = 0; i < 1 + g; i++) if (p.target.Hidup) Pukul(h, p.target, h.dh.tipe, 1f, kt * kr, galat, ketebak, 1, false, false, k);
                AkhirAksi(k);
                return k;
            }

            var j = p.jurus;
            h.sp -= Biaya(h, j); if (j.gas > 0) { h.gas -= j.gas; h.pakaiGas = true; }
            aksiHeroTerakhir = j.id; namaAksiTerakhir = j.nama;
            var semua = j.sasaran == Sasaran.Semua ? MusuhHidup : j.sasaran == Sasaran.SemuaTeman ? new List<Petarung>(hero) : new List<Petarung> { p.target ?? h };
            k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = h, aksi = j.id, teks = j.nama, target = p.target, semua = semua, tipe = j.tipe, galat = galat, ketebak = ketebak });
            float pg = 1f + a.gasPower * g;
            switch (j.id)
            {
                case "potong":
                case "kelilipan":
                    int n = j.hit + g + (h.tingkatSenjata >= 1 ? 1 : 0);
                    for (int i = 0; i < n; i++) if (p.target.Hidup) Pukul(h, p.target, j.tipe, j.power, kt * kr, galat, ketebak, 1, false, false, k);
                    break;
                case "keramas":
                    BukaKelemahan(p.target, k); TambahMeter(15, k); break;
                case "tatapan":
                    p.target.loyo = 3; k.Add(new Kejadian { jenis = Jenis.Status, target = p.target, teks = "ATK TURUN" }); break;
                case "hotspot":
                    IsiSp(p.target, 18, k); break;
                case "otp":
                    foreach (var m in h.tingkatSenjata >= 2 ? MusuhHidup : new List<Petarung> { p.target }) Mundurin(m, k);
                    break;
                case "pasang":
                    h.pasang = true; k.Add(new Kejadian { jenis = Jenis.Status, target = h, teks = "SABAR" }); break;
                case "minum":
                    foreach (var t in hero)
                    {
                        bool mati = !t.Hidup;
                        int v = Mathf.RoundToInt(j.power * kt * kr * (1 + a.gasHeal * g));
                        t.hp = Mathf.Min(t.maxHp, t.hp + v);
                        if (mati) k.Add(new Kejadian { jenis = Jenis.Bangun, target = t, bareng = true });
                        k.Add(new Kejadian { jenis = Jenis.Sembuh, target = t, nilai = v, bareng = true });
                        if (h.tingkatSenjata >= 2 && t.gas < 5) t.gas++;
                    }
                    break;
                case "sebentar":
                    bom.Add(new KeyValuePair<Perintah, KeyValuePair<Petarung, float>>(p, new KeyValuePair<Petarung, float>(h, kt * kr * pg)));
                    k.Add(new Kejadian { jenis = Jenis.Status, target = p.target, teks = "SEBENTAR..." }); break;
                default:
                    foreach (var m in semua)
                    {
                        if (j.id == "format") { m.siap = false; }
                        if (j.id == "lampu") BukaKelemahan(m, k);
                        int potong = j.id == "ketok" ? (h.tingkatSenjata >= 2 ? 3 : 2) : 1;
                        Pukul(h, m, j.tipe, j.power * pg, kt * kr, galat, ketebak, potong, semua.Count > 1, j.id == "botak", k);
                        if (j.id == "botak" && h.tingkatSenjata >= 2 && m.Hidup && !LagiJebol(m)) Jebolin(m, k);
                    }
                    break;
            }
            AkhirAksi(k);
            return k;
        }

        void Mundurin(Petarung m, List<Kejadian> k)
        {
            if (urutan.Remove(m)) urutan.Add(m); else if (urutanDepan.Remove(m)) urutanDepan.Add(m);
            k.Add(new Kejadian { jenis = Jenis.Status, target = m, teks = "TUNGGU 59 DTK" });
        }

        void PakaiBarang(DataBarang b, Petarung t, List<Kejadian> k)
        {
            if (b.efek == "hp") { t.hp = Mathf.Min(t.maxHp, t.hp + b.nilai); k.Add(new Kejadian { jenis = Jenis.Sembuh, target = t, nilai = b.nilai }); }
            else if (b.efek == "sp") IsiSp(t, b.nilai, k);
            else if (b.efek == "gas") { t.gas = Mathf.Min(5, t.gas + b.nilai); k.Add(new Kejadian { jenis = Jenis.IsiGas, target = t, nilai = b.nilai }); }
            else if (b.efek == "bangun")
            {
                if (!t.Hidup) k.Add(new Kejadian { jenis = Jenis.Bangun, target = t });
                t.hp = Mathf.Max(t.hp, Mathf.RoundToInt(t.maxHp * b.nilai / 100f)); k.Add(new Kejadian { jenis = Jenis.Sembuh, target = t, nilai = Mathf.RoundToInt(t.maxHp * b.nilai / 100f) });
            }
        }

        void IsiSp(Petarung t, int v, List<Kejadian> k) { t.sp = Mathf.Min(t.maxSp, t.sp + v); k.Add(new Kejadian { jenis = Jenis.IsiSp, target = t, nilai = v }); }

        void BukaKelemahan(Petarung m, List<Kejadian> k)
        {
            for (int i = 0; i < m.ketauan.Length; i++) m.ketauan[i] = true;
            k.Add(new Kejadian { jenis = Jenis.Kelemahan, target = m, bareng = true });
        }

        public void TambahMeter(int v, List<Kejadian> k)
        {
            meter = Mathf.Min(100, meter + v);
            k.Add(new Kejadian { jenis = Jenis.Meter, nilai = meter, bareng = true });
        }

        public int PerkiraanDamage(Petarung h, Petarung m, Perintah p, List<Kat> tebakan)
        {
            Tipe t = p.kat == Kat.Serang ? h.dh.tipe : p.jurus.tipe;
            float pw = p.kat == Kat.Serang ? 1f + p.gas : p.jurus.id == "potong" || p.jurus.id == "kelilipan" ? p.jurus.power * (p.jurus.hit + p.gas + (h.tingkatSenjata >= 1 ? 1 : 0)) : p.jurus.power * (1 + a.gasPower * p.gas);
            float kt = p.gertak ? a.kaliGertak : tebakan.Contains(p.kat) ? a.kaliKetebak : a.kaliGalat;
            bool l = System.Array.IndexOf(m.lemah, t) >= 0 && m.ketauan[System.Array.IndexOf(m.lemah, t)];
            float df = p.jurus != null && p.jurus.id == "botak" ? 0 : m.def;
            return Mathf.RoundToInt(h.atk * pw * 100f / (100f + df) * (l ? a.kaliLemah : 1f) * (LagiJebol(m) ? a.kaliJebol : 1f) * kt * (resonansi > 0 ? a.kaliResonansi : 1f));
        }

        void Pukul(Petarung h, Petarung m, Tipe t, float power, float kali, bool galat, bool ketebak, int potong, bool bareng, bool tembus, List<Kejadian> k)
        {
            int il = System.Array.IndexOf(m.lemah, t);
            bool lemah = il >= 0; bool jb = LagiJebol(m);
            float d = h.atk * power * 100f / (100f + (tembus ? 0 : m.def)) * (lemah ? a.kaliLemah : 1f) * (jb ? a.kaliJebol : 1f) * kali * Acak(0.95f, 1.05f);
            int v = Mathf.Max(1, Mathf.RoundToInt(d));
            m.hp = Mathf.Max(0, m.hp - v);
            if (lemah) m.ketauan[il] = true;
            k.Add(new Kejadian { jenis = Jenis.Kena, siapa = h, target = m, nilai = v, tipe = t, lemah = lemah, galat = galat, ketebak = ketebak, bareng = bareng, jebol = jb });
            if (!m.Hidup) { k.Add(new Kejadian { jenis = Jenis.Tumbang, target = m, bareng = bareng }); return; }
            if (lemah && !jb)
            {
                m.tameng = Mathf.Max(0, m.tameng - potong);
                k.Add(new Kejadian { jenis = Jenis.Tameng, target = m, nilai = m.tameng, bareng = true });
                if (m.tameng == 0) Jebolin(m, k);
            }
        }

        void Jebolin(Petarung m, List<Kejadian> k)
        {
            m.tameng = 0; m.jebolSampai = ronde + 1; m.siap = false;
            urutan.RemoveAll(x => x == m); urutanDepan.RemoveAll(x => x == m);
            k.Add(new Kejadian { jenis = Jenis.Jebol, target = m });
            TambahMeter(a.meterJebol, k);
        }

        void AkhirAksi(List<Kejadian> k) { }

        public List<Kejadian> Amuk()
        {
            var k = new List<Kejadian>(); meter = 0;
            int total = 0; foreach (var h in HeroHidup) total += h.atk;
            var l = MusuhHidup;
            k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = HeroHidup[0], aksi = "amuk", teks = "AMUK MASSA", semua = l });
            foreach (var m in l)
            {
                bool jb = LagiJebol(m);
                int v = Mathf.RoundToInt(total * a.amukPower * 100f / (100f + m.def) * (jb ? a.kaliJebol : 1f) * Acak(0.95f, 1.05f));
                m.hp = Mathf.Max(0, m.hp - v);
                k.Add(new Kejadian { jenis = Jenis.Kena, siapa = HeroHidup[0], target = m, nilai = v, tipe = Tipe.Hantam, galat = true, bareng = true, jebol = jb });
                if (!m.Hidup) { k.Add(new Kejadian { jenis = Jenis.Tumbang, target = m, bareng = true }); continue; }
                if (!jb) { m.tameng = Mathf.Max(0, m.tameng - 3); k.Add(new Kejadian { jenis = Jenis.Tameng, target = m, nilai = m.tameng, bareng = true }); if (m.tameng == 0) Jebolin(m, k); }
            }
            k.Add(new Kejadian { jenis = Jenis.Meter, nilai = meter, bareng = true });
            return k;
        }

        public List<Kejadian> Panggil(string siapa)
        {
            var k = new List<Kejadian>(); panggilanDipakai = true;
            k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = HeroHidup[0], aksi = "panggil_" + siapa, teks = siapa == "rex" ? "LIVE DULU" : "CATOK DARURAT" });
            if (siapa == "rex") TambahMeter(30, k);
            else foreach (var h in HeroHidup) { h.gas = Mathf.Min(5, h.gas + 1); k.Add(new Kejadian { jenis = Jenis.IsiGas, target = h, nilai = 1, bareng = true }); }
            return k;
        }

        public List<Kejadian> NyalainArmor()
        {
            resonansi = 3; resonansiDipakai = true;
            return new List<Kejadian> { new Kejadian { jenis = Jenis.Aksi, siapa = HeroHidup[0], aksi = "resonansi", teks = "OVERDRIVE" } };
        }

        // ---------- Aksi musuh ----------
        public List<Kejadian> LewatTidur(Petarung h)
        {
            h.ngantuk--;
            return new List<Kejadian> { new Kejadian { jenis = Jenis.Lewat, siapa = h, teks = "NGANTUK" } };
        }

        Petarung TargetHero()
        {
            var pasang = hero.Find(h => h.Hidup && h.pasang);
            return pasang ?? Pilih(HeroHidup);
        }

        void PukulHero(Petarung m, Petarung h, float power, bool bareng, bool tunggal, List<Kejadian> k)
        {
            if (!h.Hidup) return;
            float d = m.atk * (m.loyo > 0 ? 0.7f : 1f) * power * 100f / (100f + h.def) * Acak(0.95f, 1.05f);
            if (h.bertahan) d *= 0.5f;
            if (h.pasang && tunggal) d *= 0.4f;
            int v = Mathf.Max(1, Mathf.RoundToInt(d));
            h.hp = Mathf.Max(0, h.hp - v);
            k.Add(new Kejadian { jenis = Jenis.Kena, siapa = m, target = h, nilai = v, bareng = bareng, ketebak = h.bertahan });
            TambahMeter(a.meterKena, k);
            if (!h.Hidup) { h.bertahan = h.pasang = false; h.ngantuk = 0; urutan.Remove(h); k.Add(new Kejadian { jenis = Jenis.Tumbang, target = h, bareng = bareng }); }
            else if (h.pasang && tunggal && h.tingkatSenjata >= 1 && m.Hidup)
            {
                k.Add(new Kejadian { jenis = Jenis.Omong, siapa = h, teks = "Gantian." });
                Pukul(h, m, Tipe.Hantam, 0.7f, 1f, false, false, 1, false, false, k);
            }
        }

        Kejadian Aksi(Petarung m, string id, string teks, Petarung t = null, List<Petarung> semua = null)
        {
            return new Kejadian { jenis = Jenis.Aksi, siapa = m, aksi = id, teks = teks, target = t, semua = semua };
        }

        public List<Kejadian> AksiMusuh(Petarung m)
        {
            var k = new List<Kejadian>();
            m.hitung++;
            if (m.dm.omongan != null && m.dm.omongan.Length > 0 && (m.hitung == 1 || rnd.NextDouble() < 0.28))
                k.Add(new Kejadian { jenis = Jenis.Omong, siapa = m, teks = m.dm.omongan[(m.hitung == 1 ? 0 : rnd.Next(m.dm.omongan.Length))] });
            double r = rnd.NextDouble();
            Petarung t = TargetHero();
            switch (m.dm.otak)
            {
                case "gema":
                    k.Add(Aksi(m, r < 0.4 ? "nyontek" : "seruduk", r < 0.4 ? namaAksiTerakhir + " (Salinan)" : m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); break;
                case "satpam":
                    k.Add(Aksi(m, "seruduk", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k);
                    if (t.Hidup && t.gas > 0) { t.gas--; k.Add(new Kejadian { jenis = Jenis.Status, target = t, teks = "BOOST -1 (PARKIR)" }); }
                    break;
                case "pendeta":
                    if (r < 0.4 && MusuhHidup.Exists(x => x.hp < x.maxHp))
                    {
                        var s = MusuhHidup; s.Sort((x, y) => ((float)x.hp / x.maxHp).CompareTo((float)y.hp / y.maxHp));
                        int v = Mathf.RoundToInt(110 * data.kaliHp); s[0].hp = Mathf.Min(s[0].maxHp, s[0].hp + v);
                        k.Add(Aksi(m, "sembuh", "Afirmasi Positif", s[0])); k.Add(new Kejadian { jenis = Jenis.Sembuh, target = s[0], nilai = v });
                    }
                    else { k.Add(Aksi(m, "sinar", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); }
                    break;
                case "kipas":
                    if (r < 0.35) { k.Add(Aksi(m, "angin", "Nomor Tiga", null, HeroHidup)); foreach (var h in HeroHidup) PukulHero(m, h, 0.55f, true, false, k); }
                    else { k.Add(Aksi(m, "seruduk", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); }
                    break;
                case "toilet":
                    k.Add(Aksi(m, "siram", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k);
                    if (t.Hidup && r < 0.35) { int v = Mathf.Min(t.sp, 14); t.sp -= v; k.Add(new Kejadian { jenis = Jenis.Status, target = t, teks = "SP -" + v }); }
                    break;
                case "pendeta_besar":
                    if (m.hitung % 4 == 0)
                    {
                        k.Add(Aksi(m, "seminar", "Seminar 6 Jam", null, HeroHidup));
                        foreach (var h in HeroHidup) PukulHero(m, h, 0.5f, true, false, k);
                        var l = HeroHidup; if (l.Count > 1) { var z = Pilih(l); z.ngantuk = 1; k.Add(new Kejadian { jenis = Jenis.Status, target = z, teks = "NGANTUK" }); }
                    }
                    else if (r < 0.2 && m.hp < m.maxHp * 0.7f)
                    {
                        int v = Mathf.RoundToInt(m.maxHp * 0.05f); m.hp += v; k.Add(Aksi(m, "sembuh", "Snack Satu (Dimakan Sendiri)", m)); k.Add(new Kejadian { jenis = Jenis.Sembuh, target = m, nilai = v });
                    }
                    else { k.Add(Aksi(m, "sinar", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); }
                    break;
                case "minibus":
                    if (m.siap)
                    {
                        m.siap = false; k.Add(Aksi(m, "rem_blong", "REM BLONG", null, HeroHidup)); foreach (var h in HeroHidup) PukulHero(m, h, 1.25f, true, false, k);
                    }
                    else if (r < 0.25) { m.siap = true; k.Add(Aksi(m, "ngetem", "Ngetem Dulu")); k.Add(new Kejadian { jenis = Jenis.Status, target = m, teks = "NGETEM (AWAS)" }); }
                    else { k.Add(Aksi(m, "seruduk", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); }
                    break;
                case "komandan":
                    if (m.siap)
                    {
                        m.siap = false; k.Add(Aksi(m, "panas", "MESIN KEPANASAN", null, HeroHidup)); foreach (var h in HeroHidup) PukulHero(m, h, 1.1f, true, false, k);
                    }
                    else if (m.hitung % 5 == 3)
                    {
                        for (int i = 0; i < 3 && HeroHidup.Count > 0; i++)
                        {
                            var q = TargetHero(); k.Add(new Kejadian { jenis = Jenis.Omong, siapa = m, teks = m.dm.omongan[i] });
                            k.Add(Aksi(m, "seruduk", "Terakhir Ya (" + (i + 1) + ")", q)); PukulHero(m, q, 0.6f, false, true, k);
                        }
                    }
                    else if (r < 0.2) { m.siap = true; k.Add(Aksi(m, "ngetem", "Buka Katup Uap")); k.Add(new Kejadian { jenis = Jenis.Status, target = m, teks = "KATUP KEBUKA (AWAS)" }); }
                    else { k.Add(Aksi(m, "seruduk", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); }
                    break;
                case "vesper":
                case "vesper2":
                    bool galak = m.dm.otak == "vesper2";
                    int f = m.hitung % 6;
                    if (f == 2)
                    {
                        dilarang = rnd.NextDouble() < 0.6 ? Kat.Jurus : Kat.Bertahan; dilarangSisa = 2;
                        k.Add(Aksi(m, "syarat", "Syarat & Ketentuan Berlaku")); k.Add(new Kejadian { jenis = Jenis.Pelan, siapa = m, teks = "Pasal 7: " + (dilarang == Kat.Jurus ? "JURUS" : "BERTAHAN") + " dilarang ronde ini dan ronde depan." });
                    }
                    else if (f == 4)
                    {
                        utang++; k.Add(Aksi(m, "bunga", "Bunga 2% per Hari")); k.Add(new Kejadian { jenis = Jenis.Utang, siapa = m, nilai = utang, teks = "UTANG NUMPUK x" + utang });
                    }
                    else if (f == 0)
                    {
                        k.Add(Aksi(m, "tagihan", "TAGIHAN JATUH TEMPO", null, HeroHidup));
                        foreach (var h in HeroHidup) PukulHero(m, h, 0.75f + 0.13f * Mathf.Min(utang, 5), true, false, k);
                    }
                    else if (galak && r < 0.3)
                    {
                        k.Add(Aksi(m, "kontak", "Akses Kontak Diizinkan", null, HeroHidup));
                        foreach (var h in HeroHidup) if (h.gas > 0) { h.gas--; k.Add(new Kejadian { jenis = Jenis.Status, target = h, teks = "BOOST -1", bareng = true }); }
                        PukulHero(m, t, 0.7f, false, true, k);
                    }
                    else { k.Add(Aksi(m, "sinar", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); }
                    break;
                default:
                    k.Add(Aksi(m, "tembak", m.dm.serangan, t)); PukulHero(m, t, 1f, false, true, k); break;
            }
            return k;
        }

        public List<Kejadian> AkhirRonde()
        {
            var k = new List<Kejadian>();
            foreach (var b in bom)
            {
                var t = b.Key.target; var h = b.Value.Key;
                if (!t.Hidup) { var l = MusuhHidup; if (l.Count == 0) break; t = l[0]; }
                k.Add(new Kejadian { jenis = Jenis.Aksi, siapa = h, aksi = "meledak", teks = "Sebentar Ya: Udah", target = t });
                Pukul(h, t, Tipe.Tembak, b.Key.jurus.power, b.Value.Value, b.Value.Value > 1f, b.Value.Value < 1f, 1, false, false, k);
            }
            bom.Clear();
            return k;
        }
    }
}
