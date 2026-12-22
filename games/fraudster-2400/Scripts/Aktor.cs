using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Fraudster
{
    // Tokoh pixel di dunia 3D. Lembar tokoh = 16 kolom x 2 baris, sel 80x78:
    // 0-1 diam depan, 2 kedip, 3-8 jalan depan, 9-10 diam samping, 11-16 jalan samping, 17 diam belakang, 18-23 jalan belakang, 24-25 siap tarung, 26 ancang, 27 ayun, 28 cast, 29 kena, 30 tumbang, 31 menang
    public class Aktor : MonoBehaviour
    {
        public const int SelW = 80, SelH = 78;
        public string aset, id; public float lebar, tinggi; public bool jalan, balik; public char arah = 'd'; public bool tarung; public float laju = 1f; public Vector3 geser; public float miringZ, skalaX = 1, skalaY = 1; public bool beku; public int paksa = -1;
        MeshRenderer r; Material mat; Transform badan; float t, kedip, kilatSisa; Color kilat; MeshRenderer bayang; int bingkai, kolom, barisN; bool orang; readonly List<Material> lapisMat = new List<Material>(); readonly List<GameObject> lapis = new List<GameObject>(); Vector3 lalu; float kedipT;
        public bool Orang { get { return orang; } }

        public static Aktor Buat(string gbr, Transform induk, Vector3 pos)
        {
            var g = new GameObject(gbr); g.transform.SetParent(induk, false); g.transform.localPosition = pos; var a = g.AddComponent<Aktor>(); a.Pasang(gbr); return a;
        }
        public void Pasang(string gbr)
        {
            aset = gbr; var tx = Gbr.Tex(gbr); if (tx == null) { Debug.LogWarning("Tokoh gak ketemu: " + gbr); return; }
            orang = tx.width == SelW * 16; float w, h; if (orang) { kolom = 16; barisN = 2; bingkai = 32; w = SelW; h = SelH; } else { kolom = 2; barisN = 1; bingkai = 2; w = tx.width / 2; h = tx.height; }
            lebar = orang ? 2.6f : w / 16f; tinggi = orang ? 4.6f : h / 16f * Bangun.Tegak;
            if (badan == null)
            {
                badan = new GameObject("badan").transform; badan.SetParent(transform, false); badan.gameObject.AddComponent<MeshFilter>(); r = badan.gameObject.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.TwoSided; r.receiveShadows = true; mat = new Material(Bangun.Lit); r.sharedMaterial = mat;
                var b = new GameObject("bayang"); b.transform.SetParent(transform, false); b.transform.localPosition = new Vector3(0, 0.03f, 0.05f); b.transform.localRotation = Quaternion.Euler(90, 0, 0); b.AddComponent<MeshFilter>().sharedMesh = Bangun.Satuan; bayang = b.AddComponent<MeshRenderer>(); bayang.shadowCastingMode = ShadowCastingMode.Off; var mb = new Material(Bangun.Tembus); mb.mainTexture = Gbr.Bulat(16).texture; mb.color = new Color(0.08f, 0.04f, 0.12f, 0.42f); bayang.sharedMaterial = mb;
            }
            float qw = w / 16f, qh = h / 16f * Bangun.Tegak, y0 = orang ? -2f / 16f : 0; mesh = Bangun.Kuad(new Vector3(-qw / 2, y0, 0), new Vector3(qw / 2, y0, 0), new Vector3(-qw / 2, y0 + qh, 0), new Vector3(qw / 2, y0 + qh, 0), new Vector3(0, 0.3f, -0.95f), 0, 0, 1, 1);
            badan.GetComponent<MeshFilter>().sharedMesh = mesh; bayang.transform.localScale = new Vector3(lebar * 0.72f, Mathf.Min(1.6f, lebar * 0.3f), 1); mat.mainTexture = tx; t = Random.value * 3f; kedip = Random.Range(1f, 4f); LepasSuit(); if (orang && AturanGame.I.Hero(Nama) != null) PakaiSuit(); Bingkai(0);
        }
        Mesh mesh; string Nama { get { return aset.Substring(aset.IndexOf('/') + 1); } }

        void LepasSuit() { foreach (var g in lapis) Destroy(g); foreach (var m in lapisMat) Destroy(m); lapis.Clear(); lapisMat.Clear(); }
        // bagian suit yang udah dikumpulin nempel di badan
        public void PakaiSuit()
        {
            LepasSuit(); int n = 0; foreach (var b in Suit.Bagian) { if (!Suit.Punya(Nama, b)) continue; var g = new GameObject("suit " + b); g.transform.SetParent(badan, false); g.transform.localPosition = new Vector3(0, 0, -0.02f * ++n); g.AddComponent<MeshFilter>().sharedMesh = mesh; var q = g.AddComponent<MeshRenderer>(); q.shadowCastingMode = ShadowCastingMode.Off; var m = new Material(Bangun.Lit) { mainTexture = Gbr.Tex(aset + "_" + b) }; q.sharedMaterial = m; lapis.Add(g); lapisMat.Add(m); }
        }

        void Bingkai(int i)
        {
            i = Mathf.Clamp(i, 0, bingkai - 1); int c = i % kolom, b = i / kolom; float s = 1f / kolom, v = 1f / barisN; bool f = orang ? balik : balik; var sk = new Vector2(f ? -s : s, v); var of = new Vector2(f ? (c + 1) * s : c * s, 1 - (b + 1) * v);
            mat.mainTextureScale = sk; mat.mainTextureOffset = of; foreach (var m in lapisMat) { m.mainTextureScale = sk; m.mainTextureOffset = of; }
        }
        // hadap sesuai arah gerak: x kanan, z menjauh
        public void Hadap(float x, float z)
        {
            if (!orang) { if (Mathf.Abs(x) > 0.05f) balik = x > 0; return; } if (Mathf.Abs(x) > Mathf.Abs(z) * 0.85f) { arah = 's'; balik = x < 0; } else if (Mathf.Abs(z) > 0.05f) { arah = z > 0 ? 'b' : 'd'; balik = false; }
        }
        public void Kilat(Color c, float d = 0.09f) { kilat = c; kilatSisa = d; }
        public void Warnai(Color c) { mat.SetColor("_BaseColor", c); foreach (var m in lapisMat) m.SetColor("_BaseColor", c); }
        public void Sembunyi(bool b) { r.enabled = !b; bayang.enabled = !b; foreach (var g in lapis) g.SetActive(!b); }
        public Vector3 Tengah { get { return transform.position + new Vector3(0, tinggi * 0.5f, -0.3f); } }
        public Vector3 Kepala { get { return transform.position + new Vector3(0, tinggi + 0.2f, -0.3f); } }

        void Update()
        {
            if (mat == null) return; float dt = Time.deltaTime * laju; if (!beku) t += dt; int i;
            if (paksa >= 0) i = paksa;
            else if (!orang) i = Mathf.Repeat(t, 1.3f) < 0.65f ? 0 : 1;
            else if (tarung) i = Mathf.Repeat(t, 1.1f) < 0.55f ? 24 : 25;
            else if (jalan) { int f = (int)(t * 10f) % 6; i = (arah == 'd' ? 3 : arah == 's' ? 11 : 18) + f; }
            else { bool n = Mathf.Repeat(t, 1.6f) < 0.8f; i = arah == 'd' ? (n ? 0 : 1) : arah == 's' ? (n ? 9 : 10) : 17; if (arah == 'd') { kedip -= dt; if (kedip < 0) { i = 2; if (kedip < -0.12f) kedip = Random.Range(1.6f, 5f); } } }
            badan.localPosition = geser; badan.localRotation = Quaternion.Euler(0, 0, miringZ); badan.localScale = new Vector3(skalaX, skalaY, 1); Bingkai(i);
            if (kilatSisa > 0) { kilatSisa -= Time.unscaledDeltaTime; var c = kilatSisa <= 0 ? Color.black : kilat; mat.SetColor("_EmissionColor", c); foreach (var m in lapisMat) m.SetColor("_EmissionColor", c); }
        }
        public bool KakiNapak { get { int f = (int)(t * 10f) % 6; return f == 1 || f == 4; } }
        void OnDestroy() { if (mat != null) Destroy(mat); foreach (var m in lapisMat) if (m != null) Destroy(m); if (bayang != null && bayang.sharedMaterial != null) Destroy(bayang.sharedMaterial); }
    }
}
