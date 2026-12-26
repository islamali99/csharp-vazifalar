# Vazifa 143. Ochilib yopiladigan teg

**Video:** 12.10

Dastur `tamom` gacha butun sonlarni o'qiydi va ularni `<sonlar>` tegi ichida chiqaradi. Tegni `Teg` class ochadi va yopadi. Oxirida yig'indi chiqadi. Savol chiqarmaydi.

Kiritilsa:

```
10
20
tamom
```

Natija:

```
<sonlar>
10
20
</sonlar>
Jami: 30
```

Son o'rniga boshqa narsa kelsa, o'qish to'xtaydi. Teg baribir yopiladi, yig'indi chiqmaydi. `10`, keyin `olma` kiritilsa:

```
<sonlar>
10
</sonlar>
Xato: son emas
```

Shartlar:

1. `Teg.cs`: `public class Teg : IDisposable`. Konstruktori `Teg(string nom)`: `<nom>` ni chiqaradi.
2. `Dispose`: `</nom>` ni chiqaradi. Ikki marta chaqirilsa ham, yopuvchi teg bir marta chiqadi.
3. `Program.cs` da `Dispose` ni qo'lda chaqirmang, `using` yozing.

**Test nimani tekshiradi:** natijani 4 xil suhbatda; `Dispose` ikki marta chaqirilganda ham bir marta yopilishini; `using` borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa143
dotnet test --filter Vazifa143
```
