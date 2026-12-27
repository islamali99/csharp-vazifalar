# Vazifa 152. Omadli son

**Video:** 17.10

`GET /son`:

```json
{ "son": 42, "nechanchi": 1 }
```

`son`: 1 dan 100 gacha tasodifiy son. `nechanchi`: server yoqilgandan beri bu nechanchi so'rov.

Shartlar:

1. `ITasodif.cs`: `public interface ITasodif`, ichida `int Keyingi();`.
2. `Tasodif.cs`: `public class Tasodif : ITasodif`.
3. `Hisoblagich.cs`: `public class Hisoblagich`, ichida `public int Oshir()`: sanoqni bittaga oshirib, yangisini qaytaradi. Ko'p so'rov birdan kelsa ham adashmaydi.
4. `Program.cs` da `new Tasodif()` va `new Hisoblagich()` yozilmaydi: ikkalasi `builder.Services` orqali beriladi. O'ylab ko'ring: sanoq har so'rovda 1 bo'lib qolmasligi uchun qaysi metod kerak?

**Test nimani tekshiradi:** javobni, sanoqni, 200 ta birdan kelgan so'rovni va DI ishlatilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa152
dotnet test --filter Vazifa152
```

Serverni qo'lda sinash: `sinov.http` faylini oching (17.2). `app.Run()` ichiga manzil yozmang: test o'z portini beradi.
