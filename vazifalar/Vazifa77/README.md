# Vazifa 77. Asli o'zgarmasin

**Video:** 9.2

Ikkita yordamchi metod yozing: biri yangi massiv qaytaradi, ikkinchisi massivning o'zini o'zgartiradi. Dastur bitta qator sonlarni o'qiydi. Savol chiqarmaydi.

`3 1 2` yozilsa:

```
Tartiblangan: 1 2 3
Asl: 3 1 2
Almashgan: 2 1 3
```

Shartlar:

1. Yangi `Massivlar.cs` fayl, ichida `public static class Massivlar`.
2. `public static int[] Tartiblangan(int[] a)`: o'sish tartibidagi yangi massiv. Berilgan massiv o'zgarmaydi.
3. `public static void Almashtir(int[] a, int i, int j)`: shu massivning ikki elementini almashtiradi.
4. Ikkinchi qator: asl massiv. Uchinchisi: birinchi va oxirgi elementi almashgan asl massiv.
5. Kamida bitta son bo'ladi.

**Test nimani tekshiradi:** natijani 4 xil kiritishda; ikkala metodning o'zini, asl massiv o'zgarmaganini ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa77
dotnet test --filter Vazifa77
```
