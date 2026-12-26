# Vazifa 132. Telefon daftari

**Video:** 15.11

Birinchi qatorda yozuvlar soni, keyin har qatorda ism va raqam `;` bilan ajratilgan. Bitta raqam turlicha yozilishi mumkin: `+998 90 123-45-67`, `998901234567` va `90 123 45 67` bir raqam. Raqam birinchi marta uchrasa, yozuv daftarga qo'shiladi. Takror bo'lsa, birinchi egasini chiqaring. Oxirida daftardagi yozuvlar soni. Savol chiqarmaydi.

Kiritilsa:

```
3
Ali;+998 90 123-45-67
Vali;91 000 00 01
Gani;901234567
```

Natija:

```
Gani: bu raqam Ali da bor
Jami: 2
```

Shartlar:

1. `RaqamQoidasi.cs`: `public class RaqamQoidasi : IEqualityComparer<string>`.
2. Faqat raqamlar olinadi (`char.IsDigit`), keyin oxirgi 9 tasi solishtiriladi. 9 tadan kam bo'lsa, hammasi.
3. `Equals` da ikkalasi `null` bo'lsa `true`, bittasi `null` bo'lsa `false`.
4. Daftar: `new Dictionary<string, string>(new RaqamQoidasi())`.

**Test nimani tekshiradi:** natijani 4 xil daftarda; `Equals` va `GetHashCode` ni alohida, `null` bilan ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa132
dotnet test --filter Vazifa132
```
