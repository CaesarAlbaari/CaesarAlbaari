using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    // Suit AI tiap hero. Intinya udah nempel dari awal, empat bagian lain dicari di kapal.
    public static class Suit
    {
        public static readonly string[] Bagian = { "kepala", "tangan", "kaki", "punggung" };
        public class Info { public string nama, ket, petunjuk; }
        public class Ai { public string nama, sifat, kenal; public Color warna; }
        static readonly Dictionary<string, Info> info = new Dictionary<string, Info>(); static readonly Dictionary<string, Ai> ai = new Dictionary<string, Ai>();
        static void B(string k, string nama, string ket, string petunjuk) { info[k] = new Info { nama = nama, ket = ket, petunjuk = petunjuk }; }
        static Suit()
        {
            ai["silas"] = new Ai { nama = "ALIBI", sifat = "Gak bisa bohong. Kepasang di badan tukang bohong.", kenal = "Halo. Saya ALIBI. Detak jantung Anda naik tiap Anda ngomong. Itu normal?", warna = Warna.Kuning };
            ai["kenji"] = new Ai { nama = "PATCH", sifat = "Minta maaf buat semua hal, termasuk cuaca.", kenal = "Maaf ganggu. Maaf udah nyala. Maaf.", warna = Warna.Toska };
            ai["boris"] = new Ai { nama = "TONNE", sifat = "Nimbang apa aja. Gak pernah basa-basi.", kenal = "TONNE. Berat Anda 104 kilo. Berat hati: 31.", warna = Warna.Emas };
            ai["nova"] = new Ai { nama = "FLARE", sifat = "Selalu ngitung jumlah anggota regu. Selalu.", kenal = "FLARE aktif. Anggota regu: satu. Harusnya enam.", warna = Warna.Hijau };
            B("silas_kepala", "Topeng Jujur", "Kaca depannya bening. Kata ALIBI, itu disengaja.", "Ada salon yang gak pernah kalah. Bikin dia kalah.");
            B("silas_tangan", "Sarung Tangan Copet", "Jarinya sepuluh. Yang kepake delapan.", "Penjaga malam yakin gak ada maling di kapal ini.");
            B("silas_kaki", "Sepatu Kabur", "Solnya aus di bagian belakang. Dipake buat mundur.", "Mesin minuman di distrik suka nelen koin. Sabar, terus kasar.");
            B("silas_punggung", "Jubah Tanda Tangan", "Kalau dibalik, isinya kontrak semua.", "Katanya stik es Big Pop ada yang berhadiah.");
            B("kenji_kepala", "Kacamata Rapat", "Bikin lu keliatan nyimak.", "TV di atap masih nangkep satu siaran. Cari salurannya.");
            B("kenji_tangan", "Sarung Tangan Minta Maaf", "Otomatis nangkup tiap salah ketik.", "Yang mulia suka tidur di atas barang hilang.");
            B("kenji_kaki", "Sepatu Kabel", "Colok dulu sebelum lari.", "Ada tombol yang jelas-jelas dilarang dicolek.");
            B("kenji_punggung", "Ransel Cadangan", "Isinya cadangan dari cadangan.", "Rex punya barang endorse yang gak pernah dibuka.");
            B("boris_kepala", "Helm Beku", "Dingin. Enak buat mikir.", "Di ruang pendingin ada balok es yang ada isinya. Butuh yang panas.");
            B("boris_tangan", "Tangan Timbangan", "Sekali genggam langsung ketauan beratnya.", "Pedagang Grubb nyimpen kuitansi lama. Tawar yang bener.");
            B("boris_kaki", "Sepatu Antre", "Betah berdiri berjam-jam.", "Di terminal, yang sabar dapet lebih dari sekadar bus.");
            B("boris_punggung", "Lengan Cadangan", "Dua tangan lagi. Buat megang piring.", "Di Tanah Karat, tumpukan yang paling jelek suka paling jujur.");
            B("nova_kepala", "Kacamata Bidik", "Bisa liat bintang. Bintangnya gak gerak.", "Pohon di kebun dilarang dipeluk. Kenapa ya?");
            B("nova_tangan", "Sarung Tangan Regu", "Ada inisial di dalemnya. Bukan inisial Nova.", "Jemuran di atap udah tiga tahun gak diangkat.");
            B("nova_kaki", "Sepatu Lompat", "Kekecilan dikit. Tetep dipake.", "Bocah di alun-alun pake sepatu kegedean. Dia kehilangan sandal.");
            B("nova_punggung", "Sayap Jaminan", "Pernah digadein buat tiga gelas kopi.", "Theo ninggal jaminan di kedai kopi. Tebus utangnya.");
        }
        public static Info Data(string hero, string bagian) { return info[hero + "_" + bagian]; }
        public static Ai OtakSuit(string hero) { return ai[hero]; }
        public static bool Punya(string hero, string bagian) { return Simpanan.Ada("suit_" + hero + "_" + bagian); }
        public static int Jumlah(string hero) { int n = 0; foreach (var b in Bagian) if (Punya(hero, b)) n++; return n; }
        public static int Total { get { int n = 0; foreach (var h in Simpanan.Urut) n += Jumlah(h); return n; } }
        public static int Tingkat(int bagian) { return bagian >= 4 ? 2 : bagian >= 2 ? 1 : 0; }
        public static string NamaB(string b) { return b == "kepala" ? "HELM" : b == "tangan" ? "TANGAN" : b == "kaki" ? "KAKI" : "PUNGGUNG"; }
    }
}
