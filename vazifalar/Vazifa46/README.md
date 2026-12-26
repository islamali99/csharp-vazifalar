# Vazifa 46. Kalkulyator

**Video:** 7.3

Dastur uch qator o'qiydi: birinchi son, amal belgisi, ikkinchi son. Sonlar butun. Savol chiqarmaydi.

Kiritilsa:

```
12
+
5
```

Natija:

```
17
```

Kiritilsa:

```
7
/
0
```

Natija:

```
Nolga bo'lib bo'lmaydi
```

Kiritilsa:

```
7
%
2
```

Natija:

```
Noma'lum amal
```

Shartlar:

1. Amallar: `+`, `-`, `*`, `/`. Bo'lish butun: `7 / 2` natijasi `3`.
2. Amalni `switch` bilan tanlang.
3. Boshqa amal bo'lsa: `Noma'lum amal`.

**Test nimani tekshiradi:** natijani 7 xil kiritishda; kodda `switch` va `default` (yoki `_`) borligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa46
dotnet test --filter Vazifa46
```
