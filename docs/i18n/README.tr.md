<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>Windows sistem tepsisinde çalışan snippet yöneticisi ve metin genişletici.</em>

[⬇ En son sürümü indir (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 yükleyici · x64/ARM64 Taşınabilir

<details>
<summary>Diller</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Português](README.pt.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · **Türkçe**

</details>

![Paneli herhangi bir pencerenin üzerinde çağır, birkaç harf yaz, snippet imlecin olduğu yere düşsün](../images/quicktext-demo.webp)

**Aynı şeyi iki kez yazmayı bırakın.** QuickText, Windows sistem tepsisinde durur: tekrar tekrar başvurduğunuz metinleri — e-posta, adresler, imzalar, şablonlar, hazır yanıtlar, görseller — bir kez saklayın, ardından **herhangi bir giriş kutusunda** birkaç tuşa veya bir kısaltmaya basın; metin tam imlecinizin olduğu yere düşsün. Çok satırlı içerik, özel karakterler ve emojiler karakter karakter korunur.

- WPF / .NET 10, tek dosyalık taşınabilir exe, **hesap yok, varsayılan olarak çevrimdışı** — yalnızca isteğe bağlı güncelleme denetimi GitHub'a bağlanır.
- Veriler kendi klasörünüzdeki **yerel JSON** olarak durur — senkronize etmek için Dropbox / OneDrive / bir NAS içine koyun.
- Koyu ve açık tema (veya Windows’u izle), **18 arayüz dili** (Arapça için sağdan sola yansıtmayla), ayarlar anında uygulanır.

## 30 saniyede görün

**Yazı yazabildiğiniz herhangi bir yerde** — diyelim ki bir sohbet kutusunda e-postanız lazım:

1. **Çağırın** — `Ctrl+Shift+8` tuşlarına basın; panel etkin pencerenin üzerinde belirir. Tuşları bırakıp kısayola yeniden bastığınızda panel gizlenir.
2. **Arayın** — birkaç harf yazın; eşleşmeler vurgulanır. Ad, pinyin (tam + baş harfler), kısaltma ve gövde üzerinden eşleşir. Yalnızca gövde eşleştiğinde, sonuç satırı eşleşen satırı gösterir.
3. **Enter** — e-posta **imlecinizin bulunduğu yere** yapıştırılır. Bitti.

- Kategoriye göre göz atmak için hiçbir şey yazmayın; `Son kullanılanlar` / `Sık kullanılanlar` en üste sabitlenir; en çok kullandıklarınız otomatik olarak **üste çıkar**. Boş bir kategori, boş durum mesajını ve yeni parçacığı oraya yerleştiren «Metin ekle» düğmesini gösterir; altbilgide satır ipuçları görünmez.
- `↑↓` gezinir · `←→` kategori değiştirir · `Alt+1–9` hızlı seçim · göndermek için parçaya çift tıklama · kapatmak için `Esc`.
- Arama metnini seçmek için `Ctrl+F`, kategori listesini açmak için `Alt+↓` tuşlarına basın. Adında boşluk olsa bile yalnızca seçilen kategoride arama yapılır. Sonuç yoksa aynı sözcükleri tüm kategorilerde arayın veya seçili kategoride metin oluşturmak için `Enter` tuşuna basın.
- Kategorilerde gezinirken en sık kullanılan 9 metin için `Ctrl+1`, tüm favoriler için `Ctrl+2` tuşlarına basın. Favorilere eklemek veya favorilerden çıkarmak için metnin yanındaki yıldıza tıklayın veya `Ctrl+D` tuşlarına basın.
- Metinde bulunan sözcük bağlamıyla gösterilir. Önizlemeyi `Ctrl+Space` ile genişletin, uzun metinlerde `Page Up` / `Page Down` ile gezinin veya önizleme çubuğundan resmi tam boyutta açın.
- Her satır kopyalama, yapıştırma veya yapıştırıp Enter tuşuna basma işlemini gösterir. Altta seçili satırın işlemi görünür. Hedef yoksa yalnızca kopyalanır. Sabitlenen panel sonucu kısa süre gösterir.
- Metin oluştururken `Enter` tuşunu IME yönetir. Metni onayladıktan sonra seçili arama sonucunu göndermek için `Enter` tuşuna basın.

## İndir

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Paket | Çalışma zamanı |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Yükleyici (x64) | dahil |
| `QuickText-<tag>-win-x64.zip` — Taşınabilir | dahil |
| `QuickText-<tag>-win-arm64.zip` — Taşınabilir | dahil |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Kompakt | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Kompakt | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Yeni kurulumlar varsayılan olarak geçerli kullanıcı içindir. Güncelleme, geçerli kullanıcı veya tüm kullanıcılar için yapılmış mevcut kurulumun kapsamını korur. [1.5.0 ve 1.5.1 birlikte kuruluysa eski sürümü kaldırma (İngilizce)](../duplicate-install.md#english)

Kaldırma işlemi verilerinizi korur ve bu kopyaya işaret eden QuickText başlangıç girdilerini kaldırır. Oturumu kapalı kullanıcıların profillerindeki başlangıç girdilerini elle kaldırmanız gerekebilir.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

Program kod imzalı değildir, bu nedenle ilk çalıştırmada Windows SmartScreen uyarır: **Daha fazla bilgi → Yine de çalıştır**'a tıklayın.


## Nerelerde kullanırsınız

**Windows'ta aynı şeyi tekrar tekrar yazdığınız** her yerde. Tepside durur ve her giriş kutusunda çalışır (sohbet pencereleri, tarayıcı formları, editörler, e-posta istemcileri — tek bir uygulamaya bağlı değildir). Tek başına bir **snippet yöneticisi ve metin genişletici** olmasının yanında pinyin arama, değişken şablonları ve görseller de sunar.

| Kim                            | Ne saklar                                                                                                         |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------- |
| **Destek / e-ticaret**         | Hazır yanıtlar, standart cevaplar, promosyon metinleri, QR kodları veya ürün fotoğrafları                         |
| **Satış / iş geliştirme**      | E-posta şablonları, açılış cümleleri, teklifler, kapanış imzaları                                                 |
| **Geliştiriciler / operasyon** | Komutlar, yapılandırma, JSON, taslak kod (`{...}` olduğu gibi çıkar, asla ayrıştırılmaz)                          |
| **Ofis / form doldurma**       | E-posta, adres, telefon, kimlik numaraları, toplantı notu şablonları (size sorar, son değeri hatırlar)            |
| **İK / idari / hukuk**         | İşe alım bildirimleri, standart bildirimler, sorumluluk reddi metinleri — yerel, çevrimdışı, hassas içeriğe uygun |

> **Hassas bir şey saklamadan önce.** Parçacıklar **düz metin JSON** olarak kaydedilir; bilerek şifrelenmez — dosyayı kendiniz okuyabilin, karşılaştırabilin ve düzenleyebilin diye. Yalnızca sizin kullandığınız bir makinede şablonlar ve kalıp metinler için bu gayet uygundur. Ama şu anlama da gelir: oraya koyduğunuz kimlik numarası ya da parola, o dosyayı okuyabilen her şey tarafından okunabilir — hesabınızla çalışan diğer programlar dâhil, klasörü Dropbox / OneDrive'a koyduysanız senkronizasyon sağlayıcısı dâhil. Gerçek sırlar için bir parola yöneticisi kullanın; QuickText'e ise ortada durmasından rahatsız olmayacağınız metni bırakın.

## Ona ulaşmanın üç yolu — size uyanı seçin

Aynı kitaplık, ondan alma üç yolu; serbestçe karıştırın:

| Yol                       | Nasıl tetiklenir                                                | Ne için en iyi                                          |
| ------------------------- | --------------------------------------------------------------- | ------------------------------------------------------- |
| 🔍 **Panel araması**      | `Ctrl+Shift+8` → yaz → Enter                                    | Çok sayıda snippet, ara sıra kullanım, seçerek göz atma |
| ⌨️ **Satır içi kısaltma** | Sadece `;sig` yazın, ardından Space / Tab / Enter               | Yüksek frekanslı sabit ifadeler, panele gerek yok       |
| 🧩 **Değişken şablonu**   | Yukarıdakilerden biriyle `{variables}` içeren bir snippet çekin | E-posta / formlar: tek şablon, birkaç kelime değişir    |

- **Görseller de**: panodan veya dosyadan ekleyin, gönderirken görsel olarak yapıştırılır; görsellerin de kısaltması olabilir, yani kısaltmayı yazın ve resmi alın (QR kodları, logolu imzalar).
- **Snippet başına çıktı**: sohbet ifadeleri yapıştırmadan sonra otomatik gönderilir, kod snippet'leri asla gönderilmez — birbirine karışmazlar.

Kısaltmalar ve değişkenlerle ilgili tüm ayrıntılar aşağıdaki **Ayrıntılı bilgi** bölümünde — **Yer tutucular** ve **Kısaltmalar** başlıkları altında.

---

**Ayrıntılı bilgi**

## Kutudan çıktığı gibi çalışır

**`QuickText.exe`** dosyasına çift tıklayın; **sistem tepsisinde** durur (görev çubuğu düğmesi yok). **İlk çalıştırmada** şunları yapar:

- hemen deneyebilmeniz için küçük bir **başlangıç kitaplığı** bırakır (iki kategori; başlangıç metinleri İngilizce, Japonca veya Çince olarak gelir, diğer arayüz dillerinde İngilizce gösterilir);
- çağırma kısayolunu gösteren bir balon açar — varsayılan **`Ctrl+Shift+8`**.

- Panelin sağ üstündeki simgeler: **＋ Yeni** · **Yönetici** (editörü açar) · **Ayarlar** · **📌 Sabitle** (bir gönderimin ardından paneli açık tutarak arka arkaya birkaç tanesini gönderin). Tepsiye dönmeden doğrudan Yönetici / Ayarlar bölümüne geçin.
- Paneli sabitlemek veya sabitlemeyi kaldırmak için `Ctrl+P` tuşlarına basın. Panel sabitken bir parçacık kullandıktan sonra sonuçlar görünür kalır ve arama metni seçilir. Başka bir sonuç seçin veya yeni bir sorgu yazın. `F1` kullanılabilir kısayolları gösterir veya gizler.

## Metninizi ekleyin / düzenleyin

Çöp kutusunda `Ctrl+F` ile ad, metin, kısaltma veya özgün kategori arayın. Metni veya resmi önizlemek için seçin. `Ctrl` veya `Shift` ile birden fazla öğeyi özgün kategorilerine geri yükleyin. Filtreleme sırasında boşaltma düğmesi gizlenir. `Esc` aramayı temizler.

> Görüntü değiştirme ve kaldırma da kaydedilmelidir. Eski görüntüler başarılı kayıttan sonra temizlenir; değişiklikleri atmak özgün görüntüyü korur.

![Yönetici: solda kategoriler ve snippet'ler, sağda düzenleyici](../images/quicktext-manager.webp)

> Kaydetme başarısız olursa yönetici taslağı korur ve geçerli parçacıkta kalır. Arama, başarıyla kaydedilen son içeriği kullanır. Dosya yazılabilir olduğunda yeniden deneyin. Silme geri alınırken önce parçacık kaydedilir, ardından çöp kutusundaki kopyası kaldırılır. Başarısız olursa dosya yazılabilir olduğunda Ctrl+Z ile yeniden deneyin.

- **Tepsi → Yöneticiyi Aç** — tam editör: solda kategoriler, ortada snippet'ler, sağda editör. Kategori ekleyin/yeniden adlandırın/silin (**renkli** bir etiketle: 6 renk veya renksiz), snippet'leri düzenleyin (ad, kısaltma, gövde, görsel). Yeniden sıralamak veya kategoriler arasında taşımak için sürükleyin; `Ctrl+Z` bir silmeyi geri alır. Yeniden adlandırma kategorinin konumunu korur. Kategorileri veya tek bir parçacığı ↑ / ↓ ile sıralayın. Ctrl veya Shift ile birden çok parçacık seçip taşıma menüsünden bir kategori seçin veya oluşturun.
- **Tepsi → Panodan yeni** — mevcut panodan yeni bir snippet oluşturun ve tamamlamak için Yönetici'de açın (diske yazmak için **Kaydet**'e basın; Yönetici'yi kapatırken kaydetmek mi yoksa vazgeçmek mi istediğiniz sorulur).
- **Panelde oluşturun** — arama kutusuna metni yazın ve `Ctrl+N` tuşuna basarak yeni bir parça olarak kaydedin (bu metin gövde olur; `@kategori …` onu boş olsa bile o kategoriye yerleştirir) ve tamamlamak üzere Yönetici'ye geçin (`Ctrl+E` seçili olanı düzenler).

> **Uzun metin / kod**: gövdenin üzerindeki `⤢` düğmesi, onu neredeyse tam ekran bir editörde açar (veya gövdede `Ctrl+Shift+Enter` tuşlarına basın); `Esc` veya "Bitti" düzenlemeyi bitirir; bir şey değiştirdiyseniz önce kaydetmek mi yoksa atmak mı istediğiniz sorulur. "{variable} yer tutucularını etkinleştir" işaretliyken, tokenlar **türe göre renklendirilir** — değişkenler camgöbeği, `{date}` gibi otomatik tokenlar amber, `{snippet:x}` mor, `{cursor}` camgöbeği kesikli — yanlış yazılmış bir snippet adı, geçersiz bir tarih biçimi veya kapanmamış bir süslü parantez ise, üzerine gelindiğinde nedenini gösteren **kırmızı dalgalı bir çizgi** alır. Bunların hepsi gönderim sırasında **olduğu gibi** yapıştırılır; bu daha önce ancak yanlış bir şey yapıştırdıktan sonra fark edilebiliyordu. Bir tarih tokenının üzerine gelmek, çözümlenmiş değerinin önizlemesini de gösterir. Kod için kutuyu işaretsiz bırakın: vurgulama tamamen devre dışı kalır, böylece `{}` dolu bir gövde sessiz kalır ve durum çubuğu yalnızca kaç tokenın olduğu gibi çıkacağını belirtir. Ayrıca eklendi: **Enter girintiyi korur** ve **`Tab` çok satırlı bir seçimin tamamına girinti uygular**.
>
> Yönetici metninde `Ctrl+Shift+F` veya genişletilmiş düzenleyicide `Ctrl+F` ile arayın. `Enter` ve `Shift+Enter` sonuçlar arasında gezinir. `Esc` önce aramayı kapatır. Değişkenler etkinken alt çubuktan yer tutucu ekleyebilir veya sonrakine geçebilirsiniz.
>
> Resim eklemek veya değiştirmek için düzenleyiciye bırakın ya da dosya veya panoyu kullanın. Pencereye sığdırmak ya da %100 görmek için resme tıklayın. Kaldırınca metin korunur.
>
> Büyütülmüş pencere **her zaman satır numaralarını gösterir** ve alt kısmında bir **kod biçimi** seçici sunar — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell ve INI, toplam 13 — bu, gövdenin sözdizimini vurgular ve snippet başına hatırlanır. **Saklanan metin düz kalır ve yapıştırılan şey değişmez.** Yer tutucu vurgulaması arka planı boyar, sözdizimi vurgulaması ise karakterleri renklendirir, böylece ikisi asla çakışmaz: içinde `{variables}` bulunan bir JSON gövdesi hem yapısını hem de değişkenlerini aynı anda gösterir.

## Yer tutucular (tek şablon, birçok durum) · snippet başına isteğe bağlı

İlk boş alandan başlanır. `Tab` alan değiştirir, Sonraki boş alan dolu alanları atlar. Son değer önceliklidir. Ok veya `Ctrl+D` ile varsayılanı geri yükleyin. Listelere metin yazılabilir ve alanlar boş bırakılabilir.

Yöneticide `Ctrl+K` ile kategori arayın. ↑ / ↓ ile seçin, `Enter` ile geçin ve `Esc` ile aramayı temizleyin. Arama sırasında taslak ve seçim korunur. **Buraya taşı** seçili parçacıkları o kategoriye taşır. **…** veya sağ tıklama ile adı, rengi, sırayı değiştirin veya kategoriyi silin.

Yöneticide `Ctrl+3` ile tüm kategorilerde ada, kısaltmaya, içeriğe veya kategori adına göre arama yapın. Gelişmiş filtreleri de kullanabilirsiniz. Sonucu kendi kategorisinde açmak için tıklayın veya `Enter` tuşuna basın. Satırdaki düğmelerle yalnızca o parçayı favorilere ekleyebilir veya taşıyabilirsiniz. `Ctrl+3` son aramayı geri getirir.

Tüm kategorilerde kitaplık sırasını izlemek için sonuçları kategoriye göre gruplayın. Grup başlığının yanındaki Tümünü seç yalnız o gruptaki eşleşmeleri işaretler. Sık kullanılan veya son düzenlenen parçaları önce görmek için kullanım sayısına veya değişiklik zamanına tıklayın. Yeniden tıklamak sırayı tersine çevirir. Kayıtlı sırayı değiştirmeden tüm sonuçları birlikte sıralamak için gruplamayı kapatın.

Başlığa tıklayarak tek grubu, üstteki düğmeyle tüm grupları daraltıp genişletebilirsiniz. Daraltılan grubun seçimleri temizlenir. Tümünü seç yalnızca açık grupları kapsar. `Ctrl+G` ile kategori adının bir bölümünü yazıp ↑ / ↓ ile seçin. `Enter` grubu açıp ilk sonuca gider. `Esc` aramayı ve sıralamayı değiştirmeden geri döner.

Birden çok öğe işaretli olsa bile yalnızca ilgili parçayı önizlemek, düzenlemek, yerini bulmak, favori durumunu değiştirmek veya taşımak için sonuca sağ tıklayın. Yıldızın altındaki kalem hızlı düzenlemeyi açar.

Sonucu başlığından veya metninden tutup hedef kategoriye sürükleyin. İşaretli bir sonucu sürüklerseniz tüm işaretliler, aksi halde yalnızca o sonuç taşınır. Vurgulanan kategori önceki ve sonraki sayıyı gösterir. İptal için `Esc` tuşuna basın.

Çubuk yalnızca taşınan parçaları sayar. Önceki kategorileri ve konumları görmek için genişletin. Çubuğu kapatmadan, tekrar taşımadan, silmeden, yeniden yüklemeden veya yöneticiyi kapatmadan önce **Taşımayı geri al** seçeneğini ya da sonuçlarda `Ctrl+Z` kullanın. Yeni kategori korunur.

Arama kutusunda veya sonuçlarda `F1` ile kısayolları görün. `Ctrl+Shift+G` gruplamayı değiştirir, `Ctrl+↑ / ↓` komşu grubu açar, `Ctrl+Enter` işareti değiştirir. `Ctrl+Shift+A` açık sonuçları seçer, `Ctrl+Shift+D` favorileri değiştirir, `Ctrl+M` seçimi taşır. `F6` arama ve liste arasında geçiş yapar. Listede `Space` işaretler, `Ctrl+A` tümünü seçer, `Delete` silme onayını açar. Listede `Shift+↑ / ↓` seçili aralığı genişletir veya daraltır.

Tam metni veya resmi görmek için önizleme simgesine tıklayın ya da arama kutusunda `Ctrl+Space` tuşlarına basın. Düzenlemek için `F2`, sonuçlar arasında geçmek için `Ctrl+PageUp` / `Ctrl+PageDown`, kaydetmek için `Ctrl+S` ve dönmek için `Esc` kullanın. Düzenlemeden sonra eşleşmeyen parçalar sonuçlardan çıkar.

Tek tek sonuçları veya mevcut sonuçların tümünü seçin. Kaynak kategorileri görmek için seçim sayısının üzerine gelin. Alt çubuktan seçimi taşıyabilir, favorilere ekleyebilir veya tümü favoriyse favorilerden çıkarabilirsiniz. Filtrenin gizlediği sonuçların seçimi kalkar. Hedefteki parçalar taşıma sırasında atlanır.

Silmeden önce adları ve sayıları kategoriye göre kontrol edin. Silmeyi geri almak tüm grubu özgün kategorilerine ve konumlarına döndürür. Geri yükle… yalnızca bu grubu gösterir ve seçilen parçaları özgün kategorilerine döndürür. Diğerleri çöp kutusunda kalır.

Yöneticide yıldızla favorileri değiştirin. Sağ tıklayarak seçimi ekleyin veya tümü işaretliyse favorilerden çıkarın. `Ctrl+1` en çok kullanılan dokuz parçayı, `Ctrl+2` tüm favorileri gösterir. Kategori, ad, kısaltma veya içerikle arayın ve özgün kategoriyi açmak için sonuca tıklayın. `Esc` aramayı temizler, tekrar basınca kategorilere döner.

`Ctrl+Shift+L` ile gelişmiş filtreleri açarak aramayı tür, favori durumu ve kullanımla birleştirin. Sayıyı kontrol edip sonuçlar için `Enter` veya iptal için `Esc` tuşuna basın. × filtreleri temizler ve aramayı korur. Bu pencerede kategoriler, son kullanılanlar ve favoriler ayrı filtreler kullanır. 30 günlük hareketsizlik filtresi hiç kullanılmamış parçaları içermez.

Yöneticide **Sırala** kategoriler, son kullanılanlar ve favoriler için geçerlidir. Her satırda değerini görmek için kullanım sayısını, son kullanımı veya değişiklik zamanını seçin. Yönü değiştirmek için menüyü yeniden açın. Yalnızca bu pencerenin görünümü değişir. Kategoriler arasında taşıma yapabilirsiniz. Elle sıralamak için varsayılan sıraya dönüp filtreyi temizleyin.

Yöneticide yeni parça için `Ctrl+N`, çoğaltmak için `Ctrl+D` ve yeniden adlandırmak için `F2` tuşlarına basın. Kopya aslının hemen ardından gelir, içerik ve çıktı ayarları korunur, kısaltma boş kalır. Ad kullanılıyorsa öneriyi seçebilir veya kendi adınızı koruyabilirsiniz.

Birden çok parçacığı işaretleyin. Seçim sayısına tıklayarak listeyi inceleyin ve istenmeyen seçimleri kaldırın. Hedef kategoriyi seçin veya çöp kutusuna taşımadan önce kaynak kategoriyi, sayıyı ve adları doğrulayın. Çubuktaki × yalnızca düzenlenen parçacığı seçili bırakır.

Sildikten sonra düzenleyicinin altında kategori ve adlar görünür. Son silinen grubun tamamını geri yüklemek için **Geri al**’a tıklayın veya metin kutusu dışında `Ctrl+Z` tuşlarına basın. Daha önce silinenler için yandaki çöp kutusunu açın. Kapatınca son geri yüklenen grubun ilk parçası seçilir.

Altı noktalı tutamacı satırın üst veya alt yarısına sürükleyerek önüne veya arkasına ekleyin. Çizgi ve başlık konumu gösterir. Seçili satırı vurgulanan kategoriye veya kategori arama sonucuna bırakarak seçimi liste sırasıyla taşıyın. Sıralamak için parçacık filtresini temizleyin.

Yöneticide Ctrl+S kaydeder, Ctrl+F filtre metnini seçer. Filtre yalnızca geçerli kategoride arar; temizlemek çoklu seçimi ve taslağı korur. Kaydedilmemiş değişiklik göstergesi, kaydetme başarısız olsa bile değişiklikler kaydedilene veya atılana kadar görünür kalır.

Üstte kategori, ad ve konum gösterilir. Ok düğmeleriyle veya `Ctrl+PageUp` ve `Ctrl+PageDown` ile filtrelenen sonuçlar arasında geçiş yapın. Değişen alanları Kaydet düğmesinin yanında görebilirsiniz. Geçişte kaydedebilir, değişiklikleri atabilir veya geçişi iptal edebilirsiniz.

Yönetici listesinde metnin ilk satırı ve varsa ön ekiyle birlikte kısaltma görünür. Panel aramasını veya yönetici filtresini temizlemek için × kullanın; filtreyi temizlemek mevcut taslağı korur. Kategori ve metin listeleri kullanılabilir yüksekliği paylaşır, dar pencerelerde resim düğmeleri alt satıra geçer.

Aramayı ad, metin veya kısaltmayla sınırlayın. Önizleme, metindeki eşleşmeyi gösterir. Tümünü seç yalnızca mevcut sonuçları seçer. Tek seçime dönebilirsiniz. Sorguyu temizlemek için arama kutusunda `Esc` tuşuna basın.

Yer tutucular **snippet başına bir anahtardır**: Yönetici editöründe "**{variable} yer tutucularını etkinleştir**" seçeneğini işaretleyin; aşağıdaki tokenlar gönderimde çözümlenir; **işaretlenmediğinde (varsayılan), gövde olduğu gibi gönderilir** — düz `{...}` dolu kod, script ve JSON asla yanlış ayrıştırılmaz veya sorulmaz.

> Yükseltme: yer tutucular eskiden her zaman açıktı. Yükseltmeden sonraki ilk başlatma, gövdesinde `{...}` bulunan **mevcut snippet'ler** için anahtarı otomatik olarak işaretler, böylece davranış değişmez; gerçekten kod olanlar için Yönetici'de işareti kaldırın.

Etkinleştirildiğinde, bu yer tutucular gönderimde çözümlenir:

| Yer tutucu                     | Ne yapar                                                                                                                                                                                                                                                        |
| ------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (herhangi bir etiket) | Yapıştırmadan önce **doldurmanızı ister**; **son değerinizi hatırlar**, böylece tekrarlar yeniden sormaz                                                                                                                                                        |
| `{name:John}`                  | **Varsayılan** değerli değişken, istemde önceden doldurulmuş                                                                                                                                                                                                    |
| `{env\|dev\|test\|prod}`       | **Seçenekli** değişken — istem bir açılır liste gösterir (ilk seçenek aynı zamanda varsayılandır; serbest yazma yine de mümkündür)                                                                                                                              |
| `{clipboard}`                  | Mevcut pano içeriğini ekler                                                                                                                                                                                                                                     |
| `{cursor}`                     | Yapıştırmadan sonra imleci bu noktada bırakır (otomatik Enter'ı da bastırır)                                                                                                                                                                                    |
| `{date}` `{time}` `{datetime}` | Geçerli tarihi/saati ekler; `{date+7}` (7 gün sonrası) gibi kaymaları ve `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}` gibi özel biçimleri destekler; kaymalarla birleştirilebilir: `{date+7=MM-dd}`. Çince takma adlar `{日期}` / `{时间}` / `{日期时间}` de çalışır |
| `{uuid}` `{random}`            | Rastgele değerler: bir UUID / 6 basamak, her oluşumda taze                                                                                                                                                                                                      |
| `{snippet:name}`               | **Başka bir snippet'in gövdesini satır içine alır** (3 seviye derinlik, döngü güvenli) — ortak imzaları tek bir yerde tutun                                                                                                                                     |

Örnek: `Best regards,\n{name}` imzası (yer tutucular etkinken) → gönderimde adı sorar → tamamlanmış imzayı yapıştırır.

## Kısaltmalar (yazarken genişletin, panel yok) · isteğe bağlı

Bir snippet'e herhangi bir giriş kutusunda doğrudan genişletmek için bir **kısaltma** verin. **Tetikleme öneki** bir kez Ayarlar'da belirlenir (varsayılan `;`):

1. Yönetici'de sadece **kısaltmanın kendisini** yazın — örneğin imzanız için `sig`. Önek otomatik olarak eklenir (yeniden yazmayın); alan, önünde geçerli `;` önekini gösterir. Ön eki ayarlarda önizleyin. Tüm kategorilerdeki tekrarları bulmak için filtrenin yanındaki çakışma sayısına tıklayın. Öneriyi uyguladıktan sonra kaydedin.
2. Herhangi bir giriş kutusuna **`;sig`** (= önek + kısaltma) yazın, ardından **Space / Tab / Enter** → `;sig`'i siler ve gövdeyi genişletir (o snippet'te yer tutucular etkinse önce bir `{placeholder}` sorar).
3. **Yanlış mı yazdınız?** Genişletmeden **hemen sonra** Backspace'e basarak onu tekrar `;sig`'e döndürün (aynı pencere, 5 sn içinde).

Ayrıntılar: eşleştirme **büyük/küçük harfe duyarlı değildir** (`;SIG`, CapsLock açıkken tetiklenir); Backspace ile düzeltilen bir yazım hatası yine de genişler; aynı kısaltmayı paylaşan iki snippet Yönetici'de **satır içi uyarı** alır; ve tepsi menüsünde tek tıkla **"Genişletmeyi duraklat"** anahtarı vardır (demolar/oyunlar için).

> **Önek hakkında:** önek (varsayılan `;`), sıradan yazmanın / pinyin'in çıplak bir kısaltmayı yanlışlıkla tetiklemesini engeller. **Ayarlar → Kısaltmalar → Tetikleme öneki** altında değiştirin (`,`, `:`, … olarak) veya **boş bırakın**. Önekli bir kısaltma kendi kendini sınırlar ve önündeki metne yapışık olsa bile tetiklenir (örneğin `thx;sig`); önek olmadan yalnızca kendi kelimesi olarak tetiklenir (asla `graf` gibi daha uzun bir kelimenin kuyruğu olarak değil). Kısaltmaları uygulama başına da devre dışı bırakabilir (bir kara liste, örneğin `cmd.exe; putty.exe`) veya tamamen kapatabilirsiniz.

Kısaltmalar etkinken de ölü tuşlarla Çekçedeki Š, Č ve Ř gibi aksanlı karakterleri normal şekilde yazabilirsiniz.

## Çıktı ve genel ayarlar (Tepsi → Ayarlar)

Kenar çubuğunda her kategorinin altında sık kullanılan ayarlar görünür. Pencere yüksekliği azsa bu ayarları görmek için işaretçiyi kategorinin üzerine getirin. Kategori değiştirirken kaydedilmemiş değişiklikler korunur. Pencere yeniden boyutlandırılabilir; kısa ekranlarda içerik kayar ve Kaydet görünür kalır. Kategori değiştirmek için kenar çubuğundaki ok tuşlarını veya Ctrl+Tab kullanın.

> Yalnızca panoya kopyalama kısaltmalar için de geçerlidir. Çıktı sırasında pencere değiştirmek bekleyen tuşları iptal eder. Yükseltilmiş otomatik başlangıç, yönetici hesabı gerektirir. Etkinleştirme sırasında aynı hesaptan UAC onayı istenebilir. Taşınabilir modda da görev bu bilgisayarda kalır.

- **Çıktı** Doğrudan yapıştırma (varsayılan), yalnızca kopyalama (`Ctrl+V` ile yapıştırın) veya yapıştırıp Enter tuşuna basma seçeneklerinden birini seçin. Genel Enter ayarı yalnızca arama panelinde geçerlidir. Yöneticide parçacığa özel seçilirse kısaltmada da geçerlidir. Etkin imleç yer tutucusu Enter tuşunu engeller. Tek tıklama ve pano geri yükleme bağımsızdır.
- **Panel konumu** — etkin pencereyi takip et (varsayılan) / metin imlecini takip et / son konumu hatırla.
- **Çağırma yöntemi (birini seçin)** — ① **tuş kombinasyonu**: kutuya tıklayın ve yeni bir tane basın (sıradan tuşlar `Ctrl`/`Alt`/`Shift`/`Win` gerektirir; işlev tuşları **`F1`–`F24` tek başına çalışır**); veya ② **bir değiştirici tuşa dokunun**: çağırmak için **bir değiştirici tuşa tek veya çift dokunun** (örneğin sağ `Ctrl`, sağ `Shift`) (tek başına bir değiştirici tuş normal kısayol olamayacağından dokunuşla algılanır). Dokunmayı seçmek kombinasyonu devre dışı bırakır — ikisi birbirini dışlar, böylece hangisinin etkin olduğu her zaman nettir.
  Kaydetmek için kısayol alanına tıklayın, iptal için `Esc` tuşuna basın. Varsayılan çağırma tuşunu geri yükleyebilir veya hızlı yakalama kısayolunu silebilirsiniz. Çakışmada farklı bir kısayol deneyin ya da atamayı değiştirip kaydedin.
- **Yakalama kısayolu** — panoyu **sessizce yeni bir snippet olarak kaydeden** isteğe bağlı ikinci bir kombinasyon (balon geri bildirimi, pencere yok). Sistem tepsisi menüsünde doğrudan kaydetmek için **Pano metnini hemen kaydet**, önce düzenlemek için **Panodan yeni…** seçeneğini kullanın.
- **Veri klasörü** — bir senkronizasyon sürücüsüne yönlendirin; **yedeği dışa / içe aktar** (zip, üzerine yazma onayıyla doğrulanır); bu makineye günlük **otomatik yedekleme** (en yeni 10 tanesi tutulur, tek tıkla klasör erişimi).
- **Dil** — **18 dil**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, anında değişir. **Windows ile başlat** isteğe bağlı; **oturum açarken yönetici olarak başlat** da seçilebilir (etkinleştirirken bir kez UAC onayı, sonrasında sormaz).
- **Tema** — koyu (varsayılan) / açık / Windows’u izle; seçtiğiniz anda uygulanır, yeniden başlatma gerekmez.
- **Güncellemeleri denetle** — varsayılan olarak kapalı; açıkken başlangıçta GitHub'a bağlanarak yeni sürümü denetler ve yerel diske indirir (çalışan programın yerini almaz; çevrimiçi olduğu tek an). «Şimdi denetle» ile isteğe bağlı çalıştırın.

## Klavye kısa referansı

Tepsi menüsü ayarlanan kısayolları gösterir. Kopyalamak, favorilere eklemek, düzenlemek veya yeni metin oluşturmak için bir sonuca sağ tıklayın. Yöneticide sağ tıklayarak tek öğeyi çoğaltabilir veya seçimi taşıyabilir ya da silebilirsiniz.

| Eylem                                 | Tuşlar                                                          |
| ------------------------------------- | --------------------------------------------------------------- |
| Paneli çağır / kapat                  | `Ctrl+Shift+8` (yapılandırılabilir) / `Esc`                     |
| Seç / kategori değiştir / hızlı seçim | `↑↓` / `←→` / `Alt+1–9`                                         |
| Gönder                                | `Enter` veya parçaya çift tıklama (tek tıklama isteğe bağlı)            |
| Sık kullanılana ekle / çıkar          | `Ctrl+D`                                                        |
| Panelde oluştur / düzenle             | `Ctrl+N` / `Ctrl+E`                                             |
| Önizleme: genişlet / daralt           | `Ctrl+Space` (önizleme görünüyorsa)                             |
| Silmeyi geri al (Yönetici)            | `Ctrl+Z`                                                        |
| Kısaltma: tetikle / geri al           | kısaltma yaz + Space·Tab·Enter / genişlettikten sonra Backspace |

---

## Bir bakışta özellikler

- **Çağırma**: global kısayol — bir **tuş kombinasyonu** (işlev tuşları tek tuş olarak çalışır) veya **bir değiştirici tuşa tek/çift dokunma** (örneğin sağ Ctrl), **birini seçin**; panel etkin pencereyi / metin imlecini / hatırlanan konumu takip eder; üst sıra düğmeleri **Yeni / Yönetici / Ayarlar** bölümüne atlar; arka arkaya birkaç tane göndermek için sabitleyin; hatırlanan boyutla sürükleyip yeniden boyutlandırın.
- **Arama**: ad / pinyin / baş harfler / kısaltma / gövde, vurgulanmış; **eşitlikler kullanım sıklığıyla (frecency) çözülür**; `@category keywords` aramayı tek bir kategoriyle sınırlar (çıplak `@category` ona göz atar).
- **İçerik**: düz metin (çok satırlı, özel karakterler, kayıpsız emoji), yer tutucular (varsayılanlar / seçenek açılır listeleri / snippet iç içe geçirme / özel tarih biçimleri / uuid / random — **snippet başına isteğe bağlı**), **görseller** (panodan veya dosyadan, gönderimde görsel olarak yapıştırılır; **görsellerin de kısaltması olabilir** — kısaltmayı yazın, görseli alın).
- **Kısaltmalar**: sonlandırıcı tetiklemeli, değişken istemi, tek tuşla geri alma, Backspace ile yazım düzeltme, büyük/küçük harfe duyarsız, ölü tuş aksan koruması, tıklama tokenı böler, yinelenme uyarısı, uygulama başına kara liste, **tek tıkla tepsiden duraklatma**.
- **Çıktı**: doğrudan yapıştır / yalnızca kopyala; isteğe bağlı otomatik Enter, panoyu geri yükleme, tek tıkla gönderme; **snippet başına çıktı geçersiz kılma**; yakalama kısayolu (pano → tek basışta snippet).
- **Yönetici**: **geniş gövde editörü** (`⤢ Büyüt` onu kendi penceresinde açar; kaydedilmemiş değişiklikler her zaman sorulur — pencereyi kapatırken ve başka bir kayda geçerken), **yer tutucu vurgulama** (türe göre renklendirilir; ölü snippet referansları / geçersiz tarih biçimleri / kapanmamış süslü parantezler, üzerine gelindiğinde nedeniyle birlikte kırmızı dalgalı çizgiyle gösterilir; yer tutucular kapalıyken hiçbir şey vurgulanmaz — bunun yerine durum çubuğu bunu belirtir), **koda uygun** (büyütülmüş pencere her zaman satır numaralarını gösterir ve sözdizimi vurgulama için 13 kod biçimi sunar; Enter girintiyi korur, `Tab` çok satırlı bir seçime girinti uygular, kaydırmasız mod), kategori renkleri (6 renk veya renksiz), sürükleyerek sıralama / taşıma, **çoklu seçimle toplu taşıma / silme** (Ctrl / Shift ile seçin, sonra sağ tıklayın), silmeyi geri alma, **çöp kutusu (30 günlük geri yükleme, gövde önizlemesiyle)**, yinelenen kısaltma uyarısı, kullanım istatistikleri, kaydetme geri bildirimi.
- **Veri**: yerel JSON, sıcak yeniden yükleme (dış düzenlemeleri / senkronizasyonu otomatik birleştirir), senkronizasyon çakışması bildirimi, yedeği dışa / içe aktarma, **günlük otomatik yedekleme (10 tanesi tutulur)**, Windows ile başlatma (isteğe bağlı olarak yönetici olarak).
- **Yerelleştirme**: **18 arayüz dili** (Basitleştirilmiş / Geleneksel Çince, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …), **Arapça için sağdan sola yansıtmayla**, Ayarlar'da canlı olarak değişir. Koyu ve açık tema (veya Windows’u izle) de anında değişir.
- **Sağlamlık**: tek örnek (ikinci bir başlatma, kancaları iki kez kurmak yerine arama panelini çağırır); CI her push'ta testleri artı bir pencere duman kontrolü çalıştırır ve `v*` etiketlerinde bir x64 yükleyicisini ve dört taşınabilir ZIP dosyasını (x64/ARM64, çalışma zamanı dahil veya hariç) de yayınlar.

## Veri ve senkronizasyon

Ayarlar → Veri bölümünde tarih ve boyuta göre yedek seçin. Taşımak için ZIP dosyasını kitaplık dışına aktarın, yeni klasörü kaydedin ve içe aktarın. Üzerine yazmadan önce içeriği ve hedefi denetleyin.

> Okunamayan dizin yazmayı durdurur. İçe aktarma kategori ve görüntüleri doğrular; başarısız dışa aktarma önceki yedeği korur. Klasör değişimi başarısızsa önceki yol korunur.

Veri klasörü (varsayılan `Documents\QuickText`, Ayarlar'da değiştirilebilir, bir senkronizasyon sürücüsüne yönlendirilebilir):

```text
<data folder>/
  ├─ index.json        # category order + each category's file name and color
  ├─ <category>.json   # the snippets in that category (Snippet[])
  ├─ trash.json        # soft-deleted snippets (auto-purged after 30 days)
  └─ images/           # image files for image snippets
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage`, `ImagePath`'ten türetilir ve o da yazılır; anahtarlar büyük/küçük harfe duyarsız okunur).
- **Atomik yazma** (`*.tmp` → `File.Replace`), böylece bir senkronizasyon asla yarı yazılmış bir dosyayı okumaz; `FileSystemWatcher` sıcak yeniden yüklemesi (birleştirilmiş), bir kendi kendine yazma korumasıyla.
- Makineye özel durum **senkronizasyon klasörünün dışında kalır**: ayarlar `%APPDATA%\QuickText\settings.json` içinde, kullanım sayıları / sık kullanılanlar `%APPDATA%\QuickText\usage.stats` içinde (her gönderimde değişirler ve makineler arasında çakışırlar), günlük otomatik yedeklemeler `%APPDATA%\QuickText\backups\` içinde.
- **Verileri uygulamanın yanında sakla** — **Ayarlar → Verileri uygulamanın yanında sakla** altında açın — `QuickText.exe` yanına bir `QuickText.portable` işaretçisi bırakır ve **bir sonraki yeniden başlatmada uygulanır** (ilk taşınabilir başlatma, ayarlarınızı ve kullanımınızı beraberinde taşır, böylece yeniden yapılandırmazsınız). Ayarlar, kullanım, yedeklemeler ve varsayılan kitaplık bundan sonra `%APPDATA%` / Documents yerine `<exe folder>\Data\`. Kurulu sürüm geçerli kullanıcının Run girdisini, taşınabilir ZIP ise Başlangıç klasörü kısayolunu kullanır. Yönetici olarak başlangıç, aynı hesap için yerel bir oturum açma görevi kullanır. Uygulamayı taşıdıktan sonra başlangıcı ayarlardan onarın.

## Marka

Varlıklar `assets/branding/` içinde yaşar: `quicktext-mark.svg` (birincil), `quicktext-mark-mono.svg` (tek renk), `quicktext.ico` (16–256, uygulama / tepsi simgesi), `quicktext-256.png`, `quicktext-social.png` (1200×630 og:image), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (marka sayfası). Marka, yeni düşmüş amber bir metin bloğunun yanında nane yeşili bir karonun üzerinde bir **metin I-imlecidir** — "text▮", yani metninizi imlece koymak. "terminal alacakaranlığı" paleti: nane yeşili (uygulama vurgusu `#3DC2A0`) + amber `#F2B457`, mavimsi-yeşil mürekkep üzerinde; bir sans wordmark, Cascadia Code mono ile eşleştirilmiş.

## Mimari

Saf Core (Win32 yok, birim testi yapılabilir), Win32/UI'dan ayrı tutulur.

| Proje                        | İçerik                                                                                                                                                                                                              |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 dil)                  |
| `src/QuickText.App`          | WPF UI (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (koyu tema), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Core birim testleri (xUnit)                                                                                                                                                                                         |

**`tests/QuickText.App.Tests`** — Kaydetme, geri yükleme, kitaplık değiştirme, düzen, klavye çevirisi ve sistem etkileşimi için yalıtılmış Windows/WPF regresyon testleri.

## Derleme ve çalıştırma

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # or run QuickText.exe under bin
```

Tek dosyalık taşınabilir bir derleme yayınlayın (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

.NET 10 SDK gerektirir. Yalnızca Windows (Win32 global kısayol / klavye kancası / pano).

## 365 Açık Kaynak Planı hakkında

[365 Açık Kaynak Planı](https://github.com/rockbenben/365opensource) kapsamındaki **#023** numaralı proje — bir kişi + yapay zeka, bir yılda 300'den fazla açık kaynak proje.

[Fikrinizi paylaşın →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
