# Vazifa 185. To'garaklar

**Video:** 22.1-22.2

Bir o'quvchi bir nechta to'garakka boradi, bir to'garakda ko'p o'quvchi bor. Kodni yozishdan oldin jadvallarni qog'ozda chizing.

| So'rov | Javob |
|---|---|
| `POST /api/oquvchilar`, tana `{ "ism": "Ali" }` | `201`, `{ "id": 1, "ism": "Ali" }` |
| `POST /api/togaraklar`, tana `{ "nom": "Shaxmat" }` | `201`, `{ "id": 1, "nom": "Shaxmat" }` |
| `PUT /api/togaraklar/1/azolar/2` | `204`, 2-o'quvchi 1-to'garakka yozildi |
| `DELETE /api/togaraklar/1/azolar/2` | `204`, to'garakdan chiqdi |
| `GET /api/togaraklar` | `200`, `[{ "id": 1, "nom": "Shaxmat", "soni": 1 }]` |
| `GET /api/oquvchilar/2` | `200`, `{ "id": 2, "ism": "Vali", "togaraklar": ["Futbol", "Shaxmat"] }` |
| `DELETE /api/oquvchilar/2` | `204` |

Shartlar:

1. Yo'q to'garak yoki yo'q o'quvchi: `404`. A'zo bo'lmagan o'quvchini chiqarish ham `404`.
2. `PUT` ikki marta yuborilsa, ikkinchisi ham `204`, a'zolik bitta bo'lib qoladi.
3. O'quvchi o'chirilsa, to'garaklar joyida qoladi, ulardagi `soni` esa kamayadi.
4. Ro'yxat `id` bo'yicha, o'quvchining to'garaklari nomi bo'yicha tartiblanadi.
5. Ma'lumot `togarak.db` faylida (SQLite, EF Core): server qayta ishga tushsa ham joyida.

**Test nimani tekshiradi:** hamma so'rovlarni, ikki marta yozilishni, yo'q id larni, o'chirishdan keyingi sonlarni, qayta ishga tushishni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa185
dotnet test --filter Vazifa185
```
