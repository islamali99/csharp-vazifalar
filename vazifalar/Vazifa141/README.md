# Vazifa 141. Buyruq natijasi

**Video:** 16.9

Dasturingiz `dotnet --version` buyrug'ini ishga tushiradi va javobini o'qiydi. Hech narsa kiritilmaydi.

Natija (sizda versiya boshqa bo'lishi mumkin):

```
dotnet versiyasi: 10.0.100
```

Shartlar:

1. `Buyruq.cs`: `public static class Buyruq`.
2. `public static async Task<string> Natija(string dastur, string[] argumentlar)`: dastur yozgan matnni boshi va oxiridagi bo'shliqlarsiz qaytaradi.
3. Argument ichida bo'sh joy bo'lsa ham, u bitta argument bo'lib boradi.
4. Chiqish kodi 0 bo'lmasa, `InvalidOperationException`.
5. Javob uzun bo'lsa ham dastur qotib qolmaydi.

**Test nimani tekshiradi:** natijani; bo'sh joyli argument, uzun javob va xato kodini `dotnet` buyruqlari bilan.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa141
dotnet test --filter Vazifa141
```
