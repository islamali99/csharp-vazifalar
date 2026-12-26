# Vazifa 114. Savat

**Video:** 14.2

Dastur bitta qatorda savatni JSON ko'rinishida o'qiydi. Har mahsulotning yig'indisini, jamini va oxirida eng qimmat mahsulotni JSON qilib chiqaradi. Savol chiqarmaydi.

Kiritilsa:

```
[{"nom":"olma","narx":12000,"soni":3},{"nom":"nok","narx":18000,"soni":1}]
```

Natija:

```
olma: 36000
nok: 18000
Jami: 54000
{"nom":"nok","narx":18000,"soni":1}
```

Shartlar:

1. `Mahsulot.cs`: `public record Mahsulot(string Nom, int Narx, int Soni);`
2. O'qish `JsonSerializer.Deserialize`, chiqarish `JsonSerializer.Serialize` bilan. JSON da nomlar kichik harfda, videodagi `JsonSerializerOptions.Web` ni eslang.
3. Eng qimmat: bitta donasining narxi eng katta. Ikkita bo'lsa, birinchisi.
4. Savat bo'sh bo'lsa (`[]`), bitta qator: `Savat bo'sh`.

**Test nimani tekshiradi:** natijani 4 xil savatda; `Mahsulot` ning uchta property'sini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa114
dotnet test --filter Vazifa114
```
