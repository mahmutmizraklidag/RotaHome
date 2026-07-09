

# Tema Uyarlama Talimatı

Projede kullanılacak hazır tema, proje içerisine ayrı bir Tema adında klasörün altına eklenecektir.

Codex öncelikle tema klasörünü incelemelidir.

## Yapılması Gerekenler

1. Tema klasöründeki HTML dosyalarını incele.
2. Anasayfa için index.html yi kullan.
3. Hakkımızda sayfası için uygun iç sayfa tasarımını seç.
4. Ürünlerimiz sayfası için galeri veya portfolio yapısını kullan.
5. İletişim sayfası için contact tasarımını kullan.
6. CSS, JS, font ve image dosyalarını `wwwroot` altına uygun şekilde taşı veya referansla.
7. Tema içindeki tekrar eden header/footer alanlarını `_Layout.cshtml`, `_Navbar.cshtml` ve `_Footer.cshtml` yapısına böl.
8. Razor syntax ile sayfaları ASP.NET Core MVC’ye uyumlu hale getir.
9. Gereksiz demo içerikleri, demo linkleri ve kullanılmayan alanları temizle.
10. Tema içerisindeki bozuk pathleri düzelt.
11. SEO uyumlu title, keywords ve meta description ekle.
12. css, js ve img etiketlerini Razor syntax url.content() ile düzenle.

## Dikkat Edilecekler

- Tema tasarımı korunmalı.
- Gereksiz karmaşık yapı eklenmemeli.
- Online satış özellikleri eklenmemeli.
- Sepet, ödeme, fiyat, stok, ürün detay, kullanıcı üyeliği gibi e-ticaret yapıları oluşturulmamalı.
- Site kurumsal tanıtım ve galeri mantığında kalmalıdır.

## Menü Yapısı

Menüde şu linkler olmalıdır:

- Anasayfa
- Hakkımızda
- Ürünlerimiz
- İletişim

## Footer Yapısı

Footer içinde şu bilgiler olmalıdır:

- Mağaza kısa tanıtımı
- Adres
- Telefon
- E-posta
- Hızlı linkler
- Sosyal medya linkleri için hazır alan

## Görsel Kullanımı

Tema içinde gelen mobilya veya iç mekan görselleri varsa kullanılabilir.

Eğer uygun görsel yoksa placeholder yapısı oluşturulabilir.

Görseller şu amaçlarla kullanılmalıdır:

- Hero görseli
- Ürün galerisi
- Hakkımızda görseli
- Kategori kartları

## Kod Kalitesi

Kodlar temiz, okunabilir ve düzenli olmalıdır.

Aynı HTML tekrarları partial viewlara ayrılmalıdır.

CSS mümkün olduğunca tema dosyalarından kullanılmalıdır. Gerekiyorsa özel düzenlemeler için ayrı bir `custom.css` dosyası oluşturulmalıdır.

yazılan her kod daha sonra inceleme kolaylığı için yorum satırları ile açıklanmalıdır.