# Vazifa 121. So'zlarni sanash

**Video:** 15.1

Dastur bitta qator matn o'qiydi va har so'z necha marta kelganini chiqaradi. Tartib: so'z matnda birinchi marta uchragan tartibda. Oxirida eng ko'p kelgan so'z. Savol chiqarmaydi.

Kiritilsa:

```
olma nok Olma uzum nok olma
```

Natija:

```
olma: 3
nok: 2
uzum: 1
Eng ko'p: olma
```

Shartlar:

1. `Sanoq.cs`: `public static class Sanoq`, ichida `public static Dictionary<string, int> Sana(string matn)`.
2. Katta-kichik harf farq qilmaydi, natija kichik harfda.
3. Ortiqcha bo'sh joylar so'z emas.
4. Eng ko'pi ikkita bo'lsa, birinchi uchragani. Matnda so'z bo'lmasa, faqat `So'z yo'q`.

**Test nimani tekshiradi:** natijani 4 xil matnda; `Sana` qaytargan lug'atni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa121
dotnet test --filter Vazifa121
```
