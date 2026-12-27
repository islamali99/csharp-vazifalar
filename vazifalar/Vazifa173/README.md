# Vazifa 173. O'zi yig'iladigan menyu

**Video:** 19.2

Botda har yangi buyruq uchun `switch` ga qator qo'shardik. Endi yorliq yetadi: metodga `[Buyruq]` qo'yilsa, menyuda o'zi paydo bo'ladi.

Kiritilsa:

```
/yordam
/salom Ali
/teskari olma
/uzunlik salom dunyo
/raqs
```

Natija:

```
/salom: ism bilan salomlashadi
/teskari: so'zni teskari yozadi
/uzunlik: belgilar sonini aytadi
Salom, Ali!
amlo
11
Bunday buyruq yo'q
```

Shartlar:

1. `BuyruqAttribute.cs`: `public class BuyruqAttribute(string nom, string izoh) : Attribute`, `Nom` va `Izoh` xossalari bilan. Faqat metodga qo'yiladi.
2. `Buyruqlar.cs`: `public static class Buyruqlar`. Har buyruq bitta metod: `public static string Metod(string gap)`. `gap`: buyruqdan keyingi hamma matn.
3. `Menyu.cs`: `public class Menyu(Type tur)`. `tur` dagi `[Buyruq]` li metodlarni reflection bilan topadi. `public string Bajar(string qator)` bitta qatorga javob beradi.
4. `/yordam` ni `Menyu` ning o'zi bajaradi: hamma buyruqni nomi bo'yicha (`StringComparer.Ordinal`), har birini alohida qatorda.
5. `Menyu.cs` da `/salom` kabi nomlar yozilmaydi. Yangi buyruq qo'shganda faqat `Buyruqlar.cs` o'zgarsin.
6. `Program.cs` qatorlarni kiritish tugaguncha o'qiydi (`Console.ReadLine()` `null` bo'lguncha).

**Test nimani tekshiradi:** natijani 3 xil kiritishda; `Menyu` ni o'z classi bilan, unda siz ko'rmagan buyruqlar bor.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa173
dotnet test --filter Vazifa173
```
