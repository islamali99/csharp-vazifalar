# Vazifa 175. Javobi yashirin savollar

**Video:** 19.8

Viktorina serveri. O'qituvchi savolni javobi bilan yuboradi, o'quvchi javobni ko'rmasligi kerak.

| So'rov | Javob |
|---|---|
| `POST /api/savollar`, tana `{ "matn": "2 + 2 nechchi?", "javob": "4" }` | `200`, savol |
| `GET /api/savollar` | `200`, hammasi `id` bo'yicha |
| `POST /api/savollar/1/tekshir`, tana `{ "javob": "4" }` | `200`, `{ "togri": true }` |

Savol tashqariga shunday chiqadi, javobsiz:

```json
{ "id": 1, "matn": "2 + 2 nechchi?" }
```

Shartlar:

1. `id` ni server beradi: 1, 2, 3... Tanada `id` kelsa ham, unga qaralmaydi.
2. `matn` 5-200 belgi, `javob` 1-50 belgi. Bo'lmasa `400` va qaysi maydon xato ekani `errors` ichida.
3. Tekshirishda harf katta-kichikligi va chetidagi bo'sh joylar farq qilmaydi: `" Toshkent "` va `"toshkent"` bir xil.
4. Yo'q savolni tekshirish: `404`.
5. To'g'ri javob hech qaysi javobda ko'rinmasin.

**Test nimani tekshiradi:** hamma so'rovlarni, noto'g'ri ma'lumotni, javob sizib chiqmasligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa175
dotnet test --filter Vazifa175
```
