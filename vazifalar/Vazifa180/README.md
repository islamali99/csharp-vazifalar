# Vazifa 180. Kitob qidiruvi

**Video:** 19.17

Kitoblar ro'yxati: filtr, tartib va sahifa birga ishlaydi.

| So'rov | Javob |
|---|---|
| `POST /api/kitoblar`, tana `{ "nom": "Shum bola", "muallif": "G'afur G'ulom", "yil": 1936, "narx": 40000 }` | `201` |
| `GET /api/kitoblar` | `200`, ro'yxat |

Ro'yxat javobi:

```json
{ "jami": 1, "kitoblar": [ { "id": 1, "nom": "Shum bola", "muallif": "G'afur G'ulom", "yil": 1936, "narx": 40000 } ] }
```

Manzil oxirida yozsa bo'ladiganlari:

| Nom | Ma'nosi | Yozilmasa |
|---|---|---|
| `muallif` | aynan shu muallif | hammasi |
| `yildan` | shu yil va undan keyingilar | hammasi |
| `narxgacha` | shu narx va undan arzonlar | hammasi |
| `tartib` | `yil`, `-yil`, `narx`, `-narx`. Minus: kattasi birinchi | `id` bo'yicha |
| `sahifa` | 1 dan boshlanadi | 1 |
| `olcham` | 1-50 | 10 |

Shartlar:

1. `jami`: filtrdan o'tgan hamma kitoblar soni, sahifadagisi emas.
2. Yili yoki narxi teng bo'lsa, `id` si kichigi birinchi.
3. `sahifa` yoki `olcham` chegaradan chiqsa yoki `tartib` boshqa so'z bo'lsa, `400`.
4. Oxirgi sahifadan keyingisi: `200`, bo'sh ro'yxat, `jami` o'zgarmaydi.
5. Filtr parametrlari bitta classda, `[FromQuery]` bilan.

Ma'lumot xotirada tursa ham, SQLite da tursa ham bo'ladi.

**Test nimani tekshiradi:** har filtrni alohida va birga, tartibni, sahifalarni, noto'g'ri qiymatlarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa180
dotnet test --filter Vazifa180
```
