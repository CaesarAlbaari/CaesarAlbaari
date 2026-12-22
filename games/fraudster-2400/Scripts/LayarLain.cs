using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Kedai Big Pop
    public static class Toko
    {
        public static IEnumerator Buka()
        {
            var l = AturanGame.I.barang.FindAll(b => b.harga > 0); int s = 0, lalu = -1; Transform g = null; var bg = Ui.Grup("toko"); Ui.Kotak(bg, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0.5f), 23000); Ui.Gbr_(Gbr.Poligon(270, 270, new[] { new Vector2(0, 0), new Vector2(270, 0), new Vector2(210, 270), new Vector2(0, 270) }, Warna.Merah, Warna.Krem, 3), bg, 0, 0, 23001); Ui.Pola("garis", bg, 0, 0, 200, 270, Warna.A(Warna.Marun, 0.5f), 23002); int w, h; var sp = Gbr.Orang("tokoh/pop", false, out w, out h); Ui.Gbr_(sp, bg, 318, 40, 23003).transform.localScale = new Vector3(3, 3, 1); Teks.Ancaman(bg, "BIG POP", 12, 10, 23010, 4, Warna.Krem, Warna.Kuning, Warna.Tinta); Suara.Efek("ding"); string om = "Kiamat boleh. Ngutang jangan."; int beli = 0; var sil = MenuUtama.PasangSilang(); yield return null;
            while (true)
            {
                if (Tombol.Bawah) { s = (s + 1) % l.Count; Suara.Efek("geser"); } if (Tombol.Atas) { s = (s + l.Count - 1) % l.Count; Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < l.Count; i++) if (Tombol.Di(10, 66 + i * 36, 230, 34)) { s = i; klik = Tombol.Klik; }
                if (Tombol.Oke || klik) { Tombol.Habiskan(); if (Simpanan.D.kredit >= l[s].harga) { Simpanan.D.kredit -= l[s].harga; Simpanan.Beri(l[s].id, 1); if (l[s].id.StartsWith("es_")) Simpanan.D.es++; beli++; Suara.Efek("koin"); om = beli == 1 ? "Enak. Jangan tanya susunya." : beli == 2 ? "Lagi? Dompet lu sehat?" : l[s].id == "balsem" ? "Jangan kena mata. Jangan kena apa-apa." : "Gue suka lu. Dompet lu maksudnya."; } else { Suara.Efek("batal"); om = "Kurang. Gue bilang apa soal ngutang?"; } lalu = -1; }
                if (s != lalu)
                {
                    lalu = s; if (g != null) Object.Destroy(g.gameObject); g = Ui.Grup("isi", bg); for (int i = 0; i < l.Count; i++) { bool z = i == s; Ui.Gbr_(Gbr.Miring(z ? 226 : 210, 31, 8, z ? Warna.Tinta : Warna.Marun, z ? Warna.Emas : Warna.Koral, z ? 2 : 1), g, 6 + (z ? 8 : 0), 66 + i * 36, 23010); Ui.Gbr_(Gbr.Satu("barang/" + l[i].id), g, 22, 66 + i * 36, 23011); Ui.Tulis(g, l[i].nama, 60, 72 + i * 36, Warna.Krem, 23012); Ui.Tulis(g, "{k}" + l[i].harga + "{/} kredit   punya " + Simpanan.Punya(l[i].id), 60, 84 + i * 36, Warna.Abu2, 23012); }
                    Ui.Gbr_(Gbr.Poligon(230, 58, new[] { new Vector2(6, 0), new Vector2(230, 6), new Vector2(224, 58), new Vector2(0, 52) }, Warna.Krem, Warna.Tinta, 2), g, 240, 204, 23010); Ui.Tulis(g, Teks.Bungkus(l[s].keterangan, 34), 254, 212, Warna.Tinta, 23011); Ui.Tulis(g, "Duit: " + Simpanan.D.kredit, 254, 246, Warna.Merah, 23011); int bw = Mathf.Min(200, om.Length * 6 + 18); var ob = Teks.Bungkus(om, 30); Ui.Gbr_(Gbr.Miring(Teks.Panjang(ob) + 16, ob.Split('\n').Length * 11 + 8, 3, Warna.Kuning, Warna.Tinta, 1), g, 262, 14, 23010); Ui.Tulis(g, ob, 272, 19, Warna.Tinta, 23011);
                }
                if (Tombol.Batal || Tombol.Menu) break; yield return null;
            }
            Tombol.Habiskan(); Suara.Efek("batal"); MenuUtama.CopotSilang(sil); Object.Destroy(bg.gameObject);
        }
    }

    // Nyukur orang. Pencet pas jarum di zona hijau; makin lama makin kenceng.
    public static class MainCukur
    {
        public static bool Aktif, Siap; public static float Jarum, Zona, Lebar;
        static readonly string[] bagus = { "RAPI", "MANTAP", "HALUS", "PAS" }, jelek = { "ITU KUPING", "ALIS ILANG", "ADUH", "NANTI TUMBUH LAGI" };
        public static IEnumerator Main_(bool lomba, System.Action<int> hasil)
        {
            Aktif = true; var g = Ui.Grup("cukur"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Biru, 23000); Ui.Pola("garis", g, -64, 0, 608, 270, Warna.A(Warna.H(0x23507A), 0.8f), 23001); var titik = Ui.Gbr_(Gbr.Satu("ui/pola_titik"), g, 0, 0, 23002, Warna.A(Warna.Tinta, 0.6f)); Teks.Ancaman(g, lomba ? "PERANG SALON" : "CUKUR", 12, 10, 23010, 4, Warna.Krem, Warna.Merah, Warna.Emas); string[] kl = { "warga_a", "warga_b", "pip", "grubb_b", "penjaga" }; string k = kl[Random.Range(0, kl.Length)]; var o = Ui.Grup("kepala", g, 150, 66); Ui.Gbr_(Gbr.Potong("tokoh/" + k, 24, 0, 34, 38), o, 0, 0, 23005).transform.localScale = new Vector3(4, 4, 1);
            Ui.Kotak(g, 90, 222, 300, 18, Warna.Tinta, 23010); var z = Ui.Kotak(g, 0, 225, 40, 12, Warna.Hijau, 23011); var z2 = Ui.Kotak(g, 0, 225, 10, 12, Warna.Kuning, 23012); var j = Ui.Kotak(g, 0, 218, 4, 26, Warna.Krem, 23013); var st = Ui.Tulis(g, "", 336, 60, Warna.Krem, 23012); Ui.Tulis(g, "Pencet {k}Z{/} pas jarumnya di ijo. Kuning lebih bagus.", 96, 246, Warna.Krem, 23012); int nilai = 0, lawan = 0, n = lomba ? 8 : 6; Suara.Efek("ding"); yield return null;
            for (int i = 0; i < n; i++)
            {
                float laju = 170 + i * 34, x = Random.Range(0f, 60f), arah = 1; Lebar = Mathf.Max(26, 52 - i * 4); Zona = Random.Range(60f, 296 - Lebar); Ui.Taruh(z, 90 + Zona, 225); Ui.Ukur(z, Lebar, 12); Ui.Taruh(z2, 90 + Zona + Lebar / 2 - 5, 225); st.Isi("Potongan " + (i + 1) + "/" + n + "\n\nNilai: {k}" + nilai + "{/}" + (lomba ? "\nLucien: {r}" + lawan + "{/}" : ""), Warna.Krem); float w = 0;
                while (true) { float dt = Time.unscaledDeltaTime; w += dt; x += arah * laju * dt; if (x > 296) { x = 296; arah = -1; } if (x < 0) { x = 0; arah = 1; } Jarum = x; Siap = true; Ui.Taruh(j, 90 + x, 218); if (Tombol.Oke || Tombol.Klik) break; if (w > 7) break; yield return null; } Siap = false; Tombol.Habiskan();
                float d = Mathf.Abs(x + 2 - (Zona + Lebar / 2)); bool ok = d < Lebar / 2 + 2, sip = d < 8; nilai += sip ? 100 / n + 1 : ok ? 72 / n : 0; if (lomba) lawan += Random.Range(52, 92) / n; string kt = ok ? bagus[Random.Range(0, 4)] : jelek[Random.Range(0, 4)]; var t = Teks.Ancaman(g, kt, 300, 130 + Random.Range(-10, 30), 23030, 2, ok ? Warna.Hijau : Warna.Koral, Warna.Krem, Warna.Tinta); Suara.Efek(ok ? "tebas" : "kena"); if (sip) Suara.Efek("galat"); yield return Gerak.Jalan(0.4f, q => { o.localPosition = Ui.P(150 + Mathf.Sin(q * 40) * (ok ? 1 : 5) * (1 - q), 66); }, true); Object.Destroy(t.gameObject);
            }
            nilai = Mathf.Min(100, nilai); bool menang = !lomba || nilai >= lawan; Teks.Ancaman(g, nilai >= 80 ? "SEMPURNA" : nilai >= 45 ? "LUMAYAN" : "BOTAK SEBELAH", 60, 110, 23040, 5, Warna.Kuning, Warna.Krem, Warna.Merah); Ui.Tulis(g, "Nilai " + nilai + (lomba ? "  Lucien " + lawan : ""), 70, 170, Warna.Krem, 23041, 2); Suara.Efek(nilai >= 45 ? "naik_level" : "kalah"); float w8 = 0; while (w8 < 4 && !((Tombol.Oke || Tombol.Klik) && w8 > 0.6f)) { w8 += Time.unscaledDeltaTime; yield return null; } Tombol.Habiskan(); Object.Destroy(g.gameObject); Aktif = false; if (lomba) { Simpanan.D.bendera.Remove("lomba_menang"); if (menang) Simpanan.Set("lomba_menang"); } hasil(nilai);
        }
    }

    // Peta kapal dibelah: liat posisi, tujuan, dan pindah cepat
    public static class PetaKapal
    {
        const float X0 = 58, Y0 = 40, PM = 1.6f, TL = 36, TR = 30;   // sama kayak ukuran di gambar ui/peta_kapal
        static float Px(float x) { return X0 + x * PM; }
        static float Py(int lt) { return Y0 + lt * TL; }
        public static IEnumerator Buka(System.Action<bool> pindah = null)
        {
            Naskah.Jalan_ = true; float ts = Time.timeScale; Time.timeScale = 0; Suara.Efek("menu"); var g = Ui.Grup("peta"); Ui.Kotak(g, 0, 0, 480, 270, Warna.H(0x241A3A), 26000); var pol = Ui.Pola("titik", g, -64, -64, 640, 420, Warna.A(Warna.Ungu, 0.5f), 26001); Ui.Gbr_(Gbr.Satu("ui/peta_kapal"), g, 0, 0, 26002); Teks.Ancaman(g, "PETA KAPAL", 10, 5, 26020, 2, Warna.Krem, Warna.Merah, Warna.Emas); var sil = MenuUtama.PasangSilang();
            var ds = Kapal.I.dek.FindAll(d => d.lantaiKe < 9 && !Kapal.Terkunci(d)); foreach (var d in Kapal.I.dek) { if (d.lantaiKe >= 9) continue; bool kunci = Kapal.Terkunci(d); if (!kunci && Simpanan.Ada("ke_" + d.id)) continue; Ui.Kotak(g, Px(d.x), Py(d.lantaiKe), d.lebar * PM - 1, TR, Warna.A(Warna.Tinta, 0.78f), 26003); Ui.Tulis(g, kunci ? "dikunci" : "?", Px(d.x) + d.lebar * PM / 2 - (kunci ? 21 : 6), Py(d.lantaiKe) + (kunci ? 11 : 6), Warna.Abu2, 26004, kunci ? 1 : 2); }
            int s = ds.IndexOf(Jelajah.I.DekKini); if (s < 0) s = 0; int lalu = -1; var bk = new SpriteRenderer[4]; for (int i = 0; i < 4; i++) bk[i] = Ui.Kotak(g, 0, 0, 1, 1, Warna.Kuning, 26006); var aku = Ui.Grup("aku", g); Ui.Gbr_(Gbr.Potong("tokoh/" + Simpanan.D.pemimpin, 28, 12, 24, 22), aku, -12, -11, 26009); Ui.Gbr_(Gbr.Poligon(12, 6, new[] { new Vector2(0, 0), new Vector2(12, 0), new Vector2(6, 6) }, Warna.Koral, Warna.Koral, 0), aku, -6, 11, 26009);
            var m = Misi.Kini(); var tj = Ui.Gbr_(Gbr.Satu("ui/tanda"), g, 0, 0, 26010); var td = m.dek != null ? Kapal.I.dek.Find(d => d.id == m.dek) : null; if (td == null) tj.gameObject.SetActive(false);
            // kartu keterangan di kanan bawah
            var kr = Ui.Grup("kartu", g, 286, 134); Ui.Gbr_(Gbr.Poligon(190, 116, new[] { new Vector2(8, 0), new Vector2(190, 4), new Vector2(184, 116), new Vector2(0, 112) }, Warna.Tinta, Warna.Emas, 2), kr, 0, 0, 26012); Ui.Kotak(kr, 14, 7, 160, 72, Warna.Krem, 26013); var gb = Ui.Gbr_(null, kr, 16, 9, 26014); var tn = Ui.Tulis(kr, "?", 88, 32, Warna.Abu2, 26015, 2); var nm = Ui.Tulis(kr, "", 14, 83, Warna.Emas, 26015); var kt = Ui.Tulis(kr, "", 14, 94, Warna.Krem, 26015);
            Ui.Kotak(g, 0, 253, 480, 17, Warna.Tinta, 26011); Ui.Tulis(g, m.judul.Length > 0 ? "{k}" + (m.samping ? "SAMPINGAN" : "MISI") + "{/} " + m.judul : "", 10, 257, Warna.Krem, 26015); Ui.Tulis(g, "{k}Z{/} pindah ke sini  {k}X{/} balik", 288, 257, Warna.Abu2, 26015); float t = 0; Dek ke = null; yield return null;
            while (true)
            {
                t += Time.unscaledDeltaTime; pol.transform.localPosition = Ui.P(-64 + t * 8 % 64, -64 + t * 8 % 64); aku.localPosition = Ui.P(Px(Jelajah.I.Pos.x), Py(Jelajah.I.Lantai) + 11 + Mathf.Round(Mathf.Sin(t * 5) * 1.5f)); if (td != null) Ui.Taruh(tj, Px(td.x + m.x) - 12, Py(td.lantaiKe) - 16 + Mathf.Round(Mathf.Sin(t * 5 + 2) * 2));
                int l0 = s; if (Tombol.Kanan) s = Cari(ds, s, 1, 0); if (Tombol.Kiri) s = Cari(ds, s, -1, 0); if (Tombol.Bawah) s = Cari(ds, s, 0, 1); if (Tombol.Atas) s = Cari(ds, s, 0, -1); bool klik = false; for (int i = 0; i < ds.Count; i++) if (Tombol.Di(Px(ds[i].x), Py(ds[i].lantaiKe), ds[i].lebar * PM, TR)) { s = i; klik = Tombol.Klik; } if (s != l0) Suara.Efek("geser"); var kd = Mathf.Repeat(t, 0.5f) < 0.3f ? Warna.Kuning : Warna.Krem; foreach (var b in bk) b.color = kd;
                if (s != lalu)
                {
                    lalu = s; var d = ds[s]; float x = Px(d.x) - 2, y = Py(d.lantaiKe) - 2, w = d.lebar * PM + 3, h = TR + 4; Ui.Taruh(bk[0], x, y); Ui.Ukur(bk[0], w, 2); Ui.Taruh(bk[1], x, y + h - 2); Ui.Ukur(bk[1], w, 2); Ui.Taruh(bk[2], x, y); Ui.Ukur(bk[2], 2, h); Ui.Taruh(bk[3], x + w - 2, y); Ui.Ukur(bk[3], 2, h);
                    bool pernah = Simpanan.Ada("ke_" + d.id); gb.sprite = pernah ? Gbr.Satu("ui/cuplik_" + d.id) : null; tn.gameObject.SetActive(!pernah); nm.Isi((pernah ? d.nama : "Belum pernah ke sini") + "  {b}" + Misi.Lt(d.lantaiKe) + "{/}", Warna.Emas); int ps = 0; foreach (var q in Kapal.I.titik) if (q.jenis == "barang" && q.dek == d && q.Aktif) ps++;
                    kt.Isi(!pernah ? "Jalan kaki dulu sekali, baru bisa pindah." : (td == d ? "{r}! Misi di sini.{/} " : d == Jelajah.I.DekKini ? "Lu di sini. " : "") + (ps > 0 ? ps + " barang." : "Barangnya abis."), Warna.Krem); string kk = Teks.Bungkus(kt.Mentah, 28); kt.Isi(kk, Warna.Krem);
                }
                if (Tombol.Batal || Tombol.Peta || Tombol.Menu) break; if (Tombol.Oke || klik) { if (Simpanan.Ada("ke_" + ds[s].id)) { if (ds[s] != Jelajah.I.DekKini) { ke = ds[s]; break; } } else Suara.Efek("batal"); } yield return null;
            }
            MenuUtama.CopotSilang(sil); Tombol.Habiskan(); Time.timeScale = ts == 0 && pindah != null ? 0 : 1; if (ke != null) { Suara.Efek("pilih"); Time.timeScale = 1; if (pindah != null) pindah(true); float tx = td == ke ? Mathf.Clamp(m.x - 4, 2, ke.lebar - 2) : ke.lebar / 2; yield return Jelajah.I.Teleport(ke, tx, 10, g); Jelajah.I.SegarkanTujuan(); } else { Suara.Efek("batal"); Object.Destroy(g.gameObject); } if (pindah == null) Naskah.Jalan_ = false;
        }
        static int Cari(List<Dek> l, int s, int dx, int dy) { var a = l[s]; float ax = a.x + a.lebar / 2; int b = s; float m = 1e9f; for (int i = 0; i < l.Count; i++) { if (i == s) continue; var d = l[i]; float x = d.x + d.lebar / 2 - ax; int y = d.lantaiKe - a.lantaiKe; float n; if (dx != 0) { if (y != 0 || x * dx <= 0) continue; n = Mathf.Abs(x); } else { if (y * dy <= 0) continue; n = Mathf.Abs(y) * 1000 + Mathf.Abs(x); } if (n < m) { m = n; b = i; } } return b; }
    }

    // Kredit akhir: daftar semua orang yang lu tipu
    public static class Penutup
    {
        public static bool Aktif;
        static readonly string[,] daftar = { { "tipu_resepsionis", "Resepsionis Jemaat: ngaku petugas dari pusat" }, { "tipu_lelang", "Juru Lelang: jual barang yang udah lu jual" }, { "tipu_sisa", "Pos Kaum Sisa: ngaku tukang servis kipas" }, { "tipu_penjaga", "Penjaga Malam: nyuri sarung tangannya, atas permintaan" }, { "tipu_gerbang", "Gerbang Dermaga: ngaku udah meninggal" }, { "tipu_marge", "Marge: ngaku lupa bawa dompet, kali ke-41" }, { "tipu_vesper", "Lord Vesper: gak nipu. Cuma bilang apa adanya" } };
        public static IEnumerator Tamat(string e)
        {
            Aktif = true; Suara.Musik(e == "jujur" ? "tunas" : e == "padam" ? "sedih" : "judul"); var g = Ui.Grup("tamat"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Tinta, 27000); var d = Simpanan.D; string j = e == "jujur" ? "ENDING JUJUR" : e == "padam" ? "ENDING PADAM" : "ENDING KABUR"; Simpanan.Set("tamat_" + e); PlayerPrefs.SetInt("fr_tamat_" + e, 1); PlayerPrefs.Save(); var s = new System.Text.StringBuilder(); s.Append("{k}BON TERAKHIR{/}\n\nYang ditipu Silas sepanjang jalan:\n\n"); int n = 0; for (int i = 0; i < daftar.GetLength(0); i++) if (Simpanan.Ada(daftar[i, 0])) { s.Append("- " + daftar[i, 1] + "\n"); n++; } if (n == 0) s.Append("- Gak ada. Ini siapa? Ini bukan Silas.\n");
            s.Append("\nJujur            " + d.jujur + " kali\nSalah tebak      " + d.galat + " kali\nMenang tarung    " + d.menang + "\nBagian suit      " + Suit.Total + "/16\nSampah           " + Simpanan.Koleksi + "/13\nWaktu            " + (int)(d.waktu / 60) + " menit\n\n\n\n{k}FRAUDSTER 2400{/}\n\n\nIde dan arahan\nCaesar (FJFZ)\n\nGambar, kode, cerita, musik\nAI (Claude)\n\n\nTerima kasih buat Theo;\nyang gak pernah nagih.\n\n\n\n\nKopi udah lunas.");
            Color w0 = e == "jujur" ? Warna.H(0x3C9A5F) : e == "padam" ? Warna.H(0x4A3A8C) : Warna.Merah; Ui.Kotak(g, 0, 0, 480, 270, w0, 27001); var sin = Ui.Gbr_(Gbr.Satu("ui/pola_sinar"), g, -50, -30, 27002, Warna.A(Warna.Krem, 0.25f)); sin.transform.localScale = new Vector3(1.25f, 1.25f, 1); var kp = Ui.Pola("kartu", g, -64, -64, 640, 420, Warna.A(Warna.Tinta, 0.25f), 27003); Ui.Gbr_(Gbr.Satu("ui/pola_titik"), g, 0, 0, 27004, Warna.A(Warna.Tinta, 0.85f));
            // judul ending, huruf jatuh gede di tengah
            string[] jk = j.Split(' '); var jd = Ui.Grup("jd", g); var j1 = Teks.Ancaman(jd, jk[0], 240 - jk[0].Length * 18, 74, 27010, 5, Warna.Krem, Warna.Tinta, Warna.Emas); Teks.Ancaman(jd, jk[1], 240 - jk[1].Length * 29, 128, 27030, 8, Warna.Emas, Warna.Krem, w0); Suara.Efek("bab"); Layar.I.Kilat(Warna.Krem, 1f); float w = 0, gt = 0; while (w < 3.6f && !(Tombol.Oke && w > 1f)) { w += Time.unscaledDeltaTime; Latar(sin, kp, ref gt); float z = 1 + Mathf.Max(0, 0.5f - w * 4); jd.localScale = new Vector3(z, z, 1); jd.localPosition = Ui.P(240 * (1 - z), 135 * (1 - z)); yield return null; } Tombol.Habiskan(); Object.Destroy(jd.gameObject);
            // bon panjang jalan ke atas, potret gantian di kanan
            var kertas = Ui.Grup("kertas", g); string isi = s.ToString(); float tg = isi.Split('\n').Length * 11 + 60, y = 270; Ui.Kotak(kertas, 5, 6, 262, tg, Warna.A(Warna.Tinta, 0.5f), 27005); Ui.Kotak(kertas, 0, 0, 262, tg, Warna.Krem, 27006); for (int i = 0; i < 22; i++) { Ui.Gbr_(Gbr.Poligon(12, 7, new[] { new Vector2(0, 7), new Vector2(6, 0), new Vector2(12, 7) }, Warna.Krem, Warna.Krem, 0), kertas, i * 12, -6, 27006); Ui.Gbr_(Gbr.Poligon(12, 7, new[] { new Vector2(0, 0), new Vector2(12, 0), new Vector2(6, 7) }, Warna.Krem, Warna.Krem, 0), kertas, i * 12, tg, 27006); } Ui.Tulis(kertas, isi.Replace("{k}", "").Replace("{/}", ""), 22, 26, Warna.Tinta, 27007); var cap = Ui.Gbr_(Gbr.Satu("ui/cap_lunas"), kertas, 134, tg - 62, 27008); cap.transform.localRotation = Quaternion.Euler(0, 0, 8);
            int pk = -1; Transform pot = null; float pt = 0; while (y > -tg - 10) { float dt = Time.unscaledDeltaTime; y -= dt * (Tombol.TahanOke ? 130 : 22); kertas.localPosition = Ui.P(16, y); Latar(sin, kp, ref gt); pt += dt; int k = (int)((270 - y) / (tg + 280) * Simpanan.D.anggota.Count); k = Mathf.Clamp(k, 0, Simpanan.D.anggota.Count - 1); if (k != pk) { pk = k; pt = 0; if (pot != null) Object.Destroy(pot.gameObject); string id = Simpanan.D.anggota[k]; pot = Ui.Grup("pot", g, 480, 30); Ui.Gbr_(Gbr.Siluet("ui/potret_" + id, 144, 0), pot, 7, 6, 27009, Warna.Tinta).transform.localScale = new Vector3(1.5f, 1.5f, 1); Ui.Gbr_(Gbr.Satu("ui/potret_" + id), pot, 0, 0, 27010).transform.localScale = new Vector3(1.5f, 1.5f, 1); } pot.localPosition = Ui.P(480 - 206 * Gerak.KeluarKubik(pt / 0.35f), 32 + Mathf.Sin(pt * 1.8f) * 2); yield return null; }
            yield return Layar.I.Tutup(); Object.Destroy(g.gameObject); Aktif = false;
        }
        static void Latar(SpriteRenderer sin, SpriteRenderer kp, ref float gt) { gt += Time.unscaledDeltaTime; if (gt > 0.13f) { gt = 0; sin.flipX = !sin.flipX; } float t = Time.unscaledTime; Ui.Taruh(kp, -64 + t * 12 % 64, -64 + t * 12 % 64);
        }
    }
}
