# GraphQL Library API

Modern GraphQL örnek projesi; katmanlı mimari, sahte veri deposu ve HotChocolate tabanlı şema ile kitap/yazar kataloğu sağlar. Banana Cake Pop arayüzü sayesinde sorgu ve mutasyonları tarayıcıdan deneyebilirsiniz.

## Ön Koşullar

- .NET SDK 10 (önizleme) veya projedeki hedef çerçeveyi destekleyen en güncel SDK
- İsteğe bağlı: `ASP.NET Core HTTPS development certificate` (SDK ile birlikte gelir)

> Eğer yalnızca .NET 8/9 yüklü ise `GraphQL.Api.csproj` içindeki `TargetFramework` değerini kullanılan sürüme güncelleyin.

## Projenin Derlenmesi ve Çalıştırılması

```bash
cd GraphQL.Api
 dotnet restore
 dotnet run
```

Uygulama varsayılan olarak `https://localhost:5001` (veya konsol çıktısında belirtilen portlarda) dinler.

## Banana Cake Pop Arayüzü

1. Uygulama çalışır durumdayken tarayıcıda `https://localhost:5001/graphql/ui` adresine gidin.
2. Sol üstten `Docs` panelini açarak kullanılabilir sorgu/mutasyonları ve tipleri inceleyin.
3. Sorgu editörüne örnek sorguları yapıştırıp `▶ Execute` düğmesine basın.
4. Arayüz, sonuçları sağ panelde JSON olarak gösterecektir.

## Örnek Sorgular

### Sayfalı kitap listesi

```graphql
query ListBooks {
  books(first: 5) {
    totalCount
    edges {
      node {
        id
        title
        genre
        price
        author {
          fullName
          country
        }
      }
    }
  }
}
```

### Tür filtresi ile kitaplar

```graphql
query BooksByGenre {
  booksByGenre(genre: SCIENCE_FICTION) {
    id
    title
    publishedOn
    reviews {
      reviewerName
      rating
    }
  }
}
```

### Yazar detayı

```graphql
query AuthorDetail($id: UUID!) {
  authorById(id: $id) {
    id
    fullName
    primaryGenres
  }
}
```

```json
{
  "id": "1a058b15-4f9b-4fe4-a2f1-3b6a780d5eaa"
}
```

## Örnek Mutasyonlar

### Yeni kitap ekleme

```graphql
mutation CreateBook($input: CreateBookInput!) {
  createBook(input: $input) {
    id
    title
    author {
      fullName
    }
  }
}
```

```json
{
  "input": {
    "authorId": "1a058b15-4f9b-4fe4-a2f1-3b6a780d5eaa",
    "title": "Always Coming Home",
    "isbn": "978-0-06-091518-6",
    "description": "Kesh halkının kültürünü inceleyen spekülatif çalışma.",
    "price": 19.99,
    "genre": "FANTASY",
    "publishedOn": "1985-09-01"
  }
}
```

### Kitap fiyatı güncelleme

```graphql
mutation UpdatePrice {
  updateBookPrice(input: { bookId: "5181c112-772b-47e1-8ad0-2732b6a1e510", price: 17.49 }) {
    id
    title
    price
  }
}
```

## Mimari Özet

- `Domain` klasörü temel entity ve enum tanımlarını barındırır.
- `Application` katmanı iş kuralları ve servislerin sözleşmelerini içerir.
- `Infrastructure` katmanı sahte in-memory veri kaynağı (eşzamanlı güvenli `FakeDbContext`) ve repository implementasyonlarını sunar.
- `GraphQL` klasörü HotChocolate tipleri, sorgu/mutasyon kökleri ve DataLoader tanımlarını içerir.
- `Program.cs` katmanları kaydeder, GraphQL sunucusunu ve Banana Cake Pop arayüzünü ayağa kaldırır.

## Test İpuçları

- Sorgu/mutasyon çalıştırdıktan sonra `reviews` alanları otomatik eşleşir; DataLoader sayesinde `author` alanında N+1 problemi yaşanmaz.
- Sahte veriler `Infrastructure/Data/FakeDataSeeder.cs` içinde bulunur; yeni senaryolar eklemek için burada düzenleme yapabilirsiniz.
