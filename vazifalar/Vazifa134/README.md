# Vazifa 134. Eski ombor

**Video:** 15.12

Eski dasturda hamma narsa bitta `ArrayList` da yotibdi: sonlar ham, so'zlar ham. Bir qator kiritiladi, bo'laklari bo'sh joy bilan ajratilgan. Son bo'lsa `int`, bo'lmasa `string` holida `ArrayList` ga solinadi. Keyin sonlar yangi `List<int>` ga ko'chiriladi. Savol chiqarmaydi.

Kiritilsa:

```
12 olma 5 nok -3
```

Natija:

```
Qutilar: 5
Sonlar: 12, 5, -3
Yig'indi: 14
```

Bitta ham son bo'lmasa, masalan `olma nok`:

```
Qutilar: 2
Sonlar: yo'q
Yig'indi: 0
```

Shartlar:

1. `EskiOmbor.cs`: `public static class EskiOmbor`, ichida ikkita metod.
2. `public static ArrayList Yig(string qator)`: sonlar `int`, qolganlari `string`, tartib o'sha. Ortiqcha bo'sh joylar hisobga olinmaydi.
3. `public static List<int> Sonlar(ArrayList eski)`: faqat `int` larni oladi. Ichida `null`, `string` yoki `long` bo'lsa, tashlab ketadi, dastur yiqilmaydi.
4. Berilgan `ArrayList` o'zgarmaydi.

**Test nimani tekshiradi:** natijani 4 xil qatorda; ikkala metodni alohida, `null` va `long` bilan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa134
dotnet test --filter Vazifa134
```
