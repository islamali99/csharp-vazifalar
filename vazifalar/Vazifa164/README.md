# Vazifa 164. Kundalik baholar

**Video:** 18.7

Bitta class hammasini qilmasin: hisoblash alohida, ko'rinish alohida.

Har qatorda fan va baho, oxirida `tamom`.

Kiritilsa:

```
Matematika 5
Tarix 4
Fizika 7
Matematika 4
tamom
```

Natija:

```
Baho 1 dan 5 gacha: 7
Matematika: 5, 4 (o'rtacha 4.5)
Tarix: 4 (o'rtacha 4.0)
Umumiy: 4.3
```

Fanlar birinchi yozilgan tartibda chiqadi. O'rtacha nuqtadan keyin bitta xona bilan. Baho umuman bo'lmasa: `Baho yo'q`.

Shartlar:

1. `Baholar.cs`: `public class Baholar`. `bool Qosh(string fan, int baho)`: baho 1 dan 5 gacha bo'lmasa `false` va qo'shilmaydi. `double Ortacha()`: hamma baholar o'rtachasi, bo'sh bo'lsa 0.
2. `BahoMatni.cs`: `public class BahoMatni`, `string Yasa(Baholar baholar)` tayyor matnni qaytaradi.
3. `Console` ikkala faylda ham yo'q, u faqat `Program.cs` da. `Baholar.cs` da chiroyli matn yasalmaydi.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; classlarni alohida; `Console` faqat `Program.cs` da ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa164
dotnet test --filter Vazifa164
```
