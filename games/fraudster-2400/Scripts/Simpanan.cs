using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    [System.Serializable]
    public class DataSimpan
    {
        public List<string> bendera = new List<string>(), anggota = new List<string>(), barangId = new List<string>(), pamungkas = new List<string>(); public List<int> barangN = new List<int>(), hp = new List<int> { -1, -1, -1, -1 }, sp = new List<int> { -1, -1, -1, -1 };
        public int kredit = 15, level = 1, exp, jujur, galat, menang, es; public string pemimpin = "silas"; public float x, z, waktu; public int lantai; public string tujuan = "", lacak = ""; public List<string> utas = new List<string>();
    }

    public static class Simpanan
    {
        public static DataSimpan D = new DataSimpan(); const string Kunci = "fraudster_simpan_1";
        public static bool Goyang = true, Sensor; public static float LajuTeks = 1f, LajuTarung = 1f;
        public static readonly string[] Urut = { "silas", "kenji", "boris", "nova" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { D = new DataSimpan(); Goyang = PlayerPrefs.GetInt("fr_goyang", 1) == 1; Sensor = PlayerPrefs.GetInt("fr_sensor", 0) == 1; LajuTeks = PlayerPrefs.GetFloat("fr_teks", 1f); LajuTarung = PlayerPrefs.GetFloat("fr_laju", 1f); }
        public static void SimpanOpsi() { PlayerPrefs.SetInt("fr_goyang", Goyang ? 1 : 0); PlayerPrefs.SetInt("fr_sensor", Sensor ? 1 : 0); PlayerPrefs.SetInt("fr_tunjuk", Misi.Penunjuk ? 1 : 0); PlayerPrefs.SetFloat("fr_teks", LajuTeks); PlayerPrefs.SetFloat("fr_laju", LajuTarung); Suara.SimpanVolume(); }

        public static bool AdaSimpanan { get { return PlayerPrefs.HasKey(Kunci); } }
        public static void Simpan() { PlayerPrefs.SetString(Kunci, JsonUtility.ToJson(D)); PlayerPrefs.Save(); }
        public static bool Muat() { try { var d = JsonUtility.FromJson<DataSimpan>(PlayerPrefs.GetString(Kunci)); if (d == null || d.anggota.Count == 0) return false; if (d.utas == null) d.utas = new List<string>(); if (d.lacak == null) d.lacak = ""; for (int i = 0; i < d.bendera.Count; i++) if (d.bendera[i].EndsWith("_teman")) d.bendera[i] = d.bendera[i].Replace("_teman", "_temen"); D = d; return true; } catch (System.Exception) { return false; } }
        public static void Baru() { D = new DataSimpan(); D.anggota.Add("silas"); Beri("es_coklat", 2); }

        public static bool Ada(string b) { return D.bendera.Contains(b); }
        public static void Set(string b) { if (!Ada(b)) D.bendera.Add(b); }
        // "a&b" harus semua, "!a" berarti belum
        public static bool Cocok(string jika, string kecuali)
        {
            if (!string.IsNullOrEmpty(jika)) foreach (var s in jika.Split('&')) if (s[0] == '!' ? Ada(s.Substring(1)) : !Ada(s)) return false;
            if (!string.IsNullOrEmpty(kecuali)) foreach (var s in kecuali.Split('&')) if (Ada(s)) return false;
            return true;
        }
        public static int Punya(string id) { int i = D.barangId.IndexOf(id); return i < 0 ? 0 : D.barangN[i]; }
        public static void Beri(string id, int n) { int i = D.barangId.IndexOf(id); if (i < 0) { D.barangId.Add(id); D.barangN.Add(n); } else D.barangN[i] = Mathf.Max(0, D.barangN[i] + n); }
        public static int Koleksi { get { int n = 0; foreach (var b in AturanGame.I.barang) if (string.IsNullOrEmpty(b.efek) && Punya(b.id) > 0) n++; return n; } }
        public static bool Anggota(string id) { return D.anggota.Contains(id); }
        public static void Gabung(string id) { if (!Anggota(id)) D.anggota.Add(id); D.anggota.Sort((a, b) => System.Array.IndexOf(Urut, a).CompareTo(System.Array.IndexOf(Urut, b))); }

        public static Petarung Hero(string id)
        {
            int i = System.Array.IndexOf(Urut, id); var p = MesinTarung.BuatHero(AturanGame.I, id, D.level, Suit.Jumlah(id)); if (D.hp[i] >= 0) p.hp = Mathf.Min(p.maxHp, D.hp[i]); if (D.sp[i] >= 0) p.sp = Mathf.Min(p.maxSp, D.sp[i]); return p;
        }
        public static void CatatHero(Petarung p) { int i = System.Array.IndexOf(Urut, p.id); D.hp[i] = Mathf.Max(1, p.hp); D.sp[i] = p.sp; }
        public static void Pulih() { for (int i = 0; i < 4; i++) D.hp[i] = D.sp[i] = -1; }
        public static int ButuhExp { get { return AturanGame.I.expPerLevel * D.level; } }
        public static bool TambahExp(int e) { D.exp += e; bool naik = false; while (D.exp >= ButuhExp && D.level < 20) { D.exp -= ButuhExp; D.level++; naik = true; } return naik; }

        static readonly string[] kasar = { "jancok", "ndasmu", "bangsat", "kampret", "anjir", "sialan", "bajingan", "brengsek", "keparat", "tai", "asu", "cok" };
        public static string Saring(string s)
        {
            if (!Sensor) return s; var k = s.Split(' ');
            for (int i = 0; i < k.Length; i++) { var p = k[i].Trim('.', ',', '!', '?', '"', '(', ')').ToLowerInvariant(); if (System.Array.IndexOf(kasar, p) >= 0) k[i] = System.Text.RegularExpressions.Regex.Replace(k[i], p, "MEONG", System.Text.RegularExpressions.RegexOptions.IgnoreCase); }
            return string.Join(" ", k);
        }
    }
}
