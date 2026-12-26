# Vazifa 126. Joyida birlashtirish

**Video:** 15.6

Birinchi qatorda `a`, ikkinchi qatorda `b`: ikkalasi ham o'sish tartibida, sonlar bo'sh joy bilan ajratilgan. Birlashgan tartibli ro'yxatni bitta qatorda chiqaring. Qator bo'sh bo'lishi mumkin, u holda ro'yxat ham bo'sh. Savol chiqarmaydi.

Kiritilsa:

```
1 4 7
2 3 9 10
```

Natija:

```
1 2 3 4 7 9 10
```

Shartlar:

1. `Royxat.cs`: `public static class Royxat`, ichida `public static void Birlashtir(int[] a, int m, int[] b)`.
2. `a` ning uzunligi `m + b.Length`: boshida `m` ta tartibli son, oxirida bo'sh joylar (nollar). Natija `a` ning o'zida qolsin.
3. Yangi massiv ochmang va `Sort` ishlatmang. Maslahat: eng kattasidan boshlab, oxiridan to'ldiring. Boshidan to'ldirsangiz, hali olinmagan sonlar ustiga yozib yuborasiz.

**Test nimani tekshiradi:** natijani 4 xil ro'yxatda; `Birlashtir` ni 4 xil massivda, `b` o'zgarmaganini ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa126
dotnet test --filter Vazifa126
```
