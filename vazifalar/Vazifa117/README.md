# Vazifa 117. O'z tugmangiz

**Video:** 14.6

Blazor'dagi `Katak` bosilganini sahifaga aytadi, o'zi hech narsa qilmaydi. Shuni oddiy C# da yozing.

Uchta tugma bor: `qizil`, `yashil`, `kok`. Dastur `tamom` gacha qaysi tugma bosilganini o'qiydi, har bosishda shu tugma necha marta bosilganini chiqaradi. Bunday tugma bo'lmasa, `Bunday tugma yo'q`. Savol chiqarmaydi.

Kiritilsa:

```
qizil
kok
qizil
sariq
tamom
```

Natija:

```
qizil: 1
kok: 1
qizil: 2
Bunday tugma yo'q
```

Shartlar:

1. `Tugma.cs`: `public class Tugma(string matn)`, ichida:
   - `public string Matn { get; }`
   - `public Action<string>? Bosildi { get; set; }`
   - `public void Bos()`: `Bosildi` ga o'z matnini berib chaqiradi. Hech kim quloq solmayotgan bo'lsa, yiqilmaydi.
2. `Tugma` da sanoq ham, `Console` ham bo'lmasin. Sanoq `Program.cs` da.

**Test nimani tekshiradi:** natijani 3 xil ro'yxatda; `Bos()` matnni berishini; `Bosildi` bo'sh bo'lsa ham ishlashini; `Tugma.cs` da `Console` yo'qligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa117
dotnet test --filter Vazifa117
```
