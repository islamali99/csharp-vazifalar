# Vazifa 182. Kutubxona: kim nima qila oladi

**Video:** 20.4

Kutubxona serveri. Kitoblarni hamma ko'radi, olish uchun kirish kerak, yangisini faqat kutubxonachi qo'shadi.

| So'rov | Kim | Javob |
|---|---|---|
| `GET /api/kitoblar` | hamma | `200`, hammasi `id` bo'yicha |
| `POST /api/kitoblar`, tana `{ "nom": "Shum bola" }` | `kutubxonachi` | `201`, kitob |
| `POST /api/kitoblar/1/olish` | kirgan odam | `204`. Band bo'lsa `409` |
| `POST /api/kitoblar/1/qaytarish` | kitobni olgan odam yoki `kutubxonachi` | `204`. Band bo'lmasa `409` |
| `GET /api/kitoblar/meniki` | kirgan odam | `200`, o'zi olgan kitoblar |

Bitta kitob shunday ko'rinadi:

```json
{ "id": 1, "nom": "Shum bola", "band": false }
```

Shartlar:

1. Tokensiz: `401`. Tokeni bor, lekin mumkin emas: `403`. Yo'q kitob: `404`.
2. Kitobni kim olgani hech qaysi javobda ko'rinmasin, faqat `band`.
3. Odam tokendagi `sub` bilan taniladi, ismi bilan emas.
4. `builder.Services.AddAuthentication().AddJwtBearer();` ichiga hech narsa yozmang: sozlama `appsettings` dan o'qiladi. Paketlar qo'yilgan.

O'zingiz sinash uchun token:

```bash
dotnet user-jwts create --name ali --project vazifalar/Vazifa182
dotnet user-jwts create --name zuhra --role kutubxonachi --project vazifalar/Vazifa182
```

Bu buyruq `Vazifa182.csproj` ga `UserSecretsId` qo'shadi va `appsettings.Development.json` yaratadi, shunday bo'lishi kerak.

**Test nimani tekshiradi:** o'z tokenlari bilan hamma so'rovlarni, har birini tokensiz va begona odam nomidan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa182
dotnet test --filter Vazifa182
```
