# Vazifa 193. Rasmlarni moslash

**Video:** 15.14

Telefondagi rasmlar bulutda ham turishi kerak. Birinchi qator: telefondagi rasmlar, ikkinchisi: bulutdagilar. Har rasm `raqam:nom`, orasida vergul. Rasmning kaliti raqami, nomi o'zgarishi mumkin.

Kiritilsa:

```
1:dengiz.jpg, 2:tog.jpg, 4:mushuk.jpg
2:tog-eski.jpg, 3:xira.jpg
```

Natija:

```
Yuklanadi: dengiz.jpg, mushuk.jpg
O'chiriladi: xira.jpg
Nomi o'zgaradi: tog-eski.jpg -> tog.jpg
```

Shartlar:

1. `Yuklanadi`: telefonda bor, bulutda yo'q. `O'chiriladi`: bulutda bor, telefonda yo'q.
2. `Nomi o'zgaradi`: ikkalasida bor, lekin nomi boshqa. Telefondagi nom to'g'ri hisoblanadi.
3. Tartib: `Yuklanadi` va `Nomi o'zgaradi` telefondagi tartibda, `O'chiriladi` bulutdagi tartibda.
4. Bir ro'yxatda bitta raqam takrorlansa, birinchisi hisobga olinadi.
5. Hech narsa bo'lmasa: `yo'q`. Masalan `O'chiriladi: yo'q`.
6. Qator bo'sh bo'lishi mumkin: rasm yo'q.

**Test nimani tekshiradi:** bo'sh telefonni, bo'sh bulutni, takror raqamni, bir xil ro'yxatlarni.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa193
dotnet test --filter Vazifa193
```
