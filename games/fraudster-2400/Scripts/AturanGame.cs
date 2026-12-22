using System.Collections.Generic;
using UnityEngine;

namespace Fraudster
{
    public enum Tipe { Tebas, Setrum, Hantam, Tembak, Cahaya }
    public enum Kat { Serang, Jurus, Bertahan, Barang }
    public enum Sasaran { Satu, Semua, Teman, SemuaTeman, Sendiri }

    [System.Serializable]
    public class DataHero
    {
        public string id, nama;
        public Color32 warna;
        public int hp, sp, atk, def, spd;
        public Tipe tipe;
        public string senjata;
        public string[] jurus;
        public string mulai, menang, tumbang;
    }

    [System.Serializable]
    public class DataJurus
    {
        public string id, nama;
        public int sp, gas;
        public Sasaran sasaran;
        public bool serangan;
        public Tipe tipe;
        public float power = 1f;
        public int hit = 1;
        public bool pamungkas;
        [TextArea] public string teriak, keterangan;
    }

    [System.Serializable]
    public class DataMusuh
    {
        public string id, nama, aset;
        public int hp, tameng, def, spd, atk;
        public Tipe[] lemah;
        public int aksi = 1;
        public int exp, kredit;
        public string otak;
        public string serangan;
        [TextArea] public string[] omongan;
    }

    [System.Serializable]
    public class DataTarung
    {
        public string id;
        public string[] gelombang;      // tiap isi: "drone,gema"
        public string musik = "tarung";
        public bool bos;
        public float kaliHp = 1f, kaliAtk = 1f;
        public string kejahatan;        // kartu buronan bos
    }

    [System.Serializable]
    public class DataBarang
    {
        public string id, nama;
        [TextArea] public string keterangan;
        public int harga;
        public string efek;             // hp, sp, gas, bangun, atau kosong (koleksi)
        public int nilai;
    }

    [System.Serializable]
    public class DataSenjata
    {
        public string hero;
        public string[] nama = new string[3];
        [TextArea] public string[] keterangan = new string[3];
        public int hargaT2;
    }

    // Semua angka game ada di sini. Klik asetnya di folder Resources/Fraudster/Data buat ngedit lewat Inspector.
    [CreateAssetMenu(menuName = "Fraudster/Aturan Game")]
    public class AturanGame : ScriptableObject
    {
        [Header("Rumus combat")]
        public float kaliLemah = 1.35f;
        public float kaliJebol = 2f, kaliGalat = 1.25f, kaliKetebak = 0.6f, kaliGertak = 1.4f, kaliResonansi = 1.3f;
        public float gasPower = 0.6f, gasHeal = 0.5f;
        public int meterGalat = 12, meterGertak = 18, meterJebol = 20, meterKena = 4;
        public float amukPower = 2.2f;
        public float pulihAntarGelombang = 0.35f;

        [Header("Naik level")]
        public float hpPerLevel = 0.07f;
        public float atkPerLevel = 0.05f, defPerLevel = 0.8f;
        public int spPerLevel = 3, expPerLevel = 45;
        public float suitAtk = 0.055f, suitHp = 0.045f;
        [Header("Skala musuh: tim 1, 2, 3, 4 orang")]
        public float[] skalaHpTim = { 0.42f, 0.62f, 0.82f, 1f };
        public float[] skalaAtkTim = { 0.6f, 0.68f, 0.86f, 1.05f };
        public float skalaHpLevel = 0.075f, skalaAtkLevel = 0.055f;

        public List<DataHero> hero = new List<DataHero>();
        public List<DataJurus> jurus = new List<DataJurus>();
        public List<DataMusuh> musuh = new List<DataMusuh>();
        public List<DataTarung> tarung = new List<DataTarung>();
        public List<DataBarang> barang = new List<DataBarang>();
        public List<DataSenjata> senjata = new List<DataSenjata>();

        public DataHero Hero(string id) { return hero.Find(h => h.id == id); }
        public DataJurus Jurus(string id) { return jurus.Find(h => h.id == id); }
        public DataMusuh Musuh(string id) { return musuh.Find(h => h.id == id); }
        public DataTarung Tarung(string id) { return tarung.Find(h => h.id == id); }
        public DataBarang Barang(string id) { return barang.Find(h => h.id == id); }
        public DataSenjata Senjata(string heroId) { return senjata.Find(h => h.hero == heroId); }

        static AturanGame _i;
        public static AturanGame I
        {
            get
            {
                if (_i == null)
                {
                    _i = Resources.Load<AturanGame>("Fraudster/Data/AturanGame");
                    if (_i == null || _i.hero.Count == 0) { _i = CreateInstance<AturanGame>(); _i.IsiBawaan(); }
                }
                return _i;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { _i = null; }

        [ContextMenu("Balikin ke angka bawaan")]
        public void IsiBawaan()
        {
            hero.Clear(); jurus.Clear(); musuh.Clear(); tarung.Clear(); barang.Clear(); senjata.Clear();

            H("silas", "Silas", 0xF46A5E, 460, 60, 52, 22, 15, Tipe.Tebas, "gunting", "potong,keramas,tatapan,botak",
                "Tenang. Gue profesional. Profesinya apa, nanti.", "Makasih atas kepercayaannya.", "Kali ini... gue gak pura-pura...");
            H("kenji", "Kenji", 0x5CCBD6, 380, 90, 46, 18, 12, Tipe.Setrum, "laptop", "password,hotspot,otp,format",
                "Bentar, laptop gue update.", "Menang. Save dulu sebelum ada yang protes.", "Koneksi... terputus...");
            H("boris", "Boris", 0xFFC247, 580, 45, 60, 32, 9, Tipe.Hantam, "palu", "gerobak,pasang,ketok,timbangan",
                "Gue belum sarapan.", "Scrapnya gue ambil. Lu dapet pengalaman.", "Merem bentar. Bangunin pas nasi mateng.");
            H("nova", "Nova", 0x8FD16A, 350, 80, 56, 17, 17, Tipe.Tembak, "senter", "kelilipan,minum,sebentar,lampu",
                "Cepetan, gue ada cucian.", "Udah? Gue belum serius.", "Angkatin... jemuran gue...");

            J("potong", "Potong Dikit Aja", 12, Sasaran.Satu, true, Tipe.Tebas, 0.7f, 3, "Dikit kok. Yang sisa.", "Tebas 3 kali.");
            J("keramas", "Baca Orang", 8, Sasaran.Satu, false, Tipe.Tebas, 0, 0, "Lu takut. Keliatan dari baut lu.", "Buka semua kelemahan musuh. Meter +15.");
            J("tatapan", "Jual Asuransi", 14, Sasaran.Satu, false, Tipe.Tebas, 0, 0, "Kalau lu mukul gue, polisnya hangus.", "ATK musuh -30% selama 2 ronde.");
            J("botak", "PENIPUAN ABAD INI", 30, Sasaran.Satu, true, Tipe.Tebas, 4f, 1, "Tanda tangan di sini. Di sini. Nyawanya di sini.", "Tembus DEF. Korbannya baru sadar pas udah kena.", true);
            J("password", "Password Mantan", 16, Sasaran.Semua, true, Tipe.Setrum, 0.9f, 1, "Ketebak. Lu belum move on.", "Setrum semua musuh.");
            J("hotspot", "Bagi Hotspot", 10, Sasaran.Teman, false, Tipe.Setrum, 0, 0, "Jangan dipake nonton. Gue serius.", "Temen +18 SP.");
            J("otp", "Kirim Ulang OTP", 14, Sasaran.Satu, false, Tipe.Setrum, 0, 0, "Tunggu 59 detik ya.", "Lempar giliran musuh ke paling belakang.");
            J("format", "FORMAT PABRIK", 30, Sasaran.Semua, true, Tipe.Setrum, 2f, 1, "Data ilang. Harga diri ikut.", "Setrum gede ke semua, buff musuh ilang.", true);
            J("gerobak", "Gerobak Blong", 14, Sasaran.Semua, true, Tipe.Hantam, 1f, 1, "Permisi. Remnya gue jual kemarin.", "Hantam semua musuh.");
            J("pasang", "Gue Aja, Udah Biasa", 8, Sasaran.Sendiri, false, Tipe.Hantam, 0, 0, "Gue pernah dimarahin tiga bos.", "Semua serangan tunggal ke Boris, damage -60%.");
            J("ketok", "Ketok Magic", 12, Sasaran.Satu, true, Tipe.Hantam, 1.6f, 1, "Penyoknya gue pindahin ke lu.", "Kena kelemahan: Shield -2.");
            J("timbangan", "TIMBANGAN KIAMAT", 30, Sasaran.Semua, true, Tipe.Hantam, 3f, 1, "Semua gue kiloin.", "Hantaman raksasa ke semua.", true);
            J("kelilipan", "Kelilipan?", 10, Sasaran.Satu, true, Tipe.Cahaya, 0.9f, 2, "Sini gue tiupin. Dua kali.", "Cahaya 2 kali.");
            J("minum", "Minum Dulu", 16, Sasaran.SemuaTeman, false, Tipe.Cahaya, 130, 1, "Air putih. Obat segala penyakit.", "Pulihin semua, bangunin yang tumbang.");
            J("sebentar", "Sebentar Ya", 12, Sasaran.Satu, true, Tipe.Tembak, 2.2f, 1, "Sebentar.", "Meledak di akhir ronde.");
            J("lampu", "LAMPU 5000 WATT", 30, Sasaran.Semua, true, Tipe.Cahaya, 1.8f, 1, "Listrik satu blok gue pinjem.", "Cahaya ke semua, buka kelemahan.", true);

            M("drone", "Drone Vesper", "drone", 670, 3, 20, 13, 88, "Setrum,Tembak", 1, 16, 9, "drone", "Tilang Elektronik",
                "Maaf Kak. Percakapan ini direkam demi kualitas penculikan.", "Mohon jangan bergerak. Bergerak kena biaya admin.");
            M("drone_awal", "Drone Layanan", "drone", 900, 2, 20, 9, 80, "Tebas,Tembak", 1, 24, 9, "drone", "Tilang Elektronik",
                "Maaf Kak. Percakapan ini direkam demi kualitas penculikan.", "Bohong Kakak barusan kami kasih bintang empat.");
            M("gema", "Gema Rongsok", "gema", 1020, 4, 35, 8, 112, "Hantam,Cahaya", 1, 22, 13, "gema", "Nostalgia Kompor",
                "Kompor udah gue matiin belum ya...", "Punya lu gue salin. Gue ubah dikit.");
            M("satpam", "Satpam Grubb", "satpam", 900, 3, 45, 14, 96, "Hantam,Setrum", 1, 20, 14, "satpam", "Parkirnya, Bos",
                "Parkirnya, Bos.", "Nyawa lu gak laku. Bautnya boleh.");
            M("pendeta", "Jemaat Poni Miring", "pendeta", 1100, 4, 30, 10, 80, "Tebas,Cahaya", 1, 22, 13, "pendeta", "Seminar Kilat",
                "Kamu pasti bisa! Biaya seminar nyusul.", "Sudahkah Anda tersenyum hari ini? Wajib soalnya.");
            M("kipas", "Kipas Dendam", "kipas", 980, 4, 28, 16, 104, "Hantam,Setrum", 1, 24, 14, "kipas", "Masuk Angin",
                "Nomor tiga. Lu minta nomor TIGA?", "Dulu gue cuma muter. Sekarang gue muter pake niat.");
            M("toilet", "Toilet Bintang Lima", "toilet", 1250, 5, 34, 11, 110, "Cahaya,Tebas", 1, 28, 18, "toilet", "Siram Paksa",
                "Beri kami bintang 5 sebelum keluar.", "Ulasan Anda akan kami siram.");
            M("pendeta_besar", "Pendeta Besar", "pendeta_besar", 2300, 5, 30, 10, 104, "Tebas,Cahaya", 2, 90, 60, "pendeta_besar", "Pukulan Motivasi",
                "Seminar 6 jam. Snack satu. Berbagi.", "Tepuk tangan dulu buat diri kalian yang bentar lagi tiada!");
            M("minibus", "Minibus Mecha", "minibus", 3100, 6, 45, 9, 128, "Setrum,Hantam", 2, 130, 90, "minibus", "Seruduk Trotoar",
                "SATU LAGI! SATU LAGI BERANGKAT!", "GESER DIKIT, MASIH MUAT TUJUH.");
            M("komandan", "Komandan Sisa", "komandan", 4200, 7, 48, 13, 138, "Setrum,Cahaya", 2, 180, 120, "komandan", "Sabetan Kipas Kardus",
                "Terakhir ya.", "Ini baru yang terakhir.", "Yang tadi salah hitung.");
            M("vesper1", "Lord Vesper", "vesper_bos", 4800, 7, 45, 14, 140, "Tebas,Tembak", 2, 0, 0, "vesper", "Pelukan Tagihan",
                "Halo Kak! Jiwanya antrean nomor 4.812. Mohon jangan mati dulu ya.", "Tenang, abis diunggah cicilannya lunas.");
            M("vesper2", "Vesper (Mode Penagih)", "vesper_retak", 5600, 8, 50, 16, 152, "Hantam,Cahaya", 2, 0, 0, "vesper2", "Debt Collector",
                "Kakak... belum... BAYAR.", "Data perasaan Kakak aman. Cuma dibagi ke 14 mitra.");

            T("latihan", "tarung", false, 1.1f, 0.7f, null, "drone_awal");
            T("distrik1", "tarung", false, 0.85f, 0.85f, null, "drone,drone");
            T("jemaat1", "tarung", false, 0.85f, 0.85f, null, "pendeta,drone");
            T("jemaat2", "tarung", false, 0.8f, 0.72f, null, "drone,pendeta,drone");
            T("bos_pendeta", "bos", true, 1.35f, 1.2f, "Seminar 6 jam, snack satu", "pendeta_besar");
            T("pasar1", "tarung", false, 0.85f, 0.8f, null, "satpam,satpam");
            T("pasar2", "tarung", false, 0.75f, 0.75f, null, "satpam,gema,drone");
            T("bos_minibus", "bos", true, 1f, 1.2f, "Bilang \"langsung berangkat\" sejak 2394", "satpam,drone", "minibus");
            T("karat1", "tarung", false, 0.9f, 0.85f, null, "gema,gema");
            T("karat2", "tarung", false, 0.8f, 0.78f, null, "gema,drone,gema");
            T("liang1", "tarung", false, 0.85f, 0.8f, null, "kipas,kipas");
            T("liang2", "tarung", false, 0.72f, 0.7f, null, "kipas,gema,kipas");
            T("bos_komandan", "bos", true, 1f, 1.2f, "Bilang \"terakhir ya\" tiga kali", "komandan");
            T("bahtera1", "tarung", false, 0.95f, 0.95f, null, "toilet,pendeta,drone");
            T("bahtera2", "tarung", false, 0.95f, 0.95f, null, "toilet,toilet");
            T("bahtera3", "tarung", false, 0.95f, 0.95f, null, "pendeta,toilet,gema");
            T("bos_vesper1", "vesper", true, 1.05f, 1.25f, "Bunga 2% per hari. Sisanya menyusul", "vesper1");
            T("bos_vesper2", "vesper", true, 1.05f, 1.25f, "Nagih orang yang udah gak ada", "vesper2");

            B("es_coklat", "Es Coklat Iler", "HP +180 buat satu orang. Iler siapa? Jangan tanya.", 12, "hp", 180);
            B("es_stroberi", "Es Rasa Ketek", "SP +45 buat satu orang. Asemnya alami.", 14, "sp", 45);
            B("es_melon", "Es Melon Kentut", "Boost +2 buat satu orang. Gasnya beneran.", 18, "gas", 2);
            B("balsem", "Balsem Pusaka", "Bangunin yang tumbang, HP 50%. Baunya yang bangunin.", 25, "bangun", 50);
            B("usb", "USB Kunci Galat", "Jangan dijual. (Udah dua kali.)", 0, "", 0);
            B("bon_gilang", "Bon Theo", "Kopi 3x. Gak pernah ditagih. Disimpen aja.", 0, "", 0);
            B("bon", "Tagihan Pinjol", "Kertasnya melotot. Ditutupin malah nambah.", 0, "", 0);
            B("galon", "Tuan Galon", "Kosong, tapi gayanya penuh.", 0, "", 0);
            B("kerupuk", "Kerupuk Melempem", "Melempem sejak Bumi masih ada.", 0, "", 0);
            B("kentut", "Kentut Kaleng", "Edisi pesta. Jangan dikocok.", 0, "", 0);
            B("koyo", "Koyo Jidat", "Tempel di jidat, langsung keliatan punya beban.", 0, "", 0);
            B("upil", "Upil Nano", "Teknologi alien Grubb. Atau bukan teknologi.", 0, "", 0);
            B("sandal", "Sandal Kiri", "Udah merdeka. Gak mau balik ke yang kanan.", 0, "", 0);
            B("kaos_kaki", "Kaos Kaki Basi", "Dipake tiga hari, disimpen tiga abad.", 0, "", 0);
            B("daster", "Daster Sakti", "Armor tertinggi umat manusia. Yang pake gak bisa dibantah.", 0, "", 0);
            B("gigi", "Gigi Profesor", "Ketinggalan di lab. Ada yang emas satu.", 0, "", 0);
            B("poster", "Poster Kumisan", "Bukan gue yang gambar. Gue yang gambar.", 0, "", 0);

            S("silas", 0, "Gunting ALIBI|Mode dasar.", "Gunting ALIBI Mk.II|Potong Dikit Aja jadi 4 hit.", "Gunting Notaris|Penipuan Abad Ini langsung bikin BREAK.");
            S("kenji", 0, "Layar PATCH|Mode dasar.", "Layar PATCH Mk.II|Password Mantan diskon 4 SP.", "Layar Admin|Kirim Ulang OTP kena semua musuh.");
            S("boris", 0, "Palu TONNE|Mode dasar.", "Palu TONNE Mk.II|Gue Aja sekalian bales mukul.", "Palu Timbang|Ketok Magic: Shield -3.");
            S("nova", 0, "Senapan FLARE|Mode dasar.", "Senapan FLARE Mk.II|Kelilipan? jadi 3 hit.", "Mercusuar|Minum Dulu kasih +1 Boost.");
        }

        void H(string id, string nama, int w, int hp, int sp, int atk, int def, int spd, Tipe t, string senj, string jr, string a, string b, string c)
        {
            hero.Add(new DataHero { id = id, nama = nama, warna = new Color32((byte)(w >> 16), (byte)(w >> 8 & 255), (byte)(w & 255), 255), hp = hp, sp = sp, atk = atk, def = def, spd = spd, tipe = t, senjata = senj, jurus = jr.Split(','), mulai = a, menang = b, tumbang = c });
        }
        void J(string id, string nama, int sp, Sasaran s, bool serang, Tipe t, float p, int hit, string teriak, string ket, bool pam = false)
        {
            jurus.Add(new DataJurus { id = id, nama = nama, sp = sp, gas = pam ? 3 : 0, sasaran = s, serangan = serang, tipe = t, power = p, hit = hit, teriak = teriak, keterangan = ket, pamungkas = pam });
        }
        void M(string id, string nama, string aset, int hp, int tameng, int def, int spd, int atk, string lemah, int aksi, int exp, int kredit, string otak, string serangan, params string[] omong)
        {
            var l = new List<Tipe>();
            foreach (var s in lemah.Split(',')) l.Add((Tipe)System.Enum.Parse(typeof(Tipe), s));
            musuh.Add(new DataMusuh { id = id, nama = nama, aset = aset, hp = hp, tameng = tameng, def = def, spd = spd, atk = atk, lemah = l.ToArray(), aksi = aksi, exp = exp, kredit = kredit, otak = otak, serangan = serangan, omongan = omong });
        }
        void T(string id, string musik, bool bos, float khp, float katk, string jahat, params string[] gel)
        {
            tarung.Add(new DataTarung { id = id, musik = musik, bos = bos, kaliHp = khp, kaliAtk = katk, kejahatan = jahat, gelombang = gel });
        }
        void B(string id, string nama, string ket, int harga, string efek, int nilai)
        {
            barang.Add(new DataBarang { id = id, nama = nama, keterangan = ket, harga = harga, efek = efek, nilai = nilai });
        }
        void S(string h, int harga, params string[] t)
        {
            var d = new DataSenjata { hero = h, hargaT2 = harga };
            for (int i = 0; i < 3; i++) { var p = t[i].Split('|'); d.nama[i] = p[0]; d.keterangan[i] = p[1]; }
            senjata.Add(d);
        }
    }
}
