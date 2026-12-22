using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Fraudster
{
    // Penerjemah naskah.txt. Semua dialog, pilihan, dan alur cerita ada di file teks itu.
    public class Naskah : MonoBehaviour
    {
        public static Naskah I; public static bool Jalan_; readonly Dictionary<string, List<string>> bagian = new Dictionary<string, List<string>>(); readonly Dictionary<string, Aktor> pemain = new Dictionary<string, Aktor>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; Jalan_ = false; }
        public IEnumerable<string> Label { get { return bagian.Keys; } }
        public List<string> Isi(string l) { return bagian[l]; }
        public bool Ada(string l) { return bagian.ContainsKey(l); }

        void Awake()
        {
            I = this; var t = Resources.Load<TextAsset>("Fraudster/Data/naskah"); if (t == null) { Debug.LogWarning("naskah.txt gak ketemu"); return; } List<string> l = null;
            foreach (var m in t.text.Split('\n')) { var s = m.Trim(); if (s.Length == 0 || s[0] == '#') continue; if (s.StartsWith("==")) { l = new List<string>(); bagian[s.Substring(2).Trim()] = l; } else if (l != null) l.Add(s); }
        }
        static float F(string s) { return float.Parse(s, CultureInfo.InvariantCulture); }

        public IEnumerator Jalan(string label)
        {
            bool luar = !Jalan_; Jalan_ = true; string kini = label; int i = 0; List<string> b; if (!bagian.TryGetValue(kini, out b)) { Debug.LogWarning("Label naskah gak ada: " + kini); Jalan_ = !luar && Jalan_; yield break; }
            while (i < b.Count)
            {
                string s = b[i++]; string lompat = null;
                if (s[0] != '@')
                {
                    if (s[0] == '-' && s.Length > 1 && s[1] == ' ') continue; int k = s.IndexOf(':'); if (k <= 0 || !Percakapan.Kenal(s.Substring(0, k))) { yield return Percakapan.I.Narasi(s); continue; }
                    string siapa = s.Substring(0, k).Trim(), kata = s.Substring(k + 1).Trim(), eks = ""; int p = siapa.IndexOf('('); if (p > 0) { eks = siapa.Substring(p + 1).TrimEnd(')', ' '); siapa = siapa.Substring(0, p).Trim(); }
                    kata = kata.Replace("[kredit]", Simpanan.D.kredit.ToString()).Replace("[koleksi]", Simpanan.Koleksi.ToString()); yield return Percakapan.I.Kata(siapa, eks, kata); continue;
                }
                int sp = s.IndexOf(' '); string c = sp < 0 ? s.Substring(1) : s.Substring(1, sp - 1), v = sp < 0 ? "" : s.Substring(sp + 1).Trim(); var a = v.Split(' ');
                switch (c)
                {
                    case "pilih":
                        {
                            var teks = new List<string>(); var ke = new List<string>(); while (i < b.Count && b[i].StartsWith("- ")) { var o = b[i++].Substring(2); int q = o.LastIndexOf("=>"); string t = o.Substring(0, q).Trim(), r = o.Substring(q + 2).Trim(); int j = t.IndexOf("[jika "); if (j >= 0) { int e = t.IndexOf(']', j); if (!Syarat(t.Substring(j + 6, e - j - 6))) continue; t = t.Remove(j, e - j + 1).Trim(); } teks.Add(t); ke.Add(r); }
                            int h = 0; yield return Percakapan.I.Pilih(v, teks, x => h = x); lompat = ke[h]; break;
                        }
                    case "lompat": lompat = v; break;
                    case "jika": { int q = v.IndexOf("=>"); if (Syarat(v.Substring(0, q).Trim())) lompat = v.Substring(q + 2).Trim(); break; }
                    case "acak": { var o = v.Split(','); lompat = o[Random.Range(0, o.Length)].Trim(); break; }
                    case "selesai": i = b.Count; break;
                    case "jeda": yield return Gerak.Tunggu(F(a[0]), true); break;
                    case "tutup": Percakapan.I.Tutup(); break;
                    case "bisu": Suara.Bisu(true); if (v == "jangkrik") Suara.Efek("jangkrik"); break;
                    case "bunyi": Suara.Bisu(false); break;
                    case "musik": Suara.Bisu(false); Suara.Musik(v); break;
                    case "suara": Suara.Efek(a[0], a.Length > 1 ? F(a[1]) : 1f); break;
                    case "goyang": Suasana.I.Goyang(F(a[0])); break;
                    case "kilat": Layar.I.Kilat(Warna.Krem, 0.8f); break;
                    case "set": foreach (var x in a) Simpanan.Set(x); Kapal.I.Segarkan(); break;
                    case "jujur": Simpanan.D.jujur += int.Parse(v, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture); break;
                    case "beri": { int n = a.Length > 1 ? int.Parse(a[1]) : 1; Simpanan.Beri(a[0], n); if (n > 0) { Suara.Efek("dapat"); Percakapan.I.Tutup(); yield return Layar.I.Pita("Dapet: " + AturanGame.I.Barang(a[0]).nama + (n > 1 ? " x" + n : ""), Warna.Emas, 1f); } break; }
                    case "kredit": { int n = int.Parse(v, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture); Simpanan.D.kredit = Mathf.Max(0, Simpanan.D.kredit + n); Suara.Efek("koin"); Layar.I.PitaBiar((n > 0 ? "+" : "") + n + " kredit", Warna.Kuning, 0.9f); break; }
                    case "suit": { Simpanan.Set("suit_" + a[0] + "_" + a[1]); if (Jelajah.I.Pemain != null && Simpanan.D.pemimpin == a[0]) Jelajah.I.Pemain.PakaiSuit(); Percakapan.I.Tutup(); yield return MenuUtama.LayarSuit(a[0], a[1]); break; }
                    case "tipu": { bool m = false; yield return Tipu.Main_(a[0], x => m = x); int q = v.IndexOf("=>"); if (m && q >= 0) lompat = v.Substring(q + 2).Trim(); break; }
                    case "gabung": Simpanan.Gabung(a[0]); Simpanan.Set(a[0] + "_gabung"); Kapal.I.Segarkan(); Percakapan.I.Tutup(); yield return MenuUtama.LayarGabung(a[0]); break;
                    case "pamungkas": if (!Simpanan.D.pamungkas.Contains(a[0])) Simpanan.D.pamungkas.Add(a[0]); Percakapan.I.Tutup(); yield return Layar.I.Pita("PAMUNGKAS KEBUKA: " + AturanGame.I.Jurus(AturanGame.I.Hero(a[0]).jurus[3]).nama, AturanGame.I.Hero(a[0]).warna, 1.8f); break;
                    case "tujuan": Misi.Ganti(v); Jelajah.I.SegarkanTujuan(); break;
                    case "bab": { Percakapan.I.Tutup(); var q = v.Split('|'); yield return Layar.I.Bab(q[0].Trim(), q.Length > 1 ? q[1].Trim() : "", q.Length > 2 ? Warna.Hex(q[2].Trim()) : Warna.Merah); break; }
                    case "tarung": { Percakapan.I.Tutup(); bool m = false; yield return LayarTarung.I.Mulai(a[0], x => m = x); if (!m) { while (!m) { bool ulang = false; yield return MenuUtama.LayarKalah(x => ulang = x); if (!ulang) { Permainan.I.KeJudul(); yield break; } Simpanan.Pulih(); yield return LayarTarung.I.Mulai(a[0], x => m = x); } } break; }
                    case "pulih": Simpanan.Pulih(); break;
                    case "simpan": Jelajah.I.CatatPosisi(); Simpanan.Simpan(); Percakapan.I.Tutup(); yield return Layar.I.Pita("Kesimpen. Aman, gak bakal diunggah Vesper.", Warna.Hijau, 1.1f); break;
                    case "toko": Percakapan.I.Tutup(); yield return Toko.Buka(); break;
                    case "cukur": { Percakapan.I.Tutup(); int n = 0; yield return MainCukur.Main_(a[0] == "lomba", x => n = x); Simpanan.D.bendera.RemoveAll(x => x.StartsWith("cukur_")); Simpanan.Set(n >= 80 ? "cukur_bagus" : n >= 45 ? "cukur_lumayan" : "cukur_ancur"); break; }
                    case "tutup_layar": Percakapan.I.Tutup(); yield return Layar.I.Tutup(); break;
                    case "buka_layar": yield return Layar.I.Buka(); break;
                    case "pindah": Jelajah.I.Pindah(a[0], F(a[1]), F(a[2])); Kapal.I.Segarkan(); break;
                    case "kamera": if (v == "balik") Jelajah.I.KameraBebas = false; else { Jelajah.I.KameraBebas = true; var d = Jelajah.I.DekKini; Suasana.I.Arahkan(new Vector3(d.x + F(a[0]), d.Y + 2f, F(a[1])), a.Length > 2 ? F(a[2]) : 3f); } break;
                    case "muncul": { var d = Jelajah.I.DekKini; var k = Aktor.Buat(a[1], d.akar.transform, new Vector3(F(a[2]), 0, F(a[3]))); if (pemain.ContainsKey(a[0]) && pemain[a[0]] != null) Destroy(pemain[a[0]].gameObject); pemain[a[0]] = k; if (a.Length > 4) k.Hadap(a[4] == "kiri" ? -1 : 1, 0); Layar.I.Muncrat(k.Tengah, 8, new List<Color32> { Warna.Krem, Warna.Abu2 }, 3f); break; }
                    case "jalan": { var k = Cari(a[0]); if (k == null) break; var d = Jelajah.I.DekKini; var ke = new Vector3(d.x + F(a[1]), d.Y, F(a[2])); bool tunggu = a.Length < 4; var co = StartCoroutine(JalanKe(k, ke, 7f)); if (tunggu) yield return co; break; }
                    case "hadap": { var k = Cari(a[0]); if (k != null) { if (a[1] == "atas") k.arah = 'b'; else if (a[1] == "bawah") k.arah = 'd'; else { k.arah = 's'; k.balik = a[1] == "kiri"; } } break; }
                    case "hilang": { var k = Cari(a[0]); if (k == null) break; if (pemain.ContainsKey(a[0])) { Layar.I.Muncrat(k.Tengah, 10, new List<Color32> { Warna.Krem, Warna.Lila2 }, 4f); Destroy(k.gameObject); pemain.Remove(a[0]); } break; }
                    case "emo": { var k = Cari(a[0]); if (k != null) { Layar.I.Angka(a[1], k.Kepala, a[1] == "!" ? Warna.Kuning : Warna.Krem, 2, 1.1f); Suara.Efek("emo"); } break; }
                    case "komentar": StartCoroutine(Layar.I.Komentar(int.Parse(v))); break;
                    case "pita": Percakapan.I.Tutup(); yield return Layar.I.Pita(v, Warna.Emas, 1.6f); break;
                    case "tamat": Percakapan.I.Tutup(); yield return Penutup.Tamat(v); Permainan.I.KeJudul(); yield break;
                    default: Debug.LogWarning("Perintah naskah gak dikenal: " + s); break;
                }
                if (lompat != null) { if (!bagian.TryGetValue(lompat, out b)) { Debug.LogWarning("Label naskah gak ada: " + lompat); break; } kini = lompat; i = 0; }
            }
            if (luar) { Percakapan.I.Tutup(); Suara.Bisu(false); foreach (var k in pemain.Values) if (k != null) Destroy(k.gameObject); pemain.Clear(); if (Jelajah.I != null) Jelajah.I.KameraBebas = false; if (Misi.AdaKartu) { yield return Gerak.Tunggu(0.25f, true); yield return Misi.Kartu(); } else Misi.CekSamping(); if (Jelajah.I != null) { Jelajah.I.HudTampil(Permainan.Layar_ == "main" && !LayarTarung.I.Aktif); Jelajah.I.SegarkanTujuan(); } Jalan_ = false; }
        }

        static bool Syarat(string s)
        {
            foreach (var p in s.Split('&'))
            {
                var q = p.Trim(); int k = q.IndexOf(">="); if (k > 0) { string n = q.Substring(0, k).Trim(); int v = int.Parse(q.Substring(k + 2)); int x = n == "jujur" ? Simpanan.D.jujur : n == "kurang" ? (Simpanan.D.jujur < 9 ? 1 : 0) : n == "kredit" ? Simpanan.D.kredit : n == "koleksi" ? Simpanan.Koleksi : n == "galat" ? Simpanan.D.galat : n == "level" ? Simpanan.D.level : n == "kumis" ? Simpanan.D.bendera.FindAll(z => z.StartsWith("kumis_")).Count : n == "anggota" ? Simpanan.D.anggota.Count : n == "suit" ? Suit.Total : n == "es" ? Simpanan.D.es : 0; if (x < v) return false; }
                else if (!Simpanan.Cocok(q, null)) return false;
            }
            return true;
        }
        Aktor Cari(string id) { Aktor k; if (id == "aku") return Jelajah.I.Pemain; if (pemain.TryGetValue(id, out k) && k != null) return k; foreach (var t in Kapal.I.titik) if (t.aktor != null && t.id == id && t.dek == Jelajah.I.DekKini && t.aktor.gameObject.activeInHierarchy) return t.aktor; return null; }
        public void Umpet(bool b) { foreach (var k in pemain.Values) if (k != null) k.gameObject.SetActive(!b); }
        public static IEnumerator JalanKe(Aktor k, Vector3 ke, float laju)
        {
            if (k == null) yield break; k.jalan = true; k.Hadap(ke.x - k.transform.position.x, ke.z - k.transform.position.z);
            while (k != null && Vector3.Distance(k.transform.position, ke) > 0.08f) { var p = k.transform.position; var d = ke - p; float l = laju * Time.deltaTime; k.transform.position = d.magnitude <= l ? ke : p + d.normalized * l; yield return null; }
            if (k != null) k.jalan = false;
        }
    }
}
