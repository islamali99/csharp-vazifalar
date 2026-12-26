# Vazifa 86. Qaytib keladigan son

**Video:** 10.7

0 dan 99 gacha son olamiz va u bilan shunday qilamiz: raqamlarini qo'shamiz, keyin sonning oxirgi raqami yoniga yig'indining oxirgi raqamini yozamiz. Yangi son chiqdi. Shu ishni takrorlasak, bir kuni boshidagi songa qaytamiz.

Masalan, 71:

| Son | Raqamlari yig'indisi | Yangi son |
|---|---|---|
| 71 | 7 + 1 = 8 | 18 |
| 18 | 1 + 8 = 9 | 89 |
| 89 | 8 + 9 = 17 | 97 |
| ... | ... | ... |

Bir xonali sonning birinchi raqami 0 deb olinadi: 5 bu `05`, yig'indisi 5, yangi son 55.

Dastur sonni o'qiydi va necha qadamda boshidagi songa qaytishini chiqaradi. Savol chiqarmaydi.

`26` yozilsa (26 → 68 → 84 → 42 → 26):

```
4
```

Shartlar:

1. `do while` ishlating. Boshida son o'ziga teng, shuning uchun oddiy `while` bir marta ham ishlamaydi.

**Test nimani tekshiradi:** natijani 26, 0, 1, 55 va 71 da; kodda `do` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa86
dotnet test --filter Vazifa86
```
