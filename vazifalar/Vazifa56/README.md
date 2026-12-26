# Vazifa 56. Nuqta doira ichidami?

**Video:** 8.7

Ikkita tur yarating: `Nuqta` va `Aylana`. Dastur besh qator o'qiydi: nuqtaning x va y i, doira markazining x va y i, radius. Markazgacha masofani va nuqta doira ichida ekanini chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
3
4
0
0
6
```

Natija:

```
Masofa: 5.00
Ichida: True
```

Shartlar:

1. `Nuqta.cs`: `public readonly struct Nuqta`, ichida `public double Masofa(Nuqta boshqa)`.
2. `Aylana.cs`: `public readonly struct Aylana`, ichida `public bool Ichida(Nuqta n)`.
3. Nuqta aynan chegarada bo'lsa, u ichida emas.
4. Masofa ikki xonagacha: `{masofa:F2}`. Kompyuteringiz `5,00` chiqarsa ham to'g'ri, test bir xil sozlamada tekshiradi.

**Test nimani tekshiradi:** natijani 5 xil kiritishda, chegarada ham; ikkala tur va metodlarini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa56
dotnet test --filter Vazifa56
```
