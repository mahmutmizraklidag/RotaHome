# Sayfa Yapısı ve İçerik Gereksinimleri

Bu dosya, mobilya mağazası web sitesinde bulunacak sayfaları ve her sayfanın içerik yapısını açıklar.

## 1. Anasayfa

Anasayfa, sitenin en güçlü tanıtım alanıdır.

Anasayfada özellikle şu mesaj öne çıkarılmalıdır:

**İzmir’in en büyük mobilya mağazası**

### Anasayfada Olması Gereken Bölümler

#### Hero / Slider Alanı

- Büyük ve etkileyici bir görsel alan olmalıdır.
- Mobilya mağazası atmosferini yansıtmalıdır.
- Başlıkta “İzmir’in En Büyük Mobilya Mağazası” ifadesi yer almalıdır.
- Alt açıklamada kalite, geniş ürün yelpazesi, güven ve mağaza deneyimi vurgulanmalıdır.
- Butonlar:
  - Ürünlerimizi İnceleyin
  - Bize Ulaşın

#### Kısa Tanıtım Alanı

Mağazanın kurumsal tanıtımı kısa şekilde verilmelidir.

Örnek mesaj:

“Modern, klasik ve özel tasarım mobilya seçenekleriyle İzmir’de geniş ürün yelpazesi sunan mağazamız, yaşam alanlarınıza değer katmak için hizmet vermektedir.”

#### Öne Çıkan Özellikler

Kart yapısı şeklinde olabilir.

Örnek başlıklar:

- İzmir’in En Büyük Mobilya Mağazası
- Geniş Ürün Yelpazesi
- Kaliteli ve Şık Tasarımlar
- Mağazada Görerek Seçme İmkanı
- Deneyimli Ekip
- Güvenilir Hizmet

#### Ürün Kategorileri Alanı

Ürünler galeri mantığında gösterilecektir. her ürünün bir kategorisi olacak ama bu kategori sadece galeri sayfasında tabbar filtrelemesi için kullanılacaktır.

Örnek kategoriler:

- Koltuk Takımları
- Yemek Odaları
- Yatak Odaları
- TV Üniteleri
- Köşe Takımları
- Sehpalar
- Aksesuarlar

#### Galeri Önizleme Alanı

Ürünlerimiz sayfasındaki bazı görseller anasayfada da gösterilebilir.

#### İletişime Yönlendirme Alanı

Sayfanın alt kısmında kullanıcı iletişim sayfasına yönlendirilmelidir.

Örnek metin:

“İzmir’in en geniş mobilya mağaza deneyimini yerinde görmek için bizimle iletişime geçin.”

---

## 2. Hakkımızda Sayfası

Hakkımızda sayfası mağazanın güvenilirliğini, büyüklüğünü ve sektördeki tecrübesini anlatmalıdır.

### İçerik Başlıkları

- Biz Kimiz?
- İzmir’in En Büyük Mobilya Mağazası
- Vizyonumuz
- Misyonumuz
- Neden Bizi Tercih Etmelisiniz?

### Metin Yaklaşımı

Metinler kurumsal, güven veren ve sade olmalıdır.

Satış baskısı oluşturmadan mağazanın büyüklüğü, ürün çeşitliliği ve müşteri memnuniyeti anlatılmalıdır.

---

## 3. Ürünlerimiz Sayfası

Bu sayfa ürün satışı için değil, ürün görsellerini sergilemek için kullanılacaktır.

### Sayfa Yapısı

- Sayfa başlığı: Ürünlerimiz
- kategorilere ait filtreleme tabları
- Ürün görselleri
- Galeri grid yapısı
- Görsele tıklayınca büyük görsel modal/lightbox olarak açılabilir. ve diğer resimler arasında geçiş yapılabilir.

### Ürün Satışı Olmayacak

Bu sayfada aşağıdaki özellikler olmamalıdır:

- Sepete ekle
- Fiyat gösterimi
- Ödeme
- Sipariş ver
- Stok durumu
- Üye girişi

### Ürün Kartı İçeriği

Her ürün kartında şunlar olabilir:

- Görsel
- Kategori adı
- Kısa başlık

Örnek:

- Modern Koltuk Takımı
- Yemek Odası Takımı
- Klasik Yatak Odası

---

## 4. İletişim Sayfası

İletişim sayfası kullanıcıların mağazaya kolay ulaşmasını sağlamalıdır.

### Olması Gereken Alanlar

- Mağaza adı
- Adres
- Telefon
- E-posta
- Çalışma saatleri
- Google Maps alanı
- İletişim formu

### İletişim Formu Alanları

- Ad Soyad
- Telefon
- E-posta
- Mesaj

Form gönderimi şu aşamada gerçek mail göndermek zorunda değildir. Ancak MVC tarafında ajax ile form post yapısı hazırlanabilir.

İleride SMTP veya başka mail servisi eklenebilecek şekilde temiz kod yazılmalıdır.