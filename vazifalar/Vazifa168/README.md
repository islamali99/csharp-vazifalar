# Vazifa 168. O'z konteyneringiz

**Video:** 18.13

Kichkina DI konteyner yozing. Paket kerak emas, sirni o'zingiz ochasiz.

Buyruqlar, oxirida `tamom`:

- `qosh <nomi> <umri>`: umri `transient`, `scoped` yoki `singleton`.
- `mijoz`: yangi mijoz keldi, ya'ni yangi scope. Birinchi mijoz boshidan bor.
- `ol <nomi>`: xizmatni so'raydi. Har yangi yaratilgan obyekt navbatdagi raqamni oladi, 1 dan boshlab hammasiga umumiy. Javob: shu raqam.

Kiritilsa:

```
qosh salfetka transient
qosh stol scoped
qosh kassa singleton
ol salfetka
ol salfetka
ol stol
ol stol
ol kassa
mijoz
ol stol
ol kassa
ol oshpaz
tamom
```

Natija:

```
1
2
3
3
4
5
4
Ro'yxatda yo'q: oshpaz
```

Shartlar:

1. `Umr.cs`: `public enum Umr` tartibi: `Transient`, `Scoped`, `Singleton`.
2. `Ombor.cs`: `public class Ombor`. `void Qosh(string nomi, Umr umr, Func<object> yasovchi)` va `Tashrif Och()`.
3. `Tashrif.cs`: `public class Tashrif`, ichida `object Ol(string nomi)`. Ro'yxatda yo'q bo'lsa, `InvalidOperationException`.
4. `yasovchi` faqat obyekt rostdan kerak bo'lganda chaqiriladi, `Qosh` paytida emas. Bir nom ikkinchi marta qo'shilsa, oxirgisi ishlaydi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; `Ombor` ni alohida: `yasovchi` necha marta chaqirilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa168
dotnet test --filter Vazifa168
```
