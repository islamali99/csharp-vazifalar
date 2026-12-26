# Vazifa 70. Navbatni boshqarish

**Video:** 8.21

`Navbat` ga ikkita metod qo'shing: joylash va o'chirish. Dastur buyruqlarni o'qiydi va har biridan keyin navbatni chiqaradi. `tamom` da to'xtaydi. Savol chiqarmaydi.

Kiritilsa:

```
qosh Ali
qosh Vali
joyla 0 Sora
joyla 2 Olim
ochir 1
ochir 9
tamom
```

Natija:

```
Ali
Ali -> Vali
Sora -> Ali -> Vali
Sora -> Ali -> Olim -> Vali
Sora -> Olim -> Vali
Bunday o'rin yo'q
```

Shartlar:

1. Vazifa69 dagi `Navbat.cs` ni shu papkaga ko'chirib, davom ettiring.
2. `public bool Joyla(int orin, string ism)`: o'rin noldan sanaladi. Navbat oxiriga ham joylasa bo'ladi.
3. `public bool Ochir(int orin)`.
4. Bunday o'rin bo'lmasa, metod `false` qaytaradi, dastur `Bunday o'rin yo'q` deydi.
5. Navbat bo'shab qolsa: `Navbat bo'sh`.
6. Massiv, `List` va boshqa tayyor to'plamlar `Navbat` ichida ishlatilmaydi.

**Test nimani tekshiradi:** natijani 4 xil suhbatda; ikkala metodning o'zini, chegaralarda ham.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa70
dotnet test --filter Vazifa70
```
