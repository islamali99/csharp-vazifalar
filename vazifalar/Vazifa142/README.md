# Vazifa 142. Foiz hisobi

**Video:** 16.11

Birinchi qatorda videoning davomiyligi (soniya, nuqta bilan). Keyin ffmpeg chiqargan qatorlar, oxirgisi `progress=end`. Har `out_time=` qatori uchun foizni butun songa qisqartirib (kasrini tashlab) chiqaring. Qolgan qatorlar tashlab ketiladi. Savol chiqarmaydi.

Kiritilsa:

```
20.5
out_time=N/A
progress=continue
out_time=00:00:05.125000
progress=continue
out_time=00:00:20.600000
progress=end
```

Natija:

```
25%
100%
Tayyor
```

Shartlar:

1. `Foiz.cs`: `public static class Foiz`.
2. `public static double? Hisobla(string qator, double jami)`: foizni kasri bilan qaytaradi. Qator `out_time=` emas yoki vaqti o'qilmasa, `null`.
3. Foiz 100 dan oshmaydi, 0 dan kamaymaydi.
4. Davomiylik `CultureInfo.InvariantCulture` bilan o'qiladi: kompyuter tili qanday bo'lmasin, ishlaydi.

**Test nimani tekshiradi:** natijani 3 xil oqimda; kodda `InvariantCulture` borligini; `Hisobla` ni alohida, `N/A` va begona qatorlar bilan.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa142
dotnet test --filter Vazifa142
```
