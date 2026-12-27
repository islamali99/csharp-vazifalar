# Vazifa 195. Kir yuvish navbati

**Video:** 23.3

Kirxonada bitta mashina va joyi cheklangan navbat bor. Birinchi qator: navbatdagi joylar soni. Keyin buyruqlar, bo'sh qator kelguncha:

| Buyruq | Nima bo'ladi |
|---|---|
| `qosh` | kiyim navbatga tushadi, yangi chipta raqami beriladi |
| `keyingi` | mashinadagi ish tugaydi, navbatdagi birinchisi mashinaga tushadi |
| `holat 2` | 2-chiptaning holati |

Kiritilsa:

```
2
qosh
qosh
qosh
keyingi
holat 1
holat 2
keyingi
holat 1
holat 7
```

Natija:

```
Chipta: 1
Chipta: 2
Joy yo'q
1: tayyorlanyapti
2: navbatda
1: tayyor
7: topilmadi
```

Shartlar:

1. Raqam 1 dan boshlanadi. Joy bo'lmasa `Joy yo'q`, bunda raqam sarflanmaydi.
2. Kiyim mashinaga faqat `keyingi` bilan tushadi. Mashinadagi kiyim navbatda joy egallamaydi.
3. Navbat bo'sh bo'lsa ham `keyingi` mashinadagi ishni tugatadi. `keyingi` hech narsa chiqarmaydi.
4. Holatlar: `navbatda`, `tayyorlanyapti`, `tayyor`, `topilmadi`.

**Test nimani tekshiradi:** to'la navbatni, joy bo'shagandan keyingi raqamni, bo'sh navbatdagi `keyingi` ni, joyi yo'q (`0`) kirxonani.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa195
dotnet test --filter Vazifa195
```
