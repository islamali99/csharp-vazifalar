# Vazifa 74. Matn yordamchilari

**Video:** 8.25

`string` ga uchta extension metod qo'shing. Dastur bitta qator matn o'qiydi va uchalasining natijasini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
Ali  ila
```

Natija:

```
So'zlar: 2
Palindrom: True
Bosh harflar: A.I.
```

`Alisher Navoiy` yozilsa:

```
So'zlar: 2
Palindrom: False
Bosh harflar: A.N.
```

Shartlar:

1. Yangi `Matnlar.cs` fayl, ichida `public static class Matnlar`.
2. `public static int SozlarSoni(this string matn)`: so'zlar orasida ortiqcha bo'sh joy bo'lishi mumkin.
3. `public static bool Palindrommi(this string matn)`: katta-kichik harf va bo'sh joylar hisobga olinmaydi.
4. `public static string BoshHarflar(this string matn)`: har so'zning birinchi harfi katta qilinadi va nuqta qo'yiladi.
5. `Program.cs` da metodlar nuqta bilan chaqiriladi: `matn.SozlarSoni()`.
6. Matnda kamida bitta so'z bo'ladi.

**Test nimani tekshiradi:** natijani 4 xil matnda; metodlar rostdan extension ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa74
dotnet test --filter Vazifa74
```
