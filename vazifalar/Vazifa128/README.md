# Vazifa 128. Rasmni buramiz

**Video:** 15.8

Birinchi qatorda necha marta burish, ikkinchi qatorda rasm: qatorlari `;` bilan, sonlari bo'sh joy bilan ajratilgan. Rasmni soat yo'nalishida shuncha marta 90 gradusga burib, natijani qatorma-qator chiqaring. Manfiy son teskari tomonga burish degani. Savol chiqarmaydi.

Kiritilsa:

```
1
1 2 3;4 5 6
```

Natija:

```
4 1
5 2
6 3
```

Shartlar:

1. `Rasm.cs`: `public static class Rasm`, ichida `public static int[,] Bur(int[,] a, int marta)`.
2. Berilgan jadval o'zgarmasin, natija yangi jadval bo'lsin.
3. `marta` juda katta bo'lishi mumkin (milliard), dastur baribir tez ishlasin. Maslahat: 4 marta burish nima beradi?

**Test nimani tekshiradi:** natijani 5 xil kirishda; `Bur` ni 5 xil `marta` da 2 soniya ichida, asl jadval o'zgarmaganini ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa128
dotnet test --filter Vazifa128
```
