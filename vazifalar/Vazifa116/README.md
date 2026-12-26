# Vazifa 116. Doskani chizish

**Video:** 14.5

X-O doskasini konsolda chizing. Doska 3 qatorda beriladi, har qatorda bo'sh joy bilan 3 ta son: `0` bo'sh, `1` X, `2` O. Savol chiqarmaydi.

Kiritilsa:

```
1 0 2
0 1 0
0 0 2
```

Natija:

```
X . O
. X .
. . O
```

Shartlar:

1. `Doska.cs`: `public static class Doska`.
2. `public static char Belgi(int k)`: 1 uchun `X`, 2 uchun `O`, boshqasiga nuqta.
3. `public static List<string> Chiz(int[][] d)`: uchta tayyor qator qaytaradi. O'zi hech narsa chiqarmaydi.

**Test nimani tekshiradi:** natijani 3 xil doskada; ikkala metodni alohida.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa116
dotnet test --filter Vazifa116
```
