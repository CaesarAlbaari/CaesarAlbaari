using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Fraudster
{
    // Kamera HD-2D, matahari, bloom, depth of field, vignette. Angka-angkanya bisa digeser langsung di Inspector pas Play.
    public class Suasana : MonoBehaviour
    {
        public static Suasana I;
        [Header("Kamera jelajah")] public float jarak = 56f;
        public float miring = 27f, fov = 25f, jarakTarung = 37f, miringTarung = 17f;
        [Header("Efek layar")] public float kekuatanBloom = 0.85f;
        public float ambangBloom = 0.78f, vignet = 0.32f;
        [Tooltip("Makin gede, makin blur depan-belakang")] public float blur = 1f;

        public Camera kam, kamUi; public Light matahari;
        Bloom bloom; Vignette vig; ChromaticAberration ca; ColorAdjustments warna; DepthOfField dof;
        Vector3 fokus, tujuan; float jk, mk, tj, tm; float goyang; float cepat = 6f; float tekanCa; float saturasi, tujuanSat; Color sekitarT = Color.white * 0.5f, matT = Color.white; float matI = 1f;
        public Vector3 Fokus { get { return fokus; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; }

        void Awake()
        {
            I = this; jk = tj = jarak; mk = tm = miring;
            var g = new GameObject("Kamera Dunia"); g.transform.SetParent(transform, false); kam = g.AddComponent<Camera>(); kam.tag = "MainCamera";
            kam.fieldOfView = fov; kam.nearClipPlane = 5f; kam.farClipPlane = 160f; kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = Warna.Tinta; kam.cullingMask = ~(1 << Ui.Lapis); g.AddComponent<AudioListener>();
            var u = new GameObject("Kamera UI"); u.transform.SetParent(transform, false); kamUi = u.AddComponent<Camera>(); kamUi.orthographic = true; kamUi.cullingMask = 1 << Ui.Lapis; kamUi.nearClipPlane = 0.1f; kamUi.farClipPlane = 50f; kamUi.clearFlags = CameraClearFlags.Depth;
            u.transform.position = new Vector3(0, 2000, -10);
            var akar = new GameObject("UI") { layer = Ui.Lapis }; akar.transform.SetParent(transform, false); akar.transform.position = new Vector3(-Ui.W / 2f / Gbr.PPU, 2000 + Ui.H / 2f / Gbr.PPU, 0); Ui.Akar = akar.transform;
            var d = kam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.renderShadows = true; d.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            var du = kamUi.GetUniversalAdditionalCameraData(); du.renderType = CameraRenderType.Overlay; du.renderPostProcessing = false; d.cameraStack.Add(kamUi);
            var m = new GameObject("Matahari"); m.transform.SetParent(transform, false); m.transform.rotation = Quaternion.Euler(48f, 28f, 0); matahari = m.AddComponent<Light>(); matahari.type = LightType.Directional; matahari.shadows = LightShadows.Soft; matahari.shadowStrength = 0.75f; matahari.shadowBias = 0.02f; matahari.shadowNormalBias = 0.1f;
            QualitySettings.shadowDistance = 95f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            var v = new GameObject("Efek Layar").AddComponent<Volume>(); v.transform.SetParent(transform, false); v.isGlobal = true; v.priority = 10; var p = ScriptableObject.CreateInstance<VolumeProfile>();
            bloom = p.Add<Bloom>(true); bloom.threshold.Override(ambangBloom); bloom.intensity.Override(kekuatanBloom); bloom.scatter.Override(0.62f);
            vig = p.Add<Vignette>(true); vig.intensity.Override(vignet); vig.smoothness.Override(0.5f); vig.color.Override(new Color(0.06f, 0.03f, 0.1f));
            ca = p.Add<ChromaticAberration>(true); ca.intensity.Override(0f);
            warna = p.Add<ColorAdjustments>(true); warna.contrast.Override(8f); warna.saturation.Override(8f); warna.postExposure.Override(0.1f);
            dof = p.Add<DepthOfField>(true); dof.mode.Override(DepthOfFieldMode.Bokeh); dof.focusDistance.Override(jarak); dof.aperture.Override(1.2f); dof.focalLength.Override(200f);
            v.sharedProfile = p;
        }

        public void Cahaya(Color mat, float kuat, Color sekitar, Color kabut) { matT = mat; matI = kuat; sekitarT = sekitar; kabutT = kabut; }
        Color kabutT = Warna.Tinta;
        public void Lompat(Vector3 f) { fokus = tujuan = f; jk = tj; mk = tm; matahari.color = matT; matahari.intensity = matI; RenderSettings.ambientLight = sekitarT; RenderSettings.fogColor = kabutT; }
        public void Arahkan(Vector3 f, float c = 6f) { tujuan = f; cepat = c; }
        public void Mode(bool tarung) { tj = tarung ? jarakTarung : jarak; tm = tarung ? miringTarung : miring; }
        public void Bingkai(float j, float m) { tj = j; tm = m; }
        public void Goyang(float k) { if (Simpanan.Goyang) goyang = Mathf.Max(goyang, k); }
        public void Kejut(float k) { tekanCa = Mathf.Max(tekanCa, k); }
        public void Abu(float s) { tujuanSat = s; }

        // posisi dunia -> kanvas UI 480x270
        public Vector2 KeUi(Vector3 w)
        {
            var v = kam.WorldToViewportPoint(w); float hh = kamUi.orthographicSize * Gbr.PPU, ww = hh * Screen.width / Screen.height; return new Vector2(240f + (v.x - 0.5f) * 2f * ww, 135f - (v.y - 0.5f) * 2f * hh);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime, l = 1 - Mathf.Exp(-cepat * dt);
            fokus = Vector3.Lerp(fokus, tujuan, l); jk = Mathf.Lerp(jk, tj, 1 - Mathf.Exp(-5f * dt)); mk = Mathf.Lerp(mk, tm, 1 - Mathf.Exp(-5f * dt));
            float aspek = (float)Screen.width / Screen.height; float f = fov; if (aspek < 1.7f) f = Mathf.Min(70f, fov * 1.7f / aspek); kam.fieldOfView = f;
            var rot = Quaternion.Euler(mk, 0, 0); Vector3 g = Vector3.zero;
            if (goyang > 0.01f) { g = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0) * goyang * 0.35f; goyang = Mathf.MoveTowards(goyang, 0, dt * 3.2f); }
            kam.transform.rotation = rot; kam.transform.position = fokus - rot * Vector3.forward * jk + g;
            kamUi.orthographicSize = Mathf.Max(Ui.H / 2f, Ui.W / 2f / aspek) / Gbr.PPU;
            matahari.color = Color.Lerp(matahari.color, matT, dt * 3f); matahari.intensity = Mathf.Lerp(matahari.intensity, matI, dt * 3f); RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, sekitarT, dt * 3f);
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, kabutT, dt * 3f); RenderSettings.fogStartDistance = jk + 12f; RenderSettings.fogEndDistance = jk + 62f;
            tekanCa = Mathf.MoveTowards(tekanCa, 0, dt * 2f); saturasi = Mathf.Lerp(saturasi, tujuanSat, dt * 6f);
            bloom.intensity.value = kekuatanBloom + tekanCa * 0.6f; bloom.threshold.value = ambangBloom; vig.intensity.value = vignet; ca.intensity.value = Mathf.Clamp01(tekanCa); warna.saturation.value = 8f + saturasi;
            dof.focusDistance.value = jk; dof.aperture.value = 1.4f / Mathf.Max(0.05f, blur);
        }
    }
}
