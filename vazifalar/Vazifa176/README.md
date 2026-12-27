# Vazifa 176. Ishlar holati

**Video:** 19.11

Ishlar ro'yxati. Har ishning holati bor: `Yangi`, `Jarayonda`, `Tayyor`.

| So'rov | Javob |
|---|---|
| `POST /api/ishlar`, tana `{ "nom": "Non olish", "holat": "Yangi" }` | `200`, ish |
| `PUT /api/ishlar/1`, tana `{ "nom": "Non olish", "holat": "Tayyor" }` | `200`, o'zgargan ish |
| `GET /api/ishlar` | `200`, hammasi `id` bo'yicha |
| `GET /api/ishlar?holat=Tayyor` | `200`, faqat shu holatdagilar |

Bitta ish shunday ko'rinadi:

```json
{ "id": 1, "nom": "Non olish", "holat": "Yangi" }
```

Shartlar:

1. JSON da holat doim matn, raqam emas.
2. `holat` yozilmasa, `Yangi`.
3. `"holat": "Uxlayapti"`, `"holat": 1`, `"holat": 9` va `?holat=Uxlayapti`: `400`.
4. Yo'q ishni o'zgartirish: `404`.
5. `Holat` enum bo'lsin.

**Test nimani tekshiradi:** hamma so'rovlarni, noto'g'ri holatlarni, `Holat` enum ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa176
dotnet test --filter Vazifa176
```
