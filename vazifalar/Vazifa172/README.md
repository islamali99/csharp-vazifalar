# Vazifa 172. So'rov yo'lidagi postlar

**Video:** 18.24

`HttpClient` va internet orasiga ikkita post qo'yasiz: biri kalit qo'yadi, ikkinchisi server charchaganda qayta urinadi. Internet kerak emas, serverni o'zingiz soxta qilasiz.

Birinchi qator: kalit. Ikkinchisi: jami necha marta urinish mumkin. Uchinchisi: soxta server navbat bilan qaytaradigan status kodlar.

Kiritilsa:

```
sinov
3
503 503 200
```

Natija:

```
kalit=sinov -> 503
kalit=sinov -> 503
kalit=sinov -> 200
Javob: 200
```

Shartlar:

1. `SoxtaServer.cs`: `public class SoxtaServer(IEnumerable<int> kodlar) : HttpMessageHandler`. Har so'rovda `kalit=... -> kod` ni yozadi va o'sha kod bilan javob beradi. Kodlar tugasa, oxirgisi takrorlanadi.
2. `KalitQoyuvchi.cs`: `public class KalitQoyuvchi(string kalit) : DelegatingHandler`. Har so'rovga `X-Kalit` sarlavhasini qo'yadi. So'rovda u allaqachon bo'lsa, tegmaydi.
3. `QaytaUrinuvchi.cs`: `public class QaytaUrinuvchi(int urinish) : DelegatingHandler`. Javob 500 va undan katta bo'lsa, qayta yuboradi, jami `urinish` martagacha. Oxirgi javobni qaytaradi. 404 yoki 401 da qayta urinmaydi: ular o'zidan tuzalib qolmaydi.
4. `Program.cs`: `HttpClient` shu zanjir bilan yasaladi, `http://soxta/` ga bitta GET yuboradi.

Haqiqiy dasturda har urinish orasida kutiladi. Bu yerda kutmang.

**Test nimani tekshiradi:** natijani 4 xil kiritishda; ikkala postni alohida, o'z soxta serveri bilan.

## Tekshirish

```bash
dotnet run --project vazifalar/Vazifa172
dotnet test --filter Vazifa172
```
