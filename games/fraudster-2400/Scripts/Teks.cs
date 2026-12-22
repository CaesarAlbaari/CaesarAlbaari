using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Font pixel buatan sendiri. Kode warna: {k}kuning{/}, {r}merah{/}, {b}biru{/}, {g}hijau{/}, {u}ungu{/}, {!}getar{/}
    public class Teks : MonoBehaviour
    {
        public int urut; public int Tampil = 9999; public float lebar;
        public string Mentah { get; private set; }
        struct H { public SpriteRenderer r; public float x, y; public bool getar; }
        readonly List<H> huruf = new List<H>(); readonly List<SpriteRenderer> kolam = new List<SpriteRenderer>();
        static Sprite[] glif, glifPolos; Color dasar; int tampilLama = -1; bool adaGetar;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { glif = null; glifPolos = null; }

        static Sprite Glif(char c, bool gelap = false)
        {
            if (gelap) { if (glifPolos == null || glifPolos[1] == null) { glifPolos = new Sprite[96]; for (int i = 0; i < 96; i++) glifPolos[i] = Gbr.Potong("ui/huruf_polos", i % 16 * 8, i / 16 * 12, 7, 11); } int q = c - 32; return q >= 0 && q < 96 ? glifPolos[q] : glifPolos['?' - 32]; }
            if (glif == null || glif[1] == null)
            {
                glif = new Sprite[96]; for (int i = 0; i < 96; i++) glif[i] = Gbr.Potong("ui/huruf", i % 16 * 8, i / 16 * 12, 7, 11);
            }
            int k = c - 32; return k >= 0 && k < 96 ? glif[k] : glif['?' - 32];
        }

        public static string Polos(string s) { var b = new System.Text.StringBuilder(); for (int i = 0; i < s.Length; i++) { if (s[i] == '{') { while (i < s.Length && s[i] != '}') i++; continue; } b.Append(s[i]); } return b.ToString(); }
        public static int Panjang(string s, int k = 1) { int m = 0; foreach (var b in Polos(s).Split('\n')) m = Mathf.Max(m, b.Length); return m * 6 * k; }
        public int Jumlah { get { return huruf.Count; } }

        public static string Bungkus(string s, int maks)
        {
            var o = new System.Text.StringBuilder(); int p = 0;
            foreach (var kata in s.Replace("\n", " \n ").Split(' '))
            {
                if (kata == "\n") { o.Append('\n'); p = 0; continue; }
                int l = Polos(kata).Length;
                if (p > 0 && p + 1 + l > maks) { o.Append('\n'); p = 0; }
                if (p > 0) { o.Append(' '); p++; }
                o.Append(kata); p += l;
            }
            return o.ToString();
        }

        public void Isi(string s, Color c)
        {
            if (s == Mentah && c.r == dasar.r && c.g == dasar.g && c.b == dasar.b && c.a == dasar.a) return;
            Mentah = s; dasar = c; huruf.Clear(); adaGetar = false; int n = 0; float x = 0, y = 0; Color w = c; bool gtr = false; lebar = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch == '\n') { x = 0; y += 11; continue; }
                if (ch == '{')
                {
                    int e = s.IndexOf('}', i); if (e < 0) break; string t = s.Substring(i + 1, e - i - 1); i = e;
                    if (t == "/") { w = c; gtr = false; } else if (t == "!") { gtr = true; adaGetar = true; }
                    else w = t == "k" ? Warna.Emas : t == "r" ? Warna.Koral : t == "b" ? Warna.Toska : t == "g" ? Warna.Hijau : t == "u" ? Warna.Lila2 : t == "a" ? Warna.Abu2 : t == "h" ? Warna.Tinta : c;
                    w.a = c.a; continue;
                }
                if (ch != ' ')
                {
                    SpriteRenderer r;
                    if (n < kolam.Count) r = kolam[n];
                    else { r = Ui.Gbr_(null, transform, 0, 0, urut); r.name = "h"; kolam.Add(r); }
                    r.sprite = Glif(ch, w.r + w.g + w.b < 1.45f); r.color = w; r.sortingOrder = urut; r.transform.localPosition = Ui.P(x, y); r.enabled = huruf.Count < Tampil;
                    huruf.Add(new H { r = r, x = x, y = y, getar = gtr }); n++;
                }
                x += 6; lebar = Mathf.Max(lebar, x);
            }
            for (int i = n; i < kolam.Count; i++) kolam[i].enabled = false;
            tampilLama = -1;
        }

        public void Alfa(float a) { foreach (var h in huruf) { var c = h.r.color; c.a = a; h.r.color = c; } }

        void LateUpdate()
        {
            if (Tampil != tampilLama) { tampilLama = Tampil; for (int i = 0; i < huruf.Count; i++) huruf[i].r.enabled = i < Tampil; }
            if (adaGetar) foreach (var h in huruf) if (h.getar) h.r.transform.localPosition = Ui.P(h.x + Random.Range(-1, 2) * 0.7f, h.y + Random.Range(-1, 2) * 0.7f);
        }

        // Judul gaya surat ancaman: tiap huruf potongan kertas beda warna, miring dikit
        public static Transform Ancaman(Transform induk, string s, float x, float y, int urut, int k, Color a, Color b, Color c, int benih = 3)
        {
            var g = Ui.Grup("ancaman", induk, x, y); var rnd = new System.Random(benih + s.Length * 7); float px = 0;
            var bg = new[] { a, b, c }; int lalu = -1;
            foreach (var ch in s)
            {
                if (ch == ' ') { px += 5 * k; continue; }
                int w = 7 * k + 2, h = 9 * k + 2; int m = rnd.Next(3); if (m == lalu) m = (m + 1) % 3; lalu = m;
                var f = Ui.Grup("p", g, px, rnd.Next(-2, 3)); f.localRotation = Quaternion.Euler(0, 0, rnd.Next(-7, 8));
                var t = new[] { new Vector2(rnd.Next(0, 3), rnd.Next(0, 3)), new Vector2(w - rnd.Next(0, 3), rnd.Next(0, 3)), new Vector2(w - rnd.Next(0, 3), h - rnd.Next(0, 3)), new Vector2(rnd.Next(0, 3), h - rnd.Next(0, 3)) };
                Ui.Gbr_(Gbr.Poligon(w, h, t, bg[m], bg[m], 0), f, 0, 0, urut);
                bool gelap = bg[m].r + bg[m].g + bg[m].b > 1.75f;
                var tx = Ui.Tulis(f, "" + ch, k + 1, k + 1, gelap ? Warna.Tinta : Warna.Krem, urut + 1, k); 
                px += w - 1;
            }
            return g;
        }
    }
}
