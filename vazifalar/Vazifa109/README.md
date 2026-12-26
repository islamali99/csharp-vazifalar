# Vazifa 109. Narx qoidalari

**Video:** 13.3

Do'konda narx qoidasi kun davomida o'zgaradi. Dastur `tamom` gacha buyruqlarni o'qiydi. Savol chiqarmaydi.

- `chegirma 10`: bundan keyin narxlar 10 foiz arzon.
- `ustama 500`: bundan keyin har narxga 500 qo'shiladi (oldingi qoida bekor).
- Son kelsa, bu narx: joriy qoidani qo'llab chiqaradi. Boshida qoida yo'q, narx o'zgarmaydi.

Kiritilsa:

```
5000
chegirma 10
5000
ustama 500
5000
tamom
```

Natija:

```
5000
4500
5500
```

Shartlar:

1. `Qoida.cs`: `public delegate int Qoida(int narx);`
2. `Qoidalar.cs`: `public static class Qoidalar`, ichida `public static Qoida Chegirma(int foiz)` va `public static Qoida Ustama(int som)`. Ikkalasi ham lambda qaytaradi.
3. Chegirma: `narx - narx * foiz / 100`, butun sonda.
4. `Program.cs` da joriy qoida bitta `Qoida` o'zgaruvchisida turadi.

**Test nimani tekshiradi:** natijani 3 xil suhbatda; ikki qoida bir-biriga xalaqit bermasligini; lambda ishlatilganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa109
dotnet test --filter Vazifa109
```
