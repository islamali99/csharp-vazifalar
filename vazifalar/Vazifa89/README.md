# Vazifa 89. Armstrong sonlari

**Video:** 10.9

Son nechta raqamli bo'lsa, har bir raqamini shu darajaga ko'taramiz va qo'shamiz. Yig'indi sonning o'ziga teng chiqsa, u **Armstrong soni** deyiladi.

153 uch raqamli: 1³ + 5³ + 3³ = 1 + 125 + 27 = 153. Demak, Armstrong soni.

Dastur `n` ni o'qiydi (1 dan 100 000 gacha) va 1 dan `n` gacha (`n` ham kiradi) hamma Armstrong sonlarini bitta qatorda, bo'sh joy bilan chiqaradi. Savol chiqarmaydi.

`200` yozilsa:

```
1 2 3 4 5 6 7 8 9 153
```

Maslahat: masalani bo'laklarga bo'ling. Raqamlar sonini topish, darajaga ko'tarish, bitta sonni tekshirish, keyin hammasini aylanib chiqish.

**Test nimani tekshiradi:** natijani 200, 5, 153, 152, 10000 va 100000 da.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa89
dotnet test --filter Vazifa89
```
