# Vazifa 163. Katalog

**Video:** 18.4

Videolar katalogi. Eng ko'p ko'rilgani birinchi, ko'rishlari teng bo'lsa, nomi alifbo bo'yicha.

Birinchi qator: bir sahifada nechta. Keyin videolar: nomi va ko'rishlar soni, oxirida `tamom`. Keyin sahifa raqamlari, oxirida yana `tamom`.

Kiritilsa:

```
2
olma 5
anor 9
behi 5
tamom
1
2
3
0
tamom
```

Natija:

```
1/2: anor 9, behi 5
2/2: olma 5
3/2: bo'sh
Sahifa 1 dan boshlanadi
```

Shartlar:

1. `Sahifalash.cs`: `public static class Sahifalash`, ikkalasi ham extension metod va istalgan tur bilan ishlaydi.
2. `List<T> Sahifa<T>(this IEnumerable<T> manba, int raqam, int olcham)`: `raqam` yoki `olcham` 1 dan kichik bo'lsa, `ArgumentOutOfRangeException`. Yo'q sahifa bo'sh ro'yxat.
3. `int SahifalarSoni<T>(this IEnumerable<T> manba, int olcham)`.

**Test nimani tekshiradi:** natijani 3 xil kiritishda; metodlarni sonlar va matnlar bilan.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa163
dotnet test --filter Vazifa163
```
