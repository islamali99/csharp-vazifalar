# Vazifa 139. Bo'luvchi qidiruv

**Video:** 16.6

Ikkita son kiritiladi: tekshiriladigan son (`long`, kamida 2) va necha millisekund kutish. Sonning 1 dan katta eng kichik bo'luvchisini toping. Topilgani sonning o'zi bo'lsa, u tub. Vaqt yetmasa, qidiruv to'xtatiladi. Savol chiqarmaydi.

Kiritilsa:

```
91 2000
```

Natija:

```
Eng kichik bo'luvchi: 7
```

`97 2000` uchun:

```
Tub son
```

`999999999999999989 100` uchun (bu tub son, tekshirish uzoq):

```
Ulgurmadi
```

Shartlar:

1. `Qidiruv.cs`: `public static class Qidiruv`.
2. `public static Task<long> Boluvchi(long son, CancellationToken token)`: og'ir hisob, `Task.Run` ichida.
3. Bekor qilinsa, `OperationCanceledException` chiqadi va hisob haqiqatan to'xtaydi.
4. Vaqt chegarasi `CancellationTokenSource` bilan.

**Test nimani tekshiradi:** natijani 4 xil juftlikda; metod darrov qaytishini; bekor qilingandan keyin bir soniya ichida to'xtashini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa139
dotnet test --filter Vazifa139
```
