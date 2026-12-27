# Vazifa 150. Xabar matni

**Video:** 17.7

Bu konsol dasturi. Uch qator o'qiladi: ism, baho, izoh. Telegramga yuboriladigan matn chiqadi. Savol chiqarmaydi.

Kiritilsa:

```
Ali
5
if(a < b) ni tushundi
```

Natija:

```
<b>Ali</b>: 5
<i>if(a &lt; b) ni tushundi</i>
```

Izoh bo'sh bo'lsa yoki faqat probel bo'lsa, ikkinchi qator chiqmaydi.

Shartlar:

1. `XabarMatni.cs`: `public static class XabarMatni`, ichida `public static string Yasa(string ism, int baho, string? izoh)`. Qatorlar orasida `\n`.
2. Ism ham, izoh ham `WebUtility.HtmlEncode` dan o'tadi.
3. Izoh 100 belgidan uzun bo'lsa, birinchi 100 belgisi va `...` qoladi. O'ylab ko'ring: avval kesamizmi yoki avval `HtmlEncode`?

**Test nimani tekshiradi:** natijani, maxsus belgilarni, uzun izohni va `Yasa` metodini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa150
dotnet test --filter Vazifa150
```
