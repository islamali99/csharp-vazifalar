# Vazifa 122. Birinchi takror

**Video:** 15.2

Dastur bitta qatorda bo'sh joy bilan ajratilgan sonlarni o'qiydi. Birinchi bo'lib takrorlangan sonni chiqaradi: ya'ni ikkinchi marta eng oldin kelgan son. Takror bo'lmasa, `Takror yo'q`. Savol chiqarmaydi.

Kiritilsa:

```
3 5 1 5 3
```

Natija:

```
5
```

3 ham takrorlangan, lekin 5 ning ikkinchisi oldinroq keldi.

Shartlar:

1. `Takror.cs`: `public static class Takror`, ichida `public static int? Birinchi(int[] sonlar)`. Takror bo'lmasa `null`.
2. Ro'yxat bo'ylab bir marta o'ting: `O(n)`. 100 000 ta son bir zumda tekshirilsin.

**Test nimani tekshiradi:** natijani 4 xil ro'yxatda; takrorsiz 100 000 ta sonda 2 soniyaga ulgurishini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa122
dotnet test --filter Vazifa122
```
