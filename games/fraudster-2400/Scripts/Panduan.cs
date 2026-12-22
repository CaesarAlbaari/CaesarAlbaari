using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Layar pembuka, tutorial tombol sebelum cerita mulai, dan kartu tips di tarung pertama.
    public static class Panduan
    {
        public static bool Aktif; public static string Minta = "";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { Aktif = false; Minta = ""; sudahPembuka = false; }
        static bool sudahPembuka;

        // ===== pembuka =====
        public static IEnumerator Pembuka()
        {
            if (sudahPembuka) yield break; sudahPembuka = true; Aktif = true; Minta = "oke";
            var g = Ui.Grup("pembuka"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Tinta, 28000); var pol = Ui.Pola("kartu", g, -64, -64, 640, 420, Warna.A(Warna.Ungu, 0.0f), 28001); var tt = Ui.Gbr_(Gbr.Satu("ui/pola_titik"), g, 0, 0, 28002, Warna.A(Warna.Marun, 0f));
            string[] kata = { "GAME INI", "DIBUAT FULL", "OLEH AI" }; float[] ukur = { 4, 5, 7 }; float y = 34; var b = new List<Transform>();
            var kecil = Ui.Tulis(g, "Gambar, kode, cerita, musik. Semuanya.", 240 - 39 * 3, 232, Warna.A(Warna.Krem, 0), 28010); var kecil2 = Ui.Tulis(g, "Idenya dari manusia. Kalau ada yang aneh, salahin AI-nya.", 240 - 58 * 3, 246, Warna.A(Warna.Abu2, 0), 28010); float t = 0; Suara.Musik("");
            for (int i = 0; i < 3; i++)
            {
                int k = (int)ukur[i]; float w = kata[i].Length * k * 7.2f; var h = Teks.Ancaman(g, kata[i], 0, 0, 28020 + i * 20, k, i == 2 ? Warna.Kuning : Warna.Krem, i == 2 ? Warna.Merah : Warna.Koral, Warna.Emas); float lebar = LebarAncaman(h, w); float x = 240 - lebar / 2, yy = y; y += k * 9 + 8; Suara.Efek("tok", 0.8f + i * 0.15f); Suasana.I.Goyang(1.2f); b.Add(h);
                yield return Gerak.Jalan(0.16f, q => { float s = 1 + 1.4f * (1 - Gerak.KeluarKubik(q)); h.localScale = new Vector3(s, s, 1); h.localPosition = Ui.P(240 - lebar / 2 * s, yy - 10 * (s - 1)); }, true); h.localPosition = Ui.P(x, yy); float w8 = 0; while (w8 < 0.34f) { w8 += Time.unscaledDeltaTime; if (Tombol.Oke || Tombol.Klik) break; yield return null; }
            }
            Suara.Efek("bab"); while (t < 3.6f && !((Tombol.Oke || Tombol.Klik || Tombol.Batal) && t > 0.3f)) { t += Time.unscaledDeltaTime; float a = Mathf.Clamp01(t / 0.4f); kecil.Isi("Gambar, kode, cerita, musik. Semuanya.", Warna.A(Warna.Krem, a)); kecil2.Isi("Idenya dari manusia. Kalau ada yang aneh, salahin AI-nya.", Warna.A(Warna.Abu2, a)); pol.color = Warna.A(Warna.Ungu, a * 0.5f); tt.color = Warna.A(Warna.Marun, a * 0.8f); Ui.Taruh(pol, -64 + t * 10 % 64, -64 + t * 10 % 64); yield return null; }
            Tombol.Habiskan(); Suara.Efek("cutin"); yield return Gerak.Jalan(0.22f, q => { g.localPosition = Ui.P(-520 * Gerak.MasukKubik(q), 0); }, true); Object.Destroy(g.gameObject); Aktif = false; Minta = "";
        }
        static float LebarAncaman(Transform h, float kira) { float m = 0; foreach (var r in h.GetComponentsInChildren<SpriteRenderer>()) m = Mathf.Max(m, r.transform.position.x - h.position.x + (r.sprite != null ? r.sprite.rect.width * r.transform.lossyScale.x : 0) / Gbr.PPU); return m > 0 ? m * Gbr.PPU : kira; }

        // ===== gambar keyboard =====
        class Tuts { public string n; public SpriteRenderer bg; public Teks t; public int w; }
        static List<Tuts> Keyboard(Transform g, float x0, float y0, int urut)
        {
            var l = new List<Tuts>(); string[] baris = { "Esc,1,2,3,4,5,6,7,8,9,0,-,=,<-", "Tab,Q,W,E,R,T,Y,U,I,O,P,[,],/", "Caps,A,S,D,F,G,H,J,K,L,;,',Enter", "Shift,Z,X,C,V,B,N,M,,,.,/,Shift ", "Ctrl,Alt,Spasi,Alt ,Ctrl " };
            for (int r = 0; r < 5; r++)
            {
                float x = x0 + r * 2.5f; string[] k = r == 3 ? new[] { "Shift", "Z", "X", "C", "V", "B", "N", "M", ",", ".", "/", "Shift " } : baris[r].Split(',');
                foreach (var n in k) { int w = n == "Spasi" ? 118 : n == "Shift" ? 40 : n == "Shift " ? 43 : n == "Enter" ? 38 : n == "Caps" ? 33 : n == "Tab" ? 27 : n == "Esc" ? 22 : n == "<-" ? 30 : n.Trim() == "Ctrl" || n.Trim() == "Alt" ? 33 : r == 1 && n == "/" ? 25 : 18; var q = new Tuts { n = n, w = w }; q.bg = Ui.Gbr_(Gbr.Miring(w, 17, 2, Warna.Ungu, Warna.Abu, 1), g, x, y0 + r * 19, urut); string s = n.Trim(); q.t = Ui.Tulis(g, s, x + w / 2f - s.Length * 3, y0 + 4 + r * 19, Warna.Abu2, urut + 1); l.Add(q); x += w + 2; }
            }
            string[] p = { "atas", "kiri", "bawah", "kanan" }; string[] s2 = { "^", "<", "v", ">" }; float px = x0 + 312; for (int i = 0; i < 4; i++) { float x = px + (i == 0 || i == 2 ? 20 : i == 1 ? 0 : 40), y = y0 + (i == 0 ? 57 : 76); var q = new Tuts { n = p[i], w = 18 }; q.bg = Ui.Gbr_(Gbr.Miring(18, 17, 2, Warna.Ungu, Warna.Abu, 1), g, x, y, urut); q.t = Ui.Tulis(g, s2[i], x + 6, y + 4, Warna.Abu2, urut + 1); l.Add(q); } return l;
        }
        static void Nyala(List<Tuts> l, string nama, bool tekan, bool kedip)
        {
            foreach (var q in l) { bool z = ("|" + nama + "|").Contains("|" + q.n.Trim() + "|"); Color c = !z ? Warna.Ungu : tekan ? Warna.Hijau : kedip ? Warna.Emas : Warna.Merah; q.bg.sprite = Gbr.Miring(q.w, 17, 2, c, z ? Warna.Krem : Warna.Abu, 1); q.t.Isi(q.n.Trim() == q.n && q.n.Length < 7 && !(q.n == "atas" || q.n == "kiri" || q.n == "bawah" || q.n == "kanan") ? q.n : q.n == "atas" ? "^" : q.n == "kiri" ? "<" : q.n == "bawah" ? "v" : q.n == "kanan" ? ">" : q.n.Trim(), z ? Warna.Tinta : Warna.Abu2); }
        }

        class Langkah { public string id, tuts, judul, isi, bagus; }
        static readonly Langkah[] L =
        {
            new Langkah { id = "jalan", tuts = "W|A|S|D|atas|kiri|bawah|kanan", judul = "JALAN", isi = "{k}WASD{/} atau {k}panah{/} buat jalan. Coba gerakin Silas.", bagus = "Nah. Udah bisa kabur." },
            new Langkah { id = "lari", tuts = "Shift|W|A|S|D|atas|kiri|bawah|kanan", judul = "LARI", isi = "Tahan {k}Shift{/} sambil jalan buat lari.", bagus = "Kepake banget pas ditagih utang." },
            new Langkah { id = "oke", tuts = "Z|Enter|Spasi", judul = "NGOBROL / PILIH", isi = "{k}Z{/} buat ngobrol, ngambil barang, dan milih. Enter sama Spasi juga bisa.", bagus = "Ini tombol yang bakal paling sering lu pencet." },
            new Langkah { id = "batal", tuts = "X|Esc|<-", judul = "BATAL / BALIK", isi = "{k}X{/} buat batal atau balik. Esc juga bisa.", bagus = "Sayang di hidup asli gak ada." },
            new Langkah { id = "menu", tuts = "C|Tab", judul = "MENU", isi = "{k}C{/} buka menu. Isinya misi, hero, suit, tas, opsi, sama simpan. Icon gerigi di sudut juga bisa.", bagus = "Kalo bingung disuruh ngapain, liat MISI di situ." },
            new Langkah { id = "peta", tuts = "M", judul = "PETA", isi = "{k}M{/} buka peta. Tempat yang udah didatengin bisa langsung dituju.", bagus = "Gak usah jalan kaki dua kali." },
            new Langkah { id = "boost", tuts = "Q|E", judul = "BOOST", isi = "{k}E{/} nambah Boost, {k}Q{/} ngurangin. Kepake pas tarung, bikin serangan lebih sakit.", bagus = "Tumpuk dulu, lepasin pas musuh BREAK." },
        };

        public static IEnumerator Tutorial()
        {
            Aktif = true; int lewat = 1; Minta = "pilih"; yield return Percakapan.I.PilihDiMenu("Mau belajar tombol dulu? Semenit doang.", new List<string> { "Boleh, ajarin", "Udah jago, langsung main" }, x => lewat = x); if (lewat != 0) { Aktif = false; Minta = ""; yield break; }
            Suara.Musik("kedai"); var g = Ui.Grup("tutorial"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Marun, 26000); var pol = Ui.Pola("kartu", g, -64, -64, 640, 420, Warna.A(Warna.Merah, 0.5f), 26001); Ui.Gbr_(Gbr.Poligon(480, 146, new[] { new Vector2(0, 14), new Vector2(480, 0), new Vector2(480, 146), new Vector2(0, 146) }, Warna.Tinta, Warna.Tinta, 0), g, 0, 124, 26002); Teks.Ancaman(g, "CARA MAIN", 10, 8, 26020, 3, Warna.Krem, Warna.Tinta, Warna.Emas); var kb = Keyboard(g, 56, 168, 26010);
            Ui.Gbr_(Gbr.Poligon(300, 14, new[] { new Vector2(10, 0), new Vector2(300, 0), new Vector2(290, 14), new Vector2(0, 14) }, Warna.Ungu, Warna.Krem, 1), g, 170, 116, 26003); var orang = Ui.Gbr_(Gbr.Potong("tokoh/silas", 0, 0, 80, 78), g, 270, 44, 26006); float px = 270; float tx = 0; bool kiri = false;
            var judul = Ui.Tulis(g, "", 16, 48, Warna.Emas, 26020, 2); var isi = Ui.Tulis(g, "", 16, 70, Warna.Krem, 26020); var no = Ui.Tulis(g, "", 430, 10, Warna.Krem, 26020); var ket = Ui.Tulis(g, "", 16, 150, Warna.Abu2, 26020); var titik = new List<SpriteRenderer>(); for (int i = 0; i < L.Length; i++) titik.Add(Ui.Gbr_(Gbr.Miring(14, 6, 3, Color.white, Warna.Tinta, 1), g, 352 + i * 17, 24, 26020)); yield return null;
            for (int s = 0; s < L.Length; s++)
            {
                var l = L[s]; Minta = l.id; judul.Isi(l.judul, Warna.Emas); isi.Isi(Teks.Bungkus(l.isi, 38), Warna.Krem); no.Isi((s + 1) + "/" + L.Length, Warna.Krem); ket.Isi("Pencet yang nyala di keyboard", Warna.Abu2); for (int i = 0; i < titik.Count; i++) titik[i].color = i < s ? Warna.Hijau : i == s ? Warna.Emas : Warna.Ungu; Suara.Efek("kartu"); float butuh = l.id == "jalan" ? 0.9f : l.id == "lari" ? 0.7f : 0; float n = 0; bool ok = false; float t = 0; bool e = false, q0 = false; bool kedipLama = false; Nyala(kb, l.tuts, false, false);
                while (!ok)
                {
                    float dt = Time.unscaledDeltaTime; t += dt; tx += dt; Ui.Taruh(pol, -64 + tx * 12 % 64, -64 + tx * 12 % 64); bool kd = Mathf.Repeat(t, 0.6f) < 0.3f; if (kd != kedipLama) { kedipLama = kd; Nyala(kb, l.tuts, false, kd); }
                    Gerakin(orang, ref px, ref kiri, tx, dt); var a = Tombol.Arah;
                    if (l.id == "jalan") { if (a.sqrMagnitude > 0.1f) n += dt; ok = n > butuh; } else if (l.id == "lari") { if (a.sqrMagnitude > 0.1f && Tombol.Lari) n += dt; ok = n > butuh; } else if (l.id == "oke") ok = Tombol.Oke || Tombol.Klik; else if (l.id == "batal") ok = Tombol.Batal; else if (l.id == "menu") ok = Tombol.Menu; else if (l.id == "peta") ok = Tombol.Peta;
                    else { if (Tombol.Tambah) { if (!e) Suara.Efek("boost"); e = true; } if (Tombol.Kurang) { if (!q0) Suara.Efek("geser"); q0 = true; } ket.Isi((e ? "{g}E udah{/}" : "E belum") + "   " + (q0 ? "{g}Q udah{/}" : "Q belum"), Warna.Abu2); ok = e && q0; }
                    yield return null;
                }
                Tombol.Habiskan(); Nyala(kb, l.tuts, true, false); Suara.Efek("galat"); ket.Isi("{g}" + l.bagus + "{/}", Warna.Hijau); float w = 0; while (w < 1.1f) { w += Time.unscaledDeltaTime; tx += Time.unscaledDeltaTime; Gerakin(orang, ref px, ref kiri, tx, Time.unscaledDeltaTime); if (w > 0.35f && (Tombol.Oke || Tombol.Klik)) break; yield return null; } Tombol.Habiskan();
            }
            Minta = "oke"; Object.Destroy(g.gameObject); yield return Rangkuman("{k}Z{/} buat mulai cerita"); Aktif = false; Minta = "";
        }
        static void Gerakin(SpriteRenderer o, ref float px, ref bool kiri, float t, float dt)
        {
            var a = Tombol.Arah; bool j = a.sqrMagnitude > 0.1f; int f; if (j && Mathf.Abs(a.x) >= Mathf.Abs(a.y) * 0.85f) { px = Mathf.Clamp(px + a.x * (Tombol.Lari ? 130 : 75) * dt, 215, 390); kiri = a.x < 0; f = 11 + (int)(t * (Tombol.Lari ? 14 : 10)) % 6; } else if (j) f = (a.y > 0 ? 18 : 3) + (int)(t * (Tombol.Lari ? 14 : 10)) % 6; else f = Mathf.Repeat(t, 1.6f) < 0.8f ? 0 : 1;
            o.sprite = Gbr.Potong("tokoh/silas", f % 16 * 80, f / 16 * 78, 80, 78); o.flipX = kiri && f >= 11 && f < 17; Ui.Taruh(o, px, 44);
        }

        static readonly string[,] semua = { { "WASD / Panah", "Jalan, geser pilihan" }, { "Shift", "Lari (tahan)" }, { "Z / Enter / Spasi", "Ngobrol, ambil, pilih, lanjut" }, { "X / Esc", "Batal, balik" }, { "C / Tab", "Menu: hero, suit, item, simpan" }, { "M", "Peta, pindah cepat" }, { "E", "Tambah Boost pas tarung" }, { "Q", "Kurangin Boost" }, { "Tahan Z", "Percepat teks" }, { "Mouse / Layar sentuh", "Klik buat milih, tahan buat jalan" } };
        // bisa dibuka lagi dari menu Opsi
        public static IEnumerator Rangkuman(string bawah)
        {
            var g = Ui.Grup("rangkuman"); Ui.Kotak(g, 0, 0, 480, 270, Warna.Tinta, 26500); Ui.Pola("titik", g, 0, 0, 480, 270, Warna.A(Warna.Marun, 0.6f), 26501); Teks.Ancaman(g, "DAFTAR TOMBOL", 16, 10, 26520, 3, Warna.Krem, Warna.Merah, Warna.Emas); int n = semua.GetLength(0); for (int i = 0; i < n; i++) { float y = 48 + i * 19; Ui.Gbr_(Gbr.Miring(150, 16, 5, i % 2 == 0 ? Warna.Merah : Warna.Koral, Warna.Krem, 1), g, 26 + i, y, 26510); Ui.Tulis(g, semua[i, 0], 38 + i, y + 5, i % 2 == 0 ? Warna.Krem : Warna.Tinta, 26511); Ui.Tulis(g, semua[i, 1], 192, y + 5, Warna.Krem, 26511); } Ui.Tulis(g, bawah, 300, 252, Warna.Abu2, 26511); float t = 0; yield return null; while (!((Tombol.Oke || Tombol.Batal || Tombol.Klik || Tombol.Menu) && t > 0.25f)) { t += Time.unscaledDeltaTime; yield return null; } Tombol.Habiskan(); Suara.Efek("pilih"); Object.Destroy(g.gameObject);
        }

        // ===== tips tarung pertama =====
        static readonly string[,] tips =
        {
            { "GILIRAN LU", "Urutan jalan ada di kiri atas. Kiri duluan. Pilih {k}SERANG{/} dulu, coba aja." },
            { "SHIELD DAN KELEMAHAN", "Kotak {k}?{/} di bawah musuh itu kelemahannya. Kena kelemahan, {b}Shield{/} turun. Shield abis, musuh {k}BREAK{/}, gak bisa gerak, dan damage lu naik." },
            { "VESPER NEBAK LU", "Balon ungu itu tebakan Vesper. Ketebak, damage lu turun. {k}Jangan pilih yang ditebak{/}. Kalau dia salah tebak, damage lu naik dan Meter Chaos nambah." },
            { "BOOST", "Tiap ronde lu dapet 1 {k}Boost{/}. Pencet {k}E{/} sebelum nyerang biar mukulnya lebih banyak. Paling enak pas musuh BREAK." },
        };
        public static IEnumerator Tip(int i)
        {
            if (i >= tips.GetLength(0)) yield break; string k = "tip_" + i; if (Simpanan.Ada(k)) yield break; Simpanan.Set(k); var g = Ui.Grup("tip"); Ui.Kotak(g, 0, 0, 480, 270, Warna.A(Warna.Tinta, 0.45f), 17500); string s = Teks.Bungkus(tips[i, 1], 46); int h = s.Split('\n').Length * 11 + 48; float y = 118 - h / 2; Ui.Gbr_(Gbr.Poligon(320, h, new[] { new Vector2(8, 0), new Vector2(320, 5), new Vector2(312, h), new Vector2(0, h - 6) }, Warna.Tinta, Warna.Emas, 2), g, 80, y, 17501); Teks.Ancaman(g, tips[i, 0], 92, y - 8, 17510, 2, Warna.Krem, Warna.Merah, Warna.Emas); Ui.Tulis(g, s, 102, y + 22, Warna.Krem, 17502); Ui.Tulis(g, "{k}Z{/} oke", 344, y + h - 18, Warna.Abu2, 17502); Suara.Efek("kartu"); float t = 0; yield return null; while (!((Tombol.Oke || Tombol.Klik || Tombol.Batal) && t > 0.3f)) { t += Time.unscaledDeltaTime; yield return null; } Tombol.Habiskan(); Suara.Efek("klik"); Object.Destroy(g.gameObject);
        }
    }
}
