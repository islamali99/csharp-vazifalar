# Vazifa 75. Omonat hisobi

**Video:** 8.26

`Hisob` va undan yasalgan `Omonat` turlarini yozing. Dastur buyruqlarni o'qiydi va har biriga bitta qator javob beradi. `tamom` da to'xtaydi. Boshida hisobda 0 so'm bor. Savol chiqarmaydi.

Kiritilsa:

```
qosh 1000
ol 300
foiz 10
ol 5000
qosh -5
tamom
```

Natija:

```
Pul: 1000
Pul: 700
Pul: 770
Pul yetmaydi
Xato summa
```

Shartlar:

1. `Hisob.cs`: `public class Hisob`, ichida `public int Pul`. Uni hamma o'qiydi, faqat `Hisob` ning o'zi va undan yasalganlar o'zgartiradi.
2. `public bool Qosh(int summa)`: summa musbat bo'lmasa, `false` qaytaradi va hech narsa o'zgarmaydi.
3. `public bool Ol(int summa)`: pul yetmasa ham `false`.
4. `Omonat.cs`: `public class Omonat : Hisob`, ichida `public void Foiz(int foiz)`. Qo'shiladigan pul: `Pul * foiz / 100`.
5. `ol` da avval summa tekshiriladi (`Xato summa`), keyin pul yetishi (`Pul yetmaydi`).
6. Field bo'lsa, hammasi `private`.

**Test nimani tekshiradi:** natijani 3 xil suhbatda; `Pul` ni tashqaridan o'zgartirib bo'lmasligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa75
dotnet test --filter Vazifa75
```
