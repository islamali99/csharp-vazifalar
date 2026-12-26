# Vazifa 51. Bank hisobi

**Video:** 8.2

Yangi tur yarating: `Hisob`. Dastur ikki qator o'qiydi: qo'yiladigan va yechiladigan summa. Avval pul qo'yiladi, keyin yechiladi, oxirida balans chiqadi. Savol chiqarmaydi.

Kiritilsa:

```
5000
2000
```

Natija:

```
Balans: 3000
```

Kiritilsa:

```
5000
9000
```

Natija:

```
Balans: 5000
```

Shartlar:

1. Yangi `Hisob.cs` fayl, ichida `public struct Hisob` va `private int balans`.
2. `public void Qoy(int summa)`: summa 0 dan katta bo'lsagina qo'shadi.
3. `public void Yech(int summa)`: summa 0 dan katta va balansdan oshmasa yechadi.
4. `public int GetBalans()`. Ochiq field bo'lmasin.

**Test nimani tekshiradi:** natijani 6 xil kiritishda; `balans` yopiqligini va metodlarning o'zini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa51
dotnet test --filter Vazifa51
```
