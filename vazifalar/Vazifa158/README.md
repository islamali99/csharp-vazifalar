# Vazifa 158. Hisob ogohlantiradi

**Video:** 13.10

Hisobda pul kam qolsa, u xabar beradi. Kimga va qanday, hisobning ishi emas.

Buyruqlar: `kirim 50000`, `yech 45000`, oxirida `tamom`.

Kiritilsa:

```
kirim 50000
yech 30000
yech 15000
yech 9000
tamom
```

Natija:

```
Diqqat: 5000 so'm qoldi
Pul yetmadi
Qoldiq: 5000
```

Shartlar:

1. `Hisob.cs`: `public class Hisob`, qoldiq noldan boshlanadi, `public int Qoldiq` faqat o'qiladi.
2. `public void Kirim(int summa)` pul qo'shadi.
3. `public bool Yech(int summa)`: pul yetmasa, hech narsa o'zgarmaydi va `false`. Yetsa, yechadi va `true`.
4. `public event Action<int>? KamQoldi`: pul yechilgandan keyin qoldiq 10000 dan kam bo'lsa, qoldiqni aytib xabar beradi. Aynan 10000 kam emas.
5. `Hisob.cs` ichida `Console` ishlatilmaydi. `Diqqat` yozuvini `Program.cs` dagi obunachi chiqaradi.

**Test nimani tekshiradi:** natijani 4 xil buyruqda; `event` ekanini; obunachisiz va ikki obunachi bilan ishlashini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa158
dotnet test --filter Vazifa158
```
