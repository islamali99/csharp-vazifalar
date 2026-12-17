# Vazifa 15. StringBuilder: ro'yxat

**Video:** 4.11

Kodingizni shu qatorlar bilan boshlang:

```csharp
using System.Text;

string xarid = "olma,anor,nok";
```

Keyin `StringBuilder` bilan matn yig'ib, ekranga aynan shu 5 qatorni chiqaring:

```
>> Xaridlar ro'yxati
1. olma
2. anor
3. nok
Jami: 3 ta
```

Shartlar:

1. `xarid` ni vergul belgisidan `Split` qiling (4.9-video).
2. `StringBuilder` yarating. Avval `AppendLine("Xaridlar ro'yxati")`.
3. `for` sikli bilan (C++ dagi kabi) har bir mevani `AppendLine` bilan qo'shing: tartib raqami, nuqta, bo'sh joy, meva nomi. Raqam `i + 1` bo'ladi.
4. Oxirgi qatorni `Append` bilan qo'shing: mevalar sonini `Length` bersin.
5. Hammasi tayyor bo'lgach, boshiga `">> "` ni `Insert` bilan qo'shing.
6. Ekranga **faqat bir marta** chiqaring: `Console.WriteLine(sb.ToString());`.

**Test nimani tekshiradi:** natijani harfma-harf; kodda `new StringBuilder`, `Append`, `AppendLine`, `Insert`, `ToString`, `Split`, `for`, `Length` borligini; `Console.Write` faqat bir marta ishlatilganini; mevalar, raqamlar va `Jami: 3` qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa15
dotnet test --filter Vazifa15
```
