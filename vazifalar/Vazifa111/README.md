# Vazifa 111. O'z filtringiz

**Video:** 13.5

Tayyor `Where` va `Count` ichida nima borligini o'zingiz yozib ko'rasiz. Dastur bitta qatorda bo'sh joy bilan ajratilgan sonlarni o'qiydi. Savol chiqarmaydi.

Kiritilsa:

```
4 -15 8 23 -42 7
```

Natija:

```
Juft: 4 8 -42
Musbat: 4 8 23 7
Ikki xonali: 3
```

Ikki xonali sonlarga manfiylari ham kiradi (`-15`, `-42`). Mos son bo'lmasa, ikki nuqtadan keyin hech narsa chiqmaydi.

Shartlar:

1. `Kengaytma.cs`: `public static class Kengaytma`.
2. `public static List<int> Filtr(this int[] sonlar, Func<int, bool> shart)`: shartga mos sonlar, tartibi saqlanadi.
3. `public static int Nechta(this int[] sonlar, Func<int, bool> shart)`: shartga moslari nechta.
4. Bu faylda `Where`, `Count`, `FindAll` kabi tayyor metodlar ishlatilmaydi.

**Test nimani tekshiradi:** natijani 3 xil qatorda; ikkala metodni boshqa shart bilan ham; tayyor metod ishlatilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa111
dotnet test --filter Vazifa111
```
