using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !TIRUAN
using UnityEngine.InputSystem;
#endif

namespace Fraudster
{
    // Keyboard, gamepad, mouse, dan sentuh jadi satu.
    public static class Tombol
    {
        public static Vector2 Arah;                 // gerak bebas
        public static bool Oke, Batal, Menu, Peta, Tambah, Kurang, Atas, Bawah, Kiri, Kanan, Lari, Klik, TahanKlik, TahanOke;
        public static Vector2 Kursor;               // posisi di kanvas 480x270
        public static bool PakaiMouse;
        static float ulang; static Vector2 arahLama; public static int Silang;   // > 0: ada tombol X di sudut kanan atas

#if TIRUAN
        public static readonly System.Collections.Generic.HashSet<string> Palsu = new System.Collections.Generic.HashSet<string>();
        public static Vector2 ArahPalsu;
#endif

        public static void Baca()
        {
            Oke = Batal = Menu = Peta = Tambah = Kurang = Klik = false; Vector2 a = Vector2.zero; Vector2 layar = Vector2.zero; bool adaKursor = false; TahanKlik = TahanOke = Lari = false;
#if TIRUAN
            Oke = Palsu.Contains("oke"); Batal = Palsu.Contains("batal"); Menu = Palsu.Contains("menu"); Peta = Palsu.Contains("peta"); Tambah = Palsu.Contains("tambah"); Kurang = Palsu.Contains("kurang"); TahanOke = Palsu.Contains("tahan"); Lari = Palsu.Contains("lari"); a = ArahPalsu;
            if (Palsu.Contains("atas")) a.y = 1; if (Palsu.Contains("bawah")) a.y = -1; if (Palsu.Contains("kiri")) a.x = -1; if (Palsu.Contains("kanan")) a.x = 1;
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k != null)
            {
                Oke = k.zKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame;
                TahanOke = k.zKey.isPressed || k.enterKey.isPressed || k.spaceKey.isPressed;
                Batal = k.xKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame;
                Menu = k.cKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame; Peta = k.mKey.wasPressedThisFrame;
                Tambah = k.eKey.wasPressedThisFrame; Kurang = k.qKey.wasPressedThisFrame; Lari = k.leftShiftKey.isPressed || k.rightShiftKey.isPressed;
                if (k.wKey.isPressed || k.upArrowKey.isPressed) a.y += 1; if (k.sKey.isPressed || k.downArrowKey.isPressed) a.y -= 1;
                if (k.aKey.isPressed || k.leftArrowKey.isPressed) a.x -= 1; if (k.dKey.isPressed || k.rightArrowKey.isPressed) a.x += 1;
            }
            var g = Gamepad.current;
            if (g != null)
            {
                Oke |= g.buttonSouth.wasPressedThisFrame; TahanOke |= g.buttonSouth.isPressed; Batal |= g.buttonEast.wasPressedThisFrame; Menu |= g.startButton.wasPressedThisFrame || g.buttonNorth.wasPressedThisFrame; Peta |= g.selectButton.wasPressedThisFrame;
                Tambah |= g.rightShoulder.wasPressedThisFrame; Kurang |= g.leftShoulder.wasPressedThisFrame; Lari |= g.buttonWest.isPressed;
                var s = g.leftStick.ReadValue(); var d = g.dpad.ReadValue(); if (s.magnitude > 0.3f) a = s; if (d.magnitude > 0.3f) a = d;
            }
            var p = Pointer.current;
            if (p != null) { layar = p.position.ReadValue(); Klik = p.press.wasPressedThisFrame; TahanKlik = p.press.isPressed; adaKursor = true; if (Klik || p.delta.ReadValue().sqrMagnitude > 4f) PakaiMouse = true; }
#else
            Oke = Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space); TahanOke = Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.Space);
            Batal = Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace); Menu = Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.Tab); Peta = Input.GetKeyDown(KeyCode.M);
            Tambah = Input.GetKeyDown(KeyCode.E); Kurang = Input.GetKeyDown(KeyCode.Q); Lari = Input.GetKey(KeyCode.LeftShift);
            a = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); layar = Input.mousePosition; Klik = Input.GetMouseButtonDown(0); TahanKlik = Input.GetMouseButton(0); adaKursor = true; if (Klik) PakaiMouse = true;
#endif
            if (a.magnitude > 1f) a = a.normalized;
            if (a.sqrMagnitude > 0.01f || Oke) PakaiMouse = false;
            Arah = a;
            // versi "sekali pencet" buat menu, dengan pengulangan kalau ditahan
            Vector2 d2 = new Vector2(Mathf.Abs(a.x) > 0.5f ? Mathf.Sign(a.x) : 0, Mathf.Abs(a.y) > 0.5f ? Mathf.Sign(a.y) : 0);
            bool baru = d2.x != arahLama.x || d2.y != arahLama.y; if (baru) ulang = 0.35f; else ulang -= Time.unscaledDeltaTime;
            bool jadi = baru || ulang <= 0; if (!baru && ulang <= 0) ulang = 0.1f; arahLama = d2;
            Kiri = jadi && d2.x < 0; Kanan = jadi && d2.x > 0; Atas = jadi && d2.y > 0; Bawah = jadi && d2.y < 0;
            if (adaKursor)
            {
                float s = Mathf.Min(Screen.width / 480f, Screen.height / 270f); Kursor = new Vector2((layar.x - Screen.width / 2f) / s + 240f, 135f - (layar.y - Screen.height / 2f) / s); if (Klik && Silang > 0 && Kursor.x > 448 && Kursor.y < 32) { Klik = false; Batal = true; }
            }
        }
        public static bool Di(float x, float y, float w, float h) { return PakaiMouse && Kursor.x >= x && Kursor.y >= y && Kursor.x < x + w && Kursor.y < y + h; }
        public static void Habiskan() { Oke = Batal = Menu = Peta = Klik = Atas = Bawah = Kiri = Kanan = Tambah = Kurang = false; }
    }
}
