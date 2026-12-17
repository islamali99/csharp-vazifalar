# Vazifa 12. Kesish va o'zgartirish

**Video:** 4.8

Kodingizni shu 3 qator bilan boshlang:

```csharp
string ism = "   aLiJoN   ";
string telefon = "+998 90 123 45 67";
string fayl = "hisobot.dekabr.pdf";
```

Keyin string metodlarini ishlatib, ekranga aynan shu 7 qatorni chiqaring:

```
Ism: [aLiJoN]
Katta harfda: ALIJON
Kichik harfda: alijon
Telefon: +998901234567
Operator kodi: 90
Kengaytma: pdf
Nomi: hisobot.dekabr
```

Shartlar:

1. Natijalarni qo'lda yozmang: ularni metodlar qaytarsin. Interpolation (`$"..."`, 4.3-video) qulay.
2. 1-qator: `Trim`. Kvadrat qavslar bo'sh joylar ketganini ko'rsatadi.
3. 2- va 3-qator: `Trim` va `ToUpper` / `ToLower` (zanjir qilib chaqirsa bo'ladi).
4. 4-qator: `Replace` bilan bo'sh joylarni o'chiring.
5. 5-qator: `Substring` bilan `telefon` dan ikkita belgini kesib oling.
6. 6-qator: `LastIndexOf` bilan oxirgi nuqtani toping, keyin `Substring`.
7. 7-qator: o'sha nuqtadan boshlab `Remove`.
8. Asl o'zgaruvchilarni o'zgartirmang: oxirida `ism`, `telefon`, `fayl` boshidagidek qolsin.

**Test nimani tekshiradi:** natijani harfma-harf; kodda `Trim`, `ToUpper`, `ToLower`, `Replace`, `Substring`, `Remove`, `LastIndexOf` borligini; `ALIJON`, `alijon`, `+998901234567`, `pdf`, `hisobot.dekabr`, `14`, `15` qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa12
dotnet test --filter Vazifa12
```
