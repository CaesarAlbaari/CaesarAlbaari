using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Pintu masuk game. Taruh komponen ini di satu GameObject kosong, sisanya dibangun sendiri.
    public class Permainan : MonoBehaviour
    {
        public static Permainan I; public static string Layar_ = ""; Coroutine utama;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; Layar_ = ""; }

        void Awake()
        {
            I = this; Application.targetFrameRate = 60; Application.runInBackground = true; Time.timeScale = 1; Tombol.Silang = 0;
            foreach (var t in new[] { typeof(Suasana), typeof(Suara), typeof(Layar), typeof(Percakapan), typeof(Kapal), typeof(Jelajah), typeof(Naskah), typeof(LayarTarung), typeof(MenuUtama) }) gameObject.AddComponent(t);
            Kapal.I = GetComponent<Kapal>(); Kapal.I.Susun();
        }
        void Start() { utama = StartCoroutine(Judul()); }
        void Update() { Tombol.Baca(); }

        public void KeJudul() { StopAllCoroutines(); foreach (var m in GetComponents<MonoBehaviour>()) if (m != this && !(m is Suara) && !(m is Suasana)) m.StopAllCoroutines(); UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex); }

        IEnumerator Judul()
        {
            Layar_ = "judul"; Kapal.I.Tampilkan(-999, 0); yield return Panduan.Pembuka(); Suara.Musik("judul"); Kapal.I.Tampilkan(-999, 0); var g = Ui.Grup("judul"); var jauh = Ui.Gbr_(Gbr.Satu("dek/judul_jauh"), g, 0, 0, 10000); jauh.transform.localScale = new Vector3(1.06f, 1.06f, 1); var kpl = Ui.Gbr_(Gbr.Satu("dek/judul_kapal"), g, 0, 0, 10002); var lg = Ui.Gbr_(Gbr.Satu("dek/judul_logo"), g, 0, -90, 10010); Ui.Gbr_(Gbr.Poligon(480, 60, new[] { new Vector2(0, 18), new Vector2(480, 0), new Vector2(480, 60), new Vector2(0, 60) }, Warna.Tinta, Warna.Tinta, 0), g, 0, 214, 10011);
            var sub = Ui.Tulis(g, "KIAMAT BOLEH. NGUTANG JANGAN.", 154, 258, Warna.Abu2, 10020); bool ada = Simpanan.AdaSimpanan; var o = new List<string> { "MULAI" }; if (ada) o.Insert(0, "LANJUT"); o.Add("OPSI");
#if !UNITY_WEBGL && !WEBGL
            o.Add("KELUAR");
#endif
            int s = 0, lalu = -1; float t = 0; var b = new List<Transform>(); var bg = new List<SpriteRenderer>(); var tx = new List<Teks>(); float lb = 96, x0 = 240 - o.Count * lb / 2; for (int i = 0; i < o.Count; i++) { var q = Ui.Grup("o", g, x0 + i * lb, 300); b.Add(q); bg.Add(Ui.Gbr_(null, q, 0, 0, 10015)); tx.Add(Ui.Tulis(q, o[i], 44 - o[i].Length * 3, 7, Warna.Krem, 10020)); }
            if (Layar.I.Tertutup) StartCoroutine(Layar.I.Buka()); 
            while (true)
            {
                float dt = Time.unscaledDeltaTime; t += dt; Ui.Taruh(kpl, Mathf.Sin(t * 0.5f) * 3, 6 + Mathf.Sin(t * 0.9f) * 4 + 60 * (1 - Gerak.KeluarKubik(t / 0.9f))); Ui.Taruh(jauh, -8 - Mathf.Sin(t * 0.13f) * 6, -6); Ui.Taruh(lg, 0, -90 + 90 * Gerak.KeluarBack((t - 0.35f) / 0.5f) + Mathf.Sin(t * 1.3f)); if (Tombol.Kanan) { s = (s + 1) % o.Count; Suara.Efek("geser"); } if (Tombol.Kiri) { s = (s + o.Count - 1) % o.Count; Suara.Efek("geser"); } bool klik = false; for (int i = 0; i < o.Count; i++) if (Tombol.Di(x0 + i * lb, 228, lb - 6, 26)) { if (s != i) { s = i; Suara.Efek("geser"); } klik = Tombol.Klik; }
                if (s != lalu) { lalu = s; for (int i = 0; i < o.Count; i++) { bool p = i == s; bg[i].sprite = Gbr.Miring(p ? 90 : 80, 20, 7, p ? Warna.Merah : Warna.Ungu, p ? Warna.Emas : Warna.Abu, p ? 2 : 1); tx[i].Isi(o[i], p ? Warna.Krem : Warna.Abu2); } } for (int i = 0; i < b.Count; i++) b[i].localPosition = Ui.P(x0 + i * lb - (i == s ? 4 : 0), Mathf.Lerp(300, (i == s ? 229 : 233) - i * 1.5f, Gerak.KeluarKubik((t - 0.7f - i * 0.06f) / 0.25f)));
                if ((Tombol.Oke || klik) && t > 0.8f) { Tombol.Habiskan(); Suara.Efek("pilih"); if (o[s] == "OPSI") { yield return MenuUtama.HalOpsi(g); continue; } if (o[s] == "KELUAR") { Application.Quit(); continue; } if (o[s] == "MULAI" && ada) { int h = 1; yield return Percakapan.I.Pilih("Simpanan lama lu bakal ketimpa.", new List<string> { "Mulai dari awal", "Gak jadi" }, x => h = x, 1, true); if (h != 0) continue; } break; }
                yield return null;
            }
            bool baru = o[s] == "MULAI"; yield return Layar.I.Tutup(); Destroy(g.gameObject); if (!baru && !Simpanan.Muat()) baru = true; if (baru) { Simpanan.Baru(); Layar_ = "tutorial"; yield return Layar.I.Buka(); yield return Panduan.Tutorial(); yield return Layar.I.Tutup(); } Layar_ = "main"; if (baru) Naskah.Jalan_ = false; Jelajah.I.Mulai(baru); StartCoroutine(Jelajah.I.Jalan()); if (baru) { yield return Naskah.I.Jalan("prolog"); } else yield return Layar.I.Buka(); Jelajah.I.SegarkanTujuan();
        }

        // jaga-jaga kalau scene-nya kosong: tetep jalan
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Pastikan() { if (I == null && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Fraudster") new GameObject("Fraudster").AddComponent<Permainan>(); }
    }
}
