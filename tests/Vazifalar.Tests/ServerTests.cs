using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vazifalar.Tests;

/// <summary>Gives every test its own temporary folder and stops the servers it started.</summary>
public abstract class ServerTest
{
    private readonly List<ServerRunner> servers = [];

    private protected string Papka { get; } = ServerRunner.NewFolder();

    [TestCleanup]
    public void Yop()
    {
        servers.ForEach(s => s.Dispose());
        ServerRunner.DeleteFolder(Papka);
    }

    private protected async Task<ServerRunner> Yoq(string project, params (string Nom, string? Qiymat)[] settings)
    {
        var server = await ServerRunner.Start(project, Papka, settings);
        servers.Add(server);
        return server;
    }

    private protected static void Kod(HttpStatusCode kutilgan, Javob javob, string nima)
        => Assert.AreEqual((int)kutilgan, (int)javob.Kod, $"{nima}: status kod boshqa. Javob: `{javob.Tana}`");

    private protected static void Matn(string kutilgan, Javob javob, string nima)
    {
        Kod(HttpStatusCode.OK, javob, nima);
        Assert.AreEqual(kutilgan, javob.Matn, nima);
    }

    /// <summary>Compares JSON by value: spaces and the order of fields do not matter.</summary>
    private protected static void Json(string kutilgan, Javob javob, string nima)
        => Assert.IsTrue(
            JsonElement.DeepEquals(JsonSerializer.Deserialize<JsonElement>(kutilgan), javob.Json),
            $"{nima}\nKutilgan natija: {kutilgan}\nSizning natijangiz: {javob.Tana}");

    private protected static void Manzil(string kutilgan, Javob javob)
        => Assert.IsTrue(
            javob.Xabar.Headers.Location?.OriginalString.EndsWith(kutilgan, StringComparison.OrdinalIgnoreCase) ?? false,
            $"`Location` `{kutilgan}` bo'lsin, sizda `{javob.Xabar.Headers.Location}`.");
}

[TestClass]
public sealed class Vazifa144Tests : ServerTest
{
    [TestMethod]
    public async Task Javoblar()
    {
        var server = await Yoq("Vazifa144");
        foreach(var (yol, javob) in new[]
        {
            ("/", "Kalkulyator"), ("/qoshish/2/3", "5"), ("/qoshish/-10/4", "-6"), ("/kopaytirish/4/-3", "-12"),
            ("/juftmi/8", "juft"), ("/juftmi/7", "toq"), ("/juftmi/0", "juft"), ("/juftmi/-3", "toq"), ("/juftmi/-4", "juft"),
        })
        {
            Matn(javob, await server.Get(yol), $"GET {yol}");
        }
    }

    [TestMethod]
    public async Task SonEmas()
    {
        var server = await Yoq("Vazifa144");
        foreach(var yol in new[] { "/juftmi/olma", "/qoshish/2/uch", "/kopaytirish/2.5/2" })
        {
            Kod(HttpStatusCode.NotFound, await server.Get(yol), $"GET {yol}");
        }
    }
}

[TestClass]
public sealed class Vazifa145Tests : ServerTest
{
    [TestMethod]
    public async Task Cheklar()
    {
        var server = await Yoq("Vazifa145");
        Matn("0", await server.Get("/jami"), "Hali chek yo'q");
        Matn("olma: 3 x 12000 = 36000", await server.Post("/chek", """{ "nom": "olma", "narx": 12000, "soni": 3 }"""), "POST /chek");
        Matn("non: 2 x 4000 = 8000", await server.Post("/chek", """{ "nom": "non", "narx": 4000, "soni": 2 }"""), "POST /chek");
        Matn("44000", await server.Get("/jami"), "GET /jami");
    }

    [TestMethod]
    public async Task KopKassa()
    {
        var server = await Yoq("Vazifa145");
        await Task.WhenAll(Enumerable.Range(0, 300).Select(_ => server.Post("/chek", """{ "nom": "suv", "narx": 1000, "soni": 2 }""")));
        Matn("600000", await server.Get("/jami"), "300 ta chek birdan keldi");
    }
}

[TestClass]
public sealed class Vazifa146Tests : ServerTest
{
    [TestMethod]
    public async Task QoshishVaOqish()
    {
        var server = await Yoq("Vazifa146");
        Json("[]", await server.Get("/kitoblar"), "Bo'sh javon");

        var birinchi = await server.Post("/kitoblar", """{ "nomi": "Sariq devni minib", "sahifa": 240 }""");
        Kod(HttpStatusCode.Created, birinchi, "POST /kitoblar");
        Manzil("/kitoblar/1", birinchi);
        Json("""{"id":1,"nomi":"Sariq devni minib","sahifa":240}""", birinchi, "POST /kitoblar");

        await server.Post("/kitoblar", """{ "nomi": "Alifbo", "sahifa": 1 }""");
        Json("""{"id":2,"nomi":"Alifbo","sahifa":1}""", await server.Get("/kitoblar/2"), "GET /kitoblar/2");
        Json("""[{"id":1,"nomi":"Sariq devni minib","sahifa":240},{"id":2,"nomi":"Alifbo","sahifa":1}]""",
            await server.Get("/kitoblar"), "GET /kitoblar");
        Kod(HttpStatusCode.NotFound, await server.Get("/kitoblar/3"), "GET /kitoblar/3");
    }

    [TestMethod]
    public async Task RadEtish()
    {
        var server = await Yoq("Vazifa146");
        foreach(var (tana, sabab) in new[]
        {
            ("""{ "nomi": "", "sahifa": 10 }""", "Nomi kerak"),
            ("""{ "nomi": "   ", "sahifa": 10 }""", "Nomi kerak"),
            ("""{ "sahifa": 10 }""", "Nomi kerak"),
            ("""{ "nomi": "Alifbo", "sahifa": 0 }""", "Sahifa 1 dan kam bo'lmasin"),
            ("""{ "nomi": "Alifbo", "sahifa": -5 }""", "Sahifa 1 dan kam bo'lmasin"),
        })
        {
            var javob = await server.Post("/kitoblar", tana);
            Kod(HttpStatusCode.BadRequest, javob, tana);
            Assert.AreEqual(sabab, javob.Matn, tana);
        }

        var yaxshi = await server.Post("/kitoblar", """{ "nomi": "Alifbo", "sahifa": 90 }""");
        Json("""{"id":1,"nomi":"Alifbo","sahifa":90}""", yaxshi, "Rad etilgan kitob raqam olmasin.");
    }
}

[TestClass]
public sealed class Vazifa147Tests : ServerTest
{
    private static string Tolov(string id, string ism, int summa)
        => $$"""{ "eventId": "{{id}}", "vaqt": "2026-12-27", "data": { "ism": "{{ism}}", "summa": {{summa}} } }""";

    [TestMethod]
    public async Task Balans()
    {
        var server = await Yoq("Vazifa147");
        Matn("0", await server.Get("/balans/Ali"), "To'lov yo'q");
        foreach(var tolov in new[] { Tolov("t-1", "Ali", 50000), Tolov("t-2", "Vali", 7000), Tolov("t-1", "Ali", 50000), Tolov("t-3", "Ali", 50000) })
        {
            Kod(HttpStatusCode.OK, await server.Post("/webhook", tolov), tolov);
        }

        Matn("100000", await server.Get("/balans/Ali"), "t-1 ikki marta keldi, t-3 esa yangi to'lov");
        Matn("7000", await server.Get("/balans/Vali"), "GET /balans/Vali");
    }

    [TestMethod]
    public async Task BirPaytda()
    {
        var server = await Yoq("Vazifa147");
        var bir_xil = Enumerable.Repeat(Tolov("t-1", "Ali", 1000), 40);
        var har_xil = Enumerable.Range(100, 100).Select(n => Tolov($"t-{n}", "Vali", 10));
        var javoblar = await Task.WhenAll(bir_xil.Concat(har_xil).Select(t => server.Post("/webhook", t)));
        Assert.IsTrue(javoblar.All(j => j.Kod == HttpStatusCode.OK), "Har bir xabarga `200` qaytsin.");
        Matn("1000", await server.Get("/balans/Ali"), "40 ta bir xil xabar birdan keldi");
        Matn("1000", await server.Get("/balans/Vali"), "100 ta har xil xabar birdan keldi");
    }
}

[TestClass]
public sealed class Vazifa148Tests
{
    [TestMethod]
    [DataRow("""[{"label":"Ism","value":"Ali"},{"label":"Soat","value":2.5},{"label":"Mavzular","value":["Massiv","Sikl"]},{"label":"Vazifa","value":true},{"label":"Izoh","value":null}]""",
        "Ism: Ali|Soat: 2.5|Mavzular: Massiv, Sikl|Vazifa: ha|Izoh: javob yo'q", DisplayName = "README misoli")]
    [DataRow("""[{"label":"Keldi","value":false},{"label":"Baholar","value":[5,4.5]},{"label":"Kun","value":-3}]""",
        "Keldi: yo'q|Baholar: 5, 4.5|Kun: -3", DisplayName = "Ro'yxat ichida sonlar")]
    [DataRow("""[{"label":"Ism","value":"Ali"}""", "JSON buzuq", DisplayName = "Yopilmagan qavs")]
    [DataRow("salom", "JSON buzuq", DisplayName = "JSON emas")]
    public void Javoblar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa148", kirish));

    [TestMethod]
    public void Converter()
    {
        TaskRunner.Run("Vazifa148", "[]");
        var tur = TaskRunner.Type("Vazifa148", "QiymatConverter", "class");
        Assert.IsTrue(typeof(JsonConverter<string>).IsAssignableFrom(tur), "`QiymatConverter` `JsonConverter<string>` dan meros olsin.");
    }
}

[TestClass]
public sealed class Vazifa149Tests : ServerTest
{
    [TestMethod]
    public async Task KalitsizToxtaydi()
    {
        var ekran = await ServerRunner.StartAndFail("Vazifa149", Papka, ("Ob__Kalit", null));
        StringAssert.Contains(ekran, "InvalidOperationException", "Kalit bo'lmasa, `InvalidOperationException` tashlang.");
        StringAssert.Contains(ekran, "Ob:Kalit topilmadi", "Xato matnida `Ob:Kalit topilmadi` bo'lsin.");
    }

    [TestMethod]
    public async Task KalitBilan()
    {
        var kalit = $"k-{Guid.NewGuid():N}";
        var server = await Yoq("Vazifa149", ("Ob__Kalit", kalit));
        Matn("Kalit bor", await server.Get("/holat"), "GET /holat");

        var togri = await server.Post("/tekshir", $$"""{ "kalit": "{{kalit}}" }""");
        Kod(HttpStatusCode.OK, togri, "To'g'ri kalit");
        Kod(HttpStatusCode.Unauthorized, await server.Post("/tekshir", """{ "kalit": "boshqa" }"""), "Noto'g'ri kalit");
        Kod(HttpStatusCode.Unauthorized, await server.Post("/tekshir", """{ "kalit": "" }"""), "Bo'sh kalit");
        Kod(HttpStatusCode.Unauthorized, await server.Post("/tekshir", "{}"), "Kalit yuborilmadi");

        Assert.DoesNotContain(kalit, togri.Tana, "Kalit javobda ko'rinmasin.");
        Assert.DoesNotContain(kalit, server.Ekran, "Kalit terminalda ko'rinmasin.");
    }
}

[TestClass]
public sealed class Vazifa150Tests
{
    [TestMethod]
    [DataRow("Ali|5|if(a < b) ni tushundi", "<b>Ali</b>: 5|<i>if(a &lt; b) ni tushundi</i>", DisplayName = "README misoli")]
    [DataRow("A&B <guruh>|4|zo'r", "<b>A&amp;B &lt;guruh&gt;</b>: 4|<i>zo&#39;r</i>", DisplayName = "Ismda maxsus belgi")]
    [DataRow("Vali|3|", "<b>Vali</b>: 3", DisplayName = "Izoh bo'sh")]
    [DataRow("Vali|3|   ", "<b>Vali</b>: 3", DisplayName = "Izohda faqat probel")]
    public void Suhbat(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa150", kirish.Split('|')));

    [TestMethod]
    public void Yasa()
    {
        TaskRunner.Run("Vazifa150", "Ali", "5", "");
        var metod = TaskRunner.Type("Vazifa150", "XabarMatni", "static class").GetMethod("Yasa", [typeof(string), typeof(int), typeof(string)]);
        Assert.IsNotNull(metod, "`public static string Yasa(string ism, int baho, string? izoh)` topilmadi.");
        string Yasa(string? izoh) => (string)metod.Invoke(null, ["Ali", 5, izoh])!;

        Assert.AreEqual("<b>Ali</b>: 5", Yasa(null), "Izoh `null`.");
        Assert.AreEqual($"<b>Ali</b>: 5\n<i>{new string('a', 100)}</i>", Yasa(new string('a', 100)), "Roppa-rosa 100 belgi kesilmaydi.");
        Assert.AreEqual($"<b>Ali</b>: 5\n<i>{new string('a', 100)}...</i>", Yasa(new string('a', 101)), "101 belgi kesiladi.");
        Assert.AreEqual(
            $"<b>Ali</b>: 5\n<i>{string.Concat(Enumerable.Repeat("&lt;", 100))}...</i>",
            Yasa(new string('<', 150)),
            "Avval kesing, keyin `HtmlEncode`: aks holda `&lt;` o'rtasidan bo'linadi.");
    }
}

[TestClass]
public sealed class Vazifa151Tests : ServerTest
{
    [TestMethod]
    public async Task Production()
    {
        var server = await Yoq("Vazifa151");
        Matn("Baraka", await server.Get("/nomi"), "GET /nomi");
        Matn("18000", await server.Get("/narx/20000"), "Production: chegirma 10");
        Kodda();
    }

    [TestMethod]
    public async Task Development()
    {
        var server = await Yoq("Vazifa151", ("ASPNETCORE_ENVIRONMENT", "Development"));
        Matn("Baraka", await server.Get("/nomi"), "Development: nomi `appsettings.json` dan");
        Matn("10000", await server.Get("/narx/20000"), "Development: chegirma 50");
    }

    [TestMethod]
    public async Task MuhitOzgaruvchisi()
    {
        var server = await Yoq("Vazifa151", ("Dokon__Chegirma", "25"), ("Dokon__Nomi", "Navbahor"));
        Matn("Navbahor", await server.Get("/nomi"), "Dokon__Nomi=Navbahor");
        Matn("15000", await server.Get("/narx/20000"), "Dokon__Chegirma=25");
    }

    private static void Kodda()
    {
        var kod = TaskRunner.Source("Vazifa151");
        Assert.DoesNotContain("Baraka", kod, "Do'kon nomi kodda turmasin.");
        Assert.DoesNotMatchRegex(@"\b(10|50)\b", kod, "Chegirma kodda turmasin.");
    }
}

[TestClass]
public sealed class Vazifa152Tests : ServerTest
{
    [TestMethod]
    public async Task Sonlar()
    {
        var server = await Yoq("Vazifa152");
        for(var i = 1; i <= 3; i++)
        {
            var javob = (await server.Get("/son")).Json;
            Assert.AreEqual(i, javob.GetProperty("nechanchi").GetInt32(), "`nechanchi` har so'rovda bittaga oshsin.");
        }

        var javoblar = await Task.WhenAll(Enumerable.Range(0, 200).Select(_ => server.Get("/son")));
        var sanoqlar = javoblar.Select(j => j.Json.GetProperty("nechanchi").GetInt32()).Order().ToArray();
        CollectionAssert.AreEqual(Enumerable.Range(4, 200).ToArray(), sanoqlar, "200 ta so'rov birdan keldi: sanoq adashdi.");

        var sonlar = javoblar.Select(j => j.Json.GetProperty("son").GetInt32()).ToArray();
        Assert.IsTrue(sonlar.All(s => s is >= 1 and <= 100), "`son` 1 dan 100 gacha bo'lsin.");
        Assert.IsGreaterThan(1, sonlar.Distinct().Count(), "`son` tasodifiy bo'lsin.");
    }

    [TestMethod]
    public async Task DiOrqali()
    {
        await Yoq("Vazifa152");
        var interfeys = TaskRunner.Type("Vazifa152", "ITasodif", "interface");
        Assert.IsTrue(interfeys.IsInterface, "`ITasodif` `interface` bo'lsin.");
        Assert.IsTrue(interfeys.IsAssignableFrom(TaskRunner.Type("Vazifa152", "Tasodif", "class")), "`Tasodif` `ITasodif` ni bajarsin.");
        Assert.IsNotNull(TaskRunner.Type("Vazifa152", "Hisoblagich", "class").GetMethod("Oshir", []), "`public int Oshir()` topilmadi.");

        var kod = TaskRunner.Source("Vazifa152");
        TaskRunner.Has(kod, @"\bAdd\w+\s*<\s*ITasodif\s*,\s*Tasodif\s*>", "`ITasodif` ni `builder.Services` ga qo'shing.");
        TaskRunner.Has(kod, @"\bAdd\w+\s*<\s*Hisoblagich\s*>", "`Hisoblagich` ni `builder.Services` ga qo'shing.");
        Assert.DoesNotMatchRegex(@"\bnew\s+(Tasodif|Hisoblagich)\b", kod, "`new` yozmang, DI o'zi yaratadi.");
    }
}

[TestClass]
public sealed class Vazifa153Tests : ServerTest
{
    [TestMethod]
    public async Task Ishlar()
    {
        var server = await Yoq("Vazifa153");
        Json("[]", await server.Get("/ishlar"), "Hali ish yo'q");
        Json("""{"jami":0,"bajarilgan":0}""", await server.Get("/hisobot"), "Hali ish yo'q");

        var birinchi = await server.Post("/ishlar", """{ "matn": "Non olish" }""");
        Kod(HttpStatusCode.Created, birinchi, "POST /ishlar");
        Manzil("/ishlar/1", birinchi);
        Json("""{"id":1,"matn":"Non olish","bajarildi":false}""", birinchi, "POST /ishlar");
        foreach(var tana in new[] { """{ "matn": "" }""", """{ "matn": "  " }""", "{}" })
        {
            var javob = await server.Post("/ishlar", tana);
            Kod(HttpStatusCode.BadRequest, javob, tana);
            Assert.AreEqual("Matn kerak", javob.Matn, tana);
        }

        await server.Post("/ishlar", """{ "matn": "Kitob o'qish" }""");
        await server.Post("/ishlar", """{ "matn": "Yugurish" }""");
        Kod(HttpStatusCode.OK, await server.Post("/ishlar/2/bajar"), "POST /ishlar/2/bajar");
        Kod(HttpStatusCode.NotFound, await server.Post("/ishlar/99/bajar"), "POST /ishlar/99/bajar");
        Json("""[{"id":1,"matn":"Non olish","bajarildi":false},{"id":3,"matn":"Yugurish","bajarildi":false}]""",
            await server.Get("/ishlar"), "Bajarilgan ish ro'yxatda turmasin.");
        Json("""{"jami":3,"bajarilgan":1}""", await server.Get("/hisobot"), "GET /hisobot");
    }

    [TestMethod]
    public async Task OchibYonsaHamQoladi()
    {
        using(var server = await ServerRunner.Start("Vazifa153", Papka))
        {
            await server.Post("/ishlar", """{ "matn": "Non olish" }""");
            await server.Post("/ishlar", """{ "matn": "Yugurish" }""");
            await server.Post("/ishlar/1/bajar");
        }

        Assert.IsTrue(File.Exists(Path.Combine(Papka, "ishlar.db")), "Baza fayli `ishlar.db` bo'lsin.");
        var qayta = await Yoq("Vazifa153");
        Json("""{"jami":2,"bajarilgan":1}""", await qayta.Get("/hisobot"), "Server o'chib yondi: ishlar yo'qoldi.");
        Json("""[{"id":2,"matn":"Yugurish","bajarildi":false}]""", await qayta.Get("/ishlar"), "Server o'chib yondi.");
    }
}

[TestClass]
public sealed class Vazifa154Tests : ServerTest
{
    [TestMethod]
    [DataRow(null, "http://localhost:5200", DisplayName = "Sozlama yo'q: 5200")]
    [DataRow("http://localhost:7300", "http://localhost:7300", DisplayName = "Sayt=http://localhost:7300")]
    public async Task Ruxsat(string? sozlama, string sayt)
    {
        var server = await Yoq("Vazifa154", ("Sayt", sozlama));
        Matn("Salom, sayt!", await server.Get("/salom"), "GET /salom");
        Matn("Qabul qilindi: Yaxshi", await server.Post("/xabar", """{ "matn": "Yaxshi" }"""), "POST /xabar");

        Assert.AreEqual(sayt, Ruxsat(await Brauzer(server, HttpMethod.Get, "/salom", sayt)), "Ruxsat berilgan sayt, GET");
        var oldindan = await Brauzer(server, HttpMethod.Options, "/xabar", sayt);
        Assert.AreEqual(sayt, Ruxsat(oldindan), "Ruxsat berilgan sayt, POST dan oldingi OPTIONS");
        StringAssert.Contains(Sarlavha(oldindan, "Access-Control-Allow-Headers").ToLowerInvariant(), "content-type",
            "JSON yuborish uchun `AllowAnyHeader()` kerak.");

        foreach(var begona in new[] { "http://yomon-sayt.uz", "http://localhost:5201" })
        {
            Assert.AreEqual("", Ruxsat(await Brauzer(server, HttpMethod.Get, "/salom", begona)), $"{begona} ga ruxsat yo'q.");
            Assert.AreEqual("", Ruxsat(await Brauzer(server, HttpMethod.Options, "/xabar", begona)), $"{begona} ga ruxsat yo'q.");
        }
    }

    /// <summary>The request a browser sends for a page opened from another site.</summary>
    private static Task<Javob> Brauzer(ServerRunner server, HttpMethod metod, string yol, string sayt)
    {
        HttpRequestMessage sorov = new(metod, yol);
        sorov.Headers.Add("Origin", sayt);
        if(metod == HttpMethod.Options)
        {
            sorov.Headers.Add("Access-Control-Request-Method", "POST");
            sorov.Headers.Add("Access-Control-Request-Headers", "content-type");
        }

        return server.Send(sorov);
    }

    private static string Ruxsat(Javob javob) => Sarlavha(javob, "Access-Control-Allow-Origin");

    private static string Sarlavha(Javob javob, string nom)
        => javob.Xabar.Headers.TryGetValues(nom, out var qiymatlar) ? string.Join(",", qiymatlar) : "";
}

[TestClass]
public sealed class Vazifa171Tests : ServerTest
{
    [TestMethod]
    public async Task QisqartirVaOch()
    {
        var server = await Yoq("Vazifa171");
        var yangi = await Yangi(server, "https://github.com/dotnet?tab=repositories", HttpStatusCode.Created);
        var kod = yangi.GetProperty("kod").GetString()!;
        Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(kod, "^[A-Za-z0-9_-]{6,}$"), $"Kod boshqacha: `{kod}`");
        Assert.AreEqual(0, yangi.GetProperty("ochilgan").GetInt32());
        var bor = await Yangi(server, "https://github.com/dotnet?tab=repositories", HttpStatusCode.OK);
        Assert.AreEqual(kod, bor.GetProperty("kod").GetString(), "Bitta havolaga bitta kod.");

        var ochish = await server.Get($"/{kod}");
        Assert.AreEqual(HttpStatusCode.Redirect, ochish.Kod, $"GET /{kod}");
        Assert.AreEqual("https://github.com/dotnet?tab=repositories", ochish.Xabar.Headers.Location?.OriginalString);
        Assert.AreEqual(HttpStatusCode.NotFound, (await server.Get("/yoqyoqyoq")).Kod, "Yo'q kod");
    }

    [TestMethod]
    [DataRow("javascript:alert(1)")]
    [DataRow("file:///etc/passwd")]
    [DataRow("github.com")]
    [DataRow("")]
    public async Task YomonManzil(string asl)
    {
        var server = await Yoq("Vazifa171");
        var javob = await server.Post("/havolalar", JsonSerializer.Serialize(new { asl }));
        Assert.AreEqual(HttpStatusCode.BadRequest, javob.Kod, $"`{asl}` qabul qilinmasin.");
    }

    [TestMethod]
    public async Task Royxat()
    {
        var server = await Yoq("Vazifa171");
        List<string> kodlar = [];
        for(var i = 0; i < 3; i++) kodlar.Add((await Yangi(server, $"https://sayt.uz/{i}", HttpStatusCode.Created)).GetProperty("kod").GetString()!);
        await server.Get($"/{kodlar[2]}");
        await server.Get($"/{kodlar[2]}");
        await server.Get($"/{kodlar[1]}");

        Assert.AreEqual($"3: {kodlar[2]} 2, {kodlar[1]} 1, {kodlar[0]} 0", await Sahifa(server, "/havolalar"));
        Assert.AreEqual($"3: {kodlar[0]} 0", await Sahifa(server, "/havolalar?sahifa=2&olcham=2"));
        Assert.AreEqual("3: ", await Sahifa(server, "/havolalar?sahifa=9"));
        foreach(var xato in new[] { "?sahifa=0", "?olcham=0" })
        {
            Assert.AreEqual(HttpStatusCode.BadRequest, (await server.Get("/havolalar" + xato)).Kod, xato);
        }
    }

    [TestMethod]
    public async Task BirVaqtda()
    {
        var server = await Yoq("Vazifa171");
        var kod = (await Yangi(server, "https://sayt.uz", HttpStatusCode.Created)).GetProperty("kod").GetString();
        await Task.WhenAll(Enumerable.Range(0, 6000).Select(i => i % 10 != 0
            ? server.Get($"/{kod}")
            : server.Post("/havolalar", $$"""{ "asl": "https://sayt.uz/{{i}}" }""")));
        Assert.AreEqual($"601: {kod} 5400", await Sahifa(server, "/havolalar?olcham=1"), "601 ta havola, birinchisi 5400 marta ochilgan.");
    }

    private static async Task<JsonElement> Yangi(ServerRunner server, string asl, HttpStatusCode kutilgan)
    {
        var javob = await server.Post("/havolalar", JsonSerializer.Serialize(new { asl }));
        Assert.AreEqual(kutilgan, javob.Kod, $"POST /havolalar: {asl}\n{javob.Tana}");
        Assert.AreEqual(asl, javob.Json.GetProperty("asl").GetString());
        return javob.Json;
    }

    private static async Task<string> Sahifa(ServerRunner server, string yol)
    {
        var javob = await server.Get(yol);
        Assert.AreEqual(HttpStatusCode.OK, javob.Kod, $"GET {yol}");
        var qatorlar = javob.Json.GetProperty("havolalar").EnumerateArray().Select(h => $"{h.GetProperty("kod").GetString()} {h.GetProperty("ochilgan").GetInt32()}");
        return $"{javob.Json.GetProperty("jami").GetInt32()}: {string.Join(", ", qatorlar)}";
    }
}
