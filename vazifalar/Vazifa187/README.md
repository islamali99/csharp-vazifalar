# Vazifa 187. Davomat foizi

**Video:** 22.5

Har qatorda o'quvchi va uning darslari. Belgilar: `+` keldi, `k` kechikdi, `-` kelmadi, `?` o'qituvchi hali belgilamagan.

Kiritilsa:

```
Ali: + + - k
Vali: - - + +
Guli: + ? ? +
Sardor: ? ?
Zuhra: - + + -
```

Natija:

```
Ali: 75%
Vali: 50%
Guli: 100%
Sardor: belgilanmagan
Zuhra: 50%
Eng ko'p qoldirgan: Vali, Zuhra (2)
```

Shartlar:

1. Foiz faqat belgilangan darslardan hisoblanadi: `?` kelmadi degani emas. Kechikkan ham kelgan hisoblanadi.
2. Butun songa yaxlitlanadi, yarmi yuqoriga: 12,5 dan 13 chiqadi.
3. Hech qaysi darsi belgilanmagan yoki darsi yo'q o'quvchi: `belgilanmagan`.
4. Eng ko'p `-` olganlar kiritilgan tartibda, bir nechta bo'lsa, vergul bilan. Hech kim qoldirmagan bo'lsa: `Hech kim qoldirmagan`.
5. Kiritish bo'sh qator bilan yoki matn tugashi bilan tugaydi. Kamida bitta o'quvchi bo'ladi.

**Test nimani tekshiradi:** yaxlitlashni (1/8 va 5/8), `?` ni, tenglarni, darsi yo'q o'quvchini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa187
dotnet test --filter Vazifa187
```
