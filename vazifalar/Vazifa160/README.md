# Vazifa 160. Chop markazi

**Video:** 12.11

OOP bo'limining yakuniy vazifasi: meros, override, overloading va explicit implementation bitta joyda.

Har qatorda buyruq, oxirida `tamom`.

Kiritilsa:

```
oddiy salom
oddiy salom 2
rangli salom 3
faks salom
pochta salom
tamom
```

Natija:

```
salom
salom, salom
*salom*, *salom*, *salom*
Faks: salom
Pochta: salom
```

Shartlar:

1. `Printer.cs`: `public class Printer`. `public virtual string Chop(string matn)` matnni o'zini qaytaradi.
2. Shu classda overload: `public string Chop(string matn, int nusxa)`. Bitta nusxani birinchi `Chop` dan olib, vergul bilan ulaydi. U `virtual` emas.
3. `IFaks.cs` va `IPochta.cs`: ikkalasida ham `string Yubor(string matn)`.
4. `RangliPrinter.cs`: `Printer` dan meros oladi va ikkala interfaceni bajaradi. Faqat bitta parametrli `Chop` ni almashtiradi: `*salom*`. Ko'p nusxalisi o'zi to'g'ri ishlab ketishi kerak.
5. `RangliPrinter` ning ochiq `Yubor` metodi yo'q, u faqat interface orqali ko'rinadi.

**Test nimani tekshiradi:** natijani 3 xil buyruqda; `Printer` havolasidan ham rangli chiqishini; interfacelarni alohida.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa160
dotnet test --filter Vazifa160
```
