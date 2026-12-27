# Vazifa 196. Keshmi yoki bankmi?

**Video:** 23.4

Birinchi qator: kesh necha daqiqa saqlaydi. Keyin har qatorda daqiqa va valyuta, bo'sh qator kelguncha. `tozala` so'zi bo'lsa, shu valyuta keshdan o'chiriladi.

Kiritilsa:

```
10
0 dollar
4 dollar
9 yevro
10 dollar
12 tozala yevro
13 yevro
19 dollar
20 dollar
```

Natija:

```
0 dollar: bank
4 dollar: kesh
9 yevro: bank
10 dollar: bank
13 yevro: bank
19 dollar: kesh
20 dollar: bank
```

Shartlar:

1. Kesh yo'q bo'lsa yoki muddati o'tgan bo'lsa, javob `bank` dan olinadi va keshga yoziladi.
2. Muddat bankdan olingan paytdan sanaladi. Keshdan o'qish muddatni uzaytirmaydi.
3. 10 daqiqa saqlansa, 0-daqiqada olingan kurs 9-daqiqada hali yangi, 10-daqiqada eski.
4. `tozala` hech narsa chiqarmaydi. Keshda yo'q narsani tozalash xato emas.
5. Daqiqalar faqat oshib boradi yoki bir xil qoladi.

**Test nimani tekshiradi:** muddat chegarasini, o'qish muddatni uzaytirmasligini, valyutalar aralashib ketmasligini, tozalashni, `0` daqiqalik keshni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa196
dotnet test --filter Vazifa196
```
