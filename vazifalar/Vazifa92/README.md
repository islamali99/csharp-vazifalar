# Vazifa 92. Takrorsiz

**Video:** 9.6

Massiv o'sish tartibida berilgan, ba'zi sonlar takrorlanadi. Takrorlarni yangi massivsiz, shu massivning o'zida yo'qoting.

Dastur bitta qator sonlarni o'qiydi, savol chiqarmaydi.

`1 1 2 5 5 5` yozilsa:

```
Soni: 3
1 2 5
```

Shartlar:

1. Yangi `Sonlar.cs` fayl, ichida `public static class Sonlar`.
2. `public static int Takrorsiz(int[] a)`: har xil sonlarni massivning boshiga yig'adi va nechta ekanini qaytaradi. Undan keyingi kataklarda nima qolishi muhim emas.
3. Masalan `[1, 1, 2, 5, 5, 5]` uchun metod `3` qaytaradi, massivning birinchi uchta elementi `1, 2, 5` bo'ladi.
4. Bo'sh massivda `0` qaytaradi.
5. Yangi massiv, `List` yoki `Distinct` ishlatmang.
6. Dasturga kamida bitta son kiritiladi, sonlar o'sish tartibida bo'ladi.

**Test nimani tekshiradi:** natijani 5 xil kiritishda; metod berilgan massivning o'zini o'zgartirganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa92
dotnet test --filter Vazifa92
```
