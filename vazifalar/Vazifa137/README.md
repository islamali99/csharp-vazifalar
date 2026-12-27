# Vazifa 137. Yana bir urinish

**Video:** 16.4

Internet uzilib turadi, shuning uchun xat bir necha marta urinib yuboriladi. Ikkita son kiritiladi: nechanchi urinishda internet keladi va ko'pi bilan necha marta urinamiz. Savol chiqarmaydi.

Kiritilsa:

```
3 5
```

Natija:

```
1-urinish: xato
2-urinish: xato
3-urinish: yuborildi
```

Ruxsat etilgan urinishlar yetmasa, masalan `4 2`:

```
1-urinish: xato
2-urinish: xato
Yuborilmadi
```

Shartlar:

1. `Urinish.cs`: `public static class Urinish`.
2. `public static async Task<int> Bajar(Func<int, Task> ish, int marta)`: `ish` ga urinish raqamini berib chaqiradi (1 dan boshlab). Xato bo'lmasa, o'sha raqamni qaytaradi.
3. `ish` xato bersa, keyingisiga o'tadi. Oxirgi urinish ham xato bersa, o'sha xato tashqariga chiqadi.
4. Muvaffaqiyatdan keyin `ish` boshqa chaqirilmaydi. `Bajar` ekranga yozmaydi.

**Test nimani tekshiradi:** natijani 4 xil juftlikda; `Bajar` ni alohida: kutib keyin beriladigan xato, chaqirishlar soni va oxirgi xato.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa137
dotnet test --filter Vazifa137
```
