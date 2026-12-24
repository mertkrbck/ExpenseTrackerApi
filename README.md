# Expense Tracker API

Harcamaları kategori ve tarihe göre yöneten, aylık raporlar sunan REST API.

Daha önce konsolda çalışan ve verileri JSON dosyasında tutan bir harcama takip uygulaması yazmıştım. Bu proje onun API sürümü: veriler SQL Server'da duruyor, işlemler HTTP istekleriyle yapılıyor.

**Teknolojiler:** C#, ASP.NET Core, Entity Framework Core, SQL Server

## Özellikler

- Harcama ekleme, listeleme, güncelleme ve silme
- Kategori ve tarih aralığına göre filtreleme
- Genel toplam ve kategori toplamlarıyla aylık rapor
- Hatalı isteklerde uygun durum kodu ve açıklayıcı mesaj

## Çalıştırma

Gerekenler: .NET 10 SDK, SQL Server Express, Visual Studio

1. `ExpenseTrackerApi.sln` dosyasını Visual Studio ile açın.
2. SQL Server adınız `localhost\SQLEXPRESS` değilse `appsettings.json` içindeki `Server` değerini değiştirin.
3. Projeyi çalıştırın (F5). Veritabanı ve tablolar ilk açılışta oluşur.
4. Endpoint'leri `http://localhost:5080/swagger` adresinden deneyin.

## Endpoint'ler

| Metot | Adres | Açıklama |
|---|---|---|
| GET | `/api/categories` | Kategorileri listeler |
| POST | `/api/categories` | Kategori ekler |
| GET | `/api/expenses` | Harcamaları listeler; `categoryId`, `from`, `to` ile filtrelenir |
| GET | `/api/expenses/{id}` | Tek harcamayı getirir |
| POST | `/api/expenses` | Harcama ekler |
| PUT | `/api/expenses/{id}` | Harcamayı günceller |
| DELETE | `/api/expenses/{id}` | Harcamayı siler |
| GET | `/api/reports/monthly?year=2026&month=12` | Aylık raporu getirir |

Örnek harcama:

```json
{
  "amount": 45.50,
  "description": "Öğle yemeği",
  "date": "2026-12-24",
  "categoryId": 1
}
```