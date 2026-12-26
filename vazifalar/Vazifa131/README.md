# Vazifa 131. Robotning izi

**Video:** 15.10

Robot `(0, 0)` katakda turibdi. Bir qatorda buyruqlar beriladi: `T` tepaga (`Y` bittaga oshadi), `P` pastga, `O` o'ngga (`X` bittaga oshadi), `C` chapga. Robot nechta har xil katakda bo'ldi? Boshlang'ich katak ham sanaladi. Oxirgi turgan joyini ham chiqaring. Savol chiqarmaydi.

Kiritilsa:

```
OTCPO
```

Natija:

```
Kataklar: 4
Oxiri: 1, 0
```

Shartlar:

1. `Nuqta.cs`: `public class Nuqta(int x, int y)`, `X` va `Y` faqat o'qiladi (`set` yo'q). Bu mashqda `record` ishlatmang.
2. `Equals` va `GetHashCode` ni o'zingiz yozing. Ikkalasi ham `X` va `Y` ga qarasin.
3. Bo'lingan kataklarni `HashSet<Nuqta>` da saqlang.

**Test nimani tekshiradi:** natijani 5 xil yo'lda, 100 000 qadamlisi ham; `Equals` ni `null` va boshqa tur bilan; teng nuqtalarning hash qiymati bir xilligini va har xil nuqtalarniki deyarli takrorlanmasligini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa131
dotnet test --filter Vazifa131
```
