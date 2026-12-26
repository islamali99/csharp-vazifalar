# Vazifa 127. Yo'qolgan bilet

**Video:** 15.7

Biletlar 1 dan n gacha raqamlangan, bittasi yo'qolgan. Bitta qatorda qolgan biletlar aralash tartibda beriladi, bo'sh joy bilan. Yo'qolgan bilet raqamini chiqaring. Savol chiqarmaydi.

Kiritilsa:

```
4 1 5 2
```

Natija:

```
3
```

Diqqat: darsda sonlar 0 dan boshlangan, bu yerda 1 dan. Berilgan 4 ta bilet bo'lsa, jami 5 ta edi.

Shartlar:

1. `Bilet.cs`: `public static class Bilet`, ichida `public static int Yoqolgan(int[] biletlar)`.
2. Bitta sikl bilan, `Dictionary`, `HashSet` va tartiblashsiz.
3. 400 000 ta biletda ham to'g'ri va tez ishlasin: oraliqdagi hisob `int` ga sig'maydi.

**Test nimani tekshiradi:** natijani 4 xil ro'yxatda; `Yoqolgan` ni 50 000 va 400 000 ta biletda, 2 soniya ichida.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa127
dotnet test --filter Vazifa127
```
