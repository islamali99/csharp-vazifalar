# Vazifa 155. Qaysar so'rovchi

**Video:** 13.7

Son so'raydigan metod yozing: foydalanuvchi son yozmaguncha qayta so'rayveradi. Lekin metod klaviaturani ham, ekranni ham bilmaydi, ularni parametr qilib oladi.

Dastur avval yoshni, keyin sinfni so'raydi.

Kiritilsa:

```
o'n ikki
12
6
```

Natija:

```
Yoshingiz?
Bu son emas
Yoshingiz?
Sinfingiz?
Yosh: 12, sinf: 6
```

Shartlar:

1. `Sorov.cs`: `public static class Sorov`.
2. `public static int SonSora(string savol, Func<string?> kirish, Action<string> chiqish)`. Savolni `chiqish` ga beradi, javobni `kirish` dan oladi. Javob butun son bo'lmasa, `chiqish` ga `Bu son emas` deydi va boshidan so'raydi.
3. `kirish` `null` qaytarsa (javob beradigan hech kim qolmadi), metod to'xtaydi va `0` qaytaradi.
4. `Sorov.cs` ichida `Console` ishlatilmaydi. `Program.cs` da metodga `Console.ReadLine` va `Console.WriteLine` ni o'zini bering.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; metodni klaviaturasiz, tayyor javoblar bilan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa155
dotnet test --filter Vazifa155
```
