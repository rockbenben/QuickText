<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>pengelola snippet dan pemekar teks yang menetap di baki Windows.</em>

[⬇ Unduh versi terbaru (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 instalator · x64/ARM64 Portabel

<details>
<summary>Bahasa</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Português](README.pt.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · **Bahasa Indonesia** · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Panggil panel di atas jendela mana pun, ketik beberapa huruf, snippet mendarat di kursor](../images/quicktext-demo.webp)

**Berhenti mengetik hal yang sama dua kali.** QuickText tinggal di tray Windows: simpan teks yang Anda pakai berulang kali — email, alamat, tanda tangan, templat, balasan siap pakai, gambar — cukup sekali, lalu di **kotak input mana pun** ketik beberapa tombol atau sebuah singkatan dan teks itu langsung mendarat tepat di kursor Anda. Multi-baris, karakter khusus, dan emoji dipertahankan karakter demi karakter.

- WPF / .NET 10, exe portabel file tunggal, **tanpa akun, luring secara bawaan** — hanya pemeriksaan pembaruan opsional yang menghubungi GitHub.
- Data berupa **JSON lokal** di folder Anda sendiri — taruh di Dropbox / OneDrive / NAS untuk sinkronisasi.
- Tema gelap dan terang (atau ikuti Windows), **18 bahasa UI** (dengan pencerminan kanan-ke-kiri untuk bahasa Arab), pengaturan berlaku seketika.

## Lihat dalam 30 detik

Di **tempat mana pun Anda bisa mengetik** — misalnya Anda butuh email Anda di sebuah kotak chat:

1. **Panggil** — tekan `Ctrl+Shift+8`; panel muncul di atas jendela aktif. Lepaskan tombol, lalu tekan lagi pintasan itu untuk menyembunyikan panel.
2. **Cari** — ketik beberapa huruf; kecocokan disorot. Ia mencocokkan nama, pinyin (lengkap + inisial), singkatan, dan isi. Saat hanya isi yang cocok, baris hasil menampilkan baris yang cocok.
3. **Enter** — email ditempel **tepat di tempat kursor Anda tadi**. Selesai.

- Tanpa mengetik apa pun untuk menelusuri per kategori, dengan `Recent` / `Favorites` disematkan di atas; yang paling sering Anda pakai **naik ke atas** secara otomatis. Kategori kosong menampilkan pesan kosong dan tombol «Tambah snippet» yang menaruh snippet baru di sana; petunjuk baris di footer tidak ditampilkan.
- `↑↓` untuk berpindah · `←→` untuk ganti kategori · `Alt+1–9` pilih cepat · klik ganda pada cuplikan untuk mengirimnya · `Esc` untuk menutup.
- Tekan `Ctrl+F` untuk memilih teks pencarian dan `Alt+↓` untuk membuka daftar kategori. Pencarian hanya mencakup kategori yang dipilih, meski namanya berisi spasi. Jika tidak ada hasil, cari kata yang sama di semua kategori atau tekan `Enter` untuk membuat cuplikan di kategori pilihan.
- Saat menelusuri kategori, tekan `Ctrl+1` untuk melihat 9 cuplikan yang paling sering digunakan atau `Ctrl+2` untuk semua favorit. Klik bintang di samping cuplikan atau tekan `Ctrl+D` untuk menambah atau menghapusnya dari favorit.
- Hasil di isi teks menampilkan kata kunci beserta konteksnya. Buka pratinjau dengan `Ctrl+Space`, telusuri teks panjang dengan `Page Up` / `Page Down` atau buka gambar ukuran penuh dari bilah pratinjau.
- Setiap baris menunjukkan tindakan salin, tempel, atau tempel lalu tekan Enter. Bagian bawah mengikuti pilihan. Tanpa tujuan tempel, QuickText hanya menyalin. Panel yang disematkan menampilkan hasil sejenak.
- Saat merangkai teks, IME menangani tombol `Enter`. Setelah teks dikonfirmasi, tekan `Enter` untuk mengirim hasil pencarian yang dipilih.

## Unduh

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Paket | Runtime |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Penginstal (x64) | disertakan |
| `QuickText-<tag>-win-x64.zip` — Portabel | disertakan |
| `QuickText-<tag>-win-arm64.zip` — Portabel | disertakan |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Ringkas | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Ringkas | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Instalasi baru secara default untuk pengguna saat ini. Pembaruan mempertahankan instalasi untuk pengguna saat ini atau untuk semua pengguna. [Cara menghapus versi lama jika 1.5.0 dan 1.5.1 sama-sama terpasang (bahasa Inggris)](../duplicate-install.md#english)

Penghapusan instalasi mempertahankan data Anda dan menghapus entri startup QuickText yang mengarah ke salinan ini. Entri di profil pengguna yang telah keluar mungkin perlu dihapus secara manual.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

File exe tidak ditandatangani kode, sehingga Windows SmartScreen akan menampilkan peringatan saat pertama dijalankan: klik **More info → Run anyway**.


## Di mana Anda akan memakainya

Di mana pun Anda **mengetik hal yang sama berulang-ulang di Windows**. Aplikasi ini tinggal di tray dan bekerja di setiap kotak input (jendela chat, formulir browser, editor, klien email — tidak terikat pada satu aplikasi). Ini adalah **pengelola snippet dan text expander dalam satu**, plus pencarian pinyin, templat variabel, dan gambar.

| Siapa                           | Apa yang mereka simpan                                                                                    |
| ------------------------------- | --------------------------------------------------------------------------------------------------------- |
| **Support / e-commerce**        | Balasan siap pakai, jawaban standar, teks promo, kode QR atau foto produk                                 |
| **Sales / bisnis**              | Templat email, kalimat pembuka, penawaran harga, salam penutup                                            |
| **Developer / ops**             | Perintah, konfigurasi, JSON, boilerplate (`{...}` dikeluarkan apa adanya, tak pernah diurai)              |
| **Kantor / pengisian formulir** | Email, alamat, telepon, nomor identitas, templat notulen rapat (memberi prompt, mengingat nilai terakhir) |
| **HR / admin / hukum**          | Pemberitahuan onboarding, notifikasi standar, disklaimer — lokal, offline, cocok untuk konten sensitif    |

> **Sebelum menyimpan sesuatu yang sensitif.** Cuplikan disimpan sebagai **JSON teks biasa**, sengaja tidak dienkripsi — supaya Anda bisa membaca, mem-*diff*, dan menyunting berkasnya sendiri. Untuk templat dan kalimat baku di komputer yang hanya Anda pakai, ini tidak masalah. Artinya juga: nomor identitas atau kata sandi yang ditaruh di sana bisa dibaca apa pun yang bisa membaca berkas itu — termasuk program lain yang berjalan dengan akun Anda, dan penyedia sinkronisasi bila foldernya Anda taruh di Dropbox / OneDrive. Untuk rahasia yang sesungguhnya, pakai pengelola kata sandi, dan biarkan QuickText untuk teks yang Anda rela terlihat orang.

## Tiga cara mengaksesnya — pilih yang cocok

Pustaka yang sama, tiga cara mengambilnya; campur sesuka Anda:

| Cara                    | Cara memicu                                                      | Paling cocok untuk                                           |
| ----------------------- | ---------------------------------------------------------------- | ------------------------------------------------------------ |
| 🔍 **Pencarian panel**  | `Ctrl+Shift+8` → ketik → Enter                                   | Banyak snippet, pemakaian sesekali, menelusuri untuk memilih |
| ⌨️ **Singkatan inline** | Cukup ketik `;sig` lalu Space / Tab / Enter                      | Frasa tetap yang sering dipakai, tanpa perlu panel           |
| 🧩 **Templat variabel** | Ambil snippet dengan `{variables}` lewat salah satu cara di atas | Email / formulir: satu templat, beberapa kata diganti        |

- **Gambar juga**: tambahkan dari clipboard atau file, ditempel sebagai gambar saat dikirim; gambar bisa punya singkatan, jadi ketik singkatannya dan dapatkan gambarnya (kode QR, tanda tangan logo).
- **Output per snippet**: frasa chat terkirim otomatis setelah ditempel, snippet kode tak pernah — jadi tidak saling mengganggu.

Detail lengkap tentang singkatan dan variabel ada di **Rincian** di bawah — bagian **Placeholder** dan **Singkatan**.

---

**Rincian**

## Langsung jalan tanpa setup

Klik ganda **`QuickText.exe`**; ia tinggal di **system tray** (tanpa tombol taskbar). Pada **pertama kali dijalankan** ia:

- menaruh **pustaka awal** kecil (dua kategori; teks awal dalam bahasa Inggris, Jepang, atau Tionghoa, dan bahasa UI lain memakai bahasa Inggris) supaya Anda bisa langsung mencobanya;
- menampilkan balon berisi hotkey pemanggil — default **`Ctrl+Shift+8`**.

- Ikon di pojok kanan atas panel: **＋ Baru** · **Manager** (buka editor) · **Pengaturan** · **📌 Sematkan** (biarkan panel tetap terbuka setelah pengiriman, agar bisa memuntahkan beberapa berturut-turut). Langsung menuju Manager / Pengaturan tanpa harus kembali ke tray.
- Tekan `Ctrl+P` untuk menyematkan atau melepas panel. Saat disematkan, hasil tetap terlihat setelah cuplikan digunakan dan teks pencarian terpilih. Pilih hasil lain atau ketik pencarian baru. `F1` menampilkan atau menyembunyikan pintasan yang tersedia.

## Tambah / edit teks Anda

Di tempat sampah, `Ctrl+F` mencari nama, isi, singkatan atau kategori asal. Pilih untuk melihat teks atau gambar. Gunakan `Ctrl` atau `Shift` untuk memulihkan beberapa entri ke kategori asal. Tombol kosongkan disembunyikan saat memfilter. `Esc` menghapus pencarian.

> Mengganti atau menghapus gambar juga perlu disimpan. Gambar lama dibersihkan setelah penyimpanan berhasil; membuang perubahan mempertahankan gambar asli.

![Manager: kategori dan snippet di kiri, editor di kanan](../images/quicktext-manager.webp)

> Jika penyimpanan gagal, pengelola mempertahankan draf dan tetap pada cuplikan saat ini. Pencarian memakai konten terakhir yang berhasil disimpan. Coba lagi setelah berkas dapat ditulis. Saat membatalkan penghapusan, cuplikan ditulis kembali sebelum salinannya di tempat sampah dihapus. Jika gagal, coba Ctrl+Z lagi setelah berkas dapat ditulis.

- **Tray → Buka Manager** — editor lengkap: kategori dan snippet di kiri, editor di kanan. Tambah/ganti nama/hapus kategori (dengan tag warna: 6 warna atau tanpa warna), edit snippet (nama, singkatan, isi, gambar). Seret untuk menyusun ulang atau memindahkan antar kategori; `Ctrl+Z` membatalkan penghapusan. Mengganti nama mempertahankan posisi kategori. Gunakan ↑ / ↓ untuk mengurutkan kategori atau satu cuplikan. Pilih beberapa cuplikan dengan Ctrl atau Shift, lalu pilih atau buat kategori di menu pemindahan.
- **Tray → Baru dari clipboard** — buat snippet baru dari isi clipboard saat ini dan buka di Manager untuk menyelesaikannya (tekan **Simpan** untuk menulisnya ke disk; menutup Manager akan menanyakan apakah ingin menyimpan atau membuang perubahan).
- **Buat di panel** — ketik teks di kotak pencarian lalu tekan `Ctrl+N` untuk menyimpannya sebagai snippet baru (teks itu menjadi isi; `@kategori …` menaruhnya di kategori tersebut, sekalipun kategorinya kosong) dan langsung ke Manager untuk menyelesaikan (`Ctrl+E` mengedit yang terpilih).

> **Teks panjang / kode**: tombol `⤢` di atas isi membukanya dalam editor hampir layar penuh (atau tekan `Ctrl+Shift+Enter` di dalam isi); `Esc` atau "Selesai" mengakhiri penyuntingan; jika ada yang diubah, ditanya dulu apakah disimpan atau dibuang. Dengan "Aktifkan placeholder {variable}" dicentang, token **diwarnai menurut jenisnya** — variabel cyan, token otomatis seperti `{date}` amber, `{snippet:x}` ungu, `{cursor}` cyan putus-putus — sementara nama snippet yang salah eja, format tanggal yang tidak valid, atau kurung kurawal yang tidak ditutup mendapat **garis bawah bergelombang merah** yang bisa Anda arahkan kursor untuk melihat alasannya. Semua itu ditempel **apa adanya** saat dikirim, yang dulu baru diketahui setelah menempel hal yang salah. Mengarahkan kursor ke token tanggal juga menampilkan pratinjau nilai hasilnya. Untuk kode, biarkan kotak centang itu tidak dicentang: highlighting dinonaktifkan sepenuhnya sehingga isi yang penuh `{}` tetap tenang, dan status bar hanya mencatat berapa banyak token yang akan dikeluarkan apa adanya. Termasuk juga: **Enter mempertahankan indentasi** dan **`Tab` mengindentasi seluruh seleksi multi-baris**.
>
> Cari dengan `Ctrl+Shift+F` di teks pengelola atau `Ctrl+F` di editor besar. `Enter` dan `Shift+Enter` berpindah antarhasil. `Esc` menutup pencarian terlebih dahulu. Jika variabel aktif, gunakan bilah bawah untuk menyisipkan placeholder atau beralih ke yang berikutnya.
>
> Letakkan gambar di editor atau gunakan berkas atau papan klip untuk menambah atau mengganti gambar. Klik untuk menyesuaikan jendela atau melihat pada 100%. Menghapus gambar tetap menyimpan teks.
>
> Jendela yang diperbesar **selalu menampilkan nomor baris**, dan footernya menawarkan pemilih **format kode** — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell, dan INI, 13 semuanya — yang menyorot sintaks isi dan diingat per snippet. **Teks yang tersimpan tetap polos dan yang ditempel tidak berubah.** Highlighting placeholder mewarnai latar belakang sementara highlighting sintaks mewarnai glyph, jadi keduanya tidak pernah berbenturan: isi JSON dengan `{variables}` di dalamnya menampilkan struktur dan variabelnya sekaligus.

## Placeholder (satu templat, banyak situasi) · dipilih per snippet

Mulai dari kolom kosong pertama. Gunakan `Tab` untuk berpindah atau lompat ke kolom kosong berikutnya. Nilai terakhir diutamakan. Klik panah atau tekan `Ctrl+D` untuk memulihkan nilai bawaan. Daftar menerima teks bebas dan kolom boleh kosong.

Tekan `Ctrl+K` untuk mencari kategori di pengelola. Pilih dengan ↑ / ↓, pindah dengan `Enter` dan hapus pencarian dengan `Esc`. Draf dan pilihan tetap ada saat mencari. **Pindah ke sini** memindahkan cuplikan terpilih ke hasil tersebut. Gunakan **…** atau klik kanan untuk mengubah nama, warna, urutan atau menghapus kategori.

Di pengelola, tekan `Ctrl+3` untuk mencari di semua kategori berdasarkan nama, singkatan, isi atau nama kategori. Anda juga bisa memakai filter lanjutan. Klik hasil atau tekan `Enter` untuk membukanya di kategori asal. Gunakan tombol di barisnya untuk memfavoritkan atau memindahkan cuplikan itu saja. `Ctrl+3` memulihkan pencarian terakhir.

Di semua kategori, kelompokkan hasil menurut kategori untuk mengikuti urutan pustaka. Pilih semua di samping judul grup hanya mencentang hasil grup itu. Klik jumlah penggunaan atau waktu perubahan untuk melihat cuplikan yang sering digunakan atau baru diedit terlebih dahulu. Klik lagi untuk membalik urutan. Matikan pengelompokan untuk mengurutkan semua hasil tanpa mengubah urutan tersimpan.

Klik judul untuk membuka atau menciutkan grup, atau gunakan tombol atas untuk semua grup. Menciutkan grup menghapus centangnya. Pilih semua hanya berlaku untuk grup terbuka. Tekan `Ctrl+G`, ketik sebagian nama kategori dan pilih dengan ↑ / ↓. `Enter` membuka grup pada hasil pertama. `Esc` kembali tanpa mengubah pencarian atau urutan.

Klik kanan hasil untuk melihat pratinjau, mengedit, menemukan, mengubah status favorit, atau memindahkan cuplikan itu saja meski beberapa dicentang. Pensil di bawah bintang membuka edit cepat.

Seret judul atau teks hasil ke kategori tujuan. Menyeret hasil yang dicentang memindahkan semua hasil yang dicentang, sedangkan hasil lain berpindah sendiri. Kategori yang disorot menampilkan jumlah sebelum dan sesudah. Tekan `Esc` untuk membatalkan.

Bilah hanya menghitung cuplikan yang dipindahkan. Buka untuk melihat kategori dan posisi asal. Gunakan **Urungkan pemindahan** atau `Ctrl+Z` di daftar hasil sebelum menutup bilah, memindahkan lagi, menghapus, memuat ulang atau menutup pengelola. Kategori baru tetap ada.

Tekan `F1` di pencarian atau daftar hasil untuk melihat pintasan. `Ctrl+Shift+G` mengubah pengelompokan, `Ctrl+↑ / ↓` membuka grup di sebelahnya dan `Ctrl+Enter` mengubah centang. `Ctrl+Shift+A` memilih hasil terbuka, `Ctrl+Shift+D` mengubah favorit dan `Ctrl+M` memindahkan pilihan. `F6` beralih antara pencarian dan daftar. Di daftar gunakan `Space` untuk mencentang, `Ctrl+A` untuk memilih semua dan `Delete` untuk mengonfirmasi penghapusan. Dalam daftar, `Shift+↑ / ↓` memperluas atau memperkecil rentang pilihan.

Klik ikon pratinjau atau tekan `Ctrl+Space` di kotak pencarian untuk melihat teks lengkap atau gambar. Gunakan `F2` untuk mengedit, `Ctrl+PageUp` / `Ctrl+PageDown` untuk berpindah hasil, `Ctrl+S` untuk menyimpan dan `Esc` untuk kembali. Cuplikan yang tidak lagi cocok hilang dari hasil.

Centang hasil satu per satu atau pilih semua hasil saat ini. Arahkan kursor ke jumlah pilihan untuk melihat kategori asal. Bilah bawah dapat memindahkan atau memfavoritkan pilihan, atau menghapusnya dari favorit jika semuanya sudah difavoritkan. Hasil yang disembunyikan filter tidak lagi dipilih. Pemindahan melewati cuplikan yang sudah ada di tujuan.

Sebelum menghapus, periksa nama dan jumlah per kategori. Urungkan penghapusan untuk mengembalikan seluruh kelompok ke kategori dan posisi semula. Pulihkan… hanya menampilkan kelompok ini agar Anda bisa mengembalikan cuplikan tertentu ke kategori asal. Sisanya tetap di tempat sampah.

Klik bintang di pengelola untuk mengubah favorit. Klik kanan untuk menambahkan pilihan atau menghapusnya dari favorit jika semua ditandai. `Ctrl+1` menampilkan sembilan cuplikan teratas dan `Ctrl+2` semua favorit. Cari berdasarkan kategori, nama, singkatan atau isi dan klik hasil untuk membuka kategorinya. `Esc` menghapus pencarian lalu kembali ke kategori.

Buka filter lanjutan dengan `Ctrl+Shift+L` untuk menggabungkan jenis, favorit dan penggunaan dengan pencarian. Periksa jumlahnya, tekan `Enter` untuk melihat hasil atau `Esc` untuk membatalkan. × menghapus filter tanpa menghapus pencarian. Kategori, terbaru dan favorit memiliki filter terpisah di jendela ini. Filter tidak aktif 30 hari mengecualikan cuplikan yang belum pernah dipakai.

Di pengelola, **Urutkan** berlaku untuk kategori, cuplikan terbaru dan favorit. Pilih jumlah pemakaian, waktu terakhir dipakai atau diubah untuk melihat nilainya di tiap baris. Buka lagi menu untuk membalik urutan. Hanya tampilan jendela ini yang berubah. Pemindahan antar kategori tetap tersedia. Pilih urutan bawaan dan bersihkan filter untuk mengatur secara manual.

Di pengelola, tekan `Ctrl+N` untuk membuat, `Ctrl+D` untuk menggandakan dan `F2` untuk mengganti nama. Salinan muncul setelah aslinya dengan konten dan pengaturan keluaran yang sama tanpa singkatan. Jika nama sudah dipakai, pilih saran atau tetap gunakan nama sendiri.

Centang beberapa cuplikan. Klik jumlah pilihan untuk meninjau daftar dan membatalkan pilihan tertentu. Pilih tujuan untuk memindahkan atau periksa kategori asal, jumlah, dan nama sebelum membuang ke sampah. Tombol × pada bilah hanya mempertahankan pilihan cuplikan yang diedit.

Setelah menghapus, lihat kategori dan nama di bawah editor. Klik **Urungkan** atau tekan `Ctrl+Z` di luar kotak teks untuk mengembalikan seluruh kelompok yang terakhir dihapus. Gunakan ikon sampah di sebelahnya untuk penghapusan sebelumnya. Saat ditutup, cuplikan pertama dari kelompok terakhir yang dipulihkan akan dipilih.

Seret pegangan enam titik ke bagian atas atau bawah baris untuk menyisipkan sebelum atau sesudahnya. Garis dan judul menunjukkan posisi. Letakkan baris terpilih pada kategori yang disorot atau hasil pencarian kategori untuk memindahkan pilihan sesuai urutan daftar. Hapus filter cuplikan untuk mengurutkan.

Di pengelola, Ctrl+S menyimpan dan Ctrl+F memilih teks filter. Filter hanya mencari dalam kategori saat ini; menghapusnya mempertahankan pilihan jamak dan draf. Penanda perubahan belum disimpan tetap terlihat sampai disimpan atau dibuang, termasuk setelah gagal menyimpan.

Bagian atas editor menampilkan kategori, nama, dan posisi. Gunakan tombol panah atau `Ctrl+PageUp` dan `Ctrl+PageDown` untuk menelusuri hasil filter. Bidang yang diubah tampil di samping tombol simpan. Saat berpindah, simpan, buang perubahan, atau batalkan.

Daftar pengelola menampilkan baris pertama teks dan singkatan beserta awalannya jika ada. Gunakan × untuk menghapus pencarian panel atau filter pengelola; menghapus filter tetap mempertahankan draf saat ini. Daftar kategori dan cuplikan berbagi tinggi yang tersedia, dan tombol gambar membungkus di jendela sempit.

Batasi pencarian ke nama, isi, atau singkatan. Pratinjau menampilkan bagian isi yang cocok. Pilih semua hanya memilih hasil saat ini. Anda dapat kembali ke satu pilihan. Tekan `Esc` di kotak pencarian untuk menghapus kueri.

Placeholder adalah **saklar per snippet**: centang "**Aktifkan placeholder {variable}**" di editor Manager dan token di bawah akan diselesaikan saat dikirim; **jika tidak dicentang (default), isi dikirim apa adanya** — kode, skrip, dan JSON yang penuh dengan `{...}` literal tak pernah salah diurai atau ditanyakan.

> Saat memperbarui: dahulu placeholder selalu aktif. Peluncuran pertama setelah pembaruan otomatis mencentang saklar untuk **snippet yang sudah ada** yang isinya mengandung `{...}`, sehingga tidak ada perilaku yang berubah; hapus centang di Manager untuk yang sebenarnya berupa kode.

Saat diaktifkan, placeholder berikut diselesaikan saat dikirim:

| Placeholder                    | Fungsinya                                                                                                                                                                                                                                                                            |
| ------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `{name}` (label apa pun)       | **Meminta Anda mengisinya** sebelum menempel; **mengingat nilai terakhir Anda** agar pengulangan tidak menanyakan lagi                                                                                                                                                               |
| `{name:John}`                  | Variabel dengan **nilai default**, terisi otomatis di prompt                                                                                                                                                                                                                         |
| `{env\|dev\|test\|prod}`       | Variabel dengan **pilihan** — prompt menampilkan dropdown (opsi pertama sekaligus menjadi default; ketik bebas tetap diizinkan)                                                                                                                                                      |
| `{clipboard}`                  | Menyisipkan isi clipboard saat ini                                                                                                                                                                                                                                                   |
| `{cursor}`                     | Meninggalkan kursor di titik ini setelah menempel (juga menekan auto-Enter)                                                                                                                                                                                                          |
| `{date}` `{time}` `{datetime}` | Menyisipkan tanggal/waktu saat ini; mendukung offset seperti `{date+7}` (7 hari ke depan) serta format kustom seperti `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, dapat digabung dengan offset: `{date+7=MM-dd}`. Alias bahasa Tionghoa `{日期}` / `{时间}` / `{日期时间}` juga berlaku |
| `{uuid}` `{random}`            | Nilai acak: sebuah UUID / 6 digit, baru setiap kemunculan                                                                                                                                                                                                                            |
| `{snippet:name}`               | **Menyisipkan isi snippet lain** (sedalam 3 tingkat, aman dari siklus) — simpan tanda tangan bersama di satu tempat                                                                                                                                                                  |

Contoh: sebuah tanda tangan `Best regards,\n{name}` (dengan placeholder diaktifkan) → menanyakan nama saat dikirim → menempel tanda tangan yang sudah jadi.

## Singkatan (mengembang saat Anda mengetik, tanpa panel) · opsional

Beri sebuah snippet sebuah **singkatan** untuk mengembangkannya langsung di kotak input mana pun. **Prefiks pemicu** diatur sekali di Pengaturan (default `;`):

1. Di Manager, ketik cukup **singkatannya saja** — misalnya `sig` untuk tanda tangan Anda. Prefiks ditambahkan otomatis (jangan diketik ulang); kolomnya menampilkan prefiks `;` saat ini di depannya. Pratinjau awalan di Pengaturan. Klik jumlah konflik di sebelah filter untuk menemukan duplikat di semua kategori. Simpan setelah menerapkan saran.
2. Di kotak input mana pun ketik **`;sig`** (= prefiks + singkatan) lalu **Space / Tab / Enter** → ia menghapus `;sig` dan mengembangkan isinya (sebuah `{placeholder}` akan menanyakan lebih dulu bila snippet itu mengaktifkan placeholder).
3. **Salah ketik?** Tekan **Backspace tepat setelah** pengembangan untuk mengembalikannya menjadi `;sig` (jendela yang sama, dalam 5 detik).

Detail: pencocokan **tidak peka huruf besar/kecil** (`;SIG` tetap terpicu dengan CapsLock aktif); salah ketik yang dikoreksi dengan Backspace tetap mengembang; dua snippet yang berbagi singkatan yang sama mendapat **peringatan inline** di Manager; dan menu tray punya tombol **“Jeda pengembangan”** sekali klik (untuk demo/game).

> **Tentang prefiks:** prefiks (default `;`) mencegah pengetikan biasa / pinyin memicu palsu sebuah singkatan telanjang. Ubah di **Pengaturan → Singkatan → Prefiks pemicu** (menjadi `,`, `:`, …) atau **biarkan kosong**. Singkatan berprefiks bersifat membatasi diri sendiri dan terpicu bahkan saat menempel pada teks sebelumnya (mis. `thx;sig`); tanpa prefiks ia hanya terpicu sebagai kata tersendiri (tak pernah sebagai ekor kata yang lebih panjang seperti `graf`). Anda juga bisa menonaktifkan singkatan per aplikasi (daftar hitam, mis. `cmd.exe; putty.exe`) atau mematikannya sepenuhnya.

Saat singkatan diaktifkan, karakter beraksen tetap dapat diketik seperti biasa menggunakan tombol mati, termasuk Š, Č, dan Ř dalam bahasa Ceko.

## Output & pengaturan umum (Tray → Pengaturan)

Bilah samping menampilkan pengaturan yang sering digunakan di bawah setiap kategori. Jika jendela kurang tinggi, arahkan penunjuk ke kategori untuk melihatnya. Perubahan yang belum disimpan tetap ada saat berpindah kategori. Ukuran jendela dapat diubah; pada layar pendek, konten bergulir dan tombol Simpan tetap terlihat. Gunakan tombol panah di bilah samping atau Ctrl+Tab untuk berpindah kategori.

> Hanya salin ke papan klip juga berlaku untuk singkatan. Berpindah jendela saat keluaran membatalkan penekanan tombol yang masih menunggu. Mulai otomatis dengan hak tinggi memerlukan akun administrator. Saat diaktifkan, persetujuan UAC dari akun yang sama mungkin diperlukan. Tugas tetap disimpan di komputer ini dalam mode portabel.

- **Output** Pilih tempel langsung (bawaan), salin saja (tempel dengan `Ctrl+V`), atau tempel lalu Enter. Enter global hanya berlaku di panel pencarian. Jika dipilih untuk cuplikan di pengelola, Enter juga berlaku pada singkatannya. Penanda kursor aktif mencegah Enter. Klik tunggal dan pemulihan papan klip adalah opsi terpisah.
- **Posisi panel** — mengikuti jendela aktif (default) / mengikuti kursor teks / mengingat posisi terakhir.
- **Cara memanggil (pilih satu)** — ① **kombinasi tombol**: klik kotaknya dan tekan yang baru (tombol biasa perlu `Ctrl`/`Alt`/`Shift`/`Win`; tombol fungsi **`F1`–`F24` bekerja sendirian**); atau ② **ketuk sebuah modifier**: **ketuk sekali atau dua kali satu modifier** (mis. `Ctrl` kanan, `Shift` kanan) untuk memanggil (modifier tunggal tak bisa jadi hotkey biasa, jadi dideteksi lewat ketukan). Memilih ketukan menonaktifkan kombinasi — keduanya saling eksklusif, jadi selalu jelas mana yang aktif.
  Klik kolom pintasan untuk merekam dan tekan `Esc` untuk membatalkan. Pulihkan pintasan pemanggil bawaan atau hapus pintasan tangkap cepat. Jika terjadi konflik, coba pintasan lain atau ubah penetapan lama. Simpan untuk menerapkan.
- **Hotkey tangkap** — kombinasi kedua opsional yang **diam-diam menyimpan clipboard sebagai snippet baru** (umpan balik balon, tanpa jendela). Di menu baki sistem, pilih **Langsung simpan teks clipboard** untuk langsung menyimpan atau **Baru dari clipboard…** untuk mengedit terlebih dahulu.
- **Folder data** — arahkan ke drive sinkronisasi; **ekspor / impor cadangan** (zip, divalidasi dengan konfirmasi penimpaan); **cadangan otomatis harian** ke mesin ini (10 terbaru disimpan, akses folder sekali klik).
- **Bahasa** — **18 bahasa**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, diganti seketika. **Mulai bersama Windows** opsional, termasuk **mulai sebagai administrator saat login** (persetujuan UAC sekali saat diaktifkan, setelahnya tidak ada prompt).
- **Tema** — gelap (bawaan) / terang / ikuti Windows, langsung berlaku tanpa mulai ulang.
- **Periksa pembaruan** — nonaktif secara bawaan; jika aktif, terhubung ke GitHub saat mulai untuk memeriksa dan mengunduh versi baru ke disk lokal (tidak mengganti program yang sedang berjalan; satu-satunya saat daring). «Periksa sekarang» menjalankannya sesuai permintaan.

## Contekan keyboard

Menu baki sistem menampilkan pintasan yang diatur. Klik kanan hasil pencarian untuk menyalin, menambahkan ke favorit, mengedit, atau membuat snippet. Di pengelola, klik kanan untuk menggandakan satu snippet atau memindahkan atau menghapus beberapa pilihan.

| Aksi                                 | Tombol                                                           |
| ------------------------------------ | ---------------------------------------------------------------- |
| Panggil / tutup panel                | `Ctrl+Shift+8` (bisa dikonfigurasi) / `Esc`                      |
| Pilih / ganti kategori / pilih cepat | `↑↓` / `←→` / `Alt+1–9`                                          |
| Kirim                                | `Enter` atau klik ganda pada cuplikan (klik tunggal opsional)                  |
| Favorit / batal favorit              | `Ctrl+D`                                                         |
| Buat / edit di panel                 | `Ctrl+N` / `Ctrl+E`                                              |
| Pratinjau: buka / tutup              | `Ctrl+Space` (saat pratinjau tampil)                             |
| Batalkan penghapusan (Manager)       | `Ctrl+Z`                                                         |
| Singkatan: picu / batalkan           | ketik singkatan + Space·Tab·Enter / Backspace setelah mengembang |

---

## Fitur sekilas

- **Pemanggilan**: hotkey global — sebuah **kombinasi tombol** (tombol fungsi bekerja sebagai satu tombol) atau **ketuk sekali/dua kali sebuah modifier** (mis. Ctrl kanan), **pilih satu**; panel mengikuti jendela aktif / kursor teks / posisi yang diingat; tombol baris atas melompat ke **Baru / Manager / Pengaturan**; sematkan untuk mengirim beberapa berturut-turut; seret & ubah ukuran dengan ukuran yang diingat.
- **Pencarian**: nama / pinyin / inisial / singkatan / isi, disorot; **seri diputus berdasarkan frekuensi pemakaian (frecency)**; `@category keywords` mempersempit pencarian ke satu kategori (`@category` telanjang menelusurinya).
- **Konten**: teks polos (multi-baris, karakter khusus, emoji tanpa kehilangan), placeholder (default / dropdown opsi / snippet bersarang / format tanggal kustom / uuid / random — **dipilih per snippet**), **gambar** (dari clipboard atau file, ditempel sebagai gambar saat dikirim; **gambar bisa punya singkatan juga** — ketik singkatannya, dapatkan gambarnya).
- **Singkatan**: dipicu terminator, prompt variabel, batalkan sekali tekan, koreksi salah ketik dengan Backspace, tidak peka huruf besar/kecil, pelestarian aksen dead-key, klik memecah token, peringatan duplikat, daftar hitam per aplikasi, **jeda tray sekali klik**.
- **Output**: tempel langsung / salin saja; auto-Enter opsional, pulihkan clipboard, kirim klik tunggal; **penimpaan output per snippet**; hotkey tangkap (clipboard → snippet dalam satu tekan).
- **Manager**: **editor isi yang lapang** (`⤢ Perbesar` membukanya di jendela sendiri; perubahan yang belum disimpan selalu dikonfirmasi — saat menutupnya dan saat beralih ke entri lain), **highlighting placeholder** (diwarnai menurut jenis; referensi snippet yang mati / format tanggal tidak valid / kurung kurawal tak tertutup diberi garis bawah bergelombang merah dengan alasan saat diarahkan kursor; tidak ada yang disorot saat placeholder nonaktif — status bar yang memberi tahu sebagai gantinya), **ramah kode** (jendela yang diperbesar selalu menampilkan nomor baris dan menawarkan 13 format kode untuk highlighting sintaks; Enter mempertahankan indentasi, `Tab` mengindentasi seleksi multi-baris, mode tanpa bungkus), warna kategori (6 warna atau tanpa warna), seret susun ulang / pindah, **pilih banyak untuk pindah / hapus massal** (pilih dengan Ctrl / Shift, lalu klik kanan), batalkan penghapusan, **tempat sampah (pulihkan 30 hari, dengan pratinjau isi)**, peringatan singkatan duplikat, statistik pemakaian, umpan balik penyimpanan.
- **Data**: JSON lokal, hot-reload (menggabungkan otomatis suntingan eksternal / sinkronisasi), pemberitahuan konflik sinkronisasi, ekspor / impor cadangan, **cadangan otomatis harian (10 disimpan)**, mulai bersama Windows (opsional sebagai administrator).
- **Lokalisasi**: **18 bahasa UI** (Tionghoa Sederhana / Tradisional, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) dengan **pencerminan kanan-ke-kiri untuk bahasa Arab**, diganti langsung di Pengaturan. Tema gelap dan terang (atau ikuti Windows), juga langsung.
- **Ketahanan**: instance tunggal (peluncuran kedua memanggil panel pencarian alih-alih memasang hook dua kali); CI menjalankan tes plus pemeriksaan asap jendela pada setiap push dan menerbitkan penginstal x64 dan empat ZIP portabel (x64/ARM64, dengan atau tanpa runtime) pada tag `v*`.

## Data & sinkronisasi

Di Pengaturan → Data, pilih cadangan menurut tanggal dan ukuran. Untuk migrasi, ekspor ZIP ke luar pustaka, simpan folder baru lalu impor. Periksa isi dan tujuan sebelum menimpa.

> Indeks yang tidak terbaca menghentikan penulisan. Impor memvalidasi kategori dan gambar; ekspor yang gagal mempertahankan cadangan sebelumnya. Jika pergantian folder gagal, jalur sebelumnya dipertahankan.

Folder data (default `Documents\QuickText`, bisa diubah di Pengaturan, dapat mengarah ke drive sinkronisasi):

```text
<data folder>/
  ├─ index.json        # urutan kategori + nama file dan warna tiap kategori
  ├─ <category>.json   # snippet dalam kategori itu (Snippet[])
  ├─ trash.json        # snippet yang dihapus lunak (dibersihkan otomatis setelah 30 hari)
  └─ images/           # file gambar untuk snippet gambar
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` diturunkan dari `ImagePath` dan ikut ditulis; kunci dibaca tanpa peka huruf besar/kecil).
- **Penulisan atomik** (`*.tmp` → `File.Replace`) agar sinkronisasi tak pernah membaca file yang setengah tertulis; hot-reload `FileSystemWatcher` (digabungkan), dengan penjaga tulisan-sendiri.
- Status lokal-mesin tetap **di luar folder sinkronisasi**: pengaturan di `%APPDATA%\QuickText\settings.json`, hitungan pemakaian / favorit di `%APPDATA%\QuickText\usage.stats` (keduanya berubah setiap pengiriman dan akan bentrok antar mesin), cadangan otomatis harian di `%APPDATA%\QuickText\backups\`.
- **Simpan data di samping aplikasi** — **Pengaturan → Simpan data di samping aplikasi** — ia menaruh penanda `QuickText.portable` di sebelah `QuickText.exe` dan **berlaku pada restart berikutnya** (start portabel pertama membawa pengaturan dan pemakaian Anda ikut, jadi Anda tak perlu mengatur ulang). Pengaturan, pemakaian, cadangan, dan pustaka default lalu tinggal di bawah `<exe folder>\Data\`. Edisi terpasang memakai entri Run pengguna saat ini, dan ZIP portabel memakai pintasan folder Startup. Startup administrator memakai tugas masuk lokal untuk akun yang sama. Setelah memindahkan aplikasi, perbaiki startup melalui Pengaturan.

## Merek

Aset ada di `assets/branding/`: `quicktext-mark.svg` (utama), `quicktext-mark-mono.svg` (monokrom), `quicktext.ico` (16–256, ikon aplikasi / tray), `quicktext-256.png`, `quicktext-social.png` (1200×630 og:image), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (lembar merek). Markanya adalah **kursor I-beam teks** di atas ubin mint di samping blok amber berisi teks yang baru mendarat — “text▮”, yakni menempatkan teks Anda di kursor. Palet “terminal dusk”: mint (aksen aplikasi `#3DC2A0`) + amber `#F2B457` di atas tinta yang condong ke teal; wordmark sans dipadukan dengan mono Cascadia Code.

## Arsitektur

Core Murni (tanpa Win32, bisa diuji unit) dipisahkan dari Win32/UI.

| Proyek                       | Isi                                                                                                                                                                                                                  |
| ---------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 bahasa)                |
| `src/QuickText.App`          | UI WPF (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (tema gelap), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Tes unit Core (xUnit)                                                                                                                                                                                                |

**`tests/QuickText.App.Tests`** — Pengujian regresi Windows/WPF terisolasi untuk penyimpanan, pemulihan, pergantian pustaka, tata letak, penerjemahan keyboard, dan interaksi sistem.

## Build & jalankan

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # atau jalankan QuickText.exe di bawah bin
```

Terbitkan build portabel file tunggal (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Membutuhkan .NET 10 SDK. Hanya Windows (hotkey global Win32 / keyboard hook / clipboard).

## Tentang 365 Open Source Plan

Proyek **#023** dari [365 Open Source Plan](https://github.com/rockbenben/365opensource) — satu orang + AI, 300+ proyek open-source dalam setahun.

[Ajukan ide Anda →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
