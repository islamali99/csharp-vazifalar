# Vazifa 16. bool: rost yoki yolg'on

**Video:** 3.6

Dasturingiz ekranga aynan shu 3 qatorni chiqarsin:

```
Talaba: True
Ishlaydi: False
Haydovchi: False
```

Shartlar:

1. `talaba` nomli `bool` o'zgaruvchi yarating, qiymati `true`.
2. `ishlaydi` nomli `bool` o'zgaruvchi yarating, qiymati `false`.
3. Faylning oxirida `Odam` class'ini yozing, ichida bitta maydon: `public bool Haydovchi;`. Unga **qiymat bermang**.
4. `new Odam()` bilan obyekt yarating.
5. Uchala qiymatni interpolation bilan chiqaring. `Haydovchi` qatoridagi `False` maydonning default qiymatidan kelsin.

**Test nimani tekshiradi:** natijani harfma-harf; `Odam` class'ida `bool Haydovchi` maydoni borligini; kodda `bool talaba = true` va `bool ishlaydi = false` borligini; `Haydovchi` ga qiymat berilmaganini; `True`/`False` matn ichida qo'lda yozilmaganini.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa16
dotnet test --filter Vazifa16
```
