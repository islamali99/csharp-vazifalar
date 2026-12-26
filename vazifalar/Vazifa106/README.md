# Vazifa 106. Ikki hisobli hamyon

**Video:** 12.9

Bitta hamyonda ikki xil pul bor: so'm va bonus ball. Ikkalasining ham qoldig'i `Qoldiq` deb ataladi. Dastur `tamom` gacha buyruqlarni o'qiydi, oxirida ikkala qoldiqni chiqaradi. Savol chiqarmaydi.

- `som 5000`: so'm hisobiga 5000 qo'shiladi.
- `bonus 30`: bonus hisobiga 30 qo'shiladi.

Kiritilsa:

```
som 5000
bonus 30
som 2000
tamom
```

Natija:

```
So'm: 7000
Bonus: 30
```

Shartlar:

1. `ISom.cs`: `public interface ISom`, ichida `int Qoldiq { get; }` va `void Qosh(int miqdor)`.
2. `IBonus.cs`: `public interface IBonus`, ichida ham xuddi shu ikki a'zo.
3. `Hamyon.cs`: `public class Hamyon`, ikkala interfaceni explicit bajaradi. Konstruktorida parametr yo'q.
4. `Hamyon` ning o'zida ochiq `Qoldiq` ham, `Qosh` ham yo'q. Hamyon obyekti bitta.

**Test nimani tekshiradi:** natijani 3 xil suhbatda; ikki hisob aralashmasligini; `Hamyon` da ochiq a'zo yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa106
dotnet test --filter Vazifa106
```
