using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Musik dan efek. File ada di Resources/Fraudster/Suara, tinggal ditimpa kalau mau ganti.
    public class Suara : MonoBehaviour
    {
        public static Suara I;
        AudioSource musik; readonly List<AudioSource> efek = new List<AudioSource>(); int giliran; string lagi; float redup = 1f, tujuanRedup = 1f; string lama; float posisiLama;
        public static float VolMusik = 0.6f, VolEfek = 0.8f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; }

        void Awake()
        {
            I = this; musik = gameObject.AddComponent<AudioSource>(); musik.loop = true; musik.playOnAwake = false; musik.spatialBlend = 0;
            for (int i = 0; i < 10; i++) { var a = gameObject.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; efek.Add(a); }
            VolMusik = PlayerPrefs.GetFloat("fr_musik", 0.6f); VolEfek = PlayerPrefs.GetFloat("fr_efek", 0.8f);
        }
        public static void Musik(string n) { if (I == null || I.lagi == n) return; I.lagi = n; I.redup = 0f; I.tujuanRedup = 1f; var c = string.IsNullOrEmpty(n) ? null : Resources.Load<AudioClip>("Fraudster/Suara/musik_" + n); I.musik.Stop(); I.musik.clip = c; if (c != null) I.musik.Play(); }
        public static string MusikSekarang { get { return I != null ? I.lagi : null; } }
        // musik mati mendadak buat punchline
        public static void Bisu(bool b) { if (I != null) { I.tujuanRedup = b ? 0f : 1f; if (b) I.redup = 0f; } }
        public static void Efek(string n, float pitch = 1f, float vol = 1f)
        {
            if (I == null) return; var c = Resources.Load<AudioClip>("Fraudster/Suara/" + n); if (c == null) return;
            var a = I.efek[I.giliran = (I.giliran + 1) % I.efek.Count]; a.clip = c; a.pitch = pitch; a.volume = vol * VolEfek; a.Play();
        }
        void Update() { redup = Mathf.MoveTowards(redup, tujuanRedup, Time.unscaledDeltaTime * 1.6f); musik.volume = VolMusik * redup * 0.8f; }
        public static void SimpanVolume() { PlayerPrefs.SetFloat("fr_musik", VolMusik); PlayerPrefs.SetFloat("fr_efek", VolEfek); PlayerPrefs.Save(); }
    }
}
