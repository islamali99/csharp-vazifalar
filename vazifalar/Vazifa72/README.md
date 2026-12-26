# Vazifa 72. Universal quti

**Video:** 8.23

Bitta generic metod va bitta generic class yozing. Dastur uch qator o'qiydi: butun sonlar, kasr sonlar va ikkita so'z. Savol chiqarmaydi.

Kiritilsa:

```
1 2 3
1.5 3.25
olma anor
```

Natija:

```
Butun: 6
Kasr: 4.75
Quti: olma -> anor
```

Shartlar:

1. `Program.cs` da `T Yigindi<T>(T[] sonlar) where T : INumber<T>`. `int[]` uchun ham, `decimal[]` uchun ham shu bitta metod ishlaydi. Boshlang'ich qiymat: `T.Zero`.
2. Yangi `Quti.cs` fayl: `public class Quti<T>(T qiymat)`, ichida `public T Qiymat` (tashqaridan faqat o'qiladi).
3. `public T Almashtir(T yangi)`: yangisini qo'yadi, eskisini qaytaradi.
4. Oxirgi qator: qutiga birinchi so'z solingan, keyin ikkinchisiga almashtirilgan.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; `Quti` ni `int` va `string` bilan.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa72
dotnet test --filter Vazifa72
```
