[English](README_EN.md)

---

# Bahçe İşleri Otomasyonu (C# WinForms & SQL Server)

C# Windows Forms ve Microsoft SQL Server kullanılarak geliştirilmiş bir bahçe ürünleri satış ve sipariş yönetim otomasyonudur.

## Kullanılan Teknolojiler
* **Programlama Dili:** C# (.NET Windows Forms)
* **Veritabanı:** Microsoft SQL Server (`.mdf` yerel veritabanı bağlantısı)
* **Geliştirme Ortamı:** Visual Studio

## Veritabanı Tabloları
Proje aşağıdaki ilişkisel tablolar üzerinde çalışır:
* `Müşteriler`
* `Çalışanlar`
* `Nakliyeciler`
* `Ürünler`
* `Kategoriler`
* `Satıcılar`
* `Siparişler`
* `Sipariş Detayları`

## Özellikler
* **CRUD İşlemleri:** Tekrar kullanılabilir `CrudPanel` yapısı ile tüm tablolarda ekleme, güncelleme, silme ve listeleme.
* **Yeni Sipariş Ekranı:** Müşteri/çalışan/nakliyeci seçimi, ürün stok kontrolü, miktar ve indirim hesaplamalı sepet yönetimi.
* **Modern Arayüz:** Özel tema (`Tema`), veri tablosu (`Ui`) ve sekme (`TabControl`) düzeni.

## Kurulum ve Çalıştırma
1. Projeyi klonlayın:
   ```bash
   git clone [https://github.com/10develop/BahceIsleriOtomasyon.git](https://github.com/10develop/BahceIsleriOtomasyon.git)
