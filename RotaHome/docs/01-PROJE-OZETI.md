# Mobilya Mağazası Web Sitesi - Proje Özeti

Bu proje, bir mobilya mağazası için geliştirilecek kurumsal tanıtım web sitesidir.

Proje ASP.NET Core MVC ile geliştirilecektir.

Sitede online satış, sepet, ödeme, üyelik veya sipariş sistemi olmayacaktır. Site yalnızca mağazanın tanıtımı, ürün görsellerinin sergilenmesi ve iletişim bilgilerinin sunulması amacıyla kullanılacaktır.

## Ana Amaç

Web sitesinin en önemli mesajı:

**İzmir’in en büyük mobilya mağazası**

Bu ifade site genelinde güçlü, prestijli ve güven veren bir şekilde vurgulanmalıdır.

## Site Yapısı

Sitede aşağıdaki sayfalar olacaktır:

1. Anasayfa
2. Hakkımızda
3. Ürünlerimiz
4. İletişim

## Admin Panel
Bütün entityler ve içerikler admin panel üzerinden yönetilecektir.
admin panele bir login sistemi ile giriş yapılacak ve içerikler admin panel üzerinden güncellenecektir. Admin panelin tasarımı basit modern ve kullanıcı dostu olmalıdır.


## Genel Tasarım Yaklaşımı

Site modern, şık, kurumsal ve güven veren bir tasarıma sahip olmalıdır.

Mobilya sektörüne uygun olarak sıcak, kaliteli, ferah ve premium bir görünüm tercih edilmelidir.

Kullanılacak tema proje içerisine bir klasör olarak eklenecektir. Codex, bu tema klasörünü inceleyerek uygun HTML, CSS, JS, görsel alanları ve component yapılarını ASP.NET Core MVC projesine uyarlamalıdır.

## Önemli Notlar

- Online satış yapılmayacak.
- Ürün detay sayfası zorunlu değildir.
- Ürünler galeri mantığında listelenecektir.
- Veritabanı bağlantısı için connection string `appsettings.json` içerisinde yer alacaktır.
- Tema dosyaları proje içerisinde ayrı bir klasörde bulunacaktır.