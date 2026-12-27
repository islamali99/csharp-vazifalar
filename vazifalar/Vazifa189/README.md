# Vazifa 189. Dars vaqti yorlig'i

**Video:** 22.8

Markaz 08:00 dan 20:00 gacha dars boshlaydi, faqat butun soatda yoki yarimda. Bu qoida uchun o'z yorlig'ingizni yasang: `[DarsVaqti]`.

| So'rov | Javob |
|---|---|
| `POST /api/darslar`, tana `{ "nom": "C#", "boshlanadi": "14:30:00", "zaxira": null }` | `200`, xuddi shu narsa |

Shartlar:

1. `DarsVaqtiAttribute.cs`: `public class DarsVaqtiAttribute : ValidationAttribute`.
2. `boshlanadi` bo'lishi shart: yo'q bo'lsa, `Vaqt kerak`. `zaxira` (boshqa vaqt) bo'lmasligi mumkin, bo'lsa, unga ham o'sha yorliq.
3. 08:00 va 20:00 ning o'zi mumkin. Oraliqdan tashqarida: `08:00 dan 20:00 gacha bo'lsin`.
4. Oraliqda, lekin butun yoki yarim soat emas: `Butun soatda yoki yarimda boshlanadi`. `14:30:15` ham mumkin emas.
5. Xato javobi: `400`, `errors` ichida maydon nomi va xabar. Ikkala maydon xato bo'lsa, ikkalasi ham chiqadi:

```json
{ "errors": { "Boshlanadi": ["08:00 dan 20:00 gacha bo'lsin"], "Zaxira": ["Butun soatda yoki yarimda boshlanadi"] } }
```

6. Yorliqning bitta nusxasi hamma so'rovga xizmat qiladi. Birdan yuzta so'rov kelsa ham har kim o'z xabarini olsin.

**Test nimani tekshiradi:** chegaralarni, soniyani, `null` ni, ikki xatoni birga va bir vaqtda kelgan ko'p so'rovni. Maydon nomining katta-kichik harfiga qaramaydi.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa189
dotnet test --filter Vazifa189
```
