# Vazifa 57. Wi-Fi

**Video:** 8.8

Telefon bir joyda turibdi, atrofda routerlar bor. Har bir routerning signali doira bo'lib tarqaladi. Telefon nechta routerga ulana oladi? Savol chiqarmaydi.

Kiritilsa:

```
2
0 0
3
0 3 5
10 0 4
0 -2 2
5 5
1
0 0 3
```

Natija:

```
2
Internet yo'q
```

Shartlar:

1. Birinchi qator: testlar soni. Har testda: telefonning `x y` i, routerlar soni, keyin har bir router: `x y radius`.
2. Telefon aynan chegarada bo'lsa ham ulanadi.
3. Har test uchun bitta qator: routerlar soni. Bittasi ham bo'lmasa: `Internet yo'q`.
4. Sonlar orasida ortiqcha bo'sh joy bo'lishi mumkin.
5. 8.7 dagi `Nuqta` va `Aylana` ni moslab ishlating.

**Test nimani tekshiradi:** natijani 4 xil kiritishda: bir nechta test, chegara, ortiqcha bo'sh joy, uzoq masofa.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa57
dotnet test --filter Vazifa57
```
