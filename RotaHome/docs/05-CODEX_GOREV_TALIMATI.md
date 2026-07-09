# Codex Görev Talimatı

Bu dosya Codex tarafından okunacak ana görev dosyasıdır.

## Görev

Bu projeyi ASP.NET Core MVC kullanarak bir mobilya mağazası kurumsal web sitesi haline getir.

Sitede satış yapılmayacak. Site yalnızca tanıtım, ürün galerisi ve iletişim amacıyla kullanılacak.

## Öncelikli Mesaj

Site genelinde şu ifade güçlü şekilde vurgulanmalıdır:

**İzmir’in En Büyük Mobilya Mağazası**

Bu ifade özellikle anasayfa hero alanında, hakkımızda sayfasında ve uygun CTA alanlarında kullanılmalıdır.

## Yapılacak İşler

1. Proje yapısını incele.
2. `appsettings.json` içindeki connection string yapısını kontrol et.
3. Proje içine eklenmiş tema klasörünü bul ve incele.
4. Tema dosyalarından uygun sayfa yapılarını seç.
5. Belirtlen sayfalar ve özellikler için entityleri oluştur.
6. bu entityler admin panel üzerinden yönetilecek.
7. Gerekli paketleri indir ve projeye ekle.
8. databasecontext dosyası oluştur ve entityleri dbcontext ile ilişkilendir.
9. migration ve update-database komutları ile veritabanını oluştur.
10. Admin panel için basit bir login sistemi oluştur.
11. Admin panel tasarımı modern ve kullanıcı dostu olmalıdır.
12. admin panel üzerinden içerikler güncellenebilmeli, eklenebilmeli ve silinebilmeli.
13. admin panelde ürünler için kategori yönetimi yapılabilmeli.
14. admin panel bir area olarak oluşturulmalı.
15. ASP.NET Core MVC yapısına uygun controller, view, model ve layout dosyalarını oluştur.
16. Header, footer ve layout yapısını partial viewlara böl.
17. Aşağıdaki sayfaları oluştur:
   - Anasayfa
   - Hakkımızda
   - Ürünlerimiz
   - İletişim
18. SEO uyumlu title ve meta description yapısı ekle.
19. Ürünlerimiz sayfasını galeri yapısında hazırla.
21. İletişim formu için ViewModel ve validation yapısı oluştur.
21. Mobil uyumlu görünümü kontrol et.
22. Gereksiz tema dosyalarını ve demo içeriklerini temizle.
23. Projenin çalışır halde olduğundan emin ol.

## Sayfa URL’leri


Aşağıdaki route yapısı kullanılmalıdır:

- `/`
- `/hakkimizda`
- `/urunlerimiz`
- `/iletisim`

## E-Ticaret Özellikleri Eklenmeyecek

Aşağıdaki özellikler kesinlikle eklenmemelidir:

- Sepet
- Ödeme
- Sipariş
- Fiyat
- Ürün stok bilgisi
- Üye girişi
- Kullanıcı paneli
- Favoriler
- Kampanya kuponu

## Ürünlerimiz Sayfası

Ürünlerimiz sayfası galeri gibi çalışmalıdır.

Ürün kartlarında fiyat olmamalıdır.

Ürün kartlarında sadece görsel, kategori ve kısa başlık olabilir.

Görsele tıklanınca büyük görsel modal veya lightbox ile açılabilir.

## İletişim Sayfası

İletişim sayfasında şu alanlar olmalıdır:

- Adres
- Telefon
- E-posta
- Çalışma saatleri
- Google Maps alanı
- İletişim formu

Form alanları:

- Ad Soyad
- Telefon
- E-posta
- Mesaj

Form post edildiğinde başarı mesajı göster.

## İçerik Tonu

Metin dili Türkçe olmalıdır.

Ton:

- Kurumsal
- Güven veren
- Sade
- Mobilya sektörüne uygun
- Premium hissiyat veren

## Örnek Ana Başlıklar

Anasayfa hero başlığı:

“İzmir’in En Büyük Mobilya Mağazası”

Alternatif alt başlık:

“Geniş ürün yelpazemiz, şık tasarımlarımız ve kaliteli mobilya seçeneklerimizle yaşam alanlarınıza değer katıyoruz.”

CTA butonları:

- Ürünlerimizi İnceleyin
- Bize Ulaşın

## Kodlama Kuralları

- Gereksiz karmaşıklık ekleme.
- Temiz ve okunabilir kod yaz.
- ViewModel kullan.
- Controller içinde gereksiz iş mantığı biriktirme.
- Tekrarlayan view alanlarını partial viewlara ayır.
- Tema pathlerini doğru şekilde düzenle.
- `wwwroot` yapısını düzgün kullan.
- Sayfalar hata vermeden çalışmalı.

## Son Kontrol

İş bittikten sonra şunları kontrol et:

- Proje build oluyor mu?
- Anasayfa açılıyor mu?
- Menü linkleri doğru çalışıyor mu?
- Ürünlerimiz sayfası galeri olarak görünüyor mu?
- İletişim formu validation çalışıyor mu?
- Mobil görünüm bozuluyor mu?
- Tema CSS ve JS dosyaları doğru yükleniyor mu?

## Admin Panel Kontrol
- Admin panel login çalışıyor mu?
- Admin panel üzerinden içerik ekleme, güncelleme ve silme işlemleri çalışıyor mu?
- Admin panelde ürün kategorileri yönetimi düzgün çalışıyor mu?
- Admin panel tasarımı modern ve kullanıcı dostu mu?
- Admin panelde gereksiz karmaşıklık veya hatalı alanlar var mı?
- Admin panelde kullanıcı yetkilendirme ve güvenlik önlemleri yeterli mi?
- Admin panelde yapılan değişiklikler anında siteye yansıyor mu?
- Admin panelde form validation ve hata mesajları düzgün çalışıyor mu?
- 