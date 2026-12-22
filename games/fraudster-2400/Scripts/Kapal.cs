using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Fraudster
{
    // Dunia: satu kapal utuh. Isinya dibaca dari Resources/Fraudster/Data/dunia.txt, jadi peta bisa diubah tanpa ngoding.
    public class Dek
    {
        public string id, nama, musik = "distrik", lantai, cuaca, keterangan; public float x, lebar; public int lantaiKe; public GameObject akar;
        public Color matahari = Color.white, sekitar = Color.white * 0.5f, kabut = Warna.Tinta; public float kuat = 1f; public List<string[]> baris = new List<string[]>();
        public float Y { get { return -lantaiKe * Kapal.TinggiLantai; } }
    }
    public class Titik       // sesuatu yang bisa dipencet
    {
        public string jenis, id, naskah, label; public Vector3 pos; public float jangkau = 2.6f; public Aktor aktor; public GameObject benda; public string jika, kecuali; public Dek dek; public float nilai; public string tujuan; public Transform tanda;
        public bool Aktif { get { return Simpanan.Cocok(jika, kecuali); } }
    }
    public class MusuhPeta { public string tarung; public Aktor aktor; public Vector3 asal; public Dek dek; public float t, arah; public string bendera; public bool kejar; public string jika; }

    public class Kapal : MonoBehaviour
    {
        public const float TinggiLantai = 23f, Dalam = 26f, ZDepan = -1.5f;
        public static Kapal I;
        public readonly List<Dek> dek = new List<Dek>(); public readonly List<Titik> titik = new List<Titik>(); public readonly List<MusuhPeta> musuh = new List<MusuhPeta>();
        public class Rintangan { public Rect r; public Dek dek; public GameObject g; }
        public readonly List<Rintangan> rintangan = new List<Rintangan>(); readonly List<GameObject> props = new List<GameObject>();
        static readonly CultureInfo Ci = CultureInfo.InvariantCulture;
        static float F(string s) { return float.Parse(s, Ci); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; }

        public void Susun()
        {
            I = this; var ta = Resources.Load<TextAsset>("Fraudster/Data/dunia"); Dek d = null;
            foreach (var mentah in ta.text.Split('\n'))
            {
                var s = mentah.Trim(); if (s.Length == 0 || s[0] == '#') continue;
                if (s.StartsWith("==")) { var p = s.Substring(2).Trim().Split(' '); d = new Dek { id = p[0], x = F(p[1]), lantaiKe = int.Parse(p[2]) }; d.lebar = Gbr.Tex("dek/" + d.id + "_tengah").width / 16f; dek.Add(d); continue; }
                int i = s.IndexOf(' '); string k = i < 0 ? s : s.Substring(0, i), v = i < 0 ? "" : s.Substring(i + 1).Trim();
                switch (k)
                {
                    case "nama": d.nama = v; break; case "musik": d.musik = v; break; case "lantai": d.lantai = v; break; case "cuaca": d.cuaca = v; break; case "keterangan": d.keterangan = v; break;
                    case "surya": { var p = v.Split(' '); d.matahari = Warna.Hex(p[0]); d.kuat = F(p[1]); break; }
                    case "sekitar": { var p = v.Split(' '); d.sekitar = Warna.Hex(p[0]) * F(p[1]); break; }
                    case "kabut": d.kabut = Warna.Hex(v); break;
                    default: var l = new List<string> { k }; l.AddRange(v.Split(' ')); d.baris.Add(l.ToArray()); break;
                }
            }
            foreach (var q in dek) BuatDek(q);
            // sisi lambung di ujung tiap lantai
            foreach (var q in dek)
            {
                if (q.lantaiKe == 9 || q.id == "atap") continue; bool kiri = !dek.Exists(z => z.lantaiKe == q.lantaiKe && Mathf.Abs(z.x + z.lebar - q.x) < 0.1f), kanan = !dek.Exists(z => z.lantaiKe == q.lantaiKe && Mathf.Abs(z.x - q.x - q.lebar) < 0.1f);
                bool suci = q.id == "server"; var m = Bangun.Polos(suci ? Warna.Vio2 : Warna.H(0x6B3A32)); var m2 = Bangun.Polos(suci ? Warna.Lila : Warna.H(0xB25A2C));
                if (kiri) { Bangun.Balok(q.akar.transform, m, -12f, 0f, -1.5f, 11.25f, ZDepan, Dalam); Bangun.Balok(q.akar.transform, m2, -12f, 0f, 11.25f, 12.2f, ZDepan - .2f, Dalam); }
                if (kanan) { Bangun.Balok(q.akar.transform, m, q.lebar, q.lebar + 12f, -1.5f, 11.25f, ZDepan, Dalam); Bangun.Balok(q.akar.transform, m2, q.lebar, q.lebar + 12f, 11.25f, 12.2f, ZDepan - .2f, Dalam); }
            }
        }

        void Halangi(Dek d, float cx, float cz, float w, float dl, GameObject g = null) { rintangan.Add(new Rintangan { r = new Rect(d.x + cx - w / 2, cz - dl / 2, w, dl), dek = d, g = g }); }

        void BuatDek(Dek d)
        {
            d.akar = new GameObject("Dek " + d.id); d.akar.transform.SetParent(transform, false); d.akar.transform.localPosition = new Vector3(d.x, d.Y, 0); var a = d.akar.transform; string g = "dek/" + d.id + "_tengah"; float px = d.lebar * 16f;
            Bangun.Dinding(a, d.baris.Exists(q => q[0] == "gedung") ? "dek/" + d.id + "b_tengah" : g, 0, px, 0, 180, Dalam);
            // langit di belakang jendela
            var tj = Gbr.Tex("dek/" + d.id + "_jauh"); float jw = d.lantaiKe == 9 ? d.lebar * 3.4f : Mathf.Min(tj.width / 16f * 1.7f, d.lebar + 5f), jh = tj.height / 16f * 1.7f;
            Bangun.Taruh("jauh", a, Bangun.Kuad(new Vector3(d.lebar / 2 - jw / 2, -10, Dalam + 14), new Vector3(d.lebar / 2 + jw / 2, -10, Dalam + 14), new Vector3(d.lebar / 2 - jw / 2, jh - 10, Dalam + 14), new Vector3(d.lebar / 2 + jw / 2, jh - 10, Dalam + 14), Vector3.back, 0, 0, 1, 1), Bangun.Bahan("dek/" + d.id + "_jauh", true), false);
            Bangun.Lantai(a, "lantai/" + d.lantai, 0, ZDepan, d.lebar, Dalam - ZDepan, 0); if (d.lantaiKe == 9) Bangun.Lantai(a, "lantai/" + d.lantai, -48, ZDepan - 24, d.lebar + 96, Dalam - ZDepan + 26, -0.02f);
            // bibir depan kapal
            var tl = Gbr.Tex("dek/lambung"); Bangun.Taruh("bibir", a, Bangun.Kuad(new Vector3(0, -1.5f, ZDepan), new Vector3(d.lebar, -1.5f, ZDepan), new Vector3(0, 0, ZDepan), new Vector3(d.lebar, 0, ZDepan), new Vector3(0, .3f, -.95f), 0, 0, d.lebar / 15f, 1), Ulang("dek/lambung"), false);
            Bangun.Taruh("bawah", a, Bangun.Kuad(new Vector3(0, -12, ZDepan - .1f), new Vector3(d.lebar, -12, ZDepan - .1f), new Vector3(0, -1.5f, ZDepan - .1f), new Vector3(d.lebar, -1.5f, ZDepan - .1f), Vector3.back, 0, 0, 1, 1), Bangun.PolosNyala(d.kabut, 0.8f), false);
            int n = 0;
            foreach (var b in d.baris)
            {
                n++;
                try { Baris(d, a, b, n); } catch (System.Exception e) { Debug.LogError("dunia.txt, dek " + d.id + ": baris '" + string.Join(" ", b) + "' salah: " + e.Message); }
            }
            Cuaca(d, a);
        }
        Material Ulang(string g) { var m = Bangun.Bahan(g); m.mainTexture.wrapMode = TextureWrapMode.Repeat; return m; }

        static string Opsi(string[] b, string k) { foreach (var s in b) if (s.StartsWith(k + "=")) return s.Substring(k.Length + 1); return null; }

        void Baris(Dek d, Transform a, string[] b, int n)
        {
            string g = "dek/" + d.id + "_tengah";
            switch (b[0])
            {
                case "gedung":   // gedung px0 px1 pyAtas dalam warnaAtap
                    { float x0 = F(b[1]), x1 = F(b[2]), dl = F(b[4]); Bangun.Gedung(a, g, x0, x1, F(b[3]), dl, Dalam, Warna.Hex(b[5]), b.Length > 6 ? F(b[6]) : F(b[3])); Halangi(d, (x0 + x1) / 32f, Dalam - dl / 2, (x1 - x0) / 16f, dl + 1.2f); break; }
                case "ubin": Bangun.Lantai(a, "lantai/" + b[1], F(b[2]), F(b[3]), F(b[4]), F(b[5]), 0.012f + n * 0.0004f); break;
                case "tempel": Bangun.Tempelan(a, "lantai/" + b[1], F(b[2]), F(b[3]), F(b[4]), F(b[5]), 0.02f + n * 0.0004f); break;
                case "prop":
                    {
                        float x = F(b[2]), z = F(b[3]); float sk = Opsi(b, "skala") != null ? F(Opsi(b, "skala")) : 1f; var r = Bangun.Berdiri(a, "props/" + b[1], x, 0, z, Opsi(b, "balik") != null, sk); if (r == null) break; props.Add(r.gameObject);
                        float w = Gbr.Tex("props/" + b[1]).width / 16f * sk; bool tipis = b[1].StartsWith("lampu") || b[1] == "pohon" || b[1] == "meja" || b[1].StartsWith("papan"); if (Opsi(b, "tembus") == null) Halangi(d, x, z, tipis ? 0.9f : w * 0.85f, 1.1f, r.gameObject);
                        if (b[1].StartsWith("lampu")) Lampu(a, x, 5.2f, z - 2.2f, 12f, b[1] == "lampu" ? Warna.Emas : b[1] == "lampu_ungu" ? Warna.Lila2 : Warna.Toska, 15f);
                        break;
                    }
                case "kotak":    // kotak gambar x z ukuran tumpuk
                    { float x = F(b[2]), z = F(b[3]), s = F(b[4]); int t = b.Length > 5 ? int.Parse(b[5]) : 1; var w = new GameObject("tumpukan"); w.transform.SetParent(a, false); for (int i = 0; i < t; i++) Bangun.Kotak(w.transform, "props/" + b[1], x + (i % 2 == 1 ? 0.3f : 0), z, s, i * s); props.Add(w); Halangi(d, x, z, s + 0.4f, s + 0.4f, w); break; }
                case "lampu": Lampu(a, F(b[1]), F(b[2]), F(b[3]), F(b[4]), Warna.Hex(b[5]), F(b[6])); break;
                case "orang":    // orang aset x z naskah [jika=] [kecuali=] [balik]
                    {
                        var k = Aktor.Buat("tokoh/" + b[1], a, new Vector3(F(b[2]), 0, F(b[3]))); if (Opsi(b, "hadap") != null) k.Hadap(Opsi(b, "hadap") == "kiri" ? -1 : 1, 0); k.id = b[1]; var t = new Titik { jenis = "orang", id = b[1], aktor = k, benda = k.gameObject, naskah = b[4], pos = new Vector3(d.x + F(b[2]), d.Y, F(b[3])), jika = Opsi(b, "jika"), kecuali = Opsi(b, "kecuali"), dek = d }; t.label = "NGOBROL"; if (b[1] != "kucing") Halangi(d, F(b[2]), F(b[3]), 1.3f, 0.7f, k.gameObject);
                        titik.Add(t); break;
                    }
                case "benda":    // benda gambar x z naskah
                    {
                        float x = F(b[2]), z = F(b[3]); GameObject o = null; if (b[1] != "-") { var r = Bangun.Berdiri(a, b[1], x, 0, z, false, Opsi(b, "skala") != null ? F(Opsi(b, "skala")) : 1f); if (r != null) o = r.gameObject; if (o != null && Opsi(b, "tembus") == null) Halangi(d, x, z, Gbr.Tex(b[1]).width / 16f * .8f, 1f, o); if (o != null) props.Add(o); }
                        titik.Add(new Titik { jenis = "benda", id = b[1], benda = o, naskah = b[4], pos = new Vector3(d.x + x, d.Y, z), jika = Opsi(b, "jika"), kecuali = Opsi(b, "kecuali"), dek = d, label = (Opsi(b, "label") ?? "LIAT").Replace('_', ' ') }); break;
                    }
                case "hias":     // gambar yang muncul kalo syaratnya kena, gak bisa dipencet
                    { var r = Bangun.Berdiri(a, b[1], F(b[2]), 0, F(b[3]), false, Opsi(b, "skala") != null ? F(Opsi(b, "skala")) : 1f); if (r == null) break; props.Add(r.gameObject); titik.Add(new Titik { jenis = "hias", id = b[1], benda = r.gameObject, pos = new Vector3(d.x + F(b[2]), d.Y, F(b[3])), jika = Opsi(b, "jika"), kecuali = Opsi(b, "kecuali"), dek = d }); break; }
                case "barang":   // barang id x z   (koleksi yang bisa dipungut)
                    {
                        var r = Bangun.Berdiri(a, "barang/" + b[1], F(b[2]), 0.25f, F(b[3]), false, 0.8f); Lampu(r.transform, 0, 2.2f, -1.6f, 5f, Warna.Kuning, 5f);
                        titik.Add(new Titik { jenis = "barang", id = b[1], benda = r.gameObject, pos = new Vector3(d.x + F(b[2]), d.Y, F(b[3])), dek = d, label = "PUNGUT", kecuali = "ambil_" + b[1] }); break;
                    }
                case "lift":     // lift x nomor
                    {
                        float x = F(b[1]); var r = Bangun.Berdiri(a, "dek/lift", x, 0, Dalam - 0.6f); Lampu(a, x, 2.5f, Dalam - 4.5f, 8f, Warna.Hijau, 7f); titik.Add(new Titik { jenis = "lift", id = b[2], pos = new Vector3(d.x + x, d.Y, Dalam - 1.6f), dek = d, label = "NAIK LIFT", jangkau = 3.2f }); Halangi(d, x, Dalam - 0.6f, 3.6f, 0.8f); break;
                    }
                case "tangga":   // tangga x (nyambung ke lantai di atasnya)
                    { float x = F(b[1]); if (b[2] == "atas") Bangun.Berdiri(a, "dek/tangga", x, 0, Dalam - 0.5f, false, 0.95f); else Bangun.Tempelan(a, "lantai/lubang", x, Dalam - 2f, 3f, 2f); titik.Add(new Titik { jenis = "tangga", id = b[2], pos = new Vector3(d.x + x, d.Y, Dalam - 1.5f), dek = d, label = b[2] == "atas" ? "NAIK" : "TURUN", jangkau = 2.4f }); break; }
                case "musuh":    // musuh aset x z tarung [jika=]
                    {
                        var k = Aktor.Buat("musuh/" + b[1], a, new Vector3(F(b[2]), 0, F(b[3]))); musuh.Add(new MusuhPeta { aktor = k, tarung = b[4], asal = new Vector3(d.x + F(b[2]), d.Y, F(b[3])), dek = d, bendera = "kalah_" + d.id + "_" + n, jika = Opsi(b, "jika"), arah = Random.value * 6f }); break;
                    }
                case "sekat": { float x = F(b[1]); Bangun.Berdiri(a, "dek/sekat", x, 0, Dalam - 0.4f, false, 0.56f); Bangun.Balok(a, Bangun.Polos(Warna.Ungu), x - .5f, x + .5f, 0, 0.35f, ZDepan, Dalam); break; }
                case "batas": Halangi(d, F(b[1]), F(b[2]), F(b[3]), F(b[4])); break;
                default: Debug.LogWarning("Perintah dunia gak dikenal: " + b[0]); break;
            }
        }

        public static Light Lampu(Transform a, float x, float y, float z, float jangkau, Color c, float kuat)
        {
            var g = new GameObject("lampu"); g.transform.SetParent(a, false); g.transform.localPosition = new Vector3(x, y, z); var l = g.AddComponent<Light>(); l.type = LightType.Point; l.color = c; l.range = jangkau; l.intensity = kuat; l.shadows = LightShadows.None; return l;
        }

        void Cuaca(Dek d, Transform a)
        {
            if (string.IsNullOrEmpty(d.cuaca)) return; var g = new GameObject("cuaca " + d.cuaca); g.transform.SetParent(a, false); g.transform.localPosition = new Vector3(d.lebar / 2, 7f, Dalam / 2);
            var ps = g.AddComponent<ParticleSystem>(); var m = ps.main; var e = ps.emission; var s = ps.shape; var v = ps.velocityOverLifetime; var r = g.GetComponent<ParticleSystemRenderer>(); if (r == null) r = g.AddComponent<ParticleSystemRenderer>(); r.sharedMaterial = Bangun.Tembus; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            m.loop = true; m.prewarm = true; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 700; s.enabled = true; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(d.lebar, 12f, Dalam); v.enabled = true; v.space = ParticleSystemSimulationSpace.World; m.startSpeed = 0f;
            float k = d.lebar / 60f;
            switch (d.cuaca)
            {
                case "hujan": m.startLifetime = 0.8f; m.startSize = 0.07f; m.startColor = Warna.A(Warna.Toska, 0.6f); e.rateOverTime = 260 * k; v.x = -2f; v.y = -22f; v.z = 0f; r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 1f; r.velocityScale = 0.05f; g.transform.localPosition += Vector3.up * 8f; break;
                case "bara": m.startLifetime = new ParticleSystem.MinMaxCurve(2f, 5f); m.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f); m.startColor = new ParticleSystem.MinMaxGradient(Warna.Oranye, Warna.Kuning); e.rateOverTime = 26 * k; v.x = new ParticleSystem.MinMaxCurve(-0.4f, 0.6f); v.y = new ParticleSystem.MinMaxCurve(0.6f, 1.6f); v.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f); break;
                case "salju": m.startLifetime = 6f; m.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.13f); m.startColor = Warna.Krem; e.rateOverTime = 34 * k; v.x = new ParticleSystem.MinMaxCurve(-0.6f, 0.2f); v.y = new ParticleSystem.MinMaxCurve(-1.6f, -0.8f); v.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f); break;
                default: m.startLifetime = new ParticleSystem.MinMaxCurve(3f, 7f); m.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.1f); m.startColor = Warna.A(d.cuaca == "serbuk" ? Warna.Hijau : d.cuaca == "cahaya" ? Warna.Lila2 : Warna.Kuning, 0.55f); e.rateOverTime = 12 * k; v.x = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f); v.y = new ParticleSystem.MinMaxCurve(-0.1f, 0.35f); v.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.2f); break;
            }
            ps.Play();
        }

        public Dek DekDi(float x, int lt) { Dek z = null; foreach (var d in dek) if (d.lantaiKe == lt && x >= d.x && x < d.x + d.lebar) return d; else if (d.lantaiKe == lt) z = z == null || Mathf.Abs(x - (d.x + d.lebar / 2)) < Mathf.Abs(x - (z.x + z.lebar / 2)) ? d : z; return z; }
        public void Batas(int lt, float x, out float a, out float b)
        {
            var d = DekDi(x, lt); a = d.x; b = d.x + d.lebar; bool ada = true;
            while (ada) { ada = false; foreach (var q in dek) if (q.lantaiKe == lt) { if (Mathf.Abs(q.x + q.lebar - a) < 0.1f) { a = q.x; ada = true; } else if (Mathf.Abs(q.x - b) < 0.1f && !Terkunci(q)) { b = q.x + q.lebar; ada = true; } } }
        }
        public static bool Terkunci(Dek d) { return (d.id == "bahtera" || d.id == "server") && !Simpanan.Ada("dermaga_buka"); }

        // dorong keluar dari rintangan
        public Vector3 Geser(Vector3 p, int lt, float r = 0.45f)
        {
            foreach (var o in rintangan)
            {
                if (o.dek.lantaiKe != lt || (o.g != null && !o.g.activeInHierarchy)) continue; var q = o.r;
                float cx = Mathf.Clamp(p.x, q.x, q.x + q.width), cz = Mathf.Clamp(p.z, q.y, q.y + q.height); float dx = p.x - cx, dz = p.z - cz, l = dx * dx + dz * dz; if (l >= r * r) continue;
                if (l > 1e-5f) { l = Mathf.Sqrt(l); p.x = cx + dx / l * r; p.z = cz + dz / l * r; }
                else { float a = p.x - q.x, b = q.x + q.width - p.x, c = p.z - q.y, e = q.y + q.height - p.z; float m = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, e)); if (m == a) p.x = q.x - r; else if (m == b) p.x = q.x + q.width + r; else if (m == c) p.z = q.y - r; else p.z = q.y + q.height + r; }
            }
            return p;
        }

        // cuma dek yang deket yang dinyalain
        public void Tampilkan(float x, int lt, int lt2 = -1, float jauh = 34f)
        {
            foreach (var d in dek) { bool on = (d.lantaiKe == lt || d.lantaiKe == lt2) && x > d.x - jauh && x < d.x + d.lebar + jauh; if (d.akar.activeSelf != on) d.akar.SetActive(on); }
        }
        public void Segarkan()
        {
            foreach (var t in titik) if (t.benda != null && t.jenis != "lift") { bool on = t.Aktif; if (t.benda.activeSelf != on) t.benda.SetActive(on); }
            foreach (var m in musuh) { bool on = !Simpanan.Ada(m.bendera) && Simpanan.Cocok(m.jika, null); if (m.aktor.gameObject.activeSelf != on) m.aktor.gameObject.SetActive(on); }
        }
        readonly List<GameObject> umpet = new List<GameObject>();
        // kosongin panggung pertarungan dari props, orang, dan musuh lain
        public void Bersihkan(Vector3 c, float rx, float rz)
        {
            umpet.Clear(); var l = new List<GameObject>(props); foreach (var t in titik) if (t.benda != null && !l.Contains(t.benda)) l.Add(t.benda); foreach (var m in musuh) l.Add(m.aktor.gameObject);
            foreach (var g in l) if (g != null && g.activeSelf) { var p = g.name == "tumpukan" && g.transform.childCount > 0 ? g.transform.GetChild(0).GetComponent<MeshFilter>().sharedMesh.vertices[0] + g.transform.position : g.transform.position; if (Mathf.Abs(p.x - c.x) < rx && p.z < c.z + rz + (g.GetComponent<Aktor>() != null ? 5f : 0) && Mathf.Abs(p.y - c.y) < 5f) { g.SetActive(false); umpet.Add(g); } }
        }
        public void Balikin() { foreach (var g in umpet) if (g != null) g.SetActive(true); umpet.Clear(); Segarkan(); }
    }
}
