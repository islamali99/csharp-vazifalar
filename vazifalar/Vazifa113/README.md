# Vazifa 113. Oshxona

**Video:** 14.1

Buyurtmalar bir vaqtda tayyorlanadi. Dastur `tamom` gacha buyurtmalarni o'qiydi: taom nomi (bitta so'z) va tayyorlanish vaqti, millisekundda. Oxirida hammasini kiritilgan tartibida chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
choy 300
osh 700
kofe 500
tamom
```

Natija:

```
choy tayyor
osh tayyor
kofe tayyor
Jami: 3
```

Bu misol taxminan 700 millisekundda tugashi kerak, 1500 da emas: hammasi birga boshlanadi.

Shartlar:

1. `Oshxona.cs`: `public static class Oshxona`, ichida `public static async Task<string> Tayyorla(string taom, int ms)`. `ms` millisekund kutadi va `osh tayyor` kabi matn qaytaradi. O'zi hech narsa chiqarmaydi.
2. Kutish `await Task.Delay(...)` bilan. `Thread.Sleep` dasturni qotiradi, ishlatmang.
3. Avval hamma buyurtmani boshlang, keyin kuting. Boshlangan `Task` larni `List` ga yig'ing.

**Test nimani tekshiradi:** natija va tartibni; to'rtta 500 millisekundlik buyurtma 1,5 soniyadan tez tugashini; `Tayyorla` chaqirilganda darrov `Task` qaytarishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa113
dotnet test --filter Vazifa113
```
