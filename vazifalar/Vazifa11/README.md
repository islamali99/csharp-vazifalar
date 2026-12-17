# Vazifa 11. Stringda qidirish

**Video:** 4.7

Kodingizni shu qator bilan boshlang:

```csharp
string fayl = "Rasm.Oila.Yoz.JPG";
```

Keyin `fayl` ustida qidiruv metodlarini ishlatib, ekranga aynan shu 7 qatorni chiqaring:

```
oila bormi: True
Rasm bilan boshlanadimi: True
.jpg bilan tugaydimi: False
.jpg bilan tugaydimi (katta-kichik farqsiz): True
Birinchi nuqta: 4
Oxirgi nuqta: 13
Qish qayerda: -1
```

Shartlar:

1. Javoblarni (`True`, `False`, sonlar) qo'lda yozmang: ularni metodlar qaytarsin. Interpolation (`$"..."`, 4.3-video) qulay.
2. 1-qator: `Contains` bilan, katta-kichik harfga e'tibor bermasdan (`StringComparison.OrdinalIgnoreCase`). Diqqat: faylda "Oila" katta harf bilan.
3. 2-qator: `StartsWith`.
4. 3- va 4-qator: `EndsWith`, birinchisi oddiy, ikkinchisi `StringComparison.OrdinalIgnoreCase` bilan.
5. 5-qator: `IndexOf`, 6-qator: `LastIndexOf`.
6. 7-qator: `IndexOf` bilan "Qish" so'zini qidiring.

**Test nimani tekshiradi:** natijani harfma-harf; kodda `Contains`, `StartsWith`, `EndsWith`, `IndexOf`, `LastIndexOf`, `OrdinalIgnoreCase` borligini; `True`, `False`, `4`, `13` qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa11
dotnet test --filter Vazifa11
```
