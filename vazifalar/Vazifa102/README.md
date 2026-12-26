# Vazifa 102. Shakllar yuzasi

**Video:** 12.5

Dastur `tamom` gacha shakllarni o'qiydi, har birining nomi va yuzasini chiqaradi, oxirida hammasining yig'indisini. Savol chiqarmaydi.

Kiritilsa:

```
kvadrat 3
tortburchak 2 5
uchburchak 4 7
tamom
```

Natija:

```
Kvadrat: 9
Tortburchak: 10
Uchburchak: 14
Jami: 33
```

Uchburchakda birinchi son asos, ikkinchisi balandlik: yuza `asos * balandlik / 2`. Yuzalar `double`.

Shartlar:

1. `Shakl.cs`: `public class Shakl`, ichida `public virtual double Yuza()`, u `0` qaytaradi.
2. `Kvadrat(double tomon)`, `Tortburchak(double eni, double boyi)`, `Uchburchak(double asos, double balandlik)`: har biri o'z faylida, `Shakl` dan yasaladi va `Yuza` ni `override` qiladi.
3. Hamma shakl bitta `List<Shakl>` da turadi. Yuzani hisoblashda `is` ham, `switch` ham yo'q: har shakl o'zi biladi.
4. Shaklning nomi uchun `GetType().Name` dan foydalaning.

**Test nimani tekshiradi:** natijani 4 xil ro'yxatda; har shakl `Shakl` havolasi orqali ham o'z yuzasini berishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa102
dotnet test --filter Vazifa102
```
