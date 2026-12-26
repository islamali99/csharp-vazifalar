# Vazifa 88. Robot

**Video:** 10.9

Robot katakli maydonda (0, 0) nuqtada turibdi va shimolga qarayapti. U navbatma-navbat yuradi va **har yurishdan keyin** o'ngga (soat strelkasi bo'yicha) 90 gradus buriladi: shimol, sharq, janub, g'arb, yana shimol.

Shimolga yursa `y` oshadi, sharqqa yursa `x` oshadi. Qadam manfiy bo'lsa, robot burilmasdan orqaga yuradi.

Birinchi qatorda yurishlar soni, ikkinchisida har yurishdagi qadamlar bo'sh joy bilan. Dastur robotning oxirgi `x` va `y` ini chiqaradi. Savol chiqarmaydi.

`3`, keyin `4 2 1` yozilsa:

```
2 3
```

Tekshiramiz: 4 qadam shimolga (0, 4), 2 qadam sharqqa (2, 4), 1 qadam janubga (2, 3).

Maslahat: avval bitta misolni qog'ozda chizing. Yo'nalishni 0, 1, 2, 3 sonlari bilan saqlang, 3 dan keyin yana 0 keladi.

**Test nimani tekshiradi:** 1, 3, 4, 5 va 6 ta yurishni, manfiy qadamni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa88
dotnet test --filter Vazifa88
```
