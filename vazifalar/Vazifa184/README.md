# Vazifa 184. Sinflar va o'quvchilar

**Video:** 21.4-21.5

Ikki jadval: sinf va o'quvchi. Bir sinfda ko'p o'quvchi, har o'quvchi bitta sinfda.

| So'rov | Javob |
|---|---|
| `POST /api/sinflar`, tana `{ "nom": "5-A" }` | `201`, `{ "id": 1, "nom": "5-A" }` |
| `GET /api/sinflar` | `200`, `[{ "id": 1, "nom": "5-A", "soni": 2 }]` |
| `GET /api/sinflar/1` | `200`, `{ "id": 1, "nom": "5-A", "oquvchilar": [{ "id": 1, "ism": "Ali" }] }` |
| `DELETE /api/sinflar/1` | `204`. O'quvchisi bor bo'lsa, `409` |
| `POST /api/sinflar/1/oquvchilar`, tana `{ "ism": "Ali" }` | `201`, `{ "id": 1, "ism": "Ali" }` |
| `PUT /api/oquvchilar/1/sinf`, tana `{ "sinfId": 2 }` | `204`, boshqa sinfga o'tdi |
| `DELETE /api/oquvchilar/1` | `204` |

Shartlar:

1. Yo'q sinf yoki yo'q o'quvchi: `404`. O'quvchini yo'q sinfga o'tkazish ham `404`, u eski sinfida qoladi.
2. Ro'yxatlar `id` bo'yicha tartiblanadi.
3. `soni` ni baza sanasin: hamma o'quvchini o'qib kelmang, tsikl ichida so'rov yubormang. Terminaldagi SQL ga qarang, `GET /api/sinflar` da bitta `SELECT` ko'rinsin.
4. EF odatda sinf bilan birga o'quvchilarni ham o'chiradi. Bizda bunday bo'lmasin.
5. Ma'lumot `maktab.db` faylida (SQLite, EF Core): server qayta ishga tushsa ham joyida.

**Test nimani tekshiradi:** hamma so'rovlarni, yo'q sinf va o'quvchini, o'quvchisi bor sinfni o'chirishni, qayta ishga tushgandan keyingi holatni. 3-shartdagi SQL ni test ko'rmaydi, o'zingiz qarang.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa184
dotnet test --filter Vazifa184
```
