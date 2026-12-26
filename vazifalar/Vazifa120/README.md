# Vazifa 120. X-O o'yini

**Video:** 14.9

Ikki kishi navbat bilan yuradi, X boshlaydi. Har qatorda katakning qatori va ustuni (0 dan 2 gacha). Dastur o'yin tugaguncha o'qiydi, tugagach doskani va natijani chiqaradi. Savol chiqarmaydi.

Band katakka yurilsa `Band` chiqadi va navbat o'sha odamda qoladi.

Kiritilsa:

```
0 0
1 1
0 1
0 1
2 2
0 2
```

Natija:

```
Band
X X X
. O .
. . O
X yutdi
```

Shartlar:

1. Natija: `X yutdi`, `O yutdi` yoki `Durang`.
2. O'yin tugagan zahoti to'xtaydi, qolgan qatorlarni o'qimaydi.
3. Oxirgi yurishda yutgan ham yutgan, bu durang emas.
4. Vazifa116 va Vazifa119 dagi kodingizni olsangiz bo'ladi.

**Test nimani tekshiradi:** 5 xil o'yinni boshidan oxirigacha.

Ixtiyoriy: konsolda chiroyli jadval uchun [Spectre.Console](https://spectreconsole.net/) kutubxonasini ko'ring. Uni bu vazifaga emas, o'z loyihangizga ulang: test oddiy matnni kutadi.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa120
dotnet test --filter Vazifa120
```
