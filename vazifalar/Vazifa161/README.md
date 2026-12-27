# Vazifa 161. Fayl o'zgarganmi?

**Video:** 18.2

Muhim faylni kimdir o'zgartirib qo'ymadimi? Nusxasini saqlash shart emas, barmoq izi yetadi.

Har qatorda buyruq, oxirida `tamom`: `saqla <nomi> <matni>`, `tekshir <nomi> <matni>`, `izi <matni>`.

Kiritilsa:

```
saqla shartnoma Narxi 100 dollar
tekshir shartnoma Narxi 100 dollar
tekshir shartnoma Narxi 900 dollar
tekshir hisobot salom
izi salom
tamom
```

Natija:

```
saqlandi
o'zgarmagan
o'zgargan
bunday fayl yo'q
038f270c
```

Shartlar:

1. `BarmoqIzi.cs`: `public static class BarmoqIzi`, ichida `public static string Ol(string matn)`. Matnning UTF-8 baytlaridan SHA256 hash, kichik harfli hex: 64 belgi. `izi` buyrug'i uning birinchi 8 belgisini chiqaradi.
2. `Arxiv.cs`: `public class Arxiv`. `void Saqla(string nomi, string matn)` va `bool? Ozgarganmi(string nomi, string matn)`: bunday fayl bo'lmasa `null`.
3. `Arxiv` matnning o'zini saqlamaydi, faqat izini. Qayta saqlansa, yangi iz eskisining o'rniga yoziladi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; hash to'liq to'g'riligini, o'zbekcha harflar bilan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa161
dotnet test --filter Vazifa161
```
