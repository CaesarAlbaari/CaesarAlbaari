# Neko Mirage

![Nara, Bram, Lumi, Sable, Piko, dan Veyr](cats.webp)

SERA dibangun untuk menjaga waduk tetap penuh. Suatu pagi, mesin itu mencoret 82 anak kucing dari daftar penerima air. Salah satunya adik Nara. Pimpin regu tiga kucing melewati lima zaman dan sepuluh bab untuk menghentikan pemusnahan koloni terakhir.

## Bermain

Jalankan `python -m http.server 8000` dari folder game dan buka [localhost:8000](http://localhost:8000). Ketuk Mulai cerita untuk membuka prolog dan mengaktifkan musik. Di HP, putar layar ke posisi horizontal. Pilih mode Hemat dan gunakan tombol layar penuh bila didukung browser.

Temui Mira di desa pertama, aktifkan segel, kalahkan patroli dan masuki gerbang. Pilihanmu memengaruhi epilog.

| Aksi | HP | Keyboard |
| --- | --- | --- |
| Berjalan | Joystick atau ketuk tanah di desa | WASD |
| Putar kamera | Geser arena | Q atau R |
| Interaksi | Aksi saat dekat | E |
| Tembak | Tahan Panah | J |
| Jurus kelas | Jurus | K |
| Nova | Saat energi penuh | L |
| Elak | Elak | Spasi |
| Ganti anggota | Ketuk potret | 1–3 |

Enam karakter bisa direkrut melalui cerita. Pemanggilan memakai tiket gratis dari permainan. Selama koleksi belum lengkap, setiap lima panggilan berturut-turut menjamin setidaknya satu anggota baru. Pakaian di Atelier dibeli dengan koin permainan. Progres disimpan di browser. Kampanye SERA dimulai dari bab pertama saat beralih dari kampanye lama.

## Teknologi

JavaScript dan Canvas untuk dunia 3D, Web Audio untuk musik adaptif, serta Rust WebAssembly untuk material dan simulasi proyektil. Modul engine.wasm sudah disertakan. Untuk membangun ulang dengan Rust, pasang target `rustup target add wasm32-unknown-unknown` dan jalankan `sh build.sh`. Jika modul tidak tersedia, game memakai JavaScript.

Ilustrasi karakter dan latar dibuat dengan bantuan AI. Lisensi font Barlow tersedia di [Barlow-OFL.txt](Barlow-OFL.txt).
