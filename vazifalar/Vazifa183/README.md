# Vazifa 183. Eslatmalar: ikki sana

**Video:** 21.1-21.3

Eslatmalar serveri. Yozsa bo'ladi, to'liq almashtirsa bo'ladi, bir qismini o'zgartirsa ham bo'ladi. Har birida ikki sana: qachon yaratildi va qachon o'zgardi.

| So'rov | Javob |
|---|---|
| `POST /api/eslatmalar`, tana `{ "sarlavha": "Non", "matn": "2 ta" }` | `201`, eslatma |
| `GET /api/eslatmalar/1` | `200`, eslatma |
| `PUT /api/eslatmalar/1`, tana POST dagidek | `200`, eslatma |
| `PATCH /api/eslatmalar/1`, tana `{ "matn": "3 ta" }` | `200`, eslatma |

Eslatma:

```json
{ "id": 1, "sarlavha": "Non", "matn": "2 ta", "yaratildi": "2026-12-27T10:00:00+00:00", "ozgardi": "2026-12-27T10:00:00+00:00" }
```

Shartlar:

1. `matn` bo'lmasligi mumkin, u holda `null`. `sarlavha` shart: yo'q yoki bo'sh bo'lsa, `400`. PATCH da yuborilmasa mayli, bo'sh yuborilsa `400`.
2. PUT to'liq almashtiradi: `matn` yuborilmasa, eskisi ham o'chadi.
3. PATCH da yuborilmagan yoki `null` kelgan maydon o'zgarmaydi.
4. Yangi eslatmada ikki sana teng. `yaratildi` keyin hech qachon o'zgarmaydi, tanada yuborilsa ham.
5. `ozgardi` faqat biror qiymat haqiqatan o'zgarganda yangilanadi. Xuddi shu qiymatlar yuborilsa, eskisi qoladi.
6. Sanalar UTC da. Yo'q eslatma: `404`.
7. Ma'lumot `eslatma.db` faylida (SQLite, EF Core): server qayta ishga tushsa ham joyida.

**Test nimani tekshiradi:** hamma so'rovlarni, sanalarni, yo'q eslatmani, server qayta ishga tushgandan keyingi holatni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa183
dotnet test --filter Vazifa183
```
