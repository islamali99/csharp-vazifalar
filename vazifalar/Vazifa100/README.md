# Vazifa 100. Avtopark

**Video:** 12.3

Avtoparkda avtobus va yuk mashinasi bor. Avtobusning o'rinlari, yuk mashinasining necha tonna ko'tarishi muhim. Dastur `tamom` gacha mashinalarni o'qib, bitta ro'yxatga yig'adi va uchta qator chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
avtobus Isuzu 28
yuk Man 20
avtobus Yutong 45
tamom
```

Natija:

```
Mashina: 3
O'rin: 73
Yuk: 20 tonna
```

Shartlar:

1. `Mashina.cs`: `public class Mashina`, konstruktori `(string nom)`, propertysi `Nom`.
2. `Avtobus.cs`: `Mashina` dan yasaladi, konstruktori `(string nom, int orin)`, o'zining `Orin` propertysi bor.
3. `YukMashina.cs`: `Mashina` dan yasaladi, konstruktori `(string nom, int tonna)`, o'zining `Tonna` propertysi bor.
4. Hamma mashina bitta `List<Mashina>` da turadi. O'rin va tonna `is` yoki `switch` bilan olinadi.
5. `Mashina` ichida `Orin` ham, `Tonna` ham bo'lmaydi.

**Test nimani tekshiradi:** natijani 4 xil avtoparkda; `List<Mashina>` ishlatilganini; har property o'z joyida ekanini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa100
dotnet test --filter Vazifa100
```
