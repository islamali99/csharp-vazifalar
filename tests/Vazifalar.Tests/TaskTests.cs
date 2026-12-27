using System.Buffers.Text;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Vazifalar.Tests;

[TestClass]
public sealed class Vazifa01Tests
{
    [TestMethod]
    public void Kamida_uch_qator()
    {
        var lines = TaskRunner.Run("Vazifa01");
        var filled = lines.Count(l => l.Trim().Length > 0);
        Assert.IsGreaterThanOrEqualTo(3, filled, $"Kamida 3 qator kerak, sizda {filled} ta.");
    }
}

[TestClass]
public sealed class Vazifa02Tests
{
    [TestMethod]
    public void Yosh_hisoblanadi()
    {
        var lines = TaskRunner.Run("Vazifa02");
        var code = TaskRunner.Source("Vazifa02");
        StringAssert.Contains(code, "tugilganYil", "tugilganYil o'zgaruvchisi topilmadi.");
        StringAssert.Contains(code, "joriyYil", "joriyYil o'zgaruvchisi topilmadi.");
        TaskRunner.NotHardcoded(code, "16", "Yoshni joriyYil - tugilganYil bilan hisoblang.");
        TaskRunner.Lines(["16"], lines);
    }
}

[TestClass]
public sealed class Vazifa03Tests
{
    [TestMethod]
    public void Nomlar_va_natija()
    {
        var lines = TaskRunner.Run("Vazifa03");
        var code = TaskRunner.Source("Vazifa03");
        foreach(var name in new[] { "yosh", "sinf", "vazn", "tugilganYil", "maktabRaqami" })
        {
            Assert.IsTrue(Regex.IsMatch(code, $@"\bint\s+{name}\b"),
                $"`int {name}` topilmadi. Nom aynan shunday bo'lishi kerak (camelCase).");
        }

        TaskRunner.Lines(["15", "9", "50", "2011", "21"], lines);
    }
}

[TestClass]
public sealed class Vazifa04Tests
{
    [TestMethod]
    public void Bitta_obyekt_ikki_havola()
    {
        var lines = TaskRunner.Run("Vazifa04");
        var code = TaskRunner.Source("Vazifa04");
        var talaba = Type.GetType("Talaba, Vazifa04");
        Assert.IsNotNull(talaba?.GetField("Vazn"), "Talaba class'ida `public int Vazn;` maydoni yo'q.");
        Assert.HasCount(1, Regex.Matches(code, @"new\s+Talaba\s*\("),
            "`new Talaba()` faqat bir marta bo'lishi kerak: ikkinchi talaba `= birinchi` bilan olinadi.");
        TaskRunner.Lines(["55"], lines);
    }
}

[TestClass]
public sealed class Vazifa05Tests
{
    [TestMethod]
    public void Uzunlik_va_harflar()
    {
        var lines = TaskRunner.Run("Vazifa05");
        var code = TaskRunner.Source("Vazifa05");
        StringAssert.Contains(code, ".Length", "Uzunlikni `Length` bilan oling.");
        TaskRunner.NotHardcoded(code, "11", "Uzunlikni `toliqIsm.Length` bilan oling.");
        TaskRunner.Lines(["11", "A", "v"], lines);
    }
}

[TestClass]
public sealed class Vazifa06Tests
{
    [TestMethod]
    public void Asl_va_katta_harfli()
    {
        var lines = TaskRunner.Run("Vazifa06");
        var code = TaskRunner.Source("Vazifa06");
        StringAssert.Contains(code, "ToUpper()", "`ToUpper()` ishlatilmagan.");
        Assert.DoesNotContain("\"ALI\"", code, "\"ALI\" ni qo'lda yozmang, `ToUpper()` bilan oling.");
        TaskRunner.Lines(["ali", "ALI"], lines);
    }
}

[TestClass]
public sealed class Vazifa07Tests
{
    [TestMethod]
    public void Interpolation_gap()
    {
        var lines = TaskRunner.Run("Vazifa07");
        var code = TaskRunner.Source("Vazifa07");
        StringAssert.Contains(code, "$\"", "Interpolation (`$\"...\"`) ishlatilmagan.");
        TaskRunner.NotHardcoded(code, "16", "Yoshni o'zgaruvchilardan hisoblang.");
        TaskRunner.Lines(["Mening ismim Ali Valiyev, men 2010-yilda tug'ilganman, hozir 16 yoshdaman."], lines);
    }
}

[TestClass]
public sealed class Vazifa08Tests
{
    [TestMethod]
    public void Chek_interpolation()
    {
        var lines = TaskRunner.Run("Vazifa08");
        var code = TaskRunner.Source("Vazifa08");
        StringAssert.Contains(code, "$\"", "Interpolation (`$\"...\"`) ishlatilmagan.");
        Receipt.Check(lines, code);
    }
}

[TestClass]
public sealed class Vazifa09Tests
{
    [TestMethod]
    public void Chek_string_format()
    {
        var lines = TaskRunner.Run("Vazifa09");
        var code = TaskRunner.Source("Vazifa09");
        Assert.DoesNotContain("$\"", code, "Bu vazifada interpolation (`$\"`) emas, `string.Format` ishlating.");
        StringAssert.Contains(code, "{0", "Qolipda `{0}` kabi raqamlangan joylar topilmadi.");
        Receipt.Check(lines, code);
    }
}

[TestClass]
public sealed class Vazifa10Tests
{
    [TestMethod]
    public void Escape_va_verbatim()
    {
        var lines = TaskRunner.Run("Vazifa10");
        var code = TaskRunner.Source("Vazifa10");
        StringAssert.Contains(code, "@\"", "Yo'lni verbatim string (`@\"...\"`) bilan yozing.");
        StringAssert.Contains(code, "\\\"", "Qo'shtirnoqni escape (`\\\"`) bilan yozing.");
        StringAssert.Contains(code, "\\n", "3- va 4-qator orasida `\\n` ishlating.");
        StringAssert.Contains(code, "\\t", "So'zlar orasida `\\t` ishlating.");
        TaskRunner.Lines(
            [@"Papka: C:\Darslar\Vazifa10", "Ustoz: \"Kodni o'qing!\" dedi.", "Ism\tYosh", "Ali\t16"],
            lines);
    }
}

[TestClass]
public sealed class Vazifa11Tests
{
    [TestMethod]
    public void Qidirish_metodlari()
    {
        var lines = TaskRunner.Run("Vazifa11");
        var code = TaskRunner.Source("Vazifa11");
        StringAssert.Contains(code, "\"Rasm.Oila.Yoz.JPG\"", "Kodni `string fayl = \"Rasm.Oila.Yoz.JPG\";` bilan boshlang.");
        foreach(var method in new[] { "Contains", "StartsWith", "EndsWith", "IndexOf", "LastIndexOf", "OrdinalIgnoreCase" })
        {
            StringAssert.Contains(code, method, $"Kodda `{method}` topilmadi.");
        }

        Assert.IsFalse(Regex.IsMatch(code, @"\b(True|False)\b"),
            "Kodda True yoki False qo'lda yozilgan. Javobni metodlar qaytarsin.");
        TaskRunner.NotHardcoded(code, "4", "Indeksni IndexOf topsin.");
        TaskRunner.NotHardcoded(code, "13", "Indeksni LastIndexOf topsin.");
        TaskRunner.Lines(
            [
                "oila bormi: True",
                "Rasm bilan boshlanadimi: True",
                ".jpg bilan tugaydimi: False",
                ".jpg bilan tugaydimi (katta-kichik farqsiz): True",
                "Birinchi nuqta: 4",
                "Oxirgi nuqta: 13",
                "Qish qayerda: -1",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa12Tests
{
    [TestMethod]
    public void Kesish_va_ozgartirish()
    {
        var lines = TaskRunner.Run("Vazifa12");
        var code = TaskRunner.Source("Vazifa12");
        foreach(var literal in new[] { "\"   aLiJoN   \"", "\"+998 90 123 45 67\"", "\"hisobot.dekabr.pdf\"" })
        {
            StringAssert.Contains(code, literal, $"Kodda {literal} topilmadi. README'dagi 3 qator bilan boshlang.");
        }

        foreach(var method in new[] { "Trim", "ToUpper", "ToLower", "Replace", "Substring", "Remove", "LastIndexOf" })
        {
            StringAssert.Contains(code, method, $"Kodda `{method}` topilmadi.");
        }

        foreach(var text in new[] { "ALIJON", "alijon", "998901234567" })
        {
            Assert.IsFalse(code.Contains(text, StringComparison.Ordinal),
                $"Kodda {text} qo'lda yozilgan. Natijani metodlar qaytarsin.");
        }

        Assert.IsFalse(Regex.IsMatch(code, @"(?<!\.)pdf"),
            "Kodda pdf qo'lda yozilgan. Kengaytmani Substring kesib olsin.");
        Assert.IsFalse(Regex.IsMatch(code, @"hisobot\.dekabr(?!\.pdf)"),
            "Kodda hisobot.dekabr qo'lda yozilgan. Nomni Remove qaytarsin.");
        Assert.AreEqual(1, Regex.Matches(code, @"(?<!\d)90(?!\d)").Count,
            "Kodda 90 qo'lda yozilgan. Operator kodini Substring kesib olsin.");
        TaskRunner.NotHardcoded(code, "14", "Nuqtani LastIndexOf topsin.");
        TaskRunner.NotHardcoded(code, "15", "Nuqtani LastIndexOf topsin, keyin unga 1 qo'shing.");
        TaskRunner.Lines(
            [
                "Ism: [aLiJoN]",
                "Katta harfda: ALIJON",
                "Kichik harfda: alijon",
                "Telefon: +998901234567",
                "Operator kodi: 90",
                "Kengaytma: pdf",
                "Nomi: hisobot.dekabr",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa13Tests
{
    [TestMethod]
    public void Bolish_va_birlashtirish()
    {
        var lines = TaskRunner.Run("Vazifa13");
        var code = TaskRunner.Source("Vazifa13");
        foreach(var literal in new[] { "\"17.12.2026\"", "\"olma, anor,  nok ,uzum\"", "\"Bugun  havo   juda yaxshi\"" })
        {
            StringAssert.Contains(code, literal, $"Kodda {literal} topilmadi. README'dagi 3 qator bilan boshlang.");
        }

        foreach(var word in new[] { "Split", "Join", "Length", "TrimEntries", "RemoveEmptyEntries" })
        {
            StringAssert.Contains(code, word, $"Kodda `{word}` topilmadi.");
        }

        Assert.IsFalse(code.Contains("2026-12-17", StringComparison.Ordinal),
            "Kodda 2026-12-17 qo'lda yozilgan. Uni string.Join yig'sin.");
        Assert.AreEqual(1, Regex.Matches(code, "uzum").Count,
            "Kodda uzum qo'lda yozilgan. Oxirgi mevani indeks bilan oling.");
        Assert.IsFalse(Regex.IsMatch(code, @"olma\s*\|"),
            "Ro'yxat qo'lda yozilgan. Uni string.Join yig'sin.");
        TaskRunner.NotHardcoded(code, "17", "Kunni Split bilan oling.");
        TaskRunner.NotHardcoded(code, "2026", "Yilni Split bilan oling.");
        TaskRunner.NotHardcoded(code, "4", "Sonini Length bersin.");
        TaskRunner.Lines(
            [
                "Kun: 17",
                "Yil: 2026",
                "Yangi format: 2026-12-17",
                "Mevalar soni: 4",
                "Oxirgi meva: uzum",
                "Ro'yxat: olma | anor | nok | uzum",
                "So'zlar soni: 4",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa14Tests
{
    [TestMethod]
    public void Tekislash_va_solishtirish()
    {
        var lines = TaskRunner.Run("Vazifa14");
        var code = TaskRunner.Source("Vazifa14");
        foreach(var literal in new[] { "\"42\"", "\"Olma\"", "\"5000\"", "\"Admin\"", "\"admin\"", "\"Bobur\"", "\"Aziz\"" })
        {
            StringAssert.Contains(code, literal, $"Kodda {literal} topilmadi. README'dagi 7 qator bilan boshlang.");
        }

        foreach(var word in new[] { "PadLeft", "PadRight", "==", "Equals", "OrdinalIgnoreCase", "Compare", "CompareTo" })
        {
            StringAssert.Contains(code, word, $"Kodda `{word}` topilmadi.");
        }

        Assert.IsTrue(Regex.IsMatch(code, @"StringComparison\.Ordinal\b"), "Kodda `StringComparison.Ordinal` topilmadi.");
        Assert.IsFalse(Regex.IsMatch(code, @"\b(True|False)\b"),
            "Kodda True yoki False qo'lda yozilgan. Javobni solishtirish qaytarsin.");
        Assert.IsFalse(code.Contains("00042", StringComparison.Ordinal), "Kodda 00042 qo'lda yozilgan. PadLeft ishlating.");
        Assert.IsFalse(Regex.IsMatch(code, @"Olma\.|""\s+5000"), "Nuqta yoki bo'sh joylar qo'lda yozilgan. PadRight va PadLeft ishlating.");
        TaskRunner.NotHardcoded(code, "1", "Natijani Compare / CompareTo qaytarsin.");
        TaskRunner.NotHardcoded(code, "32", "Natijani Compare qaytarsin.");
        TaskRunner.Lines(
            [
                "Kod: 00042",
                "[Olma......][  5000]",
                "== natijasi: False",
                "Equals (farqsiz): True",
                "Compare: 1",
                "CompareTo: -1",
                "Ordinal: -32",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa15Tests
{
    [TestMethod]
    public void StringBuilder_royxat()
    {
        var lines = TaskRunner.Run("Vazifa15");
        var code = TaskRunner.Source("Vazifa15");
        StringAssert.Contains(code, "\"olma,anor,nok\"", "Kodni `string xarid = \"olma,anor,nok\";` bilan boshlang.");
        foreach(var word in new[] { "new StringBuilder", "Append(", "AppendLine", "Insert", "ToString", "Split", "for", "Length" })
        {
            StringAssert.Contains(code, word, $"Kodda `{word}` topilmadi.");
        }

        Assert.AreEqual(1, Regex.Matches(code, @"Console\.Write").Count,
            "Console.Write faqat bir marta bo'lsin: hamma matnni StringBuilder yig'sin.");
        foreach(var fruit in new[] { "olma", "anor", "nok" })
        {
            Assert.AreEqual(1, Regex.Matches(code, fruit).Count,
                $"Kodda {fruit} qo'lda yozilgan. Mevalarni Split bersin.");
        }

        Assert.IsFalse(Regex.IsMatch(code, @"Jami:\s*3"), "Kodda 3 qo'lda yozilgan. Sonini Length bersin.");
        Assert.IsFalse(Regex.IsMatch(code, @"""\s*[123]\."), "Tartib raqami qo'lda yozilgan. Uni sikl bersin.");
        TaskRunner.Lines(
            [
                ">> Xaridlar ro'yxati",
                "1. olma",
                "2. anor",
                "3. nok",
                "Jami: 3 ta",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa16Tests
{
    [TestMethod]
    public void Bool_va_default()
    {
        var lines = TaskRunner.Run("Vazifa16");
        var code = TaskRunner.Source("Vazifa16");
        var odam = Type.GetType("Odam, Vazifa16");
        Assert.AreEqual(typeof(bool), odam?.GetField("Haydovchi")?.FieldType,
            "Odam class'ida `public bool Haydovchi;` maydoni yo'q.");
        Assert.IsTrue(Regex.IsMatch(code, @"bool\s+talaba\s*=\s*true\s*;"), "Kodda `bool talaba = true;` yo'q.");
        Assert.IsTrue(Regex.IsMatch(code, @"bool\s+ishlaydi\s*=\s*false\s*;"), "Kodda `bool ishlaydi = false;` yo'q.");
        Assert.IsFalse(Regex.IsMatch(code, @"Haydovchi\s*=[^=]"),
            "Haydovchi ga qiymat bermang: False maydonning default qiymatidan kelsin.");
        Assert.IsFalse(Regex.IsMatch(code, @"""[^""]*(True|False)"),
            "True/False ni matn ichida qo'lda yozmang: qiymatni o'zgaruvchidan oling.");
        TaskRunner.Lines(["Talaba: True", "Ishlaydi: False", "Haydovchi: False"], lines);
    }
}

[TestClass]
public sealed class Vazifa17Tests
{
    [TestMethod]
    public void Diapazon_va_literallar()
    {
        var lines = TaskRunner.Run("Vazifa17");
        var code = TaskRunner.Source("Vazifa17");
        foreach(var (tur, net) in new[] { ("byte", "Byte"), ("short", "Int16"), ("long", "Int64") })
        {
            Assert.IsTrue(Regex.IsMatch(code, $@"\b({tur}|{net})\.MinValue\b"), $"Kodda `{tur}.MinValue` yo'q.");
            Assert.IsTrue(Regex.IsMatch(code, $@"\b({tur}|{net})\.MaxValue\b"), $"Kodda `{tur}.MaxValue` yo'q.");
        }

        Assert.IsTrue(Regex.IsMatch(code, @"long\s+aholi\s*=\s*\d{1,3}(_\d{3})+\s*;"),
            "Kodda `long aholi = 8_000_000_000;` yo'q (pastki chiziq bilan).");
        Assert.IsTrue(Regex.IsMatch(code, @"int\s+rang\s*=\s*0[xX][0-9a-fA-F_]+\s*;"),
            "Kodda `int rang = 0x...;` yo'q (o'n oltilik literal).");
        Assert.IsTrue(Regex.IsMatch(code, @"byte\s+bayroqlar\s*=\s*0[bB][01_]+\s*;"),
            "Kodda `byte bayroqlar = 0b...;` yo'q (ikkilik literal).");

        foreach(var son in new[] { "255", "32768", "32767", "9223372036854775808", "9223372036854775807" })
        {
            TaskRunner.NotHardcoded(code, son, "Diapazonni MinValue/MaxValue dan oling.");
        }

        TaskRunner.Lines(
        [
            "byte: 0 .. 255",
            "short: -32768 .. 32767",
            "long: -9223372036854775808 .. 9223372036854775807",
            "Aholi: 8000000000",
            "Rang: 255",
            "Bayroqlar: 10",
        ], lines);
    }
}

[TestClass]
public sealed class Vazifa18Tests
{
    [TestMethod]
    [DataRow("12000", "3", "True", "True", "36000", DisplayName = "To'g'ri sonlar")]
    [DataRow("12000", "uch", "True", "False", "0", DisplayName = "Soni matn")]
    [DataRow("8000000000", "3000000000", "True", "False", "0", DisplayName = "Soni int ga sig'maydi")]
    [DataRow("", "2", "False", "True", "0", DisplayName = "Narx bo'sh")]
    public void Narx_va_soni(string narx, string soni, string narxTogri, string soniTogri, string jami)
    {
        var lines = TaskRunner.Run("Vazifa18", narx, soni);
        var code = TaskRunner.Source("Vazifa18");
        Assert.IsTrue(Regex.IsMatch(code, @"\b(long|Int64)\.TryParse\b"), "Kodda `long.TryParse` topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\b(int|Int32)\.TryParse\b"), "Kodda `int.TryParse` topilmadi.");
        TaskRunner.Lines(
            [
                "Narxni kiriting:",
                "Sonini kiriting:",
                $"Narx to'g'ri: {narxTogri}",
                $"Soni to'g'ri: {soniTogri}",
                $"Jami: {jami}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa19Tests
{
    [TestMethod]
    public void Bolish_va_pul()
    {
        var lines = TaskRunner.Run("Vazifa19");
        var code = TaskRunner.Source("Vazifa19");
        Assert.IsTrue(Regex.IsMatch(code, @"%"), "Kodda `%` topilmadi: ortib qolgan konfetni qoldiq bilan hisoblang.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bdouble\b"), "Kodda `double` topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bdecimal\b"), "Kodda `decimal` topilmadi: pul uchun decimal kerak.");
        foreach(var son in new[] { "12", "4.25", "13501.50", "13501.50M" })
        {
            TaskRunner.NotHardcoded(code, son, "Javobni dastur hisoblasin.");
        }

        TaskRunner.Lines(
        [
            "Har bir bolaga: 12",
            "Ortib qoldi: 4",
            "O'rtacha ball: 4.25",
            "Jami narx: 13501.50",
        ], lines);
    }
}

[TestClass]
public sealed class Vazifa20Tests
{
    [TestMethod]
    public void Cast_va_Convert()
    {
        var lines = TaskRunner.Run("Vazifa20");
        var code = TaskRunner.Source("Vazifa20");
        foreach(var tur in new[] { "int", "byte", "char", "double" })
        {
            Assert.IsTrue(Regex.IsMatch(code, $@"\(\s*{tur}\s*\)"), $"Kodda `({tur})` cast topilmadi.");
        }

        Assert.IsTrue(Regex.IsMatch(code, @"\bConvert\.ToInt32\b"), "Kodda `Convert.ToInt32` topilmadi.");
        foreach(var son in new[] { "1999", "2000", "44", "3.5" })
        {
            TaskRunner.NotHardcoded(code, son, "Javobni dastur hisoblasin.");
        }

        TaskRunner.Lines(
        [
            "Cast: 1999",
            "Convert: 2000",
            "Byte: 44",
            "Belgi: D",
            "O'rtacha: 3.5",
        ], lines);
    }
}

[TestClass]
public sealed class Vazifa21Tests
{
    [TestMethod]
    [DataRow("0", "1", "1", DisplayName = "0!")]
    [DataRow("5", "120", "3", DisplayName = "5!")]
    [DataRow("25", "15511210043330985984000000", "26", DisplayName = "25!")]
    [DataRow("40", "815915283247897734345611269596115894272000000000", "48", DisplayName = "40!")]
    public void Faktorial(string son, string faktorial, string raqamlar)
    {
        var lines = TaskRunner.Run("Vazifa21", son);
        var code = TaskRunner.Source("Vazifa21");
        Assert.IsTrue(Regex.IsMatch(code, @"\bBigInteger\b"), "Kodda `BigInteger` topilmadi.");
        TaskRunner.Lines(
            [
                "Son kiriting:",
                $"Faktorial: {faktorial}",
                $"Raqamlar soni: {raqamlar}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa22Tests
{
    [TestMethod]
    [DataRow("Salom", "5", "5", "83 97 108 111 109", DisplayName = "Lotincha")]
    [DataRow("Салом", "5", "10", "208 161 208 176 208 187 208 190 208 188", DisplayName = "Kirillcha")]
    [DataRow("o‘n", "3", "5", "111 226 128 152 110", DisplayName = "o‘ harfi")]
    public void Belgilar_va_baytlar(string soz, string belgilar, string baytlar, string kodlar)
    {
        var lines = TaskRunner.Run("Vazifa22", soz);
        var code = TaskRunner.Source("Vazifa22");
        Assert.IsTrue(Regex.IsMatch(code, @"\bGetBytes\b"), "Kodda `GetBytes` topilmadi.");
        TaskRunner.Lines(
            [
                "So'z kiriting:",
                $"Belgilar: {belgilar}",
                $"Baytlar: {baytlar}",
                $"Kodlar: {kodlar}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa23Tests
{
    [TestMethod]
    [DataRow("Ali", "7", "12", "49", "12", DisplayName = "Ikkinchisi katta")]
    [DataRow("Vali", "9", "-3", "81", "9", DisplayName = "Birinchisi katta")]
    [DataRow("Guli", "-5", "-5", "25", "-5", DisplayName = "Teng sonlar")]
    public void Uchta_funksiya(string ism, string a, string b, string kvadrat, string katta)
    {
        var lines = TaskRunner.Run("Vazifa23", ism, a, b);
        var code = TaskRunner.Source("Vazifa23");
        Assert.IsTrue(Regex.IsMatch(code, @"\bvoid\s+Salomlash\s*\(\s*string\b"), "Kodda `void Salomlash(string ism)` funksiyasi topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bint\s+Kvadrat\s*\(\s*int\b"), "Kodda `int Kvadrat(int son)` funksiyasi topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bint\s+Katta\s*\(\s*int\b"), "Kodda `int Katta(int a, int b)` funksiyasi topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"=>"), "Kodda `=>` topilmadi: kamida bitta funksiyani qisqa yozing.");
        Assert.IsFalse(Regex.IsMatch(code, @"\bMath\s*\.\s*Max\b"), "`Math.Max` ishlatmang, `Katta` ni o'zingiz yozing.");
        TaskRunner.Lines(
            [
                $"Salom, {ism}!",
                $"Kvadrat: {kvadrat}",
                $"Kattasi: {katta}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa24Tests
{
    [TestMethod]
    [DataRow("17", "5", "3", "2", DisplayName = "Qoldiqli")]
    [DataRow("20", "4", "5", "0", DisplayName = "Qoldiqsiz")]
    [DataRow("3", "10", "0", "3", DisplayName = "Kichik songa katta son")]
    public void Bolish_va_almashtirish(string a, string b, string butun, string qoldiq)
    {
        var lines = TaskRunner.Run("Vazifa24", a, b);
        var code = TaskRunner.Source("Vazifa24");
        Assert.IsTrue(Regex.IsMatch(code, @"\bvoid\s+Bolish\s*\([^)]*\bout\s+int\b[^)]*\bout\s+int\b"), "Kodda ikkita `out int` parametrli `Bolish` funksiyasi topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bvoid\s+Almashtir\s*\(\s*ref\s+int\b[^)]*\bref\s+int\b"), "Kodda ikkita `ref int` parametrli `Almashtir` funksiyasi topilmadi.");
        TaskRunner.Lines(
            [
                $"Butun: {butun}",
                $"Qoldiq: {qoldiq}",
                $"Almashdi: {b} {a}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa25Tests
{
    [TestMethod]
    [DataRow("123", "True", "123", DisplayName = "Musbat")]
    [DataRow("-123", "True", "-123", DisplayName = "Manfiy")]
    [DataRow("0", "True", "0", DisplayName = "Nol")]
    [DataRow("12a", "False", "0", DisplayName = "Harf bor")]
    [DataRow("-", "False", "0", DisplayName = "Faqat minus")]
    [DataRow("--5", "False", "0", DisplayName = "Ikki minus")]
    [DataRow("2147483648", "False", "0", DisplayName = "Juda katta")]
    [DataRow("-2147483648", "True", "-2147483648", DisplayName = "Eng kichik int")]
    [DataRow("-99999999999999999999", "False", "0", DisplayName = "Juda kichik")]
    public void Manfiy_sonlar(string matn, string boldi, string son)
    {
        var lines = TaskRunner.Run("Vazifa25", matn);
        var code = TaskRunner.Source("Vazifa25");
        Assert.IsTrue(Regex.IsMatch(code, @"\bbool\s+TryParse\s*\(\s*string\b[^)]*\bout\s+int\b"), "Kodda `bool TryParse(string matn, out int son)` funksiyasi topilmadi.");
        Assert.IsFalse(Regex.IsMatch(code, @"\.\s*(Try)?Parse\b|\bConvert\s*\."), "Tayyor `Parse`, `TryParse` va `Convert` ishlatmang.");
        TaskRunner.Lines(
            [
                $"Bo'ldi: {boldi}",
                $"Son: {son}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa26Tests
{
    [TestMethod]
    [DataRow("5 4  3 5", "17", "5", "4.25", DisplayName = "Ortiqcha bo'sh joy")]
    [DataRow("5 2 3", "10", "5", "3.33", DisplayName = "Yaxlitlash")]
    [DataRow("4", "4", "4", "4.00", DisplayName = "Bitta baho")]
    public void Baholar(string qator, string jami, string katta, string ortacha)
    {
        var lines = TaskRunner.Run("Vazifa26", qator);
        var code = TaskRunner.Source("Vazifa26");
        Assert.IsTrue(Regex.IsMatch(code, @"\.\s*Select\s*\("), "Kodda `Select` topilmadi.");
        TaskRunner.Lines(
            [
                $"Jami: {jami}",
                $"Eng katta: {katta}",
                $"O'rtacha: {ortacha}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa27Tests
{
    [TestMethod]
    [DataRow("Men dasturchi bo'laman", "bo'laman dasturchi Men", DisplayName = "Uchta so'z")]
    [DataRow("Salom", "Salom", DisplayName = "Bitta so'z")]
    [DataRow("  bir   ikki uch ", "uch ikki bir", DisplayName = "Ortiqcha bo'sh joylar")]
    public void Sozlar_teskari(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa27", kirish);
        TaskRunner.Lines(
            [
                javob,
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa28Tests
{
    [TestMethod]
    [DataRow("Dormitory", "dirty room", "True", DisplayName = "Bo'sh joyli")]
    [DataRow("Listen", "Silent", "True", DisplayName = "Katta harfli")]
    [DataRow("aab", "abb", "False", DisplayName = "Harflar soni har xil")]
    [DataRow("ab", "abc", "False", DisplayName = "Ikkinchisi uzun")]
    [DataRow("abc", "ab", "False", DisplayName = "Birinchisi uzun")]
    public void Anagramma(string a, string b, string javob)
    {
        var lines = TaskRunner.Run("Vazifa28", a, b);
        TaskRunner.Lines(
            [
                javob,
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa29Tests
{
    [TestMethod]
    [DataRow("olma anor olma nok anor", "olma anor nok", DisplayName = "Takrorlar bor")]
    [DataRow("bir ikki uch", "bir ikki uch", DisplayName = "Takror yo'q")]
    [DataRow("olmazor olma", "olmazor olma", DisplayName = "So'z ichidagi so'z")]
    [DataRow("non non non", "non", DisplayName = "Hammasi bir xil")]
    public void Takrorsiz(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa29", kirish);
        TaskRunner.Lines(
            [
                javob,
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa30Tests
{
    [TestMethod]
    [DataRow("Kiyik va non ana", "3", "Kiyik non ana", DisplayName = "Uchta palindrom")]
    [DataRow("Men dasturchi", "0", "yo'q", DisplayName = "Palindrom yo'q")]
    [DataRow("u aka a Anna", "2", "aka Anna", DisplayName = "Bir harfli so'zlar")]
    public void Palindrom_sozlar(string gap, string soni, string sozlar)
    {
        var lines = TaskRunner.Run("Vazifa30", gap);
        TaskRunner.Lines(
            [
                $"Soni: {soni}",
                $"So'zlar: {sozlar}",
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa31Tests
{
    [TestMethod]
    [DataRow("xabba", "a", DisplayName = "a oldin turibdi")]
    [DataRow("swiss", "s", DisplayName = "Birinchi belgi")]
    [DataRow("kompyuter", "yo'q", DisplayName = "Takror yo'q")]
    [DataRow("aA", "yo'q", DisplayName = "Katta va kichik harf boshqa")]
    public void Birinchi_takrorlangan(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa31", kirish);
        TaskRunner.Lines(
            [
                javob,
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa32Tests
{
    [TestMethod]
    [DataRow("a2b1c2", "aabcc", DisplayName = "Videodagi misol")]
    [DataRow("a12", "aaaaaaaaaaaa", DisplayName = "Ikki xonali son")]
    [DataRow("x3y10z1", "xxxyyyyyyyyyyz", DisplayName = "Aralash")]
    [DataRow("k1", "k", DisplayName = "Bitta belgi")]
    public void Ochish(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa32", kirish);
        TaskRunner.Lines(
            [
                javob,
            ],
            lines);
    }
}

[TestClass]
public sealed class Vazifa33Tests
{
    [TestMethod]
    [DataRow("aba", "4", DisplayName = "Toq uzunlik")]
    [DataRow("aaa", "6", DisplayName = "Bir xil harflar")]
    [DataRow("abc", "3", DisplayName = "Faqat bittaliklar")]
    [DataRow("kiyik", "7", DisplayName = "kiyik")]
    [DataRow("abba", "6", DisplayName = "Juft uzunlik")]
    public void Palindrom_bolaklar(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa33", kirish);
        TaskRunner.Lines(
            [
                javob,
            ],
            lines);
    }
}

internal static class Receipt
{
    public static void Check(string[] lines, string code)
    {
        TaskRunner.NotHardcoded(code, "51500", "Jami summani dastur hisoblasin.");
        TaskRunner.NotHardcoded(code, "24000", "Summani soni * narxi bilan hisoblang.");
        Assert.HasCount(6, lines, "Chekda 6 qator bo'lishi kerak: sarlavha, 3 mahsulot, jami, sana.");

        var c = CultureInfo.InvariantCulture;
        string[] expected =
        [
            string.Format(c, "{0,-10}{1,5}{2,12}", "Mahsulot", "Soni", "Summa"),
            string.Format(c, "{0,-10}{1,5}{2,12:N0}", "Olma", 2, 24000),
            string.Format(c, "{0,-10}{1,5}{2,12:N0}", "Non", 3, 12000),
            string.Format(c, "{0,-10}{1,5}{2,12:N0}", "Sut", 1, 15500),
            string.Format(c, "{0,-10}{1,5}{2,12:N0}", "Jami", "", 51500),
        ];
        TaskRunner.Lines(expected, lines[..5]);
        StringAssert.Matches(lines[5], new Regex(@"^Sana: \d{2}\.\d{2}\.\d{4}$"),
            "Oxirgi qator `Sana: dd.MM.yyyy` ko'rinishida bo'lishi kerak.");
    }
}

[TestClass]
public sealed class Vazifa34Tests
{
    [TestMethod]
    public void Overflow_checked_unchecked()
    {
        var lines = TaskRunner.Run("Vazifa34");
        var code = TaskRunner.Source("Vazifa34");
        Assert.IsTrue(Regex.IsMatch(code, @"\bunchecked\b"), "Kodda `unchecked` topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bchecked\b"), "Kodda `checked` topilmadi.");
        Assert.IsTrue(Regex.IsMatch(code, @"\(\s*byte\s*\)"), "Kodda `(byte)` cast topilmadi.");
        foreach(var son in new[] { "2147483648", "2147483647", "4" })
        {
            TaskRunner.NotHardcoded(code, son, "Javobni dastur hisoblasin.");
        }

        TaskRunner.Lines(
        [
            "Max + 1: -2147483648",
            "Min - 1: 2147483647",
            "Jon + 10: 4",
            "To'g'ri: 2147483648",
        ], lines);
    }
}

[TestClass]
public sealed class Vazifa35Tests
{
    [TestMethod]
    [DataRow("0.1", "0.2", "double: 0.30000000000000004", "decimal: 0.3", DisplayName = "0.1 + 0.2")]
    [DataRow("0.5", "0.25", "double: 0.75", "decimal: 0.75", DisplayName = "0.5 + 0.25")]
    [DataRow("1.1", "2.2", "double: 3.3000000000000003", "decimal: 3.3", DisplayName = "1.1 + 2.2")]
    public void Ikki_turda(string a, string b, string birinchi, string ikkinchi)
    {
        var lines = TaskRunner.Run("Vazifa35", a, b);
        Assert.IsTrue(TaskRunner.Source("Vazifa35").Contains("InvariantCulture"), "Kodda `CultureInfo.InvariantCulture` topilmadi.");
        TaskRunner.Lines([birinchi, ikkinchi], lines);
    }

    [TestMethod]
    [DataRow("abc", "0.2", DisplayName = "Birinchisi xato")]
    [DataRow("0.1", "", DisplayName = "Ikkinchisi bo'sh")]
    public void Xato_matn(string a, string b)
    {
        TaskRunner.Lines(["Xato kiritildi"], TaskRunner.Run("Vazifa35", a, b));
    }
}

[TestClass]
public sealed class Vazifa36Tests
{
    [TestMethod]
    [DataRow("5", "3", "4", "47", "78.54", "31.42", "5.00", "5", DisplayName = "Misol")]
    [DataRow("2.5", "1", "1", "30", "19.63", "15.71", "1.41", "3", DisplayName = "Kasr radius, to'la qutilar")]
    [DataRow("1", "6", "8", "1", "3.14", "6.28", "10.00", "1", DisplayName = "Bitta tuxum")]
    public void Math_metodlari(
        string radius, string a, string b, string tuxum, string yuza, string uzunlik, string gipotenuza, string quti)
    {
        var lines = TaskRunner.Run("Vazifa36", radius, a, b, tuxum);
        var code = TaskRunner.Source("Vazifa36");
        foreach(var nom in new[] { "Math.PI", "Math.Sqrt", "Math.Ceiling" })
        {
            Assert.IsTrue(code.Contains(nom), $"Kodda `{nom}` topilmadi.");
        }

        TaskRunner.Lines(
        [
            $"Yuza: {yuza}",
            $"Uzunlik: {uzunlik}",
            $"Gipotenuza: {gipotenuza}",
            $"Qutilar: {quti}",
        ], lines);
    }
}

[TestClass]
public sealed class Vazifa37Tests
{
    [TestMethod]
    [DataRow("12 500 so'm", "7-000", "19500", DisplayName = "Misol")]
    [DataRow("asdf<>fc", "15", "15", DisplayName = "Birinchisida raqam yo'q")]
    [DataRow("", "---", "0", DisplayName = "Ikkalasida ham raqam yo'q")]
    [DataRow("9 999 999 999 999 999 999 999", "1", "10000000000000000000000", DisplayName = "long ga sig'maydi")]
    public void Tozalab_qoshish(string a, string b, string javob)
    {
        TaskRunner.Lines([javob], TaskRunner.Run("Vazifa37", a, b));
    }
}

[TestClass]
public sealed class Vazifa38Tests
{
    [TestMethod]
    [DataRow(6, 7, true, 42, DisplayName = "Oddiy")]
    [DataRow(100000, 100000, false, 0, DisplayName = "Katta")]
    [DataRow(-100000, 100000, false, 0, DisplayName = "Juda kichik")]
    [DataRow(-1, 1, true, -1, DisplayName = "Javobi -1")]
    [DataRow(-2147483648, 1, true, -2147483648, DisplayName = "int.MinValue")]
    public void Xavfsiz_kopaytirish(int a, int b, bool sigadi, int javob)
    {
        var lines = TaskRunner.Run("Vazifa38", a.ToString(), b.ToString());
        TaskRunner.Lines([sigadi ? javob.ToString() : "Sig'madi"], lines);

        var klass = System.Reflection.Assembly.Load("Vazifa38").GetType("Hisob")
            ?? throw new AssertFailedException("`Hisob` klassi topilmadi: `Hisob.cs` faylida `public class Hisob` bo'lsin.");
        var metod = klass.GetMethod("TryKopaytir", [typeof(int), typeof(int), typeof(int).MakeByRefType()])
            ?? throw new AssertFailedException("`public bool TryKopaytir(int a, int b, out int natija)` metodi topilmadi.");
        object?[] args = [a, b, null];
        Assert.AreEqual(sigadi, metod.Invoke(Activator.CreateInstance(klass), args), "`TryKopaytir` qaytargan qiymat noto'g'ri.");
        Assert.AreEqual(javob, args[2], "`natija` noto'g'ri.");
    }
}

[TestClass]
public sealed class Vazifa39Tests
{
    [TestMethod]
    [DataRow("7", "12", "toq", "12", "5", DisplayName = "Misol")]
    [DataRow("12", "7", "juft", "12", "5", DisplayName = "Birinchisi katta")]
    [DataRow("-3", "-8", "toq", "-3", "5", DisplayName = "Manfiy sonlar")]
    [DataRow("0", "0", "juft", "0", "0", DisplayName = "Teng sonlar")]
    public void Ternary(string a, string b, string juftmi, string kattasi, string farqi)
    {
        var lines = TaskRunner.Run("Vazifa39", a, b);
        var code = TaskRunner.Source("Vazifa39");
        Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(code, @"\?[^?;]*:"), "Kodda ternary operator (`shart ? a : b`) topilmadi.");
        Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(code, @"\bif\s*\("), "`if` ishlatmang, ternary yozing.");
        Assert.IsFalse(code.Contains("Math."), "`Math` ishlatmang, ternary yozing.");
        TaskRunner.Lines([$"Birinchi son: {juftmi}", $"Kattasi: {kattasi}", $"Farqi: {farqi}"], lines);
    }
}

[TestClass]
public sealed class Vazifa40Tests
{
    [TestMethod]
    [DataRow("aLI", "VALIYEV", "erkak", "Janob Ali Valiyev", DisplayName = "Erkak")]
    [DataRow("zuhra", "karimova", "ayol", "Xonim Zuhra Karimova", DisplayName = "Ayol")]
    [DataRow("  olim ", " qosimov  ", "erkak", "Janob Olim Qosimov", DisplayName = "Ortiqcha bo'sh joylar")]
    [DataRow("a", "b", "ayol", "Xonim A B", DisplayName = "Bitta harf")]
    [DataRow("", "Valiyev", "erkak", "Ism yoki familiya yozilmagan", DisplayName = "Ism bo'sh")]
    [DataRow("Ali", "   ", "erkak", "Ism yoki familiya yozilmagan", DisplayName = "Familiya faqat bo'sh joy")]
    public void Rasmiy_ism(string ism, string familiya, string jins, string javob)
    {
        var lines = TaskRunner.Run("Vazifa40", ism, familiya, jins);
        Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(TaskRunner.Source("Vazifa40"), @"\?[^?;]*:"), "Kodda ternary operator (`shart ? a : b`) topilmadi.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa41Tests
{
    [TestMethod]
    [DataRow("285000", "2", "1", "3", "5000", DisplayName = "Misol")]
    [DataRow("9999", "0", "0", "0", "9999", DisplayName = "Kupyuraga yetmaydi")]
    [DataRow("0", "0", "0", "0", "0", DisplayName = "Nol")]
    [DataRow("5000060000", "50000", "1", "1", "0", DisplayName = "int ga sig'maydi")]
    public void Bankomat(string summa, string yuz, string ellik, string on, string qoldi)
    {
        var lines = TaskRunner.Run("Vazifa41", summa);
        var code = TaskRunner.Source("Vazifa41");
        Assert.IsTrue(code.Contains('%'), "Kodda `%` topilmadi.");
        Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(code, @"\b(if|for|foreach|while)\s*\("), "`if` va sikl kerak emas: `/` va `%` yetadi.");
        TaskRunner.Lines([$"100000 dan: {yuz}", $"50000 dan: {ellik}", $"10000 dan: {on}", $"Qoldi: {qoldi}"], lines);
    }
}

[TestClass]
public sealed class Vazifa42Tests
{
    [TestMethod]
    [DataRow("e", true, false, true, DisplayName = "Kichik unli")]
    [DataRow("U", true, false, true, DisplayName = "Katta unli")]
    [DataRow("Z", true, false, false, DisplayName = "Chegaradagi harf")]
    [DataRow("9", false, true, false, DisplayName = "Chegaradagi raqam")]
    [DataRow("#", false, false, false, DisplayName = "Panjara")]
    [DataRow("[", false, false, false, DisplayName = "Z dan keyingi belgi")]
    public void Belgi(string belgi, bool harf, bool raqam, bool unli)
    {
        var lines = TaskRunner.Run("Vazifa42", belgi);
        var code = TaskRunner.Source("Vazifa42");
        Assert.IsTrue(code.Contains("&&") && code.Contains("||"), "Kodda `&&` va `||` ikkalasi ham bo'lsin.");
        Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(code, @"\bif\s*\(|char\.Is"), "`if` va `char.Is...` ishlatmang.");
        TaskRunner.Lines([$"Harf: {harf}", $"Raqam: {raqam}", $"Unli: {unli}"], lines);
    }
}

[TestClass]
public sealed class Vazifa43Tests
{
    [TestMethod]
    [DataRow("70", "5", true, true, "75", DisplayName = "Ikkalasi ham bor")]
    [DataRow("70", "", true, false, "70", DisplayName = "Bonus yo'q")]
    [DataRow("", "5", false, true, "5", DisplayName = "Ball yo'q")]
    [DataRow("0", "", true, false, "0", DisplayName = "Nol ball ham ball")]
    [DataRow("", "", false, false, "0", DisplayName = "Ikkalasi ham yo'q")]
    [DataRow("kelmadi", "10", false, true, "10", DisplayName = "Son emas")]
    public void Ball_va_bonus(string ball, string bonus, bool ballBor, bool bonusBor, string jami)
    {
        var lines = TaskRunner.Run("Vazifa43", ball, bonus);
        var code = TaskRunner.Source("Vazifa43");
        StringAssert.Contains(code, "int?", "Ball va bonusni `int?` turida saqlang.");
        StringAssert.Contains(code, "??", "Jami uchun `??` ishlating.");
        TaskRunner.Lines([$"Ball qo'yilgan: {ballBor}", $"Bonus qo'yilgan: {bonusBor}", $"Jami: {jami}"], lines);
    }
}

[TestClass]
public sealed class Vazifa44Tests
{
    [TestMethod]
    [DataRow("200000", "Chegirma: 20000", "180000", DisplayName = "Aynan chegara")]
    [DataRow("199999", "Chegirma yo'q", "199999", DisplayName = "Chegaradan bitta kam")]
    [DataRow("350000", "Chegirma: 35000", "315000", DisplayName = "Katta xarid")]
    [DataRow("50000", "Chegirma yo'q", "50000", DisplayName = "Kichik xarid")]
    [DataRow("0", "Chegirma yo'q", "0", DisplayName = "Nol")]
    public void Chegirma(string summa, string chegirma, string tolov)
    {
        var lines = TaskRunner.Run("Vazifa44", summa);
        var code = TaskRunner.Source("Vazifa44");
        Assert.IsTrue(Regex.IsMatch(code, @"\bif\s*\("), "`if` ishlating.");
        Assert.IsTrue(Regex.IsMatch(code, @"\belse\b"), "`else` ishlating.");
        Assert.IsFalse(Regex.IsMatch(code, @"\s\?\s[^;?]*:"), "Bu vazifada ternary ishlatilmaydi.");
        TaskRunner.Lines([chegirma, $"To'lov: {tolov}"], lines);
    }
}

[TestClass]
public sealed class Vazifa45Tests
{
    [TestMethod]
    [DataRow("A", "Katta harf")]
    [DataRow("Z", "Katta harf")]
    [DataRow("a", "Kichik harf")]
    [DataRow("z", "Kichik harf")]
    [DataRow("0", "Raqam")]
    [DataRow("9", "Raqam")]
    [DataRow("?", "Boshqa belgi")]
    [DataRow("[", "Boshqa belgi")]
    [DataRow("`", "Boshqa belgi")]
    public void Belgi_turi(string belgi, string javob)
    {
        var lines = TaskRunner.Run("Vazifa45", belgi);
        var code = TaskRunner.Source("Vazifa45");
        Assert.IsTrue(Regex.IsMatch(code, @"\belse\s+if\b"), "`else if` ishlating.");
        Assert.IsFalse(Regex.IsMatch(code, @"\bchar\.Is"), "Tayyor `char.Is...` metodlari ishlatilmaydi.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa46Tests
{
    [TestMethod]
    [DataRow("12", "+", "5", "17")]
    [DataRow("5", "-", "12", "-7")]
    [DataRow("6", "*", "7", "42")]
    [DataRow("7", "/", "2", "3")]
    [DataRow("0", "/", "5", "0")]
    [DataRow("7", "/", "0", "Nolga bo'lib bo'lmaydi")]
    [DataRow("7", "%", "2", "Noma'lum amal")]
    public void Kalkulyator(string a, string amal, string b, string javob)
    {
        var lines = TaskRunner.Run("Vazifa46", a, amal, b);
        var code = TaskRunner.Source("Vazifa46");
        Assert.IsTrue(Regex.IsMatch(code, @"\bswitch\b"), "`switch` ishlating.");
        Assert.IsTrue(Regex.IsMatch(code, @"\bdefault\s*:|\b_\s*=>"), "Noma'lum amal uchun `default` yozing.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa47Tests
{
    [TestMethod]
    public void Besh_qiymat()
    {
        var lines = TaskRunner.Run("Vazifa47");
        var code = TaskRunner.Source("Vazifa47");
        Assert.IsTrue(Regex.IsMatch(code, @"\bstring\s+Tavsifla\s*\(\s*object\?"), "`string Tavsifla(object? ...)` funksiyasi topilmadi.");
        Assert.IsFalse(Regex.IsMatch(code, @"\(\s*(int|string|bool)\s*\)"), "Majburiy aylantirish o'rniga `is` yoki `case int son` ishlating.");
        TaskRunner.NotHardcoded(code, "42", "Sonni kodda hisoblang: `son + 1`.");
        TaskRunner.Lines(["int: 42", "string: 4 belgi", "bool: True", "null", "boshqa: Double"], lines);
    }
}

[TestClass]
public sealed class Vazifa48Tests
{
    [TestMethod]
    [DataRow("0", "Bepul")]
    [DataRow("6", "Bepul")]
    [DataRow("7", "20000 so'm")]
    [DataRow("17", "20000 so'm")]
    [DataRow("18", "40000 so'm")]
    [DataRow("59", "40000 so'm")]
    [DataRow("60", "25000 so'm")]
    [DataRow("120", "25000 so'm")]
    [DataRow("121", "Yosh noto'g'ri")]
    [DataRow("-1", "Yosh noto'g'ri")]
    [DataRow("30", "40000 so'm")]
    public void Chipta(string yosh, string javob)
    {
        var lines = TaskRunner.Run("Vazifa48", yosh);
        var code = TaskRunner.Source("Vazifa48");
        Assert.IsTrue(Regex.IsMatch(code, @"\band\b"), "Oraliqni pattern bilan yozing: `>= 7 and <= 17`.");
        Assert.IsFalse(code.Contains("&&", StringComparison.Ordinal), "Bu vazifada `&&` ishlatilmaydi.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa49Tests
{
    [TestMethod]
    [DataRow("17", "5", "Natija: 3")]
    [DataRow("-9", "3", "Natija: -3")]
    [DataRow("17", "0", "Nolga bo'lib bo'lmaydi")]
    [DataRow("salom", "5", "Bu son emas")]
    [DataRow("17", "", "Bu son emas")]
    [DataRow("3000000000", "5", "Son juda katta")]
    public void Xavfsiz_bolish(string a, string b, string javob)
    {
        var lines = TaskRunner.Run("Vazifa49", a, b);
        var code = TaskRunner.Source("Vazifa49");
        foreach(var xato in new[] { "FormatException", "OverflowException", "DivideByZeroException" })
        {
            Assert.IsTrue(Regex.IsMatch(code, $@"\bcatch\s*\(\s*{xato}\b"), $"`catch({xato})` topilmadi.");
        }

        Assert.IsFalse(code.Contains("TryParse", StringComparison.Ordinal), "Bu vazifada `TryParse` ishlatilmaydi.");
        TaskRunner.Lines([javob, "Tugadi"], lines);
    }
}

[TestClass]
public sealed class Vazifa50Tests
{
    [TestMethod]
    [DataRow("8", "5", "08:05", "00:05")]
    [DataRow("23", "59", "23:59", "00:59")]
    [DataRow("0", "0", "00:00", "00:00")]
    public void Vaqt_va_nusxasi(string soat, string daqiqa, string asl, string nusxa)
    {
        var lines = TaskRunner.Run("Vazifa50", soat, daqiqa);
        var tur = TaskRunner.Struct("Vazifa50", "Vaqt");
        Assert.IsNotNull(tur.GetProperty("Soat"), "`public int Soat { get; set; }` topilmadi.");
        Assert.IsNotNull(tur.GetProperty("Daqiqa"), "`public int Daqiqa { get; set; }` topilmadi.");
        Assert.IsNotNull(tur.GetMethod("ChopEtish"), "`public void ChopEtish()` topilmadi.");
        TaskRunner.Lines([asl, asl, nusxa], lines);
    }
}

[TestClass]
public sealed class Vazifa51Tests
{
    [TestMethod]
    [DataRow(5000, 2000, 3000, DisplayName = "Oddiy")]
    [DataRow(5000, 5000, 0, DisplayName = "Hammasini yechish")]
    [DataRow(5000, 9000, 5000, DisplayName = "Balansdan ko'p")]
    [DataRow(-100, 50, 0, DisplayName = "Manfiy qo'yish")]
    [DataRow(5000, -300, 5000, DisplayName = "Manfiy yechish")]
    [DataRow(0, 0, 0, DisplayName = "Nollar")]
    public void Bank_hisobi(int qoy, int yech, int balans)
    {
        var lines = TaskRunner.Run("Vazifa51", qoy.ToString(), yech.ToString());
        var tur = TaskRunner.Struct("Vazifa51", "Hisob");
        Assert.IsEmpty(tur.GetFields(), "`balans` yopiq bo'lsin: `private int balans;`.");
        var hisob = Activator.CreateInstance(tur);
        Chaqir(tur, "Qoy").Invoke(hisob, [qoy]);
        Chaqir(tur, "Yech").Invoke(hisob, [yech]);
        Assert.AreEqual(balans, Chaqir(tur, "GetBalans").Invoke(hisob, null), "`Hisob` metodlari noto'g'ri balans berdi.");
        TaskRunner.Lines([$"Balans: {balans}"], lines);
    }

    private static System.Reflection.MethodInfo Chaqir(Type tur, string nom)
        => tur.GetMethod(nom) ?? throw new AssertFailedException($"`{nom}` metodi topilmadi.");
}

[TestClass]
public sealed class Vazifa52Tests
{
    [TestMethod]
    [DataRow("70", "40", false, "40", false, DisplayName = "Oddiy")]
    [DataRow("70", "150", true, "70", true, DisplayName = "Yuzdan katta")]
    [DataRow("59", "-1", true, "59", false, DisplayName = "Manfiy")]
    [DataRow("10", "60", false, "60", true, DisplayName = "Aynan 60")]
    [DataRow("50", "0", false, "0", false, DisplayName = "Nol ham ball")]
    [DataRow("50", "100", false, "100", true, DisplayName = "Aynan 100")]
    public void Talaba_bali(string birinchi, string ikkinchi, bool xabar, string ball, bool otdi)
    {
        var lines = TaskRunner.Run("Vazifa52", birinchi, ikkinchi);
        var tur = TaskRunner.Struct("Vazifa52", "Talaba");
        Assert.IsEmpty(tur.GetFields(), "`ball` yopiq bo'lsin: `private int ball;`.");
        Assert.IsNotNull(tur.GetProperty("Ball"), "`public int Ball` property topilmadi.");
        Assert.IsFalse(tur.GetProperty("Otdi")?.CanWrite ?? true, "`public bool Otdi` faqat o'qilsin, `set` bo'lmasin.");
        string[] natija = [$"Ball: {ball}", $"O'tdi: {otdi}"];
        TaskRunner.Lines(xabar ? ["Ball 0-100 oralig'ida bo'lsin", .. natija] : natija, lines);
    }
}

[TestClass]
public sealed class Vazifa53Tests
{
    [TestMethod]
    [DataRow(3, 4)]
    [DataRow(10, 2)]
    [DataRow(1, 7)]
    public void Uchta_konstruktor(int eni, int boyi)
    {
        var lines = TaskRunner.Run("Vazifa53", eni.ToString(), boyi.ToString());
        var tur = TaskRunner.Struct("Vazifa53", "Tortburchak");
        Assert.IsNotNull(tur.GetConstructor([typeof(int), typeof(int)]), "`Tortburchak(int eni, int boyi)` konstruktori topilmadi.");
        Assert.IsNotNull(tur.GetConstructor([typeof(int)]), "`Tortburchak(int tomon)` konstruktori topilmadi.");
        Assert.IsNotNull(tur.GetConstructor([]), "Parametrsiz `Tortburchak()` konstruktori topilmadi.");
        var kvadrat = Activator.CreateInstance(tur, eni);
        Assert.AreEqual(eni, tur.GetProperty("Boyi")?.GetValue(kvadrat), "Bitta tomon berilsa, `Boyi` ham shunga teng bo'lsin.");
        TaskRunner.Lines([$"{eni * boyi}", $"{eni * eni}", "1"], lines);
    }
}

[TestClass]
public sealed class Vazifa54Tests
{
    [TestMethod]
    [DataRow("O'tkan kunlar", 400)]
    [DataRow("Alpomish", 1)]
    [DataRow("Clean Code", 464)]
    public void Kitob_matni(string nomi, int bet)
    {
        var lines = TaskRunner.Run("Vazifa54", nomi, $"{bet}");
        var tur = TaskRunner.Struct("Vazifa54", "Kitob");
        Assert.AreEqual(tur, tur.GetMethod("ToString", [])?.DeclaringType, "`Kitob` ichida `public override string ToString()` topilmadi.");
        var kitob = Activator.CreateInstance(tur);
        Assert.IsNotNull(tur.GetProperty("Nomi"), "`public string Nomi { get; set; }` topilmadi.");
        Assert.IsNotNull(tur.GetProperty("Bet"), "`public int Bet { get; set; }` topilmadi.");
        tur.GetProperty("Nomi")!.SetValue(kitob, nomi);
        tur.GetProperty("Bet")!.SetValue(kitob, bet);
        Assert.AreEqual($"{nomi}, {bet} bet", kitob?.ToString(), "`ToString` boshqa matn qaytardi. `override` unutilmadimi?");
        TaskRunner.Lines([$"{nomi}, {bet} bet", $"Javonda: {nomi}, {bet} bet"], lines);
    }
}

[TestClass]
public sealed class Vazifa55Tests
{
    [TestMethod]
    [DataRow(50000, 20, 40000, DisplayName = "Oddiy")]
    [DataRow(12000, 0, 12000, DisplayName = "Chegirma yo'q")]
    [DataRow(8000, 100, 0, DisplayName = "Tekin")]
    [DataRow(300, 5, 285, DisplayName = "Kichik narx")]
    public void Chegirma(int som, int foiz, int yangi)
    {
        var lines = TaskRunner.Run("Vazifa55", $"{som}", $"{foiz}");
        var tur = TaskRunner.Struct("Vazifa55", "Narx");
        Assert.IsTrue(tur.IsDefined(typeof(System.Runtime.CompilerServices.IsReadOnlyAttribute), false), "`Narx` `public readonly struct` bo'lsin.");
        Assert.IsNotNull(tur.GetConstructor([typeof(int)]), "`Narx(int som)` konstruktori topilmadi.");
        var narx = Activator.CreateInstance(tur, som);
        var metod = tur.GetMethod("Chegirma", [typeof(int)]);
        Assert.AreEqual(tur, metod?.ReturnType, "`public Narx Chegirma(int foiz)` topilmadi.");
        Assert.AreEqual(yangi, tur.GetProperty("Som")?.GetValue(metod!.Invoke(narx, [foiz])), "`Chegirma` noto'g'ri narx qaytardi.");
        TaskRunner.Lines([$"{som} so'm", $"{yangi} so'm", $"{som} so'm"], lines);
    }
}

[TestClass]
public sealed class Vazifa56Tests
{
    [TestMethod]
    [DataRow("3 4 0 0 6", "5.00", true, DisplayName = "Ichida")]
    [DataRow("3 4 0 0 5", "5.00", false, DisplayName = "Aynan chegarada")]
    [DataRow("1 1 3 4 3", "3.61", false, DisplayName = "Tashqarida")]
    [DataRow("-5 1 1 1 8", "6.00", true, DisplayName = "Manfiy koordinata")]
    [DataRow("0 0 0 0 1", "0.00", true, DisplayName = "Markazning o'zi")]
    public void Nuqta_va_doira(string sonlar, string masofa, bool ichida)
    {
        var lines = TaskRunner.Run("Vazifa56", sonlar.Split(' '));
        var nuqta = TaskRunner.Struct("Vazifa56", "Nuqta");
        var aylana = TaskRunner.Struct("Vazifa56", "Aylana");
        Assert.AreEqual(typeof(double), nuqta.GetMethod("Masofa", [nuqta])?.ReturnType, "`public double Masofa(Nuqta boshqa)` topilmadi.");
        Assert.AreEqual(typeof(bool), aylana.GetMethod("Ichida", [nuqta])?.ReturnType, "`public bool Ichida(Nuqta n)` topilmadi.");
        TaskRunner.Lines([$"Masofa: {masofa}", $"Ichida: {ichida}"], lines);
    }
}

[TestClass]
public sealed class Vazifa57Tests
{
    [TestMethod]
    [DataRow("2|0 0|3|0 3 5|10 0 4|0 -2 2|5 5|1|0 0 3", "2|Internet yo'q", DisplayName = "README misoli")]
    [DataRow("1|3 4|1|0 0 5", "1", DisplayName = "Aynan chegarada")]
    [DataRow("1|0  0|2| 1 1   9|2 2 9 ", "2", DisplayName = "Ortiqcha bo'sh joy")]
    [DataRow("3|-1000 -1000|1|1000 1000 1000|0 0|1|0 0 1|7 7|2|7 7 1|7 8 1", "Internet yo'q|1|2", DisplayName = "Uchta test")]
    public void Nechta_router(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa57", kirish.Split('|')));
}

[TestClass]
public sealed class Vazifa58Tests
{
    [TestMethod]
    public void Ikki_xil_olcham()
    {
        var lines = TaskRunner.Run("Vazifa58");
        var code = TaskRunner.Source("Vazifa58");
        TaskRunner.NotHardcoded(code, "24", "O'lchamni `Unsafe.SizeOf` bilan oling.");
        TaskRunner.NotHardcoded(code, "16", "O'lchamni `Unsafe.SizeOf` bilan oling.");
        Tekshir("Keng", 24);
        Tekshir("Ixcham", 16);
        TaskRunner.Lines(["Keng: 24", "Ixcham: 16"], lines);
    }

    private static void Tekshir(string nom, int olcham)
    {
        var tur = TaskRunner.Struct("Vazifa58", nom);
        var fieldlar = tur.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
            .Select(f => f.FieldType.Name).Order();
        Assert.AreEqual("Boolean, Boolean, Int64", string.Join(", ", fieldlar), $"`{nom}` ichida ikkita `bool` va bitta `long` bo'lsin.");
        var haqiqiy = typeof(System.Runtime.CompilerServices.Unsafe).GetMethod("SizeOf")!.MakeGenericMethod(tur).Invoke(null, null);
        Assert.AreEqual(olcham, haqiqiy, $"`{nom}` {olcham} bayt bo'lishi kerak. Fieldlar tartibini almashtirib ko'ring.");
    }
}

[TestClass]
public sealed class Vazifa59Tests
{
    [TestMethod]
    [DataRow("Olim|Karim|Aziz", "Aziz -> Karim -> Olim")]
    [DataRow("Olim", "Olim")]
    [DataRow("A|B|C|D|E", "E -> D -> C -> B -> A")]
    public void Otalar_zanjiri(string ismlar, string javob)
    {
        var ism = ismlar.Split('|');
        var lines = TaskRunner.Run("Vazifa59", [$"{ism.Length}", .. ism]);
        var tur = TaskRunner.Type("Vazifa59", "Odam", "class");
        Assert.IsTrue(tur.IsClass, "`Odam` `class` bo'lsin: `struct` o'zini ichida saqlay olmaydi.");
        Assert.AreEqual(tur, tur.GetProperty("Ota")?.PropertyType, "`public Odam? Ota { get; set; }` topilmadi.");
        Assert.IsFalse(TaskRunner.Source("Vazifa59").Contains("Reverse", StringComparison.Ordinal), "`Reverse` ishlatmang, `Ota` orqali yuring.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa60Tests
{
    [TestMethod]
    [DataRow("0", "Qizil: to'xtang")]
    [DataRow("1", "Sariq: tayyorlaning")]
    [DataRow("2", "Yashil: yuring")]
    [DataRow("7", "Bunday chiroq yo'q")]
    [DataRow("-1", "Bunday chiroq yo'q")]
    public void Svetofor(string son, string javob)
    {
        var lines = TaskRunner.Run("Vazifa60", son);
        TaskRunner.Variants("Vazifa60", "Chiroq", "Qizil=0, Sariq=1, Yashil=2");
        StringAssert.Contains(TaskRunner.Source("Vazifa60"), "Chiroq.", "Shartlarda `Chiroq.Qizil` kabi nomlarni ishlating.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa61Tests
{
    [TestMethod]
    [DataRow("juma", "Juma: ish kuni")]
    [DataRow("SHANBA", "Shanba: dam olish kuni")]
    [DataRow("Yakshanba", "Yakshanba: dam olish kuni")]
    [DataRow("dushanba", "Dushanba: ish kuni")]
    [DataRow("salom", "Bunday kun yo'q")]
    [DataRow("50", "Bunday kun yo'q")]
    [DataRow("", "Bunday kun yo'q")]
    public void Hafta_kuni(string matn, string javob)
    {
        var lines = TaskRunner.Run("Vazifa61", matn);
        TaskRunner.Variants("Vazifa61", "Kun", "Dushanba, Seshanba, Chorshanba, Payshanba, Juma, Shanba, Yakshanba");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa62Tests
{
    [TestMethod]
    [DataRow("ha", "yo'q", "ha", "Oqish, Ochirish", 5, false, "Ochirish")]
    [DataRow("ha", "ha", "ha", "Oqish, Yozish, Ochirish", 7, true, "Yozish, Ochirish")]
    [DataRow("yo'q", "ha", "yo'q", "Yozish", 2, true, "Yozish")]
    [DataRow("yo'q", "yo'q", "yo'q", "Yoq", 0, false, "Yoq")]
    public void Ruxsatlar(string oqish, string yozish, string ochirish, string hammasi, int son, bool yozadi, string qoldi)
    {
        var lines = TaskRunner.Run("Vazifa62", oqish, yozish, ochirish);
        var tur = TaskRunner.Variants("Vazifa62", "Ruxsat", "Yoq=0, Oqish=1, Yozish=2, Ochirish=4");
        Assert.IsTrue(tur.IsDefined(typeof(FlagsAttribute), false), "`enum` tepasida `[Flags]` yo'q.");
        TaskRunner.Lines([$"Ruxsatlar: {hammasi}", $"Son: {son}", $"Yozish bormi: {yozadi}", $"Oqishsiz: {qoldi}"], lines);
    }
}

[TestClass]
public sealed class Vazifa63Tests
{
    [TestMethod]
    [DataRow("42", "Son: 42")]
    [DataRow("0", "Son: 0")]
    [DataRow("-500", "Qarz: 500")]
    [DataRow("true", "Ha")]
    [DataRow("false", "Yo'q")]
    [DataRow("", "Hech narsa")]
    [DataRow("mandarin", "Matn: mandarin")]
    [DataRow("1234567890a", "Uzun matn: 11 ta belgi")]
    [DataRow("salom olam", "Matn: salom olam", DisplayName = "Aynan 10 ta belgi")]
    [DataRow("2.5", "Matn: 2.5")]
    public void Tavsif(string qator, string javob)
    {
        var lines = TaskRunner.Run("Vazifa63", qator);
        var code = TaskRunner.Source("Vazifa63");
        TaskRunner.Has(code, @"\bswitch\b", "`Tavsif` ichida `switch` ifodasi bo'lsin.");
        TaskRunner.Has(code, @"\bwhen\b", "Qo'shimcha shartni `when` bilan yozing.");
        Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(code, @"\bcase\b"), "`case` ishlatmang, `switch` ifodasi yetadi.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa64Tests
{
    [TestMethod]
    [DataRow("2027-01-01", "Yangi yil")]
    [DataRow("2027-03-21", "Navro'z", DisplayName = "Navro'z yakshanbada")]
    [DataRow("2027-09-01", "Mustaqillik kuni")]
    [DataRow("2027-09-02", "Ish kuni")]
    [DataRow("2027-01-02", "Dam olish kuni")]
    [DataRow("2027-01-03", "Dam olish kuni")]
    [DataRow("2027-01-04", "Ish kuni")]
    [DataRow("2027-02-30", "Sana noto'g'ri")]
    public void Qanday_kun(string sana, string javob)
    {
        var lines = TaskRunner.Run("Vazifa64", sana);
        TaskRunner.Has(TaskRunner.Source("Vazifa64"), @"\{\s*(Month|Day|DayOfWeek)\s*:", "Property pattern topilmadi: `{ Month: 1, Day: 1 }`.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa65Tests
{
    [TestMethod]
    [Timeout(10000)]
    [DataRow("qosh 5 7|ayir 5 7|salom Ali|qosh 5 x|raqs|chiq", "12|-2|Salom, Ali!|Son kerak|Bunday buyruq yo'q|Xayr!", DisplayName = "README misoli")]
    [DataRow("qosh 5||qosh 1 2 3|salom|chiq", "Bunday buyruq yo'q|Bunday buyruq yo'q|Bunday buyruq yo'q|Bunday buyruq yo'q|Xayr!", DisplayName = "So'zlar soni boshqa")]
    [DataRow("  qosh  -3   10 |ayir a 1|chiq|qosh 1 1", "7|Son kerak|Xayr!", DisplayName = "Bo'sh joylar va chiqdan keyin")]
    public void Buyruqlar(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa65", kirish.Split('|'));
        TaskRunner.Has(TaskRunner.Source("Vazifa65"), "\\[\\s*\"(qosh|ayir|salom)\"", "List pattern topilmadi: `[\"qosh\", var a, var b]`.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa66Tests
{
    [TestMethod]
    [DataRow("2010-12-30", "2026-12-26", 15, 65, "D", 100, "A", DisplayName = "Tug'ilgan kuni hali kelmagan")]
    [DataRow("2010-12-26", "2026-12-26", 16, 59, "F", 60, "D", DisplayName = "Aynan tug'ilgan kuni")]
    [DataRow("2008-02-29", "2027-02-27", 18, 79, "C", 80, "B", DisplayName = "29-fevral")]
    [DataRow("2009-05-01", "2027-04-30", 17, 90, "A", 89, "B", DisplayName = "Bali tushgan")]
    public void Karta(string tugilgan, string bugun, int yosh, int ball, string baho, int yangi, string yangiBaho)
    {
        var lines = TaskRunner.Run("Vazifa66", "Ali", tugilgan, bugun, $"{ball}", $"{yangi}");
        var tur = TaskRunner.Struct("Vazifa66", "Talaba");
        TaskRunner.Variants("Vazifa66", "Baho", "A, B, C, D, F");
        Assert.IsTrue(tur.IsDefined(typeof(System.Runtime.CompilerServices.IsReadOnlyAttribute), false), "`Talaba` `public readonly struct` bo'lsin.");
        Assert.IsNotNull(tur.GetConstructor([typeof(string), typeof(DateOnly), typeof(int)]), "`Talaba(string ism, DateOnly tugilgan, int ball)` topilmadi.");
        Assert.AreEqual(typeof(int), tur.GetMethod("Yosh", [typeof(DateOnly)])?.ReturnType, "`public int Yosh(DateOnly bugun)` topilmadi.");
        TaskRunner.Has(TaskRunner.Source("Vazifa66"), @"\bwith\s*\{", "Yangi kartani `with` bilan oling.");
        var eski = $"Ali, {yosh} yosh, {ball} ball, {baho}";
        TaskRunner.Lines([eski, $"Ali, {yosh} yosh, {yangi} ball, {yangiBaho}", eski], lines);
    }
}

[TestClass]
public sealed class Vazifa67Tests
{
    [TestMethod]
    [DataRow("Alpomish;Xalq;1998|Sariq devni minib;X. To'xtaboyev;1968|Alpomish;Xalq;1998", "Qo'shildi: Alpomish|Qo'shildi: Sariq devni minib|Bor edi: Alpomish|Jami: 2", "Alpomish, Muallif = Xalq", DisplayName = "README misoli")]
    [DataRow("A;B;2000|A;B;2001|A;C;2000|A;B;2001", "Qo'shildi: A|Qo'shildi: A|Qo'shildi: A|Bor edi: A|Jami: 3", "A, Muallif = B", DisplayName = "Nomi bir xil, o'zi boshqa")]
    [DataRow("Yagona;U;2027", "Qo'shildi: Yagona|Jami: 1", "Yagona, Muallif = U", DisplayName = "Bitta kitob")]
    public void Kitoblar(string kirish, string javob, string birinchi)
    {
        var kitoblar = kirish.Split('|');
        var lines = TaskRunner.Run("Vazifa67", [$"{kitoblar.Length}", .. kitoblar]);
        var tur = TaskRunner.Type("Vazifa67", "Kitob", "record");
        Assert.IsNotNull(tur.GetMethod("<Clone>$"), "`Kitob` `class` yoki `struct` emas, `record` bo'lsin.");
        TaskRunner.Lines([.. javob.Split('|'), $"Kitob {{ Nomi = {birinchi}, Yil = 2027 }}"], lines);
    }
}

[TestClass]
public sealed class Vazifa68Tests
{
    [TestMethod]
    [DataRow("TTO", 1, 2)]
    [DataRow("TOPC", 0, 0)]
    [DataRow("", 0, 0, DisplayName = "Qadam yo'q")]
    [DataRow("CCP", -2, -1)]
    [DataRow("OOOCCC", 0, 0)]
    public void Yol(string qadamlar, int x, int y)
    {
        var lines = TaskRunner.Run("Vazifa68", qadamlar);
        var tur = TaskRunner.Struct("Vazifa68", "Nuqta");
        Assert.IsNotNull(tur.GetMethod("op_Equality"), "`Nuqta` `record struct` bo'lsin.");
        Assert.IsTrue(tur.IsDefined(typeof(System.Runtime.CompilerServices.IsReadOnlyAttribute), false), "`Nuqta` `public readonly record struct` bo'lsin.");
        TaskRunner.Lines([$"Nuqta {{ X = {x}, Y = {y} }}", $"Boshiga qaytdimi: {x == 0 && y == 0}"], lines);
    }
}

[TestClass]
public sealed class Vazifa69Tests
{
    [TestMethod]
    [Timeout(10000)]
    [DataRow("Ali|Vali|Sora|tamom", "Ali -> Vali -> Sora|Navbatda: 3")]
    [DataRow("tamom", "Navbat bo'sh|Navbatda: 0")]
    [DataRow("Ali|tamom|Vali", "Ali|Navbatda: 1", DisplayName = "tamomdan keyingisi kirmaydi")]
    public void Navbat(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa69", kirish.Split('|'));
        TaskRunner.Lines(javob.Split('|'), lines);
        dynamic navbat = Activator.CreateInstance(TaskRunner.Chain("Vazifa69", "Navbat"))!;
        for(int i = 0; i < 1000; i++)
        {
            navbat.Qosh($"{i}");
        }

        Assert.AreEqual(1000, (int)navbat.Soni, "1000 ta ism qo'shildi, `Soni` boshqa.");
        Assert.AreEqual(string.Join(" -> ", Enumerable.Range(0, 1000)), (string)navbat.ToString(), "1000 ta ismda tartib buzildi.");
    }
}

[TestClass]
public sealed class Vazifa70Tests
{
    [TestMethod]
    [Timeout(10000)]
    [DataRow("qosh Ali|qosh Vali|joyla 0 Sora|joyla 2 Olim|ochir 1|ochir 9|tamom", "Ali|Ali -> Vali|Sora -> Ali -> Vali|Sora -> Ali -> Olim -> Vali|Sora -> Olim -> Vali|Bunday o'rin yo'q", DisplayName = "README misoli")]
    [DataRow("joyla 0 A|joyla 1 B|joyla 3 C|joyla -1 C|qosh D|tamom", "A|A -> B|Bunday o'rin yo'q|Bunday o'rin yo'q|A -> B -> D", DisplayName = "Joylash chegaralari")]
    [DataRow("ochir 0|qosh A|ochir 0|qosh B|tamom", "Bunday o'rin yo'q|A|Navbat bo'sh|B", DisplayName = "Bo'shab qolsa")]
    [DataRow("qosh A|qosh B|qosh C|ochir 2|qosh D|ochir 3|tamom", "A|A -> B|A -> B -> C|A -> B|A -> B -> D|Bunday o'rin yo'q", DisplayName = "Oxirgisini o'chirish")]
    public void Boshqarish(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa70", kirish.Split('|'));
        TaskRunner.Lines(javob.Split('|'), lines);
        dynamic navbat = Activator.CreateInstance(TaskRunner.Chain("Vazifa70", "Navbat"))!;
        Assert.IsTrue((bool)navbat.Joyla(0, "B") && (bool)navbat.Joyla(0, "A") && (bool)navbat.Joyla(2, "C"), "`Joyla` to'g'ri o'rinda `true` qaytarsin.");
        Assert.IsFalse((bool)navbat.Joyla(4, "X") || (bool)navbat.Ochir(3) || (bool)navbat.Ochir(-1), "Bunday o'rin yo'q bo'lsa, `false` qaytsin.");
        Assert.IsTrue((bool)navbat.Ochir(1), "`Ochir` to'g'ri o'rinda `true` qaytarsin.");
        Assert.AreEqual("A -> C", (string)navbat.ToString());
    }
}

[TestClass]
public sealed class Vazifa71Tests
{
    [TestMethod]
    [DataRow("3 29", "Eski: 22|Yangi: 29|O'rtacha: 24.0")]
    [DataRow("1 20", "Eski: 20|Yangi: 20|O'rtacha: 23.0", DisplayName = "Birinchi kun")]
    [DataRow("7 -10", "Eski: 26|Yangi: -10|O'rtacha: 17.9", DisplayName = "Oxirgi kun")]
    [DataRow("8 29", "Kun 1 dan 7 gacha")]
    [DataRow("0 29", "Kun 1 dan 7 gacha")]
    public void Harorat(string yangi, string javob)
    {
        var lines = TaskRunner.Run("Vazifa71", "20 21 22 23 24 25 26", yangi);
        var tur = TaskRunner.Type("Vazifa71", "Jurnal", "class");
        var indexer = tur.GetProperty("Item", typeof(int), [typeof(int)]);
        Assert.IsTrue(indexer is { CanRead: true, CanWrite: true }, "`public int this[int kun]` topilmadi (`get` va `set` bilan).");
        var jurnal = Activator.CreateInstance(tur);
        indexer!.SetValue(jurnal, 31, [7]);
        Assert.AreEqual(31, indexer.GetValue(jurnal, [7]), "7-kunga yozilgan qiymat qaytmadi.");
        foreach(var kun in new[] { 0, 8 })
        {
            Xato(() => indexer.GetValue(jurnal, [kun]));
            Xato(() => indexer.SetValue(jurnal, 1, [kun]));
        }

        TaskRunner.Lines(javob.Split('|'), lines);
    }

    private static void Xato(Action ish)
    {
        var e = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(ish, "Noto'g'ri kunda indexer xato tashlasin.");
        Assert.AreEqual(typeof(IndexOutOfRangeException), e.InnerException?.GetType(), "Xato turi `IndexOutOfRangeException` bo'lsin.");
        Assert.AreEqual("Kun 1 dan 7 gacha", e.InnerException?.Message);
    }
}

[TestClass]
public sealed class Vazifa72Tests
{
    [TestMethod]
    [DataRow("1 2 3", "1.5 3.25", "olma anor", "6", "4.75")]
    [DataRow("-5", "0.1 0.2", "bir ikki", "-5", "0.3", DisplayName = "decimal aniq qo'shadi")]
    [DataRow("10 -10", "7", "a b", "0", "7")]
    public void Generic(string butun, string kasr, string sozlar, string butunJavob, string kasrJavob)
    {
        var lines = TaskRunner.Run("Vazifa72", butun, kasr, sozlar);
        TaskRunner.Has(TaskRunner.Source("Vazifa72"), @"\bT\s+Yigindi<T>\s*\(\s*T\[\]", "`T Yigindi<T>(T[] sonlar)` topilmadi.");
        var tur = TaskRunner.Type("Vazifa72", "Quti`1", "class");
        Quti(tur.MakeGenericType(typeof(int)), 5, 9);
        Quti(tur.MakeGenericType(typeof(string)), "x", "y");
        TaskRunner.Lines([$"Butun: {butunJavob}", $"Kasr: {kasrJavob}", $"Quti: {sozlar.Replace(" ", " -> ")}"], lines);
    }

    private static void Quti(Type tur, object eski, object yangi)
    {
        var quti = Activator.CreateInstance(tur, eski);
        var qiymat = tur.GetProperty("Qiymat");
        Assert.AreEqual(eski, qiymat?.GetValue(quti), "`Qiymat` konstruktorga berilgan qiymat bo'lsin.");
        Assert.AreEqual(eski, tur.GetMethod("Almashtir")?.Invoke(quti, [yangi]), "`Almashtir` eski qiymatni qaytarsin.");
        Assert.AreEqual(yangi, qiymat!.GetValue(quti), "`Almashtir` dan keyin `Qiymat` yangisi bo'lsin.");
    }
}

[TestClass]
public sealed class Vazifa73Tests
{
    [TestMethod]
    [Timeout(10000)]
    [DataRow("Ali 500|Vali 300|tamom", "1-hisob: Ali, 500 so'm|2-hisob: Vali, 300 so'm|Hisoblar: 2|Jami: 800 so'm")]
    [DataRow("tamom", "Hisoblar: 0|Jami: 0 so'm", DisplayName = "Hisob yo'q")]
    [DataRow("A 1|B 2|C 3|tamom", "1-hisob: A, 1 so'm|2-hisob: B, 2 so'm|3-hisob: C, 3 so'm|Hisoblar: 3|Jami: 6 so'm")]
    public void Hisoblar(string kirish, string javob)
    {
        var lines = TaskRunner.RunFresh("Vazifa73", kirish.Split('|'));
        var tur = TaskRunner.Type("Vazifa73", "Hisob", "class");
        foreach(var nom in new[] { "Soni", "Jami" })
        {
            Assert.IsTrue(tur.GetProperty(nom)?.GetMethod?.IsStatic, $"`public static int {nom}` topilmadi.");
        }

        Assert.IsTrue(tur.GetMethod("Parse", [typeof(string)])?.IsStatic, "`public static Hisob Parse(string matn)` topilmadi.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa74Tests
{
    [TestMethod]
    [DataRow("Ali  ila", "2", "True", "A.I.", DisplayName = "Ortiqcha bo'sh joy, katta harf")]
    [DataRow("Alisher Navoiy", "2", "False", "A.N.")]
    [DataRow("kiyik", "1", "True", "K.")]
    [DataRow(" men seni kutdim ", "3", "False", "M.S.K.")]
    public void Matnlar(string matn, string soni, string palindrom, string harflar)
    {
        var lines = TaskRunner.Run("Vazifa74", matn);
        var tur = TaskRunner.Type("Vazifa74", "Matnlar", "static class");
        foreach(var nom in new[] { "SozlarSoni", "Palindrommi", "BoshHarflar" })
        {
            var metod = tur.GetMethod(nom, [typeof(string)]);
            Assert.IsNotNull(metod, $"`public static ... {nom}(this string matn)` topilmadi.");
            Assert.IsTrue(metod.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false),
                $"`{nom}` extension emas: birinchi parametr oldiga `this` yozing.");
        }

        Assert.IsFalse(TaskRunner.Source("Vazifa74").Contains("Matnlar."), "Metodlarni nuqta bilan chaqiring: `matn.SozlarSoni()`.");
        TaskRunner.Lines([$"So'zlar: {soni}", $"Palindrom: {palindrom}", $"Bosh harflar: {harflar}"], lines);
    }
}

[TestClass]
public sealed class Vazifa75Tests
{
    [TestMethod]
    [Timeout(10000)]
    [DataRow("qosh 1000|ol 300|foiz 10|ol 5000|qosh -5|tamom", "Pul: 1000|Pul: 700|Pul: 770|Pul yetmaydi|Xato summa", DisplayName = "README misoli")]
    [DataRow("ol 1|qosh 5|ol 5|ol 0|tamom", "Pul yetmaydi|Pul: 5|Pul: 0|Xato summa", DisplayName = "Hammasini olish")]
    [DataRow("qosh 99|foiz 10|ol -1|tamom", "Pul: 99|Pul: 108|Xato summa", DisplayName = "Foiz butun son")]
    public void Suhbat(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa75", kirish.Split('|')));

    [TestMethod]
    public void Kim_kora_oladi()
    {
        TaskRunner.Run("Vazifa75", "tamom");
        var hisob = TaskRunner.Type("Vazifa75", "Hisob", "class");
        var omonat = TaskRunner.Type("Vazifa75", "Omonat", "class");
        Assert.AreEqual(hisob, omonat.BaseType, "`Omonat` `Hisob` dan yasalsin: `public class Omonat : Hisob`.");
        Assert.IsEmpty(hisob.GetFields(), "`Hisob` ichida ochiq field bo'lmasin.");
        var pul = hisob.GetProperty("Pul");
        Assert.IsNotNull(pul, "`public int Pul` topilmadi.");
        Assert.IsTrue(pul.GetMethod?.IsPublic, "`Pul` ni hamma o'qiy olsin.");
        Assert.IsTrue(pul.SetMethod?.IsFamily, "`Pul` ni faqat `Hisob` va undan yasalganlar o'zgartirsin.");
        Assert.AreEqual(omonat, omonat.GetMethod("Foiz", [typeof(int)])?.DeclaringType, "`Foiz` `Omonat` ichida bo'lsin.");

        var obyekt = Activator.CreateInstance(hisob);
        Assert.AreEqual(false, hisob.GetMethod("Qosh")?.Invoke(obyekt, [0]), "`Qosh(0)` `false` qaytarsin.");
        Assert.AreEqual(true, hisob.GetMethod("Qosh")?.Invoke(obyekt, [50]), "`Qosh(50)` `true` qaytarsin.");
        Assert.AreEqual(false, hisob.GetMethod("Ol")?.Invoke(obyekt, [-5]), "`Ol(-5)` `false` qaytarsin.");
        Assert.AreEqual(false, hisob.GetMethod("Ol")?.Invoke(obyekt, [51]), "Pul yetmasa, `Ol` `false` qaytarsin.");
        Assert.AreEqual(50, pul.GetValue(obyekt), "Rad etilgan amaldan keyin `Pul` o'zgarmasin.");
    }
}

[TestClass]
public sealed class Vazifa76Tests
{
    [TestMethod]
    [DataRow("1 2 3 4 5", "2", "3 4 5 1 2", "2")]
    [DataRow("7 8 9", "4", "8 9 7", "7", DisplayName = "k uzunlikdan katta")]
    [DataRow("7 8 9", "0", "7 8 9", "9")]
    [DataRow("7 8 9", "3", "7 8 9", "9", DisplayName = "k uzunlikka teng")]
    [DataRow("5", "100", "5", "5", DisplayName = "Bitta son")]
    public void Surish(string sonlar, string k, string javob, string oxirgisi)
    {
        var lines = TaskRunner.Run("Vazifa76", sonlar, k);
        var code = TaskRunner.Source("Vazifa76");
        TaskRunner.Has(code, @"[\[,]\s*\.\.\s*[\w(]", "Yangi massivni `..` bilan yig'ing: `[.. birinchisi, .. ikkinchisi]`.");
        TaskRunner.Has(code, @"\[\s*\^\s*1\s*\]", "Oxirgi sonni `^1` bilan oling.");
        TaskRunner.Lines([javob, $"Oxirgisi: {oxirgisi}"], lines);
    }
}

[TestClass]
public sealed class Vazifa77Tests
{
    [TestMethod]
    [DataRow("3 1 2", "1 2 3", "2 1 3")]
    [DataRow("5", "5", "5", DisplayName = "Bitta son")]
    [DataRow("-1 10 -20 10", "-20 -1 10 10", "10 10 -20 -1")]
    [DataRow("1 2", "1 2", "2 1")]
    public void Asli_ozgarmaydi(string asl, string tartiblangan, string almashgan)
    {
        var lines = TaskRunner.Run("Vazifa77", asl);
        var tur = TaskRunner.Type("Vazifa77", "Massivlar", "static class");
        int[] a = [4, 3, 9];
        var yangi = tur.GetMethod("Tartiblangan", [typeof(int[])])?.Invoke(null, [a]) as int[];
        CollectionAssert.AreEqual(new[] { 3, 4, 9 }, yangi, "`Tartiblangan` o'sish tartibidagi massiv qaytarsin.");
        CollectionAssert.AreEqual(new[] { 4, 3, 9 }, a, "`Tartiblangan` berilgan massivni o'zgartirmasin.");
        tur.GetMethod("Almashtir", [typeof(int[]), typeof(int), typeof(int)])?.Invoke(null, [a, 1, 2]);
        CollectionAssert.AreEqual(new[] { 4, 9, 3 }, a, "`Almashtir` massivning o'zini o'zgartirsin.");
        TaskRunner.Lines([$"Tartiblangan: {tartiblangan}", $"Asl: {asl}", $"Almashgan: {almashgan}"], lines);
    }
}

[TestClass]
public sealed class Vazifa78Tests
{
    [TestMethod]
    [DataRow("2 3|1 2 3|4 5 6", "1-qator: 6|2-qator: 15|1-ustun: 5|2-ustun: 7|3-ustun: 9")]
    [DataRow("3 1|5|6|7", "1-qator: 5|2-qator: 6|3-qator: 7|1-ustun: 18", DisplayName = "Qatorlari ko'p")]
    [DataRow("1 1|-4", "1-qator: -4|1-ustun: -4")]
    [DataRow("2 2|0 1|1 0", "1-qator: 1|2-qator: 1|1-ustun: 1|2-ustun: 1")]
    public void Yigindilar(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa78", kirish.Split('|'));
        var code = TaskRunner.Source("Vazifa78");
        TaskRunner.Has(code, @"\bint\s*\[\s*(,|\w[^\]]*,)", "Jadvalni `int[,]` da saqlang.");
        TaskRunner.Has(code, @"\.GetLength\(", "O'lchamlarni `GetLength` dan oling.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa79Tests
{
    [TestMethod]
    [DataRow("1", "1")]
    [DataRow("2", "1|1 1")]
    [DataRow("5", "1|1 1|1 2 1|1 3 3 1|1 4 6 4 1")]
    public void Paskal(string n, string javob)
    {
        var lines = TaskRunner.Run("Vazifa79", n);
        TaskRunner.Has(TaskRunner.Source("Vazifa79"), @"\bint\s*\[[^\]]*\]\s*\[\s*\]", "Uchburchakni `int[][]` da saqlang.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }

    [TestMethod]
    public void Yigirmata_qator()
    {
        var lines = TaskRunner.Run("Vazifa79", "20");
        Assert.HasCount(20, lines, "20 ta qator bo'lsin.");
        Assert.AreEqual("1 19 171 969 3876 11628 27132 50388 75582 92378 92378 75582 50388 27132 11628 3876 969 171 19 1", lines[19]);
    }
}

[TestClass]
public sealed class Vazifa80Tests
{
    [TestMethod]
    [DataRow("3", "3|2|1|Start!")]
    [DataRow("1", "1|Start!")]
    [DataRow("0", "Start!", DisplayName = "Nol")]
    [DataRow("10", "10|9|8|7|6|5|4|3|2|1|Start!")]
    public void Orqaga_sanash(string son, string javob)
    {
        var lines = TaskRunner.Run("Vazifa80", son);
        var code = TaskRunner.Source("Vazifa80");
        TaskRunner.Has(code, @"\bwhile\s*\(", "`while` ishlating.");
        Assert.IsFalse(Regex.IsMatch(code, @"\bfor\s*\("), "Bu vazifada `for` emas, `while` ishlating.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa81Tests
{
    [TestMethod]
    [DataRow("6", 6, true)]
    [DataRow("28", 28, true)]
    [DataRow("8128", 8128, true)]
    [DataRow("12", 16, false)]
    [DataRow("7", 1, false)]
    [DataRow("1", 0, false)]
    public void Mukammal(string son, int yigindi, bool mukammal)
    {
        var lines = TaskRunner.Run("Vazifa81", son);
        TaskRunner.Lines([$"Yig'indi: {yigindi}", mukammal ? "Mukammal" : "Mukammal emas"], lines);
    }
}

[TestClass]
public sealed class Vazifa82Tests
{
    [TestMethod]
    [DataRow("1234", 4, 10)]
    [DataRow("10", 2, 1)]
    [DataRow("7", 1, 7)]
    [DataRow("100", 3, 1)]
    [DataRow("999999999", 9, 81)]
    public void Raqamlar(string son, int soni, int yigindi)
        => TaskRunner.Lines([$"Raqamlar soni: {soni}", $"Yig'indi: {yigindi}"], TaskRunner.Run("Vazifa82", son));
}

[TestClass]
public sealed class Vazifa83Tests
{
    private const string Ikkita = "Noto'g'ri, yana 2 ta urinish";
    private const string Bitta = "Noto'g'ri, yana 1 ta urinish";

    [TestMethod]
    [DataRow("4321|4321", "Xush kelibsiz", DisplayName = "Birinchi urinishda")]
    [DataRow("4321|1111|4321", Ikkita + "|Xush kelibsiz", DisplayName = "Ikkinchi urinishda")]
    [DataRow("4321|1111|2222|4321", Ikkita + "|" + Bitta + "|Xush kelibsiz", DisplayName = "Uchinchi urinishda")]
    [DataRow("4321|1111|2222|3333", Ikkita + "|" + Bitta + "|Karta bloklandi", DisplayName = "Bloklanadi")]
    [DataRow("4321|1111|2222|3333|4321", Ikkita + "|" + Bitta + "|Karta bloklandi", DisplayName = "Bloklangandan keyin ochilmaydi")]
    [DataRow("0123|123|0123", Ikkita + "|Xush kelibsiz", DisplayName = "0123 va 123 boshqa kod")]
    public void Pin(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa83", kirish.Split('|'));
        TaskRunner.Has(TaskRunner.Source("Vazifa83"), @"\bbreak\s*;", "Sikldan `break` bilan chiqing.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa84Tests
{
    [TestMethod]
    [DataRow("5", "120")]
    [DataRow("0", "1", DisplayName = "0! = 1")]
    [DataRow("1", "1")]
    [DataRow("13", "6227020800", DisplayName = "int ga sig'maydi")]
    [DataRow("20", "2432902008176640000")]
    public void Faktorial(string son, string javob)
    {
        var lines = TaskRunner.Run("Vazifa84", son);
        var code = TaskRunner.Source("Vazifa84");
        TaskRunner.Has(code, @"\bfor\s*\(", "`for` ishlating.");
        TaskRunner.Has(code, @"\blong\b", "Natijani `long` da saqlang.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa85Tests
{
    [TestMethod]
    [DataRow("8", "11")]
    [DataRow("13", "13", DisplayName = "O'zi tub")]
    [DataRow("1", "2", DisplayName = "1 tub emas")]
    [DataRow("2", "2")]
    [DataRow("90", "97")]
    [DataRow("25", "29", DisplayName = "5 ning kvadrati")]
    [DataRow("1000000", "1000003")]
    public void Keyingi_tub(string son, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa85", son));
}

[TestClass]
public sealed class Vazifa86Tests
{
    [TestMethod]
    [DataRow("26", "4")]
    [DataRow("0", "1")]
    [DataRow("1", "60")]
    [DataRow("55", "3")]
    [DataRow("71", "12")]
    public void Sikl(string son, string javob)
    {
        var lines = TaskRunner.Run("Vazifa86", son);
        TaskRunner.Has(TaskRunner.Source("Vazifa86"), @"\bdo\b", "`do while` ishlating.");
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa87Tests
{
    [TestMethod]
    [DataRow("5000|-300|12000|0", 2, 17000)]
    [DataRow("0", 0, 0, DisplayName = "Darrov 0")]
    [DataRow("-5|-10|0", 0, 0, DisplayName = "Faqat manfiy")]
    [DataRow("700|0|900|0", 1, 700, DisplayName = "0 dan keyin o'qilmaydi")]
    [DataRow("1|2|3|-4|5|0", 4, 11)]
    public void Kassa(string kirish, int soni, int jami)
    {
        var lines = TaskRunner.Run("Vazifa87", kirish.Split('|'));
        TaskRunner.Has(TaskRunner.Source("Vazifa87"), @"\bcontinue\s*;", "Manfiy sonni `continue` bilan tashlab keting.");
        TaskRunner.Lines([$"Soni: {soni}", $"Jami: {jami}"], lines);
    }
}

[TestClass]
public sealed class Vazifa88Tests
{
    [TestMethod]
    [DataRow("4 2 1", "2 3")]
    [DataRow("7", "0 7", DisplayName = "Bitta yurish")]
    [DataRow("1 2 3 4", "-2 -2", DisplayName = "To'liq aylanish")]
    [DataRow("1 2 3 4 5", "-2 3", DisplayName = "Yana shimolga")]
    [DataRow("6 -4 -2", "-4 8", DisplayName = "Manfiy qadam")]
    [DataRow("0 10 0 3 -5 50", "57 -5")]
    public void Robot(string qadamlar, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa88", $"{qadamlar.Split(' ').Length}", qadamlar));
}

[TestClass]
public sealed class Vazifa89Tests
{
    [TestMethod]
    [DataRow("200", "1 2 3 4 5 6 7 8 9 153")]
    [DataRow("5", "1 2 3 4 5")]
    [DataRow("153", "1 2 3 4 5 6 7 8 9 153", DisplayName = "n ham kiradi")]
    [DataRow("152", "1 2 3 4 5 6 7 8 9")]
    [DataRow("10000", "1 2 3 4 5 6 7 8 9 153 370 371 407 1634 8208 9474")]
    [DataRow("100000", "1 2 3 4 5 6 7 8 9 153 370 371 407 1634 8208 9474 54748 92727 93084")]
    public void Armstrong(string n, string javob)
    {
        // A space after the last number is fine.
        var lines = TaskRunner.Run("Vazifa89", n).Select(qator => qator.TrimEnd()).ToArray();
        TaskRunner.Lines([javob], lines);
    }
}

[TestClass]
public sealed class Vazifa90Tests
{
    [TestMethod]
    [DataRow("olma anor nok", 3, 11, "nok anor olma")]
    [DataRow("salom", 1, 5, "salom", DisplayName = "Bitta so'z")]
    [DataRow("a bb a", 3, 4, "a bb a")]
    [DataRow("bir ikki uch besh", 4, 14, "besh uch ikki bir")]
    public void Sozlar(string qator, int soni, int harflar, string teskari)
    {
        // A space after the last word is fine.
        var lines = TaskRunner.Run("Vazifa90", qator).Select(l => l.TrimEnd()).ToArray();
        var code = TaskRunner.Source("Vazifa90");
        TaskRunner.Has(code, @"\bforeach\s*\(", "Harflarni `foreach` bilan sanang.");
        TaskRunner.Has(code, @"--|-=\s*1", "Teskari tartib uchun kamayuvchi `for` ishlating.");
        Assert.DoesNotContain("Reverse(", code, "`Reverse` ishlatmang, `for` bilan orqasidan yuring.");
        TaskRunner.Lines([$"Soni: {soni}", $"Harflar: {harflar}", $"Teskari: {teskari}"], lines);
    }
}

[TestClass]
public sealed class Vazifa91Tests
{
    [TestMethod]
    [DataRow("4 -2 7", -2, "yo'q")]
    [DataRow("1 3 3 8", 1, "ha", DisplayName = "Teng qo'shnilar")]
    [DataRow("5", 5, "ha", DisplayName = "Bitta son")]
    [DataRow("9 8 7", 7, "yo'q", DisplayName = "Eng kichigi oxirida")]
    [DataRow("1 2 3 2", 1, "yo'q", DisplayName = "Oxirgisi buzadi")]
    public void Dastur(string sonlar, int kichik, string osuvchi)
        => TaskRunner.Lines([$"Eng kichik: {kichik}", $"O'suvchi: {osuvchi}"], TaskRunner.Run("Vazifa91", sonlar));

    [TestMethod]
    public void Metodlar()
    {
        TaskRunner.Run("Vazifa91", "1");
        var tur = TaskRunner.Type("Vazifa91", "Sonlar", "static class");
        var kichik = tur.GetMethod("EngKichik", [typeof(int[])]);
        Assert.IsNotNull(kichik, "`public static int EngKichik(int[] a)` topilmadi.");
        Assert.AreEqual(int.MinValue, kichik.Invoke(null, [new[] { int.MaxValue, 0, int.MinValue }]));
        var xato = Assert.Throws<System.Reflection.TargetInvocationException>(() => kichik.Invoke(null, [Array.Empty<int>()]));
        Assert.IsInstanceOfType<ArgumentException>(xato.InnerException, "Bo'sh massivda `ArgumentException` bo'lsin.");

        var osuvchi = tur.GetMethod("Osuvchi", [typeof(int[])]);
        Assert.IsNotNull(osuvchi, "`public static bool Osuvchi(int[] a)` topilmadi.");
        Assert.AreEqual(true, osuvchi.Invoke(null, [Array.Empty<int>()]), "Bo'sh massiv o'suvchi hisoblanadi.");
        Assert.AreEqual(false, osuvchi.Invoke(null, [new[] { 2, 1 }]));
    }
}

[TestClass]
public sealed class Vazifa92Tests
{
    [TestMethod]
    [DataRow("1 1 2 5 5 5", "1 2 5")]
    [DataRow("7", "7", DisplayName = "Bitta son")]
    [DataRow("4 4 4 4", "4", DisplayName = "Hammasi bir xil")]
    [DataRow("1 2 3", "1 2 3", DisplayName = "Takror yo'q")]
    [DataRow("-3 -3 0 0 9", "-3 0 9", DisplayName = "Manfiy sonlar")]
    public void Takrorsiz(string sonlar, string javob)
    {
        var lines = TaskRunner.Run("Vazifa92", sonlar);
        int[] kutilgan = [.. javob.Split(' ').Select(int.Parse)];
        var metod = TaskRunner.Type("Vazifa92", "Sonlar", "static class").GetMethod("Takrorsiz", [typeof(int[])]);
        Assert.IsNotNull(metod, "`public static int Takrorsiz(int[] a)` topilmadi.");
        int[] a = [.. sonlar.Split(' ').Select(int.Parse)];
        Assert.AreEqual(kutilgan.Length, metod.Invoke(null, [a]), "`Takrorsiz` nechta har xil son borligini qaytarsin.");
        CollectionAssert.AreEqual(kutilgan, a[..kutilgan.Length], "Har xil sonlar berilgan massivning boshida tursin.");
        Assert.AreEqual(0, metod.Invoke(null, [Array.Empty<int>()]), "Bo'sh massivda 0 qaytsin.");
        TaskRunner.Lines([$"Soni: {kutilgan.Length}", javob], lines);
    }
}

[TestClass]
public sealed class Vazifa93Tests
{
    [TestMethod]
    [DataRow("1 3 7 4 9", "Cho'qqi: 7, indeksi 2")]
    [DataRow("5 5 5", "Cho'qqi yo'q", DisplayName = "Hammasi teng")]
    [DataRow("9 2 5", "Cho'qqi: 9, indeksi 0", DisplayName = "Boshida")]
    [DataRow("1 2 3", "Cho'qqi: 3, indeksi 2", DisplayName = "Oxirida")]
    [DataRow("-8", "Cho'qqi: -8, indeksi 0", DisplayName = "Bitta son")]
    [DataRow("1 4 4 1", "Cho'qqi yo'q", DisplayName = "Ikkita teng tepa")]
    [DataRow("2 2 3 1", "Cho'qqi: 3, indeksi 2")]
    [DataRow("4 4", "Cho'qqi yo'q")]
    public void Choqqi(string sonlar, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa93", sonlar));
}

[TestClass]
public sealed class Vazifa94Tests
{
    [TestMethod]
    [DataRow("3|8|5|2|", "Soni: 4|8 2 3 5")]
    [DataRow("", "Son yo'q", DisplayName = "Darrov bo'sh qator")]
    [DataRow("-3|0|7|-4|", "Soni: 4|0 -4 -3 7", DisplayName = "Manfiy va nol")]
    [DataRow("1|3|", "Soni: 2|1 3", DisplayName = "Faqat toq")]
    [DataRow("2|2|1||9", "Soni: 3|2 2 1", DisplayName = "Bo'sh qatordan keyin o'qilmaydi")]
    [DataRow("6|5", "Soni: 2|6 5", DisplayName = "Bo'sh qatorsiz tugadi")]
    public void Juftlar(string kirish, string javob)
    {
        // A space after the last number is fine.
        var lines = TaskRunner.Run("Vazifa94", kirish.Split('|')).Select(l => l.TrimEnd()).ToArray();
        TaskRunner.Has(TaskRunner.Source("Vazifa94"), @"\bList\s*<\s*int\s*>", "Sonlarni `List<int>` da saqlang.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa95Tests
{
    [TestMethod]
    [DataRow("qosh non|qosh olma|joyla 0 sut|chiqar|ochir guruch|qisqa 3|chiqar|tamom", "sut, non, olma|Topilmadi: guruch|2 ta o'chdi|olma")]
    [DataRow("chiqar|tamom", "Bo'sh", DisplayName = "Bo'sh ro'yxat")]
    [DataRow("qosh a|qosh b|joyla 2 un|joyla 9 x|joyla -1 y|chiqar|tamom", "Noto'g'ri joy|Noto'g'ri joy|a, b, un", DisplayName = "Joylash chegarasi")]
    [DataRow("qosh non|qosh sut|qosh non|ochir non|chiqar|tamom", "sut, non", DisplayName = "Faqat birinchisi o'chadi")]
    [DataRow("qosh un|qosh un|qosh un|qisqa 2|chiqar|qisqa 5|tamom", "3 ta o'chdi|Bo'sh|0 ta o'chdi", DisplayName = "Yonma-yon qisqalar")]
    [DataRow("joyla 0 choy|chiqar|tamom|qosh kech|chiqar", "choy", DisplayName = "tamom dan keyin o'qilmaydi")]
    public void Buyruqlar(string kirish, string javob)
    {
        var lines = TaskRunner.Run("Vazifa95", kirish.Split('|'));
        TaskRunner.Has(TaskRunner.Source("Vazifa95"), @"\bList\s*<\s*string\s*>", "Ishlarni `List<string>` da saqlang.");
        TaskRunner.Lines(javob.Split('|'), lines);
    }
}

[TestClass]
public sealed class Vazifa96Tests
{
    [TestMethod]
    [DataRow("4 -2 7", "Farq: 9")]
    [DataRow("5", "Farq: 0", DisplayName = "Bitta son")]
    [DataRow("-3 -8 -5", "Farq: 5", DisplayName = "Hammasi manfiy")]
    [DataRow("", "Xato: massiv bo'sh", DisplayName = "Bo'sh qator")]
    [DataRow("2147483647 -1", "Xato: javob int ga sig'madi", DisplayName = "Sig'maydi")]
    [DataRow("2147483647 0", "Farq: 2147483647", DisplayName = "Chegarada sig'adi")]
    public void Dastur(string sonlar, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa96", sonlar));

    [TestMethod]
    public void Metod_xato_beradi()
    {
        TaskRunner.Run("Vazifa96", "1");
        var farq = TaskRunner.Type("Vazifa96", "Sonlar", "static class").GetMethod("Farq", [typeof(int[])]);
        Assert.IsNotNull(farq, "`public static int Farq(int[] a)` topilmadi.");
        Assert.AreEqual(9, farq.Invoke(null, [new[] { 4, -2, 7 }]));
        Xato<ArgumentException>([], "Bo'sh massivda `ArgumentException` bo'lsin.");
        Xato<ArgumentException>(null, "`null` da `ArgumentException` bo'lsin.");
        Xato<OverflowException>([int.MinValue, int.MaxValue], "Sig'masa `OverflowException` bo'lsin.");

        void Xato<T>(int[]? a, string izoh)
        {
            Exception? xato = null;
            try
            {
                farq.Invoke(null, [a]);
            }
            catch(System.Reflection.TargetInvocationException e)
            {
                xato = e.InnerException;
            }

            Assert.IsInstanceOfType<T>(xato, izoh);
        }
    }
}

[TestClass]
public sealed class Vazifa97Tests
{
    [TestMethod]
    [DataRow("O'quvchilar bayrami, 2-qism!", "oquvchilar-bayrami-2-qism")]
    [DataRow("Informatika", "informatika")]
    [DataRow("Ochiq   dars", "ochiq-dars", DisplayName = "Ketma-ket bo'sh joy")]
    [DataRow("  Yangi yil  ", "yangi-yil", DisplayName = "Chetlarida bo'sh joy")]
    [DataRow("C# - bu nima?", "c-bu-nima", DisplayName = "Belgilar orasida chiziqcha")]
    [DataRow("Matn!!!", "matn")]
    [DataRow("2026-yil", "2026-yil")]
    public void Slug(string sarlavha, string javob)
    {
        TaskRunner.Lines([javob], TaskRunner.Run("Vazifa97", sarlavha));
        var slug = TaskRunner.Type("Vazifa97", "Manzil", "static class").GetMethod("Slug", [typeof(string)]);
        Assert.IsNotNull(slug, "`public static string Slug(string sarlavha)` topilmadi.");
        Assert.AreEqual(javob, slug.Invoke(null, [sarlavha]));
        Assert.AreEqual("", slug.Invoke(null, [""]), "Bo'sh sarlavhadan bo'sh matn chiqsin.");
    }
}

[TestClass]
public sealed class Vazifa98Tests
{
    [TestMethod]
    [Timeout(10000)]
    [DataRow("Ali 40|Vali 30|Ali|Vali|Ali|Ali", "Vali: 60|Ali: 70|Vali: 20|Vali: 0|Ali yutdi", DisplayName = "README misoli")]
    [DataRow("Ali 10|Vali 50|Vali|Ali|Vali", "Ali: 50|Vali: 90|Ali: 0|Vali yutdi", DisplayName = "Ikkinchisi yutadi")]
    [DataRow("Olim 7|Salim 9|Olim|Salim|Olim|tamom", "Salim: 93|Olim: 91|Salim: 86|Durang", DisplayName = "Durang")]
    [DataRow("Ali 500|Vali 1|Ali", "Vali: 0|Ali yutdi", DisplayName = "Bitta zarba")]
    public void Jang(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa98", kirish.Split('|')));

    [TestMethod]
    public void Obyektlar()
    {
        TaskRunner.Run("Vazifa98", "Ali 40", "Vali 30", "tamom");
        var jangchi = TaskRunner.Type("Vazifa98", "Jangchi", "class");
        Assert.IsEmpty(jangchi.GetFields(), "`Jangchi` ichida ochiq field bo'lmasin.");
        Assert.IsNotNull(jangchi.GetConstructor([typeof(string), typeof(int)]), "`Jangchi(string ism, int kuch)` konstruktori topilmadi.");
        var ur = jangchi.GetMethod("Ur", [jangchi]);
        Assert.IsNotNull(ur, "`public void Ur(Jangchi raqib)` topilmadi.");
        var jon = jangchi.GetProperty("Jon");
        Assert.IsNotNull(jon, "`public int Jon` topilmadi.");
        Assert.IsNull(jon.GetSetMethod(), "`Jon` ni tashqaridan o'zgartirib bo'lmasin.");

        var ali = Activator.CreateInstance(jangchi, "Ali", 60);
        var vali = Activator.CreateInstance(jangchi, "Vali", 30);
        Assert.AreEqual("Ali", jangchi.GetProperty("Ism")?.GetValue(ali), "`Ism` konstruktordan olinsin.");
        Assert.AreEqual(60, jangchi.GetProperty("Kuch")?.GetValue(ali), "`Kuch` konstruktordan olinsin.");
        ur.Invoke(ali, [vali]);
        Assert.AreEqual(40, jon.GetValue(vali), "`Ur` raqibning jonini urganning kuchicha kamaytirsin.");
        Assert.AreEqual(100, jon.GetValue(ali), "Urganning o'z joni o'zgarmasin.");
        ur.Invoke(ali, [vali]);
        Assert.AreEqual(0, jon.GetValue(vali), "Jon 0 dan pastga tushmasin.");
    }
}

[TestClass]
public sealed class Vazifa99Tests
{
    [TestMethod]
    [DataRow("oquvchi Ali 15|oqituvchi Nodira 34|tamom", "O'quvchi: Ali, 15 yosh|O'qituvchi: Nodira, 34 yosh", DisplayName = "README misoli")]
    [DataRow("oqituvchi Karim 50|tamom", "O'qituvchi: Karim, 50 yosh")]
    [DataRow("oquvchi Guli 9|oquvchi Olim 10|oqituvchi Zafar 28|tamom", "O'quvchi: Guli, 9 yosh|O'quvchi: Olim, 10 yosh|O'qituvchi: Zafar, 28 yosh")]
    public void Tanishtirish(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa99", kirish.Split('|')));

    [TestMethod]
    [DataRow("Oquvchi", "O'quvchi")]
    [DataRow("Oqituvchi", "O'qituvchi")]
    public void Meros(string nom, string kim)
    {
        TaskRunner.Run("Vazifa99", "tamom");
        var odam = TaskRunner.Type("Vazifa99", "Odam", "class");
        var bola = TaskRunner.Type("Vazifa99", nom, "class");
        Assert.AreEqual(odam, bola.BaseType, $"`{nom}` `Odam` dan yasalsin.");
        foreach(var azo in new[] { "Kim", "Ism", "Yosh", "Tanishtir" })
        {
            Assert.AreEqual(odam, bola.GetMember(azo).FirstOrDefault()?.DeclaringType, $"`{azo}` faqat `Odam` ichida yozilsin.");
        }

        Assert.IsNotNull(bola.GetConstructor([typeof(string), typeof(int)]), $"`{nom}(string ism, int yosh)` konstruktori topilmadi.");
        var obyekt = Activator.CreateInstance(bola, "Sardor", 20);
        Assert.AreEqual($"{kim}: Sardor, 20 yosh", odam.GetMethod("Tanishtir")?.Invoke(obyekt, null));
    }
}

[TestClass]
public sealed class Vazifa100Tests
{
    [TestMethod]
    [DataRow("avtobus Isuzu 28|yuk Man 20|avtobus Yutong 45|tamom", "Mashina: 3|O'rin: 73|Yuk: 20 tonna", DisplayName = "README misoli")]
    [DataRow("tamom", "Mashina: 0|O'rin: 0|Yuk: 0 tonna", DisplayName = "Bo'sh avtopark")]
    [DataRow("yuk Man 20|yuk Volvo 25|tamom", "Mashina: 2|O'rin: 0|Yuk: 45 tonna", DisplayName = "Faqat yuk")]
    [DataRow("avtobus Isuzu 28|tamom", "Mashina: 1|O'rin: 28|Yuk: 0 tonna")]
    public void Hisob(string kirish, string javob)
    {
        TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa100", kirish.Split('|')));
        TaskRunner.Has(TaskRunner.Source("Vazifa100"), @"List\s*<\s*Mashina\s*>", "Hamma mashina bitta `List<Mashina>` da tursin.");
    }

    [TestMethod]
    [DataRow("Avtobus", "Orin")]
    [DataRow("YukMashina", "Tonna")]
    public void Kengaytirish(string nom, string xususiyat)
    {
        TaskRunner.Run("Vazifa100", "tamom");
        var mashina = TaskRunner.Type("Vazifa100", "Mashina", "class");
        var bola = TaskRunner.Type("Vazifa100", nom, "class");
        Assert.AreEqual(mashina, bola.BaseType, $"`{nom}` `Mashina` dan yasalsin.");
        Assert.IsNull(mashina.GetProperty(xususiyat), $"`{xususiyat}` `Mashina` ichida bo'lmasin.");
        Assert.AreEqual(mashina, bola.GetProperty("Nom")?.DeclaringType, "`Nom` faqat `Mashina` ichida yozilsin.");
        Assert.IsNotNull(bola.GetConstructor([typeof(string), typeof(int)]), $"`{nom}(string nom, int ...)` konstruktori topilmadi.");
        var obyekt = Activator.CreateInstance(bola, "Sinov", 7);
        Assert.AreEqual(7, bola.GetProperty(xususiyat)?.GetValue(obyekt), $"`{xususiyat}` konstruktordan olinsin.");
        Assert.AreEqual("Sinov", mashina.GetProperty("Nom")?.GetValue(obyekt));
    }
}

[TestClass]
public sealed class Vazifa101Tests
{
    [TestMethod]
    [DataRow("Kod 4512", "********")]
    [DataRow("a", "*")]
    [DataRow("Eshik paroli: olma", "******************")]
    public void Ikki_havola(string matn, string yulduz)
    {
        TaskRunner.Lines([yulduz, matn], TaskRunner.Run("Vazifa101", matn));
        var code = TaskRunner.Source("Vazifa101");
        TaskRunner.Has(TaskRunner.Source("Vazifa101", "MaxfiyHujjat.cs"), @"\bnew\s+(public\s+)?string\s+Korsat\b", "Yashirishni `new` bilan yozing: `public new string Korsat()`.");
        Assert.HasCount(1, System.Text.RegularExpressions.Regex.Matches(code, @"\bnew\s+MaxfiyHujjat\s*\(|\bMaxfiyHujjat\s+\w+\s*=\s*new\s*\("), "Obyekt bitta bo'lsin: ikkinchi o'zgaruvchi birinchisiga tenglanadi.");
    }

    [TestMethod]
    public void Yashirish()
    {
        TaskRunner.Run("Vazifa101", "a");
        var hujjat = TaskRunner.Type("Vazifa101", "Hujjat", "class");
        var maxfiy = TaskRunner.Type("Vazifa101", "MaxfiyHujjat", "class");
        Assert.AreEqual(hujjat, maxfiy.BaseType, "`MaxfiyHujjat` `Hujjat` dan yasalsin.");
        var ota = hujjat.GetMethod("Korsat");
        Assert.IsNotNull(ota, "`public string Korsat()` `Hujjat` ichida topilmadi.");
        Assert.IsFalse(ota.IsVirtual, "Bu vazifada `virtual` yozilmasin.");
        var obyekt = Activator.CreateInstance(maxfiy, "sir");
        Assert.AreEqual("sir", ota.Invoke(obyekt, null));
        Assert.AreEqual("***", maxfiy.GetMethod("Korsat", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly)?.Invoke(obyekt, null));
    }
}

[TestClass]
public sealed class Vazifa102Tests
{
    [TestMethod]
    [DataRow("kvadrat 3|tortburchak 2 5|uchburchak 4 7|tamom", "Kvadrat: 9|Tortburchak: 10|Uchburchak: 14|Jami: 33", DisplayName = "README misoli")]
    [DataRow("tamom", "Jami: 0", DisplayName = "Bo'sh ro'yxat")]
    [DataRow("uchburchak 3 5|tamom", "Uchburchak: 7.5|Jami: 7.5", DisplayName = "Kasr yuza")]
    [DataRow("kvadrat 1|kvadrat 2|kvadrat 3|tamom", "Kvadrat: 1|Kvadrat: 4|Kvadrat: 9|Jami: 14")]
    public void Yuzalar(string kirish, string javob)
    {
        TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa102", kirish.Split('|')));
        TaskRunner.Has(TaskRunner.Source("Vazifa102"), @"List\s*<\s*Shakl\s*>", "Hamma shakl bitta `List<Shakl>` da tursin.");
    }

    [TestMethod]
    [DataRow("Kvadrat", new[] { 4.0 }, 16.0)]
    [DataRow("Tortburchak", new[] { 4.0, 2.5 }, 10.0)]
    [DataRow("Uchburchak", new[] { 5.0, 3.0 }, 7.5)]
    public void Polimorfizm(string nom, double[] olchamlar, double javob)
    {
        TaskRunner.Run("Vazifa102", "tamom");
        var shakl = TaskRunner.Type("Vazifa102", "Shakl", "class");
        var bola = TaskRunner.Type("Vazifa102", nom, "class");
        Assert.AreEqual(shakl, bola.BaseType, $"`{nom}` `Shakl` dan yasalsin.");
        var yuza = shakl.GetMethod("Yuza");
        Assert.IsNotNull(yuza, "`public virtual double Yuza()` `Shakl` ichida topilmadi.");
        Assert.IsTrue(yuza.IsVirtual, "`Shakl` ichida `public virtual double Yuza()` bo'lsin.");
        Assert.AreEqual(0.0, yuza.Invoke(Activator.CreateInstance(shakl), null), "Oddiy `Shakl` ning yuzasi 0 bo'lsin.");
        var obyekt = Activator.CreateInstance(bola, [.. olchamlar.Cast<object>()]);
        Assert.AreEqual(javob, yuza.Invoke(obyekt, null), $"`{nom}` `Yuza` ni `override` qilsin, `new` bilan yashirmasin.");
    }
}

[TestClass]
public sealed class Vazifa103Tests
{
    [TestMethod]
    [DataRow("olma|nok|olma|anor|uzum|behi|olma|tamom", "Xato parol|Ochildi|Xato parol|Xato parol|Bloklandi|Bloklandi", DisplayName = "README misoli")]
    [DataRow("1234|1234|1234|tamom", "Ochildi|Ochildi")]
    [DataRow("a|b|b|a|b|b|a|tamom", "Xato parol|Xato parol|Ochildi|Xato parol|Xato parol|Ochildi", DisplayName = "Sanoq nolga qaytadi")]
    [DataRow("a|A|b|c|d|tamom", "Xato parol|Xato parol|Bloklandi|Bloklandi", DisplayName = "Katta harf boshqa parol")]
    public void Urinishlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa103", kirish.Split('|')));

    [TestMethod]
    public void Faqat_Och_ochiq()
    {
        TaskRunner.Run("Vazifa103", "a", "tamom");
        var seyf = TaskRunner.Type("Vazifa103", "Seyf", "class");
        var ochiq = seyf.GetMembers(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly)
            .Where(a => a is not System.Reflection.ConstructorInfo).Select(a => a.Name);
        Assert.AreEqual("Och", string.Join(", ", ochiq), "Tashqariga faqat `Och` ochiq bo'lsin.");
        var obyekt = Activator.CreateInstance(seyf, "a");
        var och = seyf.GetMethod("Och", [typeof(string)]);
        Assert.IsNotNull(och, "`public string Och(string urinish)` topilmadi.");
        string[] javoblar = [.. new[] { "x", "x", "x", "a" }.Select(u => (string)och.Invoke(obyekt, [u])!)];
        Assert.AreEqual("Xato parol, Xato parol, Bloklandi, Bloklandi", string.Join(", ", javoblar));
    }
}

[TestClass]
public sealed class Vazifa104Tests
{
    [TestMethod]
    [DataRow("oylik Ali 5000|soat Vali 40 30|sotuv Guli 2000 10000|tamom", "Ali: 5000|Vali: 1200|Guli: 3000|Jami: 9200", DisplayName = "README misoli")]
    [DataRow("tamom", "Jami: 0", DisplayName = "Xodim yo'q")]
    [DataRow("sotuv Guli 1000 95|tamom", "Guli: 1009|Jami: 1009", DisplayName = "Foiz butun son")]
    [DataRow("soat Vali 0 30|oylik Ali 1|tamom", "Vali: 0|Ali: 1|Jami: 1")]
    public void Maoshlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa104", kirish.Split('|')));

    [TestMethod]
    [DataRow("Oylikchi", new[] { 700 }, 700)]
    [DataRow("Soatbay", new[] { 8, 25 }, 200)]
    [DataRow("Sotuvchi", new[] { 500, 1000 }, 600)]
    public void Abstrakt(string nom, int[] sonlar, int javob)
    {
        TaskRunner.Run("Vazifa104", "tamom");
        var xodim = TaskRunner.Type("Vazifa104", "Xodim", "abstract class");
        var bola = TaskRunner.Type("Vazifa104", nom, "class");
        Assert.IsTrue(xodim.IsAbstract && xodim.IsClass, "`Xodim` `abstract class` bo'lsin.");
        Assert.AreEqual(xodim, bola.BaseType, $"`{nom}` `Xodim` dan yasalsin.");
        var maosh = xodim.GetMethod("Maosh");
        Assert.IsTrue(maosh?.IsAbstract, "`Xodim` ichida `public abstract int Maosh()` bo'lsin.");
        Assert.AreEqual(xodim, bola.GetMethod("Hisobot")?.DeclaringType, "`Hisobot` faqat `Xodim` ichida yozilsin.");
        var obyekt = Activator.CreateInstance(bola, [.. sonlar.Cast<object>().Prepend("Sinov")]);
        Assert.AreEqual(javob, xodim.GetMethod("Maosh")!.Invoke(obyekt, null));
        Assert.AreEqual($"Sinov: {javob}", xodim.GetMethod("Hisobot")!.Invoke(obyekt, null));
    }
}

[TestClass]
public sealed class Vazifa105Tests
{
    [TestMethod]
    [DataRow("naqd 5000|karta 5000|chet 10000|tamom", "Naqd: 5000|Karta: 5050|Chet karta: 10800|Komissiya: 850", DisplayName = "README misoli")]
    [DataRow("tamom", "Komissiya: 0", DisplayName = "To'lov yo'q")]
    [DataRow("karta 99|chet 50|tamom", "Karta: 99|Chet karta: 551|Komissiya: 501", DisplayName = "Mayda summa")]
    [DataRow("karta 1000|karta 2000|naqd 1|tamom", "Karta: 1010|Karta: 2020|Naqd: 1|Komissiya: 30")]
    public void Tolovlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa105", kirish.Split('|')));

    [TestMethod]
    [DataRow("Naqd", "Naqd", 0)]
    [DataRow("Karta", "Karta", 20)]
    [DataRow("ChetKarta", "Chet karta", 560)]
    public void Kelishuv(string nom, string yozuv, int komissiya)
    {
        TaskRunner.Run("Vazifa105", "tamom");
        var tolov = TaskRunner.Type("Vazifa105", "ITolov", "interface");
        var tur = TaskRunner.Type("Vazifa105", nom, "class");
        Assert.IsTrue(tolov.IsInterface, "`ITolov` `interface` bo'lsin.");
        Assert.IsTrue(tolov.IsAssignableFrom(tur), $"`{nom}` `ITolov` ni bajarsin.");
        Assert.AreEqual(typeof(object), tur.BaseType, $"`{nom}` boshqa classdan yasalmasin.");
        var obyekt = Activator.CreateInstance(tur);
        Assert.AreEqual(yozuv, tolov.GetProperty("Nom")?.GetValue(obyekt));
        Assert.AreEqual(komissiya, tolov.GetMethod("Komissiya", [typeof(int)])?.Invoke(obyekt, [2000]));
    }
}

[TestClass]
public sealed class Vazifa106Tests
{
    [TestMethod]
    [DataRow("som 5000|bonus 30|som 2000|tamom", "So'm: 7000|Bonus: 30", DisplayName = "README misoli")]
    [DataRow("tamom", "So'm: 0|Bonus: 0", DisplayName = "Bo'sh hamyon")]
    [DataRow("bonus 5|bonus 6|tamom", "So'm: 0|Bonus: 11", DisplayName = "Faqat bonus")]
    public void Hisoblar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa106", kirish.Split('|')));

    [TestMethod]
    public void Explicit()
    {
        TaskRunner.Run("Vazifa106", "tamom");
        var som = TaskRunner.Type("Vazifa106", "ISom", "interface");
        var bonus = TaskRunner.Type("Vazifa106", "IBonus", "interface");
        var hamyon = TaskRunner.Type("Vazifa106", "Hamyon", "class");
        Assert.IsTrue(som.IsInterface && bonus.IsInterface, "`ISom` va `IBonus` `interface` bo'lsin.");
        Assert.IsTrue(som.IsAssignableFrom(hamyon) && bonus.IsAssignableFrom(hamyon), "`Hamyon` ikkala interfaceni ham bajarsin.");
        Assert.IsEmpty(hamyon.GetMember("Qoldiq"), "`Hamyon` da ochiq `Qoldiq` bo'lmasin, explicit yozing: `int ISom.Qoldiq`.");
        Assert.IsEmpty(hamyon.GetMember("Qosh"), "`Hamyon` da ochiq `Qosh` bo'lmasin, explicit yozing: `void ISom.Qosh(int miqdor)`.");
        var obyekt = Activator.CreateInstance(hamyon);
        som.GetMethod("Qosh", [typeof(int)])?.Invoke(obyekt, [100]);
        bonus.GetMethod("Qosh", [typeof(int)])?.Invoke(obyekt, [7]);
        Assert.AreEqual(100, som.GetProperty("Qoldiq")?.GetValue(obyekt));
        Assert.AreEqual(7, bonus.GetProperty("Qoldiq")?.GetValue(obyekt));
    }
}

[TestClass]
public sealed class Vazifa107Tests
{
    [TestMethod]
    [DataRow("3 + 4|10 - 25|6 * 7|tamom", "7|-15|42", DisplayName = "README misoli")]
    [DataRow("0 * 9|tamom", "0")]
    [DataRow("-5 + 5|-5 - 5|-5 * -5|tamom", "0|-10|25", DisplayName = "Manfiy sonlar")]
    public void Hisob(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa107", kirish.Split('|')));

    [TestMethod]
    [DataRow("+", "Qosh", 11)]
    [DataRow("-", "Ayir", 5)]
    [DataRow("*", "Kopaytir", 24)]
    public void Tanlash(string belgi, string nom, int javob)
    {
        TaskRunner.Run("Vazifa107", "tamom");
        var amal = TaskRunner.Type("Vazifa107", "Amal", "delegate");
        Assert.IsTrue(typeof(Delegate).IsAssignableFrom(amal), "`Amal` `delegate` bo'lsin.");
        var tanla = TaskRunner.Type("Vazifa107", "Amallar", "static class").GetMethod("Tanla", [typeof(string)]);
        Assert.IsNotNull(tanla, "`public static Amal Tanla(string belgi)` topilmadi.");
        Assert.AreEqual(amal, tanla.ReturnType, "`Tanla` `Amal` qaytarsin.");
        var metod = (Delegate)tanla.Invoke(null, [belgi])!;
        Assert.AreEqual(nom, metod.Method.Name, $"`{belgi}` uchun `{nom}` metodining o'zi qaytsin.");
        Assert.AreEqual(javob, metod.DynamicInvoke(8, 3));
    }
}

[TestClass]
public sealed class Vazifa108Tests
{
    [TestMethod]
    [DataRow("elon Salom|qosh sms|qosh telegram|elon Ertaga dars bor|ochir sms|elon Dars soat 9 da|tamom", "Obunachi yo'q|SMS: Ertaga dars bor|Telegram: Ertaga dars bor|Telegram: Dars soat 9 da", DisplayName = "README misoli")]
    [DataRow("qosh telegram|qosh email|qosh sms|elon A|tamom", "Telegram: A|Email: A|SMS: A", DisplayName = "Qo'shilgan tartib")]
    [DataRow("qosh email|elon Bir|ochir email|elon Ikki|qosh email|elon Uch|tamom", "Email: Bir|Obunachi yo'q|Email: Uch", DisplayName = "Chiqib qaytgan")]
    public void Elonlar(string kirish, string javob)
    {
        TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa108", kirish.Split('|')));
        var xabarchi = TaskRunner.Type("Vazifa108", "Xabarchi", "delegate");
        Assert.IsTrue(typeof(Delegate).IsAssignableFrom(xabarchi), "`Xabarchi` `delegate` bo'lsin.");
        var code = TaskRunner.Source("Vazifa108");
        TaskRunner.Has(code, @"\+=", "Obunachi `+=` bilan qo'shilsin.");
        TaskRunner.Has(code, @"-=", "Obunachi `-=` bilan chiqarilsin.");
        Assert.DoesNotMatchRegex(@"\bList\s*<", code, "`List` ishlatmang, obunachilar delegate ichida tursin.");
    }
}

[TestClass]
public sealed class Vazifa109Tests
{
    [TestMethod]
    [DataRow("5000|chegirma 10|5000|ustama 500|5000|tamom", "5000|4500|5500", DisplayName = "README misoli")]
    [DataRow("chegirma 50|999|chegirma 0|999|tamom", "500|999", DisplayName = "Butun sonda")]
    [DataRow("ustama 1|1|2|3|tamom", "2|3|4")]
    public void Narxlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa109", kirish.Split('|')));

    [TestMethod]
    public void Lambdalar()
    {
        TaskRunner.Run("Vazifa109", "tamom");
        var qoida = TaskRunner.Type("Vazifa109", "Qoida", "delegate");
        Assert.IsTrue(typeof(Delegate).IsAssignableFrom(qoida), "`Qoida` `delegate` bo'lsin.");
        var qoidalar = TaskRunner.Type("Vazifa109", "Qoidalar", "static class");
        Delegate Ol(string nom, int son)
        {
            var metod = qoidalar.GetMethod(nom, [typeof(int)]);
            Assert.IsNotNull(metod, $"`public static Qoida {nom}(int ...)` topilmadi.");
            return (Delegate)metod.Invoke(null, [son])!;
        }

        var (on, yarim, ustama) = (Ol("Chegirma", 10), Ol("Chegirma", 50), Ol("Ustama", 7));
        Assert.AreEqual(900, on.DynamicInvoke(1000), "Keyin yaratilgan qoida oldingisini buzmasin.");
        Assert.AreEqual(500, yarim.DynamicInvoke(1000));
        Assert.AreEqual(1007, ustama.DynamicInvoke(1000));
        TaskRunner.Has(TaskRunner.Source("Vazifa109", "Qoidalar.cs"), @"\bnarx\s*\)?\s*=>", "Qoidani lambda bilan yozing: `narx => ...`.");
    }
}

[TestClass]
public sealed class Vazifa110Tests
{
    [TestMethod]
    [DataRow("4", "Sonlar: 10|Kvadratlar: 30|Juftlar: 6|*|**|***|****", DisplayName = "README misoli")]
    [DataRow("1", "Sonlar: 1|Kvadratlar: 1|Juftlar: 0|*")]
    [DataRow("0", "Sonlar: 0|Kvadratlar: 0|Juftlar: 0", DisplayName = "Nol")]
    public void Natija(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa110", kirish));

    [TestMethod]
    public void Umumiy_metodlar()
    {
        TaskRunner.Run("Vazifa110", "1");
        var sikl = TaskRunner.Type("Vazifa110", "Sikl", "static class");
        var yigindi = sikl.GetMethod("Yigindi", [typeof(int), typeof(Func<int, int>)]);
        Assert.IsNotNull(yigindi, "`public static int Yigindi(int n, Func<int, int> qoida)` topilmadi.");
        Func<int, int> kub = x => x * x * x;
        Assert.AreEqual(36, yigindi.Invoke(null, [3, kub]));
        var takrorla = sikl.GetMethod("Takrorla", [typeof(int), typeof(Action<int>)]);
        Assert.IsNotNull(takrorla, "`public static void Takrorla(int n, Action<int> ish)` topilmadi.");
        List<int> qadamlar = [];
        Action<int> yoz = qadamlar.Add;
        takrorla.Invoke(null, [3, yoz]);
        Assert.AreEqual("1 2 3", string.Join(" ", qadamlar), "`ish` 1 dan `n` gacha har son uchun bir marta chaqirilsin.");
    }
}

[TestClass]
public sealed class Vazifa111Tests
{
    [TestMethod]
    [DataRow("4 -15 8 23 -42 7", "Juft: 4 8 -42|Musbat: 4 8 23 7|Ikki xonali: 3", DisplayName = "README misoli")]
    [DataRow("10 99 100 9 0", "Juft: 10 100 0|Musbat: 10 99 100 9|Ikki xonali: 2", DisplayName = "Chegaralar")]
    [DataRow("2 2 1", "Juft: 2 2|Musbat: 2 2 1|Ikki xonali: 0", DisplayName = "Takror sonlar")]
    public void Ajratish(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa111", kirish));

    [TestMethod]
    public void Oz_metodlaringiz()
    {
        TaskRunner.Run("Vazifa111", "1");
        var tur = TaskRunner.Type("Vazifa111", "Kengaytma", "static class");
        var filtr = tur.GetMethod("Filtr", [typeof(int[]), typeof(Func<int, bool>)]);
        var nechta = tur.GetMethod("Nechta", [typeof(int[]), typeof(Func<int, bool>)]);
        Assert.IsNotNull(filtr, "`public static List<int> Filtr(this int[] sonlar, Func<int, bool> shart)` topilmadi.");
        Assert.IsNotNull(nechta, "`public static int Nechta(this int[] sonlar, Func<int, bool> shart)` topilmadi.");
        int[] sonlar = [5, 1, 9, 5];
        Func<int, bool> shart = x => x >= 5;
        Assert.AreEqual("5 9 5", string.Join(" ", (List<int>)filtr.Invoke(null, [sonlar, shart])!));
        Assert.AreEqual(3, nechta.Invoke(null, [sonlar, shart]));
        Assert.DoesNotMatchRegex(@"\.\s*(Where|Count|FindAll|RemoveAll)\s*\(", TaskRunner.Source("Vazifa111", "Kengaytma.cs"), "Tayyor metodni ishlatmang, siklni o'zingiz yozing.");
    }
}

[TestClass]
public sealed class Vazifa112Tests
{
    [TestMethod]
    [DataRow("olma nok behi", "4 3 4|OLMA NOK BEHI|o n b", DisplayName = "README misoli")]
    [DataRow("a", "1|A|a")]
    [DataRow("bir ikki uch bir", "3 4 3 3|BIR IKKI UCH BIR|b i u b", DisplayName = "Takror so'z")]
    public void Sozlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa112", kirish));

    [TestMethod]
    public void Soralganda_ishlaydi()
    {
        TaskRunner.Run("Vazifa112", "a");
        var metod = TaskRunner.Type("Vazifa112", "Kengaytma", "static class").GetMethod("Aylantir");
        Assert.IsNotNull(metod, "`Aylantir<T, R>` metodi topilmadi.");
        Assert.HasCount(2, metod.GetGenericArguments(), "`Aylantir<T, R>` da ikkita tur bo'lsin.");
        var ishlar = 0;
        Func<int, string> ish = x =>
        {
            ishlar++;
            return $"<{x}>";
        };
        var natija = (IEnumerable<string>)metod.MakeGenericMethod(typeof(int), typeof(string)).Invoke(null, [new[] { 1, 2, 3 }, ish])!;
        Assert.AreEqual(0, ishlar, "So'ralmaguncha `ish` chaqirilmasin: `yield return` ishlating.");
        Assert.AreEqual("<1>", natija.First());
        Assert.AreEqual(1, ishlar, "Bitta element so'ralsa, `ish` bir marta chaqirilsin.");
        Assert.AreEqual("<1> <2> <3>", string.Join(" ", natija));
        Assert.DoesNotMatchRegex(@"\.\s*Select\s*\(", TaskRunner.Source("Vazifa112", "Kengaytma.cs"), "Tayyor `Select` ni ishlatmang.");
    }
}

[TestClass]
public sealed class Vazifa113Tests
{
    [TestMethod]
    [DataRow("choy 30|osh 70|kofe 50|tamom", "choy tayyor|osh tayyor|kofe tayyor|Jami: 3", DisplayName = "README misoli")]
    [DataRow("osh 60|choy 1|tamom", "osh tayyor|choy tayyor|Jami: 2", DisplayName = "Tartib saqlanadi")]
    [DataRow("tamom", "Jami: 0", DisplayName = "Buyurtma yo'q")]
    public void Buyurtmalar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa113", kirish.Split('|')));

    [TestMethod]
    public void Birga()
    {
        var soat = System.Diagnostics.Stopwatch.StartNew();
        TaskRunner.Run("Vazifa113", "a 500", "b 500", "c 500", "d 500", "tamom");
        Assert.IsLessThan(1500, soat.ElapsedMilliseconds, "Buyurtmalar ketma-ket tayyorlanyapti. Avval hammasini boshlang, keyin kuting.");
        Assert.IsGreaterThan(450, soat.ElapsedMilliseconds, "Dastur kutmayapti: `await Task.Delay(ms)` bormi?");
    }

    [TestMethod]
    public async Task Metod()
    {
        TaskRunner.Run("Vazifa113", "tamom");
        var metod = TaskRunner.Type("Vazifa113", "Oshxona", "static class").GetMethod("Tayyorla", [typeof(string), typeof(int)]);
        Assert.IsNotNull(metod, "`public static async Task<string> Tayyorla(string taom, int ms)` topilmadi.");
        Assert.AreEqual(typeof(Task<string>), metod.ReturnType, "`Tayyorla` `Task<string>` qaytarsin.");
        var ish = (Task<string>)metod.Invoke(null, ["osh", 300])!;
        Assert.IsFalse(ish.IsCompleted, "`Tayyorla` dasturni qotirib turibdi. `Thread.Sleep` emas, `await Task.Delay(ms)`.");
        Assert.AreEqual("osh tayyor", await ish);
    }
}

[TestClass]
public sealed class Vazifa114Tests
{
    [TestMethod]
    [DataRow("""[{"nom":"olma","narx":12000,"soni":3},{"nom":"nok","narx":18000,"soni":1}]""", """olma: 36000|nok: 18000|Jami: 54000|{"nom":"nok","narx":18000,"soni":1}""", DisplayName = "README misoli")]
    [DataRow("[]", "Savat bo'sh", DisplayName = "Bo'sh savat")]
    [DataRow("""[ { "soni": 2, "nom": "non", "narx": 4000 } ]""", """non: 8000|Jami: 8000|{"nom":"non","narx":4000,"soni":2}""", DisplayName = "Nomlar boshqa tartibda")]
    [DataRow("""[{"nom":"a","narx":5,"soni":1},{"nom":"b","narx":5,"soni":9}]""", """a: 5|b: 45|Jami: 50|{"nom":"a","narx":5,"soni":1}""", DisplayName = "Narxi teng")]
    public void Savat(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa114", kirish));

    [TestMethod]
    public void Mahsulot()
    {
        TaskRunner.Run("Vazifa114", "[]");
        var tur = TaskRunner.Type("Vazifa114", "Mahsulot", "record");
        Assert.AreEqual(typeof(string), tur.GetProperty("Nom")?.PropertyType, "`string Nom` bo'lsin.");
        Assert.AreEqual(typeof(int), tur.GetProperty("Narx")?.PropertyType, "`int Narx` bo'lsin.");
        Assert.AreEqual(typeof(int), tur.GetProperty("Soni")?.PropertyType, "`int Soni` bo'lsin.");
    }
}

[TestClass]
public sealed class Vazifa115Tests
{
    [TestMethod]
    [DataRow("/kitob/hayvonlar/2|/kitob/hayvonlar/abc|/kitob/hayvonlar|/rasm/hayvonlar/2|tamom", "Kitob: hayvonlar, bo'lim: 2|Topilmadi|Topilmadi|Topilmadi", DisplayName = "README misoli")]
    [DataRow("/kitob/mevalar/10/3|/|kitob/mevalar/1|/kitob//1|tamom", "Topilmadi|Topilmadi|Topilmadi|Topilmadi", DisplayName = "Chala va ortiqcha")]
    [DataRow("/kitob/ochiq-dars/150|/kitob/2/7|tamom", "Kitob: ochiq-dars, bo'lim: 150|Kitob: 2, bo'lim: 7")]
    public void Manzillar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa115", kirish.Split('|')));

    [TestMethod]
    public void Ajratish()
    {
        TaskRunner.Run("Vazifa115", "tamom");
        var tur = TaskRunner.Type("Vazifa115", "Manzil", "record");
        var ajrat = tur.GetMethod("Ajrat", [typeof(string)]);
        Assert.IsNotNull(ajrat, "`public static Manzil? Ajrat(string matn)` topilmadi.");
        var manzil = ajrat.Invoke(null, ["/kitob/mevalar/4"]);
        Assert.IsNotNull(manzil, "`/kitob/mevalar/4` to'g'ri manzil, `null` qaytmasin.");
        Assert.AreEqual("mevalar", tur.GetProperty("Slug")?.GetValue(manzil));
        Assert.AreEqual(4, tur.GetProperty("Id")?.GetValue(manzil));
        Assert.IsNull(ajrat.Invoke(null, ["/kitob/mevalar/to'rt"]), "Son bo'lmasa `null` qaytsin.");
    }
}

[TestClass]
public sealed class Vazifa116Tests
{
    [TestMethod]
    [DataRow("1 0 2|0 1 0|0 0 2", "X . O|. X .|. . O", DisplayName = "README misoli")]
    [DataRow("0 0 0|0 0 0|0 0 0", ". . .|. . .|. . .", DisplayName = "Bo'sh doska")]
    [DataRow("1 2 1|2 2 1|1 1 2", "X O X|O O X|X X O", DisplayName = "To'la doska")]
    public void Chizish(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa116", kirish.Split('|')));

    [TestMethod]
    public void Metodlar()
    {
        TaskRunner.Run("Vazifa116", "0 0 0", "0 0 0", "0 0 0");
        var doska = TaskRunner.Type("Vazifa116", "Doska", "static class");
        var belgi = doska.GetMethod("Belgi", [typeof(int)]);
        Assert.IsNotNull(belgi, "`public static char Belgi(int k)` topilmadi.");
        Assert.AreEqual("X O .", $"{belgi.Invoke(null, [1])} {belgi.Invoke(null, [2])} {belgi.Invoke(null, [0])}");
        var chiz = doska.GetMethod("Chiz", [typeof(int[][])]);
        Assert.IsNotNull(chiz, "`public static List<string> Chiz(int[][] d)` topilmadi.");
        int[][] d = [[0, 1, 0], [2, 0, 0], [0, 0, 1]];
        TaskRunner.Lines([". X .", "O . .", ". . X"], [.. (List<string>)chiz.Invoke(null, [d])!]);
    }
}

[TestClass]
public sealed class Vazifa117Tests
{
    [TestMethod]
    [DataRow("qizil|kok|qizil|sariq|tamom", "qizil: 1|kok: 1|qizil: 2|Bunday tugma yo'q", DisplayName = "README misoli")]
    [DataRow("yashil|yashil|yashil|tamom", "yashil: 1|yashil: 2|yashil: 3")]
    [DataRow("kok|yashil|qizil|kok|tamom", "kok: 1|yashil: 1|qizil: 1|kok: 2", DisplayName = "Sanoqlar alohida")]
    public void Bosish(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa117", kirish.Split('|')));

    [TestMethod]
    public void Xabar()
    {
        TaskRunner.Run("Vazifa117", "tamom");
        var tur = TaskRunner.Type("Vazifa117", "Tugma", "class");
        Assert.IsNotNull(tur.GetConstructor([typeof(string)]), "`public class Tugma(string matn)` konstruktori topilmadi.");
        var bos = tur.GetMethod("Bos", Type.EmptyTypes);
        var bosildi = tur.GetProperty("Bosildi");
        Assert.IsNotNull(bos, "`public void Bos()` topilmadi.");
        Assert.AreEqual(typeof(Action<string>), bosildi?.PropertyType, "`public Action<string>? Bosildi { get; set; }` bo'lsin.");
        var tugma = Activator.CreateInstance(tur, "sinov")!;
        Assert.AreEqual("sinov", tur.GetProperty("Matn")?.GetValue(tugma), "`Matn` konstruktordan olinsin.");
        bos.Invoke(tugma, null);
        List<string> keldi = [];
        bosildi!.SetValue(tugma, (Action<string>)keldi.Add);
        bos.Invoke(tugma, null);
        Assert.AreEqual("sinov", string.Join(",", keldi), "`Bos()` `Bosildi` ni bir marta, tugma matni bilan chaqirsin.");
        Assert.DoesNotContain("Console", TaskRunner.Source("Vazifa117", "Tugma.cs"), "`Tugma` ekranga o'zi yozmasin.");
    }
}

[TestClass]
public sealed class Vazifa118Tests
{
    [TestMethod]
    [DataRow("1 0 2|2 1 1|0 1 2", "0 1|2 0|Jami: 2", DisplayName = "README misoli")]
    [DataRow("1 2 1|2 1 2|2 1 2", "Jami: 0", DisplayName = "Joy yo'q")]
    [DataRow("0 0 0|0 1 0|0 0 0", "0 0|0 1|0 2|1 0|1 2|2 0|2 1|2 2|Jami: 8")]
    public void Boshlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa118", kirish.Split('|')));

    [TestMethod]
    public void Tanlash()
    {
        TaskRunner.Run("Vazifa118", "0 0 0", "0 0 0", "0 0 0");
        var tanla = TaskRunner.Type("Vazifa118", "Kompyuter", "static class").GetMethod("Tanla", [typeof(int[][])]);
        Assert.IsNotNull(tanla, "`public static (int Qator, int Ustun) Tanla(int[][] d)` topilmadi.");
        Assert.AreEqual(typeof((int, int)), tanla.ReturnType, "`Tanla` `(int Qator, int Ustun)` qaytarsin.");
        int[][] d = [[1, 0, 2], [2, 1, 1], [0, 1, 0]];
        HashSet<(int, int)> chiqdi = [];
        for(int i = 0; i < 300; i++)
        {
            chiqdi.Add(((int, int))tanla.Invoke(null, [d])!);
        }

        Assert.AreEqual("(0, 1) (2, 0) (2, 2)", string.Join(" ", chiqdi.Order()), "`Tanla` faqat bo'sh kataklarni, hammasini ham beradigan bo'lsin. `Next` ning yuqori chegarasi kirmaydi.");
        Assert.AreEqual("102211010", string.Concat(d.SelectMany(q => q)), "`Tanla` doskani o'zgartirmasin.");
    }
}

[TestClass]
public sealed class Vazifa119Tests
{
    [TestMethod]
    [DataRow("1 2 0|2 1 0|0 0 1", "X yutdi", DisplayName = "README misoli")]
    [DataRow("1 1 2|1 2 0|2 0 0", "O yutdi", DisplayName = "Ikkinchi diagonal")]
    [DataRow("0 2 1|1 2 0|1 2 0", "O yutdi", DisplayName = "Ustun")]
    [DataRow("0 0 0|0 0 0|0 0 0", "G'olib yo'q", DisplayName = "Bo'sh doska")]
    [DataRow("1 2 1|1 2 2|2 1 1", "G'olib yo'q", DisplayName = "Durang")]
    [DataRow("1 1 1|2 2 1|1 2 2", "X yutdi", DisplayName = "To'la doskada g'olib")]
    public void Natija(string kirish, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa119", kirish.Split('|')));

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void SakkizChiziq(int kim)
    {
        TaskRunner.Run("Vazifa119", "0 0 0", "0 0 0", "0 0 0");
        var golib = TaskRunner.Type("Vazifa119", "Oyin", "static class").GetMethod("Golib", [typeof(int[][])]);
        Assert.IsNotNull(golib, "`public static int Golib(int[][] d)` topilmadi.");
        foreach(var chiziq in new[] { "012", "345", "678", "036", "147", "258", "048", "246" })
        {
            int[][] d = [[0, 0, 0], [0, 0, 0], [0, 0, 0]];
            foreach(var katak in chiziq)
            {
                d[(katak - '0') / 3][(katak - '0') % 3] = kim;
            }

            Assert.AreEqual(kim, golib.Invoke(null, [d]), $"Chiziq topilmadi: {string.Join(" / ", d.Select(q => string.Join(" ", q)))}");
        }
    }
}

[TestClass]
public sealed class Vazifa120Tests
{
    [TestMethod]
    [DataRow("0 0|1 1|0 1|0 1|2 2|0 2", "Band|X X X|. O .|. . O|X yutdi", DisplayName = "README misoli")]
    [DataRow("0 0|0 2|1 0|1 1|2 2|2 0", "X . O|X O .|O . X|O yutdi", DisplayName = "O yutadi")]
    [DataRow("0 0|1 1|0 2|0 1|2 1|1 0|1 2|2 2|2 0", "X O X|O O X|X X O|Durang", DisplayName = "Durang")]
    [DataRow("0 0|0 1|0 2|1 0|1 2|1 1|2 0|2 1|2 2", "X O X|O O X|X O .|O yutdi", DisplayName = "Tugagach o'qimaydi")]
    [DataRow("0 0|0 1|1 1|0 2|1 2|1 0|2 1|2 0|2 2", "X O O|O X X|O X X|X yutdi", DisplayName = "Oxirgi yurishda yutish")]
    public void Oyin(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa120", kirish.Split('|')));
}

[TestClass]
public sealed class Vazifa121Tests
{
    [TestMethod]
    [DataRow("olma nok Olma uzum nok olma", "olma: 3|nok: 2|uzum: 1|Eng ko'p: olma", DisplayName = "README misoli")]
    [DataRow("  bir   ikki  IKKI bir ", "bir: 2|ikki: 2|Eng ko'p: bir", DisplayName = "Teng va bo'sh joylar")]
    [DataRow("a b b", "a: 1|b: 2|Eng ko'p: b")]
    [DataRow("   ", "So'z yo'q", DisplayName = "So'z yo'q")]
    public void Sozlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa121", kirish));

    [TestMethod]
    public void Lugat()
    {
        TaskRunner.Run("Vazifa121", "a");
        var sana = TaskRunner.Type("Vazifa121", "Sanoq", "static class").GetMethod("Sana", [typeof(string)]);
        Assert.IsNotNull(sana, "`public static Dictionary<string, int> Sana(string matn)` topilmadi.");
        Assert.AreEqual(typeof(Dictionary<string, int>), sana.ReturnType, "`Sana` `Dictionary<string, int>` qaytarsin.");
        var soni = (Dictionary<string, int>)sana.Invoke(null, ["Non suv non"])!;
        Assert.AreEqual("non=2 suv=1", string.Join(" ", soni.OrderBy(p => p.Key).Select(p => $"{p.Key}={p.Value}")));
    }
}

[TestClass]
public sealed class Vazifa122Tests
{
    [TestMethod]
    [DataRow("3 5 1 5 3", "5", DisplayName = "README misoli")]
    [DataRow("1 2 3 4", "Takror yo'q", DisplayName = "Takror yo'q")]
    [DataRow("0 7 0", "0", DisplayName = "Nol ham son")]
    [DataRow("-1 4 4 -1", "4")]
    public void Sonlar(string kirish, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa122", kirish));

    [TestMethod]
    public void Tezlik()
    {
        TaskRunner.Run("Vazifa122", "1 1");
        var metod = TaskRunner.Type("Vazifa122", "Takror", "static class").GetMethod("Birinchi", [typeof(int[])]);
        Assert.IsNotNull(metod, "`public static int? Birinchi(int[] sonlar)` topilmadi.");
        int[] sonlar = [.. Enumerable.Range(1, 100_000)];
        var ish = Task.Run(() => metod.Invoke(null, [sonlar]));
        Assert.IsTrue(ish.Wait(TimeSpan.FromSeconds(2)), "100 000 ta sonda juda sekin. Ichma-ich sikl o'rniga ko'rganingizni eslab qoling.");
        Assert.IsNull(ish.Result, "Takror yo'q, `null` qaytsin.");
    }
}

[TestClass]
public sealed class Vazifa123Tests
{
    [TestMethod]
    [DataRow("2 7 11 15", "9", "0 1", DisplayName = "README misoli")]
    [DataRow("3 2 4", "6", "1 2", DisplayName = "O'zini ikki marta olmaydi")]
    [DataRow("3 3", "6", "0 1", DisplayName = "Ikki bir xil son")]
    [DataRow("-5 10 1 8", "3", "0 3", DisplayName = "Manfiy son")]
    [DataRow("1 2 3", "100", "Topilmadi", DisplayName = "Juftlik yo'q")]
    public void Orinlar(string sonlar, string maqsad, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa123", sonlar, maqsad));

    [TestMethod]
    public void Tezlik()
    {
        TaskRunner.Run("Vazifa123", "1 2", "3");
        var metod = TaskRunner.Type("Vazifa123", "Juftlik", "static class").GetMethod("Top", [typeof(int[]), typeof(int)]);
        Assert.IsNotNull(metod, "`public static (int, int)? Top(int[] sonlar, int maqsad)` topilmadi.");
        int[] sonlar = [.. Enumerable.Range(1, 100_000)];
        var ish = Task.Run(() => metod.Invoke(null, [sonlar, -1]));
        Assert.IsTrue(ish.Wait(TimeSpan.FromSeconds(2)), "100 000 ta sonda juda sekin. Ichma-ich sikl o'rniga ko'rganingizni eslab qoling.");
        Assert.IsNull(ish.Result, "Juftlik yo'q, `null` qaytsin.");
    }
}

[TestClass]
public sealed class Vazifa124Tests
{
    [TestMethod]
    [DataRow("41.311081, 69.240562|-33.86,151.2|95, 10|salom|tamom", "shimol 41.311081, sharq 69.240562|janub 33.86, sharq 151.2|Chegaradan chiqdi|Xato yozilgan", DisplayName = "README misoli")]
    [DataRow("90,-180|0,0|-90.1,0|0,180.5|tamom", "shimol 90, g'arb 180|shimol 0, sharq 0|Chegaradan chiqdi|Chegaradan chiqdi", DisplayName = "Chegaralar")]
    [DataRow("41|1,2,3|a,2|tamom", "Xato yozilgan|Xato yozilgan|Xato yozilgan", DisplayName = "Buzuq matn")]
    public void Oqish(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa124", kirish.Split('|')));

    [TestMethod]
    public void Tekshiruv()
    {
        TaskRunner.Run("Vazifa124", "tamom");
        var tur = TaskRunner.Type("Vazifa124", "Koordinata", "record struct");
        var xato = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => Activator.CreateInstance(tur, -500.0, 0.0), "`new Koordinata(-500, 0)` xato bersin: boshlang'ich qiymat `init` dan o'tmaydi.");
        Assert.IsInstanceOfType<ArgumentOutOfRangeException>(xato.InnerException);
        var joy = Activator.CreateInstance(tur, 1.0, 2.0);
        Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => tur.GetProperty("Uzunlik")!.SetValue(joy, 200.0), "`with { Uzunlik = 200 }` ham xato bersin.");
    }

    [TestMethod]
    public void OzbekchaKompyuter()
    {
        TaskRunner.Run("Vazifa124", "tamom");
        var tur = TaskRunner.Type("Vazifa124", "Koordinata", "record struct");
        var oqi = tur.GetMethod("Oqi", [typeof(string)]);
        Assert.IsNotNull(oqi, "`public static Koordinata Oqi(string matn)` topilmadi.");
        var eski = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new("uz-Latn-UZ");
            Assert.AreEqual(41.5, tur.GetProperty("Kenglik")!.GetValue(oqi.Invoke(null, ["41.5, 69.25"])));
        }
        catch(System.Reflection.TargetInvocationException e)
        {
            Assert.Fail($"O'zbekcha kompyuterda `41.5` o'qilmadi ({e.InnerException?.GetType().Name}). `CultureInfo.InvariantCulture` kerak.");
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = eski;
        }
    }
}

[TestClass]
public sealed class Vazifa125Tests
{
    [TestMethod]
    [DataRow("41.311081, 69.240562/Bozor|41.326418, 69.235359/Nonvoy|41.312500, 69.243000/Kitob|41.305000, 69.250000/tamom", "Eng yaqin: Nonvoy, 258 m/1 km ichida: 1", DisplayName = "README misoli")]
    [DataRow("0, 0/A|0, 1/B|0, -0.5/tamom", "Eng yaqin: B, 55597 m/1 km ichida: 0", DisplayName = "Uzoqda")]
    [DataRow("41, 69/tamom", "Do'kon yo'q", DisplayName = "Do'kon yo'q")]
    public void Dokonlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('/'), TaskRunner.Run("Vazifa125", kirish.Split('/')));

    [TestMethod]
    [DataRow(41.311081, 69.240562, 41.311081, 69.240562, 0)]
    [DataRow(41.311081, 69.240562, 39.654167, 66.959722, 266_700)]
    [DataRow(0, 0, 0, 180, 20_015_087)]
    [DataRow(-33.86, 151.2, -33.86, -170, 3_560_000)]
    public void Masofa(double k1, double u1, double k2, double u2, double metr)
    {
        TaskRunner.Run("Vazifa125", "0, 0", "tamom");
        var tur = TaskRunner.Type("Vazifa125", "Koordinata", "record struct");
        var masofa = tur.GetMethod("Masofa", [tur]);
        Assert.IsNotNull(masofa, "`public double Masofa(Koordinata boshqa)` topilmadi.");
        var a = Activator.CreateInstance(tur, k1, u1);
        var b = Activator.CreateInstance(tur, k2, u2);
        var borish = (double)masofa.Invoke(a, [b])!;
        Assert.AreEqual(metr, borish, metr * 0.001 + 0.001, "Masofa noto'g'ri. Graduslar radianga o'tkazildimi?");
        Assert.AreEqual(borish, (double)masofa.Invoke(b, [a])!, 0.001, "Borish va qaytish teng bo'lsin.");
    }
}

[TestClass]
public sealed class Vazifa126Tests
{
    [TestMethod]
    [DataRow("1 4 7", "2 3 9 10", "1 2 3 4 7 9 10", DisplayName = "README misoli")]
    [DataRow("", "2 3", "2 3", DisplayName = "Birinchisi bo'sh")]
    [DataRow("-5 0", "", "-5 0", DisplayName = "Ikkinchisi bo'sh")]
    [DataRow("5 6", "1 2 5", "1 2 5 5 6", DisplayName = "Bir xil sonlar")]
    public void Royxatlar(string a, string b, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa126", a, b));

    [TestMethod]
    [DataRow(new[] { 1, 2, 3, 0, 0, 0 }, 3, new[] { 2, 5, 6 }, new[] { 1, 2, 2, 3, 5, 6 })]
    [DataRow(new[] { 4, 5, 6, 0, 0, 0 }, 3, new[] { 1, 2, 3 }, new[] { 1, 2, 3, 4, 5, 6 }, DisplayName = "b hammasidan kichik")]
    [DataRow(new[] { 0 }, 0, new[] { 1 }, new[] { 1 }, DisplayName = "a da son yo'q")]
    [DataRow(new[] { -3, -1, 0, 0 }, 2, new[] { -2, -2 }, new[] { -3, -2, -2, -1 }, DisplayName = "Manfiy sonlar")]
    public void Joyida(int[] a, int m, int[] b, int[] kutilgan)
    {
        TaskRunner.Run("Vazifa126", "1", "2");
        var metod = TaskRunner.Type("Vazifa126", "Royxat", "static class").GetMethod("Birlashtir", [typeof(int[]), typeof(int), typeof(int[])]);
        Assert.IsNotNull(metod, "`public static void Birlashtir(int[] a, int m, int[] b)` topilmadi.");
        int[] eski = [.. b];
        metod.Invoke(null, [a, m, b]);
        CollectionAssert.AreEqual(kutilgan, a, $"`a` da: {string.Join(" ", a)}. Kutilgan: {string.Join(" ", kutilgan)}.");
        CollectionAssert.AreEqual(eski, b, "`b` o'zgarmasin.");
    }
}

[TestClass]
public sealed class Vazifa127Tests
{
    [TestMethod]
    [DataRow("4 1 5 2", "3", DisplayName = "README misoli")]
    [DataRow("2 3", "1", DisplayName = "Birinchisi yo'q")]
    [DataRow("3 1 2", "4", DisplayName = "Oxirgisi yo'q")]
    [DataRow("1", "2", DisplayName = "Bitta bilet qolgan")]
    public void Biletlar(string kirish, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa127", kirish));

    [TestMethod]
    [DataRow(50_000, 777)]
    [DataRow(400_000, 399_999)]
    public void KopBilet(int n, int yoq)
    {
        TaskRunner.Run("Vazifa127", "1");
        var metod = TaskRunner.Type("Vazifa127", "Bilet", "static class").GetMethod("Yoqolgan", [typeof(int[])]);
        Assert.IsNotNull(metod, "`public static int Yoqolgan(int[] biletlar)` topilmadi.");
        int[] biletlar = [.. Enumerable.Range(1, n).Where(i => i != yoq).Reverse()];
        var ish = Task.Run(() => metod.Invoke(null, [biletlar]));
        Assert.IsTrue(ish.Wait(TimeSpan.FromSeconds(2)), $"{n} ta biletda juda sekin. Qidirmang, hisoblang.");
        Assert.AreEqual(yoq, ish.Result, $"{n} ta biletda noto'g'ri. Oraliqdagi hisob `int` ga sig'adimi?");
    }
}

[TestClass]
public sealed class Vazifa128Tests
{
    [TestMethod]
    [DataRow("1", "1 2 3;4 5 6", "4 1|5 2|6 3", DisplayName = "README misoli")]
    [DataRow("2", "1 2 3;4 5 6", "6 5 4|3 2 1", DisplayName = "Ikki marta")]
    [DataRow("-1", "1 2 3;4 5 6", "3 6|2 5|1 4", DisplayName = "Teskari tomonga")]
    [DataRow("0", "1 2;3 4", "1 2|3 4", DisplayName = "Burilmaydi")]
    [DataRow("1", "7 8 9", "7|8|9", DisplayName = "Bitta qator")]
    public void Rasmlar(string marta, string rasm, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa128", marta, rasm));

    [TestMethod]
    [DataRow(1, "4 1 5 2 6 3")]
    [DataRow(4, "1 2 3 4 5 6")]
    [DataRow(-6, "6 5 4 3 2 1", DisplayName = "Manfiy, 4 dan katta")]
    [DataRow(1_000_000_001, "4 1 5 2 6 3", DisplayName = "Milliard bir marta")]
    [DataRow(int.MinValue, "1 2 3 4 5 6", DisplayName = "Eng kichik int")]
    public void KopMarta(int marta, string javob)
    {
        TaskRunner.Run("Vazifa128", "0", "1");
        var metod = TaskRunner.Type("Vazifa128", "Rasm", "static class").GetMethod("Bur", [typeof(int[,]), typeof(int)]);
        Assert.IsNotNull(metod, "`public static int[,] Bur(int[,] a, int marta)` topilmadi.");
        int[,] a = { { 1, 2, 3 }, { 4, 5, 6 } };
        var ish = Task.Run(() => (int[,])metod.Invoke(null, [a, marta])!);
        Assert.IsTrue(ish.Wait(TimeSpan.FromSeconds(2)), $"marta = {marta} da juda sekin.");
        Assert.AreEqual(javob, string.Join(" ", ish.Result.Cast<int>()), $"marta = {marta} da natija noto'g'ri.");
        Assert.AreEqual("1 2 3 4 5 6", string.Join(" ", a.Cast<int>()), "Berilgan jadval o'zgarmasin.");
        Assert.AreNotSame(a, ish.Result, "Natija yangi jadval bo'lsin.");
    }
}

[TestClass]
public sealed class Vazifa129Tests
{
    [TestMethod]
    [DataRow("2 7 6;9 5 1;4 3 8", "Sehrli: 15", DisplayName = "README misoli")]
    [DataRow("5", "Sehrli: 5", DisplayName = "Bitta katak")]
    [DataRow("1 2 3;3 1 2;2 3 1", "Sehrli emas", DisplayName = "Birinchi diagonal buzilgan")]
    [DataRow("1 2 3;2 3 1;3 1 2", "Sehrli emas", DisplayName = "Ikkinchi diagonal buzilgan")]
    [DataRow("1 1 1;1 1 1;1 1 2", "Sehrli emas", DisplayName = "Oxirgi qator buzilgan")]
    [DataRow("0 3 0;0 1 2;2 -1 2", "Sehrli emas", DisplayName = "Ustunlar buzilgan")]
    public void Kvadratlar(string jadval, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa129", jadval));

    [TestMethod]
    public void KvadratEmas()
    {
        TaskRunner.Run("Vazifa129", "5");
        var metod = TaskRunner.Type("Vazifa129", "Kvadrat", "static class").GetMethod("Sehrlimi", [typeof(int[,])]);
        Assert.IsNotNull(metod, "`public static bool Sehrlimi(int[,] a)` topilmadi.");
        Assert.AreEqual(false, metod.Invoke(null, [new int[,] { { 1, 1, 1 }, { 1, 1, 1 } }]), "2 x 3 jadval kvadrat emas.");
        Assert.AreEqual(false, metod.Invoke(null, [new int[,] { { 1, 1 }, { 1, 1 }, { 1, 1 } }]), "3 x 2 jadval kvadrat emas.");
    }
}

[TestClass]
public sealed class Vazifa130Tests
{
    [TestMethod]
    [DataRow("Ali Vali Gani Ali", "Gani Lola Ali", "Ikkalasi: Ali Gani|Faqat futbol: Vali|Bittasi: 2|Jami: 4", DisplayName = "README misoli")]
    [DataRow("Zuhra Bek", "Olim", "Ikkalasi: yo'q|Faqat futbol: Bek Zuhra|Bittasi: 3|Jami: 3", DisplayName = "Umumiy bola yo'q")]
    [DataRow("Olim Bek", "Bek Olim Bek", "Ikkalasi: Bek Olim|Faqat futbol: yo'q|Bittasi: 0|Jami: 2", DisplayName = "Bir xil ro'yxatlar")]
    [DataRow("", "Lola Ali", "Ikkalasi: yo'q|Faqat futbol: yo'q|Bittasi: 2|Jami: 2", DisplayName = "Futbolda hech kim yo'q")]
    [DataRow("Ali", "", "Ikkalasi: yo'q|Faqat futbol: Ali|Bittasi: 1|Jami: 1", DisplayName = "Shaxmatda hech kim yo'q")]
    public void Togaraklar(string futbol, string shaxmat, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa130", futbol, shaxmat));

    [TestMethod]
    public void AsliOzgarmaydi()
    {
        TaskRunner.Run("Vazifa130", "Ali", "Ali");
        var metod = TaskRunner.Type("Vazifa130", "Togarak", "static class").GetMethod("Ikkalasi", [typeof(HashSet<string>), typeof(HashSet<string>)]);
        Assert.IsNotNull(metod, "`public static HashSet<string> Ikkalasi(HashSet<string> a, HashSet<string> b)` topilmadi.");
        HashSet<string> a = ["Ali", "Vali"];
        HashSet<string> b = ["Vali", "Lola"];
        var natija = (HashSet<string>)metod.Invoke(null, [a, b])!;
        Assert.AreEqual("Vali", string.Join(" ", natija.Order()), "Umumiy ismlar noto'g'ri.");
        Assert.AreEqual("Ali Vali", string.Join(" ", a.Order()), "Birinchi to'plam o'zgarib qoldi.");
        Assert.AreEqual("Lola Vali", string.Join(" ", b.Order()), "Ikkinchi to'plam o'zgarib qoldi.");
    }
}

[TestClass]
public sealed class Vazifa131Tests
{
    [TestMethod]
    [DataRow("OTCPO", 1, "Kataklar: 4|Oxiri: 1, 0", DisplayName = "README misoli")]
    [DataRow("", 1, "Kataklar: 1|Oxiri: 0, 0", DisplayName = "Buyruq yo'q")]
    [DataRow("CCPP", 1, "Kataklar: 5|Oxiri: -2, -2", DisplayName = "Manfiy tomonga")]
    [DataRow("OC", 50, "Kataklar: 2|Oxiri: 0, 0", DisplayName = "Oldinga va orqaga")]
    [DataRow("OT", 50_000, "Kataklar: 100001|Oxiri: 50000, 50000", DisplayName = "100 000 qadam")]
    public void Yollar(string buyruq, int marta, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa131", string.Concat(Enumerable.Repeat(buyruq, marta))));

    [TestMethod]
    public void Tenglik()
    {
        TaskRunner.Run("Vazifa131", "");
        var tur = TaskRunner.Type("Vazifa131", "Nuqta", "class");
        Assert.IsTrue(tur.IsClass && tur.GetMethod("<Clone>$") is null, "`Nuqta` oddiy `class` bo'lsin, `record` yoki `struct` emas.");
        Assert.IsNotNull(tur.GetConstructor([typeof(int), typeof(int)]), "`Nuqta(int x, int y)` konstruktori topilmadi.");
        Assert.IsFalse(tur.GetProperties().Any(p => p.CanWrite), "`X` va `Y` faqat o'qilsin: `{ get; }`.");
        object Yangi(int x, int y) => Activator.CreateInstance(tur, x, y)!;
        Assert.IsTrue(Yangi(3, -4).Equals(Yangi(3, -4)), "(3, -4) va (3, -4) teng bo'lsin.");
        Assert.IsFalse(Yangi(3, 4).Equals(Yangi(3, 5)), "Y har xil: teng emas.");
        Assert.IsFalse(Yangi(3, 4).Equals(Yangi(5, 4)), "X har xil: teng emas.");
        Assert.IsFalse(Yangi(3, 4).Equals(null), "`null` bilan teng emas.");
        Assert.IsFalse(Yangi(3, 4).Equals("3, 4"), "Matn bilan teng emas.");
        Assert.AreEqual(Yangi(3, -4).GetHashCode(), Yangi(3, -4).GetHashCode(), "Teng nuqtalarning hash qiymati bir xil bo'lsin.");
        var hashlar = Enumerable.Range(0, 10_000).Select(i => Yangi(i / 100, i % 100).GetHashCode()).Distinct().Count();
        Assert.IsGreaterThan(9_000, hashlar, "Hash juda ko'p takrorlanyapti. `HashCode.Combine(X, Y)` ni ko'ring.");
    }
}

[TestClass]
public sealed class Vazifa132Tests
{
    [TestMethod]
    [DataRow("Ali;+998 90 123-45-67|Vali;91 000 00 01|Gani;901234567", "Gani: bu raqam Ali da bor|Jami: 2", DisplayName = "README misoli")]
    [DataRow("Ali;998901234567|Vali;90 123 45 67|Gani;(90) 123-45-67", "Vali: bu raqam Ali da bor|Gani: bu raqam Ali da bor|Jami: 1", DisplayName = "Uch xil yozuv")]
    [DataRow("Ali;901234567|Ali;901234568", "Jami: 2", DisplayName = "Ismi bir xil, raqami boshqa")]
    [DataRow("Ali;101|Vali;1-01|Gani;102", "Vali: bu raqam Ali da bor|Jami: 2", DisplayName = "Qisqa raqamlar")]
    public void Daftarlar(string yozuvlar, string javob)
    {
        string[] qatorlar = yozuvlar.Split('|');
        TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa132", [$"{qatorlar.Length}", .. qatorlar]));
    }

    [TestMethod]
    public void Qoida()
    {
        TaskRunner.Run("Vazifa132", "0");
        var tur = TaskRunner.Type("Vazifa132", "RaqamQoidasi", "class");
        var qoida = Activator.CreateInstance(tur) as IEqualityComparer<string>;
        Assert.IsNotNull(qoida, "`RaqamQoidasi : IEqualityComparer<string>` bo'lsin.");
        Assert.IsTrue(qoida.Equals("+998 90 123-45-67", "901234567"), "Bir raqam, turlicha yozilgan.");
        Assert.IsFalse(qoida.Equals("901234567", "901234568"), "Oxirgi raqami boshqa.");
        Assert.IsTrue(qoida.Equals(null, null), "Ikkalasi `null` bo'lsa, `true`.");
        Assert.IsFalse(qoida.Equals(null, "901234567"), "Bittasi `null` bo'lsa, `false`.");
        Assert.IsFalse(qoida.Equals("901234567", null), "Bittasi `null` bo'lsa, `false`.");
        Assert.AreEqual(qoida.GetHashCode("+998 90 123-45-67"), qoida.GetHashCode("901234567"), "Teng raqamlarning hash qiymati bir xil bo'lsin.");
        Assert.AreNotEqual(qoida.GetHashCode("901234567"), qoida.GetHashCode("901234568"), "Har xil raqamga har xil hash bering, aks holda daftar sekinlashadi.");
    }
}

[TestClass]
public sealed class Vazifa133Tests
{
    [TestMethod]
    [DataRow("-5, buzuq, -2,, -9", "O'lchovlar: 3|Eng issig'i: -2|Eng sovug'i: -9", DisplayName = "README misoli")]
    [DataRow("buzuq", "O'lchovlar: 0|Eng issig'i: yo'q|Eng sovug'i: yo'q", DisplayName = "Bitta ham son yo'q")]
    [DataRow("0", "O'lchovlar: 1|Eng issig'i: 0|Eng sovug'i: 0", DisplayName = "Nol ham o'lchov")]
    [DataRow("12,30,7,30", "O'lchovlar: 4|Eng issig'i: 30|Eng sovug'i: 7", DisplayName = "Hammasi musbat")]
    public void Kundalik(string qator, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa133", qator));

    [TestMethod]
    public void KirishYoq()
        => TaskRunner.Lines(["O'lchovlar: 0", "Eng issig'i: yo'q", "Eng sovug'i: yo'q"], TaskRunner.Run("Vazifa133"));

    [TestMethod]
    public void Metodlar()
    {
        TaskRunner.Run("Vazifa133", "1");
        var tur = TaskRunner.Type("Vazifa133", "Haroratlar", "static class");
        System.Reflection.MethodInfo Metod(string nom, Type qaytaradi, params Type[] kirish)
        {
            var metod = tur.GetMethod(nom, kirish);
            Assert.IsNotNull(metod, $"`{nom}` metodi topilmadi.");
            Assert.AreEqual(qaytaradi, metod.ReturnType, $"`{nom}` boshqa tur qaytaryapti.");
            Assert.IsTrue(metod.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false), $"`{nom}` extension emas: birinchi parametrda `this` yo'q.");
            return metod;
        }

        var olish = Metod("Sonlar", typeof(int), typeof(string), typeof(int[]).MakeByRefType());
        object?[] kirish = [null, null];
        Assert.AreEqual(0, olish.Invoke(null, kirish), "Matn `null` bo'lsa, 0 qaytsin.");
        Assert.AreEqual("", string.Join(" ", (int[])kirish[1]!), "Matn `null` bo'lsa, massiv bo'sh bo'lsin.");
        kirish = ["4, x, -1", null];
        Assert.AreEqual(2, olish.Invoke(null, kirish), "Sonlar nechtaligi noto'g'ri.");
        Assert.AreEqual("4 -1", string.Join(" ", (int[])kirish[1]!), "Sonlar matndagi tartibda bo'lsin.");

        int[] sonlar = [4, -1, 9, 2];
        foreach(var (nom, javob) in new[] { ("EngKattasi", 9), ("EngKichigi", -1) })
        {
            var metod = Metod(nom, typeof(int?), typeof(int[]));
            Assert.AreEqual(javob, metod.Invoke(null, [sonlar]), $"`{nom}` noto'g'ri.");
            Assert.IsNull(metod.Invoke(null, [Array.Empty<int>()]), $"`{nom}`: bo'sh massivda `null` qaytsin.");
            Assert.IsNull(metod.Invoke(null, [null]), $"`{nom}`: massiv `null` bo'lsa, `null` qaytsin.");
        }

        Assert.AreEqual("4 -1 9 2", string.Join(" ", sonlar), "Berilgan massiv o'zgarib qoldi.");
    }
}

[TestClass]
public sealed class Vazifa134Tests
{
    [TestMethod]
    [DataRow("12 olma 5 nok -3", "Qutilar: 5|Sonlar: 12, 5, -3|Yig'indi: 14", DisplayName = "README misoli")]
    [DataRow("olma nok", "Qutilar: 2|Sonlar: yo'q|Yig'indi: 0", DisplayName = "Bitta ham son yo'q")]
    [DataRow("  7   non  ", "Qutilar: 2|Sonlar: 7|Yig'indi: 7", DisplayName = "Ortiqcha bo'sh joylar")]
    [DataRow("5 -5 12a", "Qutilar: 3|Sonlar: 5, -5|Yig'indi: 0", DisplayName = "Yig'indi nol, lekin sonlar bor")]
    public void Ombor(string qator, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa134", qator));

    [TestMethod]
    public void Metodlar()
    {
        TaskRunner.Run("Vazifa134", "1");
        var tur = TaskRunner.Type("Vazifa134", "EskiOmbor", "static class");
        var yig = tur.GetMethod("Yig", [typeof(string)]);
        Assert.IsNotNull(yig, "`Yig(string)` metodi topilmadi.");
        Assert.AreEqual(typeof(System.Collections.ArrayList), yig.ReturnType, "`Yig` `ArrayList` qaytarsin.");
        var qutilar = (System.Collections.ArrayList)yig.Invoke(null, ["8 non 2"])!;
        CollectionAssert.AreEqual(new object[] { 8, "non", 2 }, qutilar, "`Yig`: son `int`, so'z `string` bo'lib, o'z tartibida tushsin.");

        var sonlar = tur.GetMethod("Sonlar", [typeof(System.Collections.ArrayList)]);
        Assert.IsNotNull(sonlar, "`Sonlar(ArrayList)` metodi topilmadi.");
        Assert.AreEqual(typeof(List<int>), sonlar.ReturnType, "`Sonlar` `List<int>` qaytarsin.");
        object?[] aralash = [4, null, "9", 7L, -1];
        var eski = new System.Collections.ArrayList(aralash);
        try
        {
            CollectionAssert.AreEqual(new List<int> { 4, -1 }, (List<int>)sonlar.Invoke(null, [eski])!, "`Sonlar` faqat `int` larni olsin: `null`, `string` va `long` tashlab ketiladi.");
        }
        catch(System.Reflection.TargetInvocationException e)
        {
            Assert.Fail($"`Sonlar` xato bilan to'xtadi: {e.InnerException?.GetType().Name}. Qutini ochishdan oldin ichida nima borligini `is` bilan so'rang.");
        }

        CollectionAssert.AreEqual(aralash, eski, "Berilgan `ArrayList` o'zgarib qoldi.");
    }
}

[TestClass]
public sealed class Vazifa135Tests
{
    [TestMethod]
    [DataRow("10 100 1000", "10: 4|100: 25|1000: 168", DisplayName = "README misoli")]
    [DataRow("2 3 1", "2: 0|3: 1|1: 0", DisplayName = "Juda kichik sonlar")]
    [DataRow("100000 5", "100000: 9592|5: 2", DisplayName = "Kiritilgan tartib saqlanadi")]
    public void Navbat(string qator, string javob)
        => TaskRunner.Lines(["Hisob boshlandi", .. javob.Split('|')], TaskRunner.Run("Vazifa135", qator));

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Qotmaydi()
    {
        TaskRunner.Run("Vazifa135", "10");
        var metod = TaskRunner.Type("Vazifa135", "Tub", "static class").GetMethod("SanaAsync", [typeof(int)]);
        Assert.IsNotNull(metod, "`public static Task<int> SanaAsync(int n)` topilmadi.");
        Assert.AreEqual(typeof(Task<int>), metod.ReturnType, "`SanaAsync` `Task<int>` qaytarsin.");
        var ish = (Task<int>)metod.Invoke(null, [3_000_000])!;
        Assert.IsFalse(ish.IsCompleted, "`SanaAsync` hisob tugaguncha dasturni qotirib turdi. Og'ir hisobni `Task.Run` ga bering.");
        Assert.AreEqual(216_816, await ish, "3 000 000 dan kichik tub sonlar soni noto'g'ri.");
    }
}

[TestClass]
public sealed class Vazifa136Tests
{
    [TestMethod]
    [DataRow("Toshkent Buxoro Namangan", "Toshkent: 18|Buxoro: 16|Namangan: 18|Eng issiq: Toshkent", DisplayName = "README misoli")]
    [DataRow("Xiva", "Xiva: 14|Eng issiq: Xiva", DisplayName = "Bitta shahar")]
    [DataRow("Xiva Samarqand Nukus", "Xiva: 14|Samarqand: 19|Nukus: 15|Eng issiq: Samarqand", DisplayName = "Eng issig'i o'rtada")]
    public void Shaharlar(string qator, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa136", qator));

    [TestMethod]
    public async Task Birga()
    {
        TaskRunner.Run("Vazifa136", "Xiva");
        var tur = TaskRunner.Type("Vazifa136", "ObHavo", "static class");
        var olish = tur.GetMethod("Olish", [typeof(string)]);
        Assert.IsNotNull(olish, "`public static async Task<int> Olish(string shahar)` topilmadi.");
        Assert.AreEqual(typeof(Task<int>), olish.ReturnType, "`Olish` `Task<int>` qaytarsin.");
        var bitta = (Task<int>)olish.Invoke(null, ["Samarqand"])!;
        Assert.IsFalse(bitta.IsCompleted, "`Olish` dasturni qotirib turibdi. `Thread.Sleep` emas, `await Task.Delay(...)`.");
        Assert.AreEqual(19, await bitta);
        Assert.DoesNotContain("Thread.Sleep", TaskRunner.Source("Vazifa136", "ObHavo.cs"), "`Thread.Sleep` ishchini band qilib turadi. `await Task.Delay(...)` yozing.");

        var hammasi = tur.GetMethod("Hammasi", [typeof(string[])]);
        Assert.IsNotNull(hammasi, "`public static async Task<int[]> Hammasi(string[] shaharlar)` topilmadi.");
        Assert.AreEqual(typeof(Task<int[]>), hammasi.ReturnType, "`Hammasi` `Task<int[]>` qaytarsin.");
        // 14, 13, ... 7 letters: 4200 ms one by one, 700 ms together.
        var nomlar = Enumerable.Range(0, 8).Select(i => new string('a', 14 - i)).ToArray();
        var soat = System.Diagnostics.Stopwatch.StartNew();
        var javob = await (Task<int[]>)hammasi.Invoke(null, [nomlar])!;
        CollectionAssert.AreEqual(new[] { 24, 23, 22, 21, 20, 19, 18, 17 }, javob, "Javoblar berilgan tartibda bo'lsin.");
        Assert.IsGreaterThan(600, soat.ElapsedMilliseconds, "`Olish` har harf uchun 50 millisekund kutsin.");
        Assert.IsLessThan(2_500, soat.ElapsedMilliseconds, "Shaharlar bittadan so'ralyapti. Hammasini boshlab, keyin `await Task.WhenAll(...)`.");
    }
}

[TestClass]
public sealed class Vazifa137Tests
{
    [TestMethod]
    [DataRow("3 5", "1-urinish: xato|2-urinish: xato|3-urinish: yuborildi", DisplayName = "README misoli")]
    [DataRow("4 2", "1-urinish: xato|2-urinish: xato|Yuborilmadi", DisplayName = "Urinishlar yetmadi")]
    [DataRow("1 3", "1-urinish: yuborildi", DisplayName = "Birinchi urinishda")]
    [DataRow("2 2", "1-urinish: xato|2-urinish: yuborildi", DisplayName = "Oxirgi urinishda")]
    public void Urinishlar(string qator, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa137", qator));

    [TestMethod]
    [Timeout(10_000, CooperativeCancellation = true)]
    public async Task Metod()
    {
        TaskRunner.Run("Vazifa137", "1 1");
        var metod = TaskRunner.Type("Vazifa137", "Urinish", "static class").GetMethod("Bajar", [typeof(Func<int, Task>), typeof(int)]);
        Assert.IsNotNull(metod, "`public static async Task<int> Bajar(Func<int, Task> ish, int marta)` topilmadi.");
        Assert.AreEqual(typeof(Task<int>), metod.ReturnType, "`Bajar` `Task<int>` qaytarsin.");

        List<int> raqamlar = [];
        Func<int, Task> uchinchida = async raqam =>
        {
            raqamlar.Add(raqam);
            await Task.Delay(20);
            if(raqam < 3) throw new InvalidOperationException($"{raqam}");
        };
        var natija = await (Task<int>)metod.Invoke(null, [uchinchida, 5])!;
        Assert.AreEqual(3, natija, "`Bajar` muvaffaqiyatli urinish raqamini qaytarsin. `ish(...)` oldida `await` bormi?");
        Assert.AreEqual("1, 2, 3", string.Join(", ", raqamlar), "`ish` 1, 2, 3 raqamlari bilan chaqirilsin, muvaffaqiyatdan keyin boshqa chaqirilmasin.");

        raqamlar.Clear();
        var xato = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => (Task<int>)metod.Invoke(null, [uchinchida, 2])!, "Hamma urinish xato bersa, oxirgi xato tashqariga chiqsin.");
        Assert.AreEqual("2", xato.Message, "Oxirgi urinishning xatosi chiqsin.");
        Assert.HasCount(2, raqamlar, "`marta` dan ko'p yoki kam urinildi.");
    }
}

[TestClass]
public sealed class Vazifa138Tests
{
    [TestMethod]
    [DataRow("2|Olma nok olma|nok OLMA uzum", "olma: 3|nok: 2|uzum: 1", DisplayName = "README misoli")]
    [DataRow("1|b a  c a", "a: 2|b: 1|c: 1", DisplayName = "Teng bo'lsa alifbo, ortiqcha bo'sh joy")]
    [DataRow("3|bir|Bir|BIR", "bir: 3", DisplayName = "Uch matnda bitta so'z")]
    public void Sozlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa138", kirish.Split('|')));

    [TestMethod]
    [Timeout(30_000, CooperativeCancellation = true)]
    public async Task Yoqolmaydi()
    {
        TaskRunner.Run("Vazifa138", "1", "a");
        var metod = TaskRunner.Type("Vazifa138", "Sanagich", "static class").GetMethod("Sana", [typeof(string[])]);
        Assert.IsNotNull(metod, "`Sana(string[])` metodi topilmadi.");
        Assert.AreEqual(typeof(Task<System.Collections.Concurrent.ConcurrentDictionary<string, int>>), metod.ReturnType,
            "`Sana` `Task<ConcurrentDictionary<string, int>>` qaytarsin.");
        var matn = string.Join(' ', Enumerable.Repeat("olma Nok", 50_000));
        var ish = (Task<System.Collections.Concurrent.ConcurrentDictionary<string, int>>)metod.Invoke(null, [Enumerable.Repeat(matn, 8).ToArray()])!;
        var sanoq = await ish;
        Assert.HasCount(2, sanoq, "Lug'atda faqat `olma` va `nok` bo'lsin.");
        const string maslahat = "So'zlar yo'qolyapti. O'qib, keyin yozish ikki alohida amal: `AddOrUpdate` ishlating.";
        Assert.AreEqual(400_000, sanoq["olma"], maslahat);
        Assert.AreEqual(400_000, sanoq["nok"], maslahat);
    }
}

[TestClass]
public sealed class Vazifa139Tests
{
    private const long KattaTub = 999_999_999_999_999_989;

    [TestMethod]
    [DataRow("91 2000", "Eng kichik bo'luvchi: 7", DisplayName = "README misoli")]
    [DataRow("97 2000", "Tub son", DisplayName = "Tub son")]
    [DataRow("2 2000", "Tub son", DisplayName = "Eng kichik tub")]
    [DataRow("999999999999999989 100", "Ulgurmadi", DisplayName = "Vaqt yetmadi")]
    public void Qidiruv(string qator, string javob)
        => TaskRunner.Lines([javob], TaskRunner.Run("Vazifa139", qator));

    [TestMethod]
    [Timeout(20_000, CooperativeCancellation = true)]
    public async Task Toxtaydi()
    {
        TaskRunner.Run("Vazifa139", "4 2000");
        var metod = TaskRunner.Type("Vazifa139", "Qidiruv", "static class").GetMethod("Boluvchi", [typeof(long), typeof(CancellationToken)]);
        Assert.IsNotNull(metod, "`public static Task<long> Boluvchi(long son, CancellationToken token)` topilmadi.");
        Assert.AreEqual(typeof(Task<long>), metod.ReturnType, "`Boluvchi` `Task<long>` qaytarsin.");
        Assert.AreEqual(3, await (Task<long>)metod.Invoke(null, [21L, CancellationToken.None])!);

        using CancellationTokenSource manba = new();
        var chaqiruv = Task.Run(() => (Task<long>)metod.Invoke(null, [KattaTub, manba.Token])!);
        await Task.Delay(200);
        Assert.IsFalse(chaqiruv.IsCompleted, "Bu tub sonni 200 millisekundda tekshirib bo'lmaydi: javob noto'g'ri.");
        await manba.CancelAsync();
        var birinchi = await Task.WhenAny(chaqiruv, Task.Delay(1_000));
        Assert.AreSame(chaqiruv, birinchi, "Bekor qilindi, lekin hisob davom etyapti. Sikl ichida `token.ThrowIfCancellationRequested()` bormi?");
        await Assert.ThrowsAsync<OperationCanceledException>(() => chaqiruv, "Bekor qilinganda `OperationCanceledException` chiqsin.");
    }

    [TestMethod]
    public void Qotmaydi()
    {
        TaskRunner.Run("Vazifa139", "4 2000");
        var metod = TaskRunner.Type("Vazifa139", "Qidiruv", "static class").GetMethod("Boluvchi", [typeof(long), typeof(CancellationToken)]);
        Assert.IsNotNull(metod, "`public static Task<long> Boluvchi(long son, CancellationToken token)` topilmadi.");
        using CancellationTokenSource manba = new(3_000);
        var ish = (Task<long>)metod.Invoke(null, [KattaTub, manba.Token])!;
        Assert.IsFalse(ish.IsCompleted, "`Boluvchi` hisob tugaguncha qaytmadi. Hisobni `Task.Run` ga bering.");
        manba.Cancel();
    }
}

[TestClass]
public sealed class Vazifa140Tests
{
    [TestMethod]
    [DataRow("dars.mp4|KIRISH.MP4|izoh.txt|Makefile", "(kengaytmasiz): 1|.mp4: 2|.txt: 1|Jami: 4", DisplayName = "README misoli")]
    [DataRow("", "Jami: 0", DisplayName = "Bo'sh papka")]
    [DataRow("b.zip|a.tar.gz|c.cs|ichki/yashirin.txt", ".cs: 1|.gz: 1|.zip: 1|Jami: 3", DisplayName = "Ichki papkaga kirilmaydi")]
    public void Papka(string fayllar, string javob)
    {
        var papka = Directory.CreateTempSubdirectory("vazifa 140 ").FullName;
        try
        {
            var yollar = fayllar.Split('|', StringSplitOptions.RemoveEmptyEntries).Select(f => Path.Combine(papka, f)).ToArray();
            foreach(var yol in yollar)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(yol)!);
                File.WriteAllText(yol, "x");
            }

            TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa140", papka));
            var tuz = TaskRunner.Type("Vazifa140", "Hisobot", "static class").GetMethod("Tuz", [typeof(string)]);
            Assert.IsNotNull(tuz, "`public static string[] Tuz(string papka)` topilmadi.");
            Assert.AreEqual(typeof(string[]), tuz.ReturnType, "`Tuz` `string[]` qaytarsin.");
            TaskRunner.Lines(javob.Split('|'), (string[])tuz.Invoke(null, [papka])!);
            Assert.IsTrue(yollar.All(File.Exists), "Dastur fayllarni o'chirib yoki ko'chirib yubordi.");
        }
        finally
        {
            Directory.Delete(papka, true);
        }
    }

    [TestMethod]
    public void Topilmadi()
        => TaskRunner.Lines(["Papka topilmadi"], TaskRunner.Run("Vazifa140", Path.Combine(Path.GetTempPath(), Path.GetRandomFileName())));
}

[TestClass]
public sealed class Vazifa141Tests
{
    [TestMethod]
    public void Versiya()
    {
        var natija = TaskRunner.Run("Vazifa141");
        Assert.HasCount(1, natija, "Bitta qator chiqsin.");
        TaskRunner.Has(natija[0], @"^dotnet versiyasi: \d+\.\d+\.\d+\S*$", $"Kutilgan ko'rinish: `dotnet versiyasi: 10.0.100`. Sizda: `{natija[0]}`");
    }

    [TestMethod]
    [Timeout(60_000, CooperativeCancellation = true)]
    public async Task Metod()
    {
        TaskRunner.Run("Vazifa141");
        var metod = TaskRunner.Type("Vazifa141", "Buyruq", "static class").GetMethod("Natija", [typeof(string), typeof(string[])]);
        Assert.IsNotNull(metod, "`public static async Task<string> Natija(string dastur, string[] argumentlar)` topilmadi.");
        Assert.AreEqual(typeof(Task<string>), metod.ReturnType, "`Natija` `Task<string>` qaytarsin.");
        Task<string> Chaqir(params string[] argumentlar) => Task.Run(() => (Task<string>)metod.Invoke(null, ["dotnet", argumentlar])!);

        var papka = Directory.CreateTempSubdirectory("vazifa 141 ").FullName;
        try
        {
            // MSBuild prints one property: a cheap way to get any text from a real program.
            var uzun = new string('a', 300_000);
            var fayl = Path.Combine(papka, "salom dunyo.proj");
            File.WriteAllText(fayl, $"<Project><PropertyGroup><Qisqa>Assalomu alaykum</Qisqa><Uzun>{uzun}</Uzun></PropertyGroup></Project>");

            Assert.AreEqual("Assalomu alaykum", await Chaqir("msbuild", fayl, "-getProperty:Qisqa"));
            var ish = Chaqir("msbuild", fayl, "-getProperty:Uzun");
            Assert.AreSame(ish, await Task.WhenAny(ish, Task.Delay(20_000)), "Uzun javobda dastur qotib qoldi. Avval `ReadToEndAsync`, keyin `WaitForExitAsync`.");
            Assert.AreEqual(uzun.Length, (await ish).Length, "Uzun javob to'liq o'qilmadi.");
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => Chaqir("msbuild", Path.Combine(papka, "yoq.proj")),
                "Chiqish kodi 0 bo'lmasa, `InvalidOperationException` chiqsin.");
        }
        finally
        {
            Directory.Delete(papka, true);
        }
    }
}

[TestClass]
public sealed class Vazifa142Tests
{
    [TestMethod]
    [DataRow("20.5|out_time=N/A|progress=continue|out_time=00:00:05.125000|progress=continue|out_time=00:00:20.600000|progress=end", "25%|100%|Tayyor", DisplayName = "README misoli")]
    [DataRow("3600|fps=30|out_time=00:59:59.000000|out_time_ms=5|progress=end", "99%|Tayyor", DisplayName = "Bir soatlik video, begona qatorlar")]
    [DataRow("10|progress=end", "Tayyor", DisplayName = "Foizsiz")]
    public void Oqim(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa142", kirish.Split('|')));

    [TestMethod]
    public void Metod()
    {
        TaskRunner.Run("Vazifa142", "10", "progress=end");
        TaskRunner.Has(TaskRunner.Source("Vazifa142"), "InvariantCulture", "Davomiylikni `CultureInfo.InvariantCulture` bilan o'qing: o'zbekcha kompyuterda `20.5` xato beradi.");
        var metod = TaskRunner.Type("Vazifa142", "Foiz", "static class").GetMethod("Hisobla", [typeof(string), typeof(double)]);
        Assert.IsNotNull(metod, "`public static double? Hisobla(string qator, double jami)` topilmadi.");
        Assert.AreEqual(typeof(double?), metod.ReturnType, "`Hisobla` `double?` qaytarsin.");
        double? Foiz(string qator, double jami) => (double?)metod.Invoke(null, [qator, jami]);

        Assert.AreEqual(12.5, Foiz("out_time=00:00:02.500000", 20)!.Value, 0.0001, "Kasri tashlanmasin.");
        Assert.AreEqual(100, Foiz("out_time=00:00:09.000000", 8)!.Value, 0.0001, "100 dan oshmasin.");
        Assert.AreEqual(0, Foiz("out_time=-00:00:00.020000", 8)!.Value, 0.0001, "0 dan kamaymasin.");
        foreach(var begona in new[] { "out_time=N/A", "progress=continue", "out_time_ms=500", "", "time=00:00:01" })
        {
            Assert.IsNull(Foiz(begona, 10), $"`{begona}` uchun `null` qaytsin.");
        }
    }
}

[TestClass]
public sealed class Vazifa143Tests
{
    [TestMethod]
    [DataRow("10|20|tamom", "<sonlar>|10|20|</sonlar>|Jami: 30", DisplayName = "README misoli")]
    [DataRow("tamom", "<sonlar>|</sonlar>|Jami: 0", DisplayName = "Son yo'q")]
    [DataRow("10|olma|5|tamom", "<sonlar>|10|</sonlar>|Xato: son emas", DisplayName = "Xato bo'lsa ham yopiladi")]
    [DataRow("-7|3|tamom", "<sonlar>|-7|3|</sonlar>|Jami: -4", DisplayName = "Manfiy son")]
    public void Sonlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa143", kirish.Split('|')));

    [TestMethod]
    public void BirMartaYopiladi()
    {
        TaskRunner.Run("Vazifa143", "tamom");
        var tur = TaskRunner.Type("Vazifa143", "Teg", "class");
        Assert.IsTrue(typeof(IDisposable).IsAssignableFrom(tur), "`Teg` `IDisposable` ni bajarsin.");
        Assert.IsNotNull(tur.GetConstructor([typeof(string)]), "`public Teg(string nom)` konstruktori topilmadi.");

        var oldingi = Console.Out;
        StringWriter ekran = new();
        try
        {
            Console.SetOut(ekran);
            var teg = (IDisposable)Activator.CreateInstance(tur, "b")!;
            teg.Dispose();
            teg.Dispose();
        }
        finally
        {
            Console.SetOut(oldingi);
        }

        TaskRunner.Lines(["<b>", "</b>"], ekran.ToString().ReplaceLineEndings("\n").TrimEnd('\n').Split('\n'));
    }

    [TestMethod]
    public void UsingBilan()
    {
        TaskRunner.Run("Vazifa143", "tamom");
        var kod = TaskRunner.Source("Vazifa143");
        TaskRunner.Has(kod, @"\busing\s*\(?\s*(var|Teg)\b", "`Program.cs` da tegni `using` bilan oching.");
        Assert.DoesNotContain("Dispose", kod, "`Program.cs` da `Dispose` ni qo'lda chaqirmang, `using` o'zi chaqiradi.");
    }
}

[TestClass]
public sealed class Vazifa155Tests
{
    [TestMethod]
    [DataRow("o'n ikki|12|6", "Yoshingiz?|Bu son emas|Yoshingiz?|Sinfingiz?|Yosh: 12, sinf: 6", DisplayName = "README misoli")]
    [DataRow("15|9", "Yoshingiz?|Sinfingiz?|Yosh: 15, sinf: 9", DisplayName = "Birinchi urinishda")]
    [DataRow("|1.5|10|a|4", "Yoshingiz?|Bu son emas|Yoshingiz?|Bu son emas|Yoshingiz?|Sinfingiz?|Bu son emas|Sinfingiz?|Yosh: 10, sinf: 4", DisplayName = "Bo'sh qator va kasr son")]
    public void Suhbat(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa155", kirish.Split('|')));

    [TestMethod]
    public void Klaviaturasiz()
    {
        TaskRunner.Run("Vazifa155", "1", "1");
        var metod = TaskRunner.Type("Vazifa155", "Sorov", "static class").GetMethod("SonSora", [typeof(string), typeof(Func<string?>), typeof(Action<string>)]);
        Assert.IsNotNull(metod, "`public static int SonSora(string savol, Func<string?> kirish, Action<string> chiqish)` topilmadi.");
        Queue<string?> javoblar = new(["yo'q", "-7", "99"]);
        List<string> ekran = [];
        Func<string?> kirish = javoblar.Dequeue;
        Action<string> chiqish = ekran.Add;
        Assert.AreEqual(-7, metod.Invoke(null, ["Son?", kirish, chiqish]));
        Assert.AreEqual("Son?|Bu son emas|Son?", string.Join("|", ekran), "Hamma yozuv `chiqish` orqali chiqsin.");
        Assert.HasCount(1, javoblar, "Son topilgach, `kirish` boshqa chaqirilmasin.");

        var soralgan = 0;
        Func<string?> hechKim = () => ++soralgan > 50 ? throw new AssertFailedException("`kirish` `null` qaytarsa, metod to'xtasin.") : null;
        Assert.AreEqual(0, metod.Invoke(null, ["Son?", hechKim, chiqish]), "`null` kelsa, `0` qaytaring.");
        Assert.DoesNotContain("Console", TaskRunner.Source("Vazifa155", "Sorov.cs"), "`Sorov.cs` da `Console` bo'lmasin.");
    }
}

[TestClass]
public sealed class Vazifa156Tests
{
    [TestMethod]
    [DataRow("olma 12000|nok 18000 yarim|non 4000 chegirma 500|tamom", "olma: 12000|nok: 9000|non: 3500", DisplayName = "README misoli")]
    [DataRow("a 99 yarim|b 300 chegirma 500|c 500 chegirma 500|tamom", "a: 49|b: 0|c: 0", DisplayName = "Toq narx va katta chegirma")]
    [DataRow("a 100 chegirma 10|b 100 chegirma 20|c 100|tamom", "a: 90|b: 80|c: 100", DisplayName = "Har birining chegirmasi o'ziniki")]
    public void Narxlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa156", kirish.Split('|')));

    [TestMethod]
    public void Boshqa_aksiya()
    {
        TaskRunner.Run("Vazifa156", "a 1", "tamom");
        var tur = TaskRunner.Type("Vazifa156", "Mahsulot", "class");
        var aksiya = tur.GetProperty("Aksiya");
        Assert.IsNotNull(aksiya, "`public Func<int, int>? Aksiya { get; set; }` topilmadi.");
        Assert.AreEqual(typeof(Func<int, int>), aksiya.PropertyType, "`Aksiya` turi `Func<int, int>` bo'lsin.");
        Assert.IsFalse(tur.GetProperty("Narx")?.CanWrite ?? true, "`Narx` faqat o'qiladigan property bo'lsin.");
        var yakuniy = tur.GetMethod("YakuniyNarx", []);
        Assert.IsNotNull(yakuniy, "`public int YakuniyNarx()` topilmadi.");
        var birinchi = Activator.CreateInstance(tur, "choy", 700);
        var ikkinchi = Activator.CreateInstance(tur, "kofe", 700);
        Func<int, int> ikkiBarobar = narx => narx * 2;
        aksiya.SetValue(birinchi, ikkiBarobar);
        Assert.AreEqual(1400, yakuniy.Invoke(birinchi, []));
        Assert.AreEqual(700, yakuniy.Invoke(ikkinchi, []), "Bitta mahsulotning aksiyasi boshqasiga o'tib ketdi.");
        aksiya.SetValue(birinchi, null);
        Assert.AreEqual(700, yakuniy.Invoke(birinchi, []), "Aksiya olib tashlansa, narx o'z holiga qaytsin.");
        var kod = TaskRunner.Source("Vazifa156", "Mahsulot.cs");
        Assert.IsFalse(kod.Contains("yarim") || kod.Contains("chegirma"), "`Mahsulot.cs` aksiya turlarini bilmasin.");
    }
}

[TestClass]
public sealed class Vazifa157Tests
{
    [TestMethod]
    [DataRow("4 7 10 3|Salom Dunyo", "[ 4, 10 ]|[ S, D ]", DisplayName = "README misoli")]
    [DataRow("1 3|kichik", "[ ]|[ ]", DisplayName = "Mos narsa yo'q")]
    [DataRow("-2 0 5|A", "[ -2, 0 ]|[ A ]", DisplayName = "Bitta harf")]
    public void Natija(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa157", kirish.Split('|')));

    [TestMethod]
    public void Har_qanday_tur()
    {
        TaskRunner.Run("Vazifa157", "1", "a");
        var tur = TaskRunner.Type("Vazifa157", "Kengaytma", "static class");
        var filtr = tur.GetMethod("Filtr");
        var matn = tur.GetMethod("Matn");
        Assert.IsTrue(filtr is { IsGenericMethodDefinition: true }, "`Filtr<T>` topilmadi.");
        Assert.IsTrue(matn is { IsGenericMethodDefinition: true }, "`Matn<T>` topilmadi.");
        Assert.AreEqual(typeof(Predicate<>), filtr.GetParameters()[^1].ParameterType.GetGenericTypeDefinition(), "Shart `Predicate<T>` bo'lsin.");

        var tekshirildi = 0;
        Predicate<string> uzunmi = soz =>
        {
            tekshirildi++;
            return soz.Length > 2;
        };
        var natija = (IEnumerable<string>)filtr.MakeGenericMethod(typeof(string)).Invoke(null, [new[] { "ha", "olma", "nok" }, uzunmi])!;
        Assert.AreEqual(0, tekshirildi, "So'ralmaguncha `shart` chaqirilmasin: `yield return` ishlating.");
        Assert.AreEqual("[ olma, nok ]", matn.MakeGenericMethod(typeof(string)).Invoke(null, [natija]));
        Assert.AreEqual(3, tekshirildi, "`Matn` manbani bir martadan ko'p aylandi.");
        Assert.DoesNotMatchRegex(@"\.\s*Where\s*\(", TaskRunner.Source("Vazifa157", "Kengaytma.cs"), "Tayyor `Where` ni ishlatmang.");
    }
}

[TestClass]
public sealed class Vazifa158Tests
{
    [TestMethod]
    [DataRow("kirim 50000|yech 30000|yech 15000|yech 9000|tamom", "Diqqat: 5000 so'm qoldi|Pul yetmadi|Qoldiq: 5000", DisplayName = "README misoli")]
    [DataRow("kirim 20000|yech 10000|yech 1|tamom", "Diqqat: 9999 so'm qoldi|Qoldiq: 9999", DisplayName = "Aynan 10000 kam emas")]
    [DataRow("kirim 500|yech 500|yech 1|tamom", "Diqqat: 0 so'm qoldi|Pul yetmadi|Qoldiq: 0", DisplayName = "Hammasini yechish")]
    [DataRow("tamom", "Qoldiq: 0")]
    public void Buyruqlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa158", kirish.Split('|')));

    [TestMethod]
    public void Obunachilar()
    {
        TaskRunner.Run("Vazifa158", "tamom");
        var tur = TaskRunner.Type("Vazifa158", "Hisob", "class");
        var kamQoldi = tur.GetEvent("KamQoldi");
        Assert.IsNotNull(kamQoldi, "`public event Action<int>? KamQoldi` topilmadi. `event` so'zi bormi?");
        Assert.AreEqual(typeof(Action<int>), kamQoldi.EventHandlerType, "`KamQoldi` turi `Action<int>` bo'lsin.");
        Assert.IsNull(tur.GetProperty("Qoldiq")?.GetSetMethod(), "`Qoldiq` ni tashqaridan o'zgartirib bo'lmasin.");
        var hisob = Activator.CreateInstance(tur)!;
        var kirim = tur.GetMethod("Kirim", [typeof(int)])!;
        var yech = tur.GetMethod("Yech", [typeof(int)])!;
        kirim.Invoke(hisob, [9000]);
        Assert.AreEqual(true, yech.Invoke(hisob, [1000]), "Obunachi bo'lmasa ham `Yech` ishlasin: `KamQoldi?.Invoke(...)`.");

        List<string> xabarlar = [];
        Action<int> birinchi = qoldiq => xabarlar.Add($"a{qoldiq}");
        Action<int> ikkinchi = qoldiq => xabarlar.Add($"b{qoldiq}");
        kamQoldi.AddEventHandler(hisob, birinchi);
        kamQoldi.AddEventHandler(hisob, ikkinchi);
        Assert.AreEqual(false, yech.Invoke(hisob, [8001]));
        Assert.IsEmpty(xabarlar, "Pul yechilmagan bo'lsa, xabar berilmasin.");
        yech.Invoke(hisob, [3000]);
        kamQoldi.RemoveEventHandler(hisob, birinchi);
        yech.Invoke(hisob, [5000]);
        Assert.AreEqual("a5000 b5000 b0", string.Join(" ", xabarlar));
        Assert.DoesNotContain("Console", TaskRunner.Source("Vazifa158", "Hisob.cs"), "`Hisob.cs` da `Console` bo'lmasin.");
    }
}

[TestClass]
public sealed class Vazifa159Tests
{
    private readonly List<(object? Kim, EventArgs Nima)> xabarlar = [];

    [TestMethod]
    [DataRow("Oshxona 20|Sinf 22|Oshxona 25|Sinf 22|Oshxona 24|tamom", "Oshxona: 20 -> 25|Oshxona: 25 -> 24", DisplayName = "README misoli")]
    [DataRow("Sinf 0|Sinf 5|Sinf 0|tamom", "Sinf: 0 -> 5|Sinf: 5 -> 0", DisplayName = "Nol ham harorat")]
    [DataRow("Sinf -3|Oshxona -3|Oshxona -4|Sinf -2|tamom", "Oshxona: -3 -> -4|Sinf: -3 -> -2", DisplayName = "Sovuq")]
    [DataRow("Oshxona 0|Oshxona 0|tamom", "", DisplayName = "O'zgarmadi")]
    public void Olchovlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|', StringSplitOptions.RemoveEmptyEntries), TaskRunner.Run("Vazifa159", kirish.Split('|')));

    [TestMethod]
    public void Kim_va_nima()
    {
        TaskRunner.Run("Vazifa159", "Sinf 1", "Sinf 2", "tamom");
        var args = TaskRunner.Type("Vazifa159", "HaroratArgs", "class");
        var tur = TaskRunner.Type("Vazifa159", "Xona", "class");
        Assert.IsTrue(args.IsSubclassOf(typeof(EventArgs)), "`HaroratArgs` `EventArgs` dan meros olsin.");
        var ozgardi = tur.GetEvent("Ozgardi");
        Assert.IsNotNull(ozgardi, "`public event EventHandler<HaroratArgs>? Ozgardi` topilmadi. `event` so'zi bormi?");
        Assert.AreEqual(typeof(EventHandler<>).MakeGenericType(args), ozgardi.EventHandlerType, "`Ozgardi` turi `EventHandler<HaroratArgs>` bo'lsin.");
        var olchov = tur.GetMethod("Olchov", [typeof(int)])!;
        var xona = Activator.CreateInstance(tur, "Hovli")!;
        olchov.Invoke(xona, [1]);
        olchov.Invoke(xona, [2]);
        ozgardi.AddEventHandler(xona, Delegate.CreateDelegate(ozgardi.EventHandlerType!, this, new EventHandler<EventArgs>(Yozib_ol).Method));
        olchov.Invoke(xona, [2]);
        olchov.Invoke(xona, [9]);
        Assert.HasCount(1, xabarlar, "Harorat o'zgarganda bitta xabar kelsin.");
        Assert.AreSame(xona, xabarlar[0].Kim, "`sender` ga `this` ni bering.");
        Assert.AreEqual(2, args.GetProperty("Eski")?.GetValue(xabarlar[0].Nima));
        Assert.AreEqual(9, args.GetProperty("Yangi")?.GetValue(xabarlar[0].Nima));
        Assert.DoesNotContain("Console", TaskRunner.Source("Vazifa159", "Xona.cs"), "`Xona.cs` da `Console` bo'lmasin.");
    }

    private void Yozib_ol(object? kim, EventArgs nima) => xabarlar.Add((kim, nima));
}

[TestClass]
public sealed class Vazifa160Tests
{
    [TestMethod]
    [DataRow("oddiy salom|oddiy salom 2|rangli salom 3|faks salom|pochta salom|tamom", "salom|salom, salom|*salom*, *salom*, *salom*|Faks: salom|Pochta: salom", DisplayName = "README misoli")]
    [DataRow("rangli a|rangli b 1|oddiy c 1|tamom", "*a*|*b*|c", DisplayName = "Bitta nusxa")]
    [DataRow("pochta x|faks y|tamom", "Pochta: x|Faks: y")]
    public void Buyruqlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa160", kirish.Split('|')));

    [TestMethod]
    public void Printerlar()
    {
        TaskRunner.Run("Vazifa160", "tamom");
        var ota = TaskRunner.Type("Vazifa160", "Printer", "class");
        var rangli = TaskRunner.Type("Vazifa160", "RangliPrinter", "class");
        Assert.AreEqual(ota, rangli.BaseType, "`RangliPrinter` `Printer` dan meros olsin.");
        var bitta = ota.GetMethod("Chop", [typeof(string)]);
        var nusxali = ota.GetMethod("Chop", [typeof(string), typeof(int)]);
        Assert.IsNotNull(bitta, "`public virtual string Chop(string matn)` topilmadi.");
        Assert.IsNotNull(nusxali, "`public string Chop(string matn, int nusxa)` topilmadi.");
        Assert.IsFalse(nusxali.IsVirtual, "Nusxali `Chop` `virtual` bo'lmasin.");
        var obyekt = Activator.CreateInstance(rangli);
        Assert.AreEqual("*a*", bitta.Invoke(obyekt, ["a"]), "`Printer` havolasidan ham rangli chiqsin: `override` bormi?");
        Assert.AreEqual("*a*, *a*", nusxali.Invoke(obyekt, ["a", 2]), "Nusxali `Chop` bitta parametrli `Chop` ni chaqirsin.");
        Assert.AreEqual("a", bitta.Invoke(Activator.CreateInstance(ota), ["a"]));
        Assert.IsEmpty(rangli.GetMember("Yubor"), "Ochiq `Yubor` bo'lmasin, explicit yozing: `string IFaks.Yubor(string matn)`.");
        Assert.AreEqual("Faks: b", TaskRunner.Type("Vazifa160", "IFaks", "interface").GetMethod("Yubor")?.Invoke(obyekt, ["b"]));
        Assert.AreEqual("Pochta: b", TaskRunner.Type("Vazifa160", "IPochta", "interface").GetMethod("Yubor")?.Invoke(obyekt, ["b"]));
    }
}

[TestClass]
public sealed class Vazifa161Tests
{
    [TestMethod]
    [DataRow("saqla shartnoma Narxi 100 dollar|tekshir shartnoma Narxi 100 dollar|tekshir shartnoma Narxi 900 dollar|tekshir hisobot salom|izi salom|tamom", "saqlandi|o'zgarmagan|o'zgargan|bunday fayl yo'q|038f270c", DisplayName = "README misoli")]
    [DataRow("saqla a bir|saqla a ikki|tekshir a bir|tekshir a ikki|tamom", "saqlandi|saqlandi|o'zgargan|o'zgarmagan", DisplayName = "Qayta saqlash")]
    [DataRow("saqla a Bir|tekshir a bir|tamom", "saqlandi|o'zgargan", DisplayName = "Bitta katta harf")]
    public void Buyruqlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa161", kirish.Split('|')));

    [TestMethod]
    [DataRow("salom")]
    [DataRow("")]
    [DataRow("Oʻzbekiston, 1 sentabr")]
    public void Izi(string matn)
    {
        TaskRunner.Run("Vazifa161", "tamom");
        var ol = TaskRunner.Type("Vazifa161", "BarmoqIzi", "class").GetMethod("Ol", [typeof(string)]);
        Assert.IsNotNull(ol, "`public static string Ol(string matn)` topilmadi.");
        var kutilgan = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(matn))).ToLowerInvariant();
        Assert.AreEqual(kutilgan, ol.Invoke(null, [matn]), $"`{matn}` ning izi boshqacha.");
    }
}

[TestClass]
public sealed class Vazifa162Tests
{
    [TestMethod]
    [DataRow("topshir qora palto|topshir sariq kurtka|ol 1|ol 1|topshir shlyapa|tamom", "Raqam: 1|Raqam: 2|qora palto|Bunday raqam yo'q: 1|Raqam: 1", DisplayName = "README misoli")]
    [DataRow("topshir a|topshir b|topshir c|ol 3|ol 1|topshir d|topshir e|topshir f|tamom", "Raqam: 1|Raqam: 2|Raqam: 3|c|a|Raqam: 1|Raqam: 3|Raqam: 4", DisplayName = "Eng kichik bo'sh raqam")]
    [DataRow("ol 5|tamom", "Bunday raqam yo'q: 5")]
    public void Buyruqlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa162", kirish.Split('|')));

    [TestMethod]
    public void IkkiXilOlish()
    {
        TaskRunner.Run("Vazifa162", "tamom");
        var type = TaskRunner.Type("Vazifa162", "Garderob", "class");
        var garderob = Activator.CreateInstance(type);
        object? Chaqir(string nom, object qiymat)
            => (type.GetMethod(nom) ?? throw new AssertFailedException($"`Garderob.{nom}` topilmadi.")).Invoke(garderob, [qiymat]);

        Assert.AreEqual(1, Chaqir("Topshir", "palto"));
        Assert.AreEqual("palto", Chaqir("Ol", 1));
        Assert.IsNull(Chaqir("OlYokiNull", 1), "Olingan kiyimning raqami bo'shasin.");
        var xato = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => Chaqir("Ol", 1));
        Assert.IsInstanceOfType<KeyNotFoundException>(xato.InnerException, "Yo'q raqamga `Ol` `KeyNotFoundException` bersin.");
    }
}

[TestClass]
public sealed class Vazifa163Tests
{
    [TestMethod]
    [DataRow("2|olma 5|anor 9|behi 5|tamom|1|2|3|0|tamom", "1/2: anor 9, behi 5|2/2: olma 5|3/2: bo'sh|Sahifa 1 dan boshlanadi", DisplayName = "README misoli")]
    [DataRow("3|a 1|b 2|c 3|tamom|1|2|tamom", "1/1: c 3, b 2, a 1|2/1: bo'sh", DisplayName = "Aynan bitta sahifa")]
    [DataRow("5|tamom|1|tamom", "1/0: bo'sh", DisplayName = "Bo'sh katalog")]
    public void Sahifalar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa163", kirish.Split('|')));

    [TestMethod]
    public void HarQandayTur()
    {
        TaskRunner.Run("Vazifa163", "1", "tamom", "tamom");
        var type = TaskRunner.Type("Vazifa163", "Sahifalash", "class");
        object? Chaqir<T>(string nom, params object[] qiymatlar)
            => (type.GetMethod(nom) ?? throw new AssertFailedException($"`{nom}` topilmadi.")).MakeGenericMethod(typeof(T)).Invoke(null, qiymatlar);

        CollectionAssert.AreEqual(new[] { 4, 5, 6 }, (List<int>)Chaqir<int>("Sahifa", Enumerable.Range(1, 7), 2, 3)!);
        CollectionAssert.AreEqual(new[] { "c" }, (List<string>)Chaqir<string>("Sahifa", new[] { "a", "b", "c" }, 2, 2)!);
        Assert.AreEqual(3, Chaqir<int>("SahifalarSoni", Enumerable.Range(1, 7), 3), "7 ta narsa 3 tadan: 3 sahifa.");
        Assert.AreEqual(2, Chaqir<int>("SahifalarSoni", Enumerable.Range(1, 6), 3), "6 ta narsa 3 tadan: 2 sahifa.");
        foreach(var (raqam, olcham) in new[] { (0, 3), (1, 0) })
        {
            var xato = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => Chaqir<int>("Sahifa", Enumerable.Range(1, 7), raqam, olcham));
            Assert.IsInstanceOfType<ArgumentOutOfRangeException>(xato.InnerException, $"raqam {raqam}, olcham {olcham}: `ArgumentOutOfRangeException` kutildi.");
        }
    }
}

[TestClass]
public sealed class Vazifa164Tests
{
    [TestMethod]
    [DataRow("Matematika 5|Tarix 4|Fizika 7|Matematika 4|tamom", "Baho 1 dan 5 gacha: 7|Matematika: 5, 4 (o'rtacha 4.5)|Tarix: 4 (o'rtacha 4.0)|Umumiy: 4.3", DisplayName = "README misoli")]
    [DataRow("tamom", "Baho yo'q", DisplayName = "Bo'sh kundalik")]
    [DataRow("Tarix 0|Tarix 1|Fizika 5|Tarix 2|tamom", "Baho 1 dan 5 gacha: 0|Tarix: 1, 2 (o'rtacha 1.5)|Fizika: 5 (o'rtacha 5.0)|Umumiy: 2.7", DisplayName = "Fanlar tartibi")]
    public void Kundalik(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa164", kirish.Split('|')));

    [TestMethod]
    public void HarKimOzIshida()
    {
        TaskRunner.Run("Vazifa164", "tamom");
        var type = TaskRunner.Type("Vazifa164", "Baholar", "class");
        var baholar = Activator.CreateInstance(type);
        Assert.AreEqual(true, type.GetMethod("Qosh")?.Invoke(baholar, ["Tarix", 5]));
        Assert.AreEqual(false, type.GetMethod("Qosh")?.Invoke(baholar, ["Tarix", 6]));
        Assert.AreEqual(5.0, type.GetMethod("Ortacha")?.Invoke(baholar, []));
        var matni = TaskRunner.Type("Vazifa164", "BahoMatni", "class");
        var matn = matni.GetMethod("Yasa", [type])?.Invoke(Activator.CreateInstance(matni), [baholar]) as string;
        Assert.AreEqual("Tarix: 5 (o'rtacha 5.0)\nUmumiy: 5.0", matn?.ReplaceLineEndings("\n").TrimEnd('\n'));
        foreach(var fayl in new[] { "Baholar.cs", "BahoMatni.cs" })
        {
            Assert.DoesNotContain("Console", TaskRunner.Source("Vazifa164", fayl), $"`{fayl}` ekran haqida bilmasin.");
        }
    }
}

[TestClass]
public sealed class Vazifa165Tests
{
    [TestMethod]
    [DataRow("naqd 50000|karta 50000|nasiya 50000|kripto 50000|tamom", "naqd: 50000|karta: 50500|nasiya: 56000|Bunday usul yo'q: kripto", DisplayName = "README misoli")]
    [DataRow("karta 999|nasiya 0|naqd 1|tamom", "karta: 1008|nasiya: 1000|naqd: 1", DisplayName = "Tiyin tashlanadi")]
    public void Tolovlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa165", kirish.Split('|')));

    [TestMethod]
    public void YangiUsul()
    {
        TaskRunner.Run("Vazifa165", "tamom");
        var tolov = TaskRunner.Type("Vazifa165", "ITolov", "interface");
        var usullar = Array.CreateInstance(tolov, 1);
        usullar.SetValue(Soxta.Yasa(tolov, (metod, qiymatlar) => metod == "get_Nomi" ? "yangi" : (int)qiymatlar[0]! * 2), 0);
        var type = TaskRunner.Type("Vazifa165", "Kassa", "class");
        var konstruktor = type.GetConstructor([typeof(IEnumerable<>).MakeGenericType(tolov)]);
        Assert.IsNotNull(konstruktor, "`public class Kassa(IEnumerable<ITolov> usullar)` bo'lsin.");
        var kassa = konstruktor.Invoke([usullar]);
        var hisobla = type.GetMethod("Hisobla", [typeof(string), typeof(int)]);
        Assert.IsNotNull(hisobla, "`public string Hisobla(string nomi, int summa)` topilmadi.");
        Assert.AreEqual("yangi: 200", hisobla.Invoke(kassa, ["yangi", 100]), "Kassa yangi usulni o'zi tanisin.");
        Assert.AreEqual("Bunday usul yo'q: naqd", hisobla.Invoke(kassa, ["naqd", 100]), "Kassa faqat o'ziga berilgan usullarni biladi.");
    }
}

/// <summary>Stands in for a class that implements the student's own interface.</summary>
public class Soxta : System.Reflection.DispatchProxy
{
    private Func<string, object?[], object?> javob = (_, _) => null;

    public static object Yasa(Type shartnoma, Func<string, object?[], object?> javob)
    {
        var obyekt = Create(shartnoma, typeof(Soxta));
        ((Soxta)obyekt).javob = javob;
        return obyekt;
    }

    protected override object? Invoke(System.Reflection.MethodInfo? metod, object?[]? qiymatlar)
        => javob(metod!.Name, qiymatlar ?? []);
}

[TestClass]
public sealed class Vazifa166Tests
{
    [TestMethod]
    [DataRow("burgut Qiron|pingvin Pinga|ordak Donald|uch|suz|tamom", "Qiron uchdi|Donald uchdi|Pinga suzdi|Donald suzdi", DisplayName = "README misoli")]
    [DataRow("pingvin Pinga|uch|burgut Qiron|uch|tamom", "Hech kim|Qiron uchdi", DisplayName = "Keyin qo'shilgan")]
    [DataRow("suz|tamom", "Hech kim")]
    public void Bog(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa166", kirish.Split('|')));

    [TestMethod]
    [DataRow("Burgut", true, false)]
    [DataRow("Pingvin", false, true)]
    [DataRow("Ordak", true, true)]
    public void KimNimaQiladi(string nomi, bool uchadi, bool suzadi)
    {
        TaskRunner.Run("Vazifa166", "tamom");
        var type = TaskRunner.Type("Vazifa166", nomi, "class");
        var hayvon = TaskRunner.Type("Vazifa166", "Hayvon", "abstract class");
        Assert.IsTrue(hayvon.IsAbstract, "`Hayvon` `abstract` bo'lsin.");
        Assert.IsTrue(type.IsSubclassOf(hayvon), $"`{nomi}` `Hayvon` dan meros olsin.");
        Assert.IsNull(hayvon.GetMethod("Uch") ?? hayvon.GetMethod("Suz"), "`Hayvon` da `Uch` ham, `Suz` ham bo'lmasin.");
        Assert.AreEqual(uchadi, type.IsAssignableTo(TaskRunner.Type("Vazifa166", "IUchadi", "interface")), $"`{nomi}` va `IUchadi`.");
        Assert.AreEqual(suzadi, type.IsAssignableTo(TaskRunner.Type("Vazifa166", "ISuzadi", "interface")), $"`{nomi}` va `ISuzadi`.");
        foreach(var fayl in Directory.GetFiles(Path.Combine(TaskRunner.Repo(), "vazifalar", "Vazifa166"), "*.cs"))
        {
            var kod = TaskRunner.Source("Vazifa166", Path.GetFileName(fayl));
            Assert.IsFalse(kod.Contains("NotSupportedException") || kod.Contains("NotImplementedException"), "Yolg'on metod yozmang.");
        }
    }
}

[TestClass]
public sealed class Vazifa167Tests
{
    [TestMethod]
    public void HaqiqiyTasodif()
    {
        string[] ismlar = ["Ali", "Vali", "Soli", "Guli", "Lola"];
        var qatorlar = TaskRunner.Run("Vazifa167", ["3", .. ismlar, "tamom"]);
        Assert.HasCount(3, qatorlar, "3 ta g'olib so'raldi.");
        var goliblar = qatorlar.Select((q, i) => q.StartsWith($"{i + 1}. ") ? q[3..] : throw new AssertFailedException($"Qator `{i + 1}. ism` ko'rinishida bo'lsin: `{q}`")).ToArray();
        Assert.AreEqual(3, goliblar.Distinct().Count(), "G'olib takrorlanmasin.");
        Assert.IsTrue(goliblar.All(ismlar.Contains), "G'olib ro'yxatdan bo'lsin.");
        TaskRunner.Lines(["Ismlar yetmaydi"], TaskRunner.Run("Vazifa167", "2", "Ali", "tamom"));
    }

    [TestMethod]
    public void SoxtaTasodif()
    {
        TaskRunner.Run("Vazifa167", "1", "Ali", "tamom");
        var shartnoma = TaskRunner.Type("Vazifa167", "ITasodif", "interface");
        List<int> chegaralar = [];
        var javoblar = new Queue<int>([1, 1, 0]);
        var tasodif = Soxta.Yasa(shartnoma, (_, qiymatlar) =>
        {
            chegaralar.Add((int)qiymatlar[0]!);
            return javoblar.Dequeue();
        });
        var type = TaskRunner.Type("Vazifa167", "Qura", "class");
        var konstruktor = type.GetConstructor([shartnoma]);
        Assert.IsNotNull(konstruktor, "`public class Qura(ITasodif tasodif)` bo'lsin.");
        var qura = konstruktor.Invoke([tasodif]);
        var goliblar = type.GetMethod("Goliblar");
        Assert.IsNotNull(goliblar, "`public List<string> Goliblar(IEnumerable<string> ismlar, int nechta)` topilmadi.");
        List<string> ismlar = ["a", "b", "c", "d"];
        var natija = (IEnumerable<string>)goliblar.Invoke(qura, [ismlar, 3])!;
        Assert.AreEqual("b, c, a", string.Join(", ", natija), "Tasodif 1, 1, 0 bersa.");
        Assert.AreEqual("4, 3, 2", string.Join(", ", chegaralar), "Har safar qolganlar soni so'ralsin.");
        Assert.HasCount(4, ismlar, "Berilgan ro'yxat o'zgarmasin.");
        var xato = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => goliblar.Invoke(qura, [ismlar, 5]));
        Assert.IsInstanceOfType<ArgumentException>(xato.InnerException);
        Assert.DoesNotContain("Random", TaskRunner.Source("Vazifa167", "Qura.cs"), "`Qura` tasodifni faqat `ITasodif` dan olsin.");
    }
}

[TestClass]
public sealed class Vazifa168Tests
{
    [TestMethod]
    [DataRow("qosh salfetka transient|qosh stol scoped|qosh kassa singleton|ol salfetka|ol salfetka|ol stol|ol stol|ol kassa|mijoz|ol stol|ol kassa|ol oshpaz|tamom", "1|2|3|3|4|5|4|Ro'yxatda yo'q: oshpaz", DisplayName = "README misoli")]
    [DataRow("qosh a singleton|qosh b singleton|ol b|mijoz|ol a|ol b|tamom", "1|2|1", DisplayName = "Kerak bo'lganda yaratiladi")]
    [DataRow("qosh a scoped|qosh b scoped|ol a|ol b|ol a|mijoz|ol b|ol b|ol a|tamom", "1|2|1|3|3|4", DisplayName = "Ikki xil scoped")]
    public void Buyruqlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa168", kirish.Split('|')));

    [TestMethod]
    [DataRow("Transient", 4)]
    [DataRow("Scoped", 2)]
    [DataRow("Singleton", 1)]
    public void Umrlar(string umr, int kutilgan)
    {
        TaskRunner.Run("Vazifa168", "tamom");
        var umrlar = TaskRunner.Variants("Vazifa168", "Umr", "Transient, Scoped, Singleton");
        var type = TaskRunner.Type("Vazifa168", "Ombor", "class");
        var tashrif = TaskRunner.Type("Vazifa168", "Tashrif", "class");
        var ombor = Activator.CreateInstance(type);
        var soni = 0;
        Func<object> yasovchi = () =>
        {
            soni++;
            return new object();
        };
        (type.GetMethod("Qosh") ?? throw new AssertFailedException("`Ombor.Qosh` topilmadi.")).Invoke(ombor, ["x", Enum.Parse(umrlar, umr), yasovchi]);
        Assert.AreEqual(0, soni, "`Qosh` hech narsa yaratmasin.");
        object? Och() => (type.GetMethod("Och") ?? throw new AssertFailedException("`Ombor.Och` topilmadi.")).Invoke(ombor, []);
        object? Ol(object? kim, string nomi) => (tashrif.GetMethod("Ol") ?? throw new AssertFailedException("`Tashrif.Ol` topilmadi.")).Invoke(kim, [nomi]);
        // Two visits are open at the same time, as requests are on a server.
        var (bir, ikki) = (Och(), Och());
        object?[] olingan = [Ol(bir, "x"), Ol(ikki, "x"), Ol(bir, "x"), Ol(ikki, "x")];
        Assert.AreEqual(kutilgan, soni, $"{umr}: ikki tashrif, ikki martadan.");
        Assert.AreEqual(kutilgan, olingan.Distinct().Count(), $"{umr}: har xil obyektlar soni.");
        var xato = Assert.ThrowsExactly<System.Reflection.TargetInvocationException>(() => Ol(bir, "yoq"));
        Assert.IsInstanceOfType<InvalidOperationException>(xato.InnerException);
    }
}

[TestClass]
public sealed class Vazifa169Tests
{
    [TestMethod]
    [DataRow("3", "Urish 1|Urish 2|Urish 3|To'xtadi", DisplayName = "README misoli")]
    [DataRow("1", "Urish 1|To'xtadi")]
    public void Dastur(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa169", kirish));

    [TestMethod]
    public async Task Hostsiz()
    {
        TaskRunner.Run("Vazifa169", "1");
        var type = TaskRunner.Type("Vazifa169", "Yurak", "class");
        Assert.AreEqual("BackgroundService", type.BaseType?.Name, "`Yurak` `BackgroundService` dan meros olsin.");

        List<int> urishlar = [];
        var uchinchi = new TaskCompletionSource();
        var yurak = Yasa(type, TimeSpan.FromMilliseconds(50), n =>
        {
            urishlar.Add(n);
            if(n == 3) uchinchi.TrySetResult();
            if(n == 2) throw new InvalidOperationException("Sinov uchun xato");
        });
        await Chaqir(yurak, "StartAsync");
        await Kut(uchinchi.Task, "Ikkinchi urishda xato chiqdi, yurak esa davom etishi kerak edi.");
        await Kut(Chaqir(yurak, "StopAsync"), "Yurak to'xtamadi.");
        Assert.AreEqual("1, 2, 3", string.Join(", ", urishlar.Take(3)));
        Assert.AreEqual(1, type.GetProperty("Xatolar")?.GetValue(yurak), "`Xatolar` soni.");
        var soni = urishlar.Count;
        await Task.Delay(200);
        Assert.HasCount(soni, urishlar, "To'xtagandan keyin urmasin.");
    }

    [TestMethod]
    public async Task KutishdaToxtaydi()
    {
        TaskRunner.Run("Vazifa169", "1");
        var birinchi = new TaskCompletionSource();
        var yurak = Yasa(TaskRunner.Type("Vazifa169", "Yurak", "class"), TimeSpan.FromMinutes(10), _ => birinchi.TrySetResult());
        await Chaqir(yurak, "StartAsync");
        await Kut(birinchi.Task, "Birinchi urish darrov bo'lsin.");
        await Kut(Chaqir(yurak, "StopAsync"), "Kutish paytida ham darrov to'xtasin: tokenni bering.");
    }

    private static object Yasa(Type type, TimeSpan oraliq, Action<int> urish)
        => (type.GetConstructor([typeof(TimeSpan), typeof(Action<int>)])
            ?? throw new AssertFailedException("`public class Yurak(TimeSpan oraliq, Action<int> urish)` bo'lsin.")).Invoke([oraliq, urish]);

    private static Task Chaqir(object yurak, string metod)
        => (Task)yurak.GetType().GetMethod(metod)!.Invoke(yurak, [CancellationToken.None])!;

    private static async Task Kut(Task ish, string xabar)
    {
        Assert.AreSame(ish, await Task.WhenAny(ish, Task.Delay(TimeSpan.FromSeconds(5))), xabar);
        await ish;
    }
}

[TestClass]
public sealed class Vazifa170Tests
{
    [TestMethod]
    [DataRow("[fayl]|Dokon:Nomi=Guliston|Dokon:Chegirma=5|[muhit]|Dokon__Chegirma=10|[buyruq]|--dokon:chegirma=15|tamom|Dokon:Chegirma|DOKON:NOMI|Dokon:Manzil|tamom", "15 (buyruq)|Guliston (fayl)|topilmadi", DisplayName = "README misoli")]
    [DataRow("[a]|Havola=https://a.uz?x=1|Nomi=eski|[b]|Nomi=|tamom|havola|Nomi|tamom", "https://a.uz?x=1 (a)| (b)", DisplayName = "Tenglik belgisi va bo'sh qiymat")]
    [DataRow("[a]|x=1|[b]|y=2|tamom|x|y|tamom", "1 (a)|2 (b)", DisplayName = "Yuqorisida yo'q bo'lsa, pastkisi")]
    public void Qatlamlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa170", kirish.Split('|')));

    [TestMethod]
    public void Alohida()
    {
        TaskRunner.Run("Vazifa170", "tamom", "tamom");
        var type = TaskRunner.Type("Vazifa170", "Sozlama", "class");
        var sozlama = Activator.CreateInstance(type);
        object? Chaqir(string nom, params object[] qiymatlar)
            => (type.GetMethod(nom) ?? throw new AssertFailedException($"`Sozlama.{nom}` topilmadi.")).Invoke(sozlama, qiymatlar);

        Chaqir("Qatlam", "bir", new[] { "Bot:Token=a", "Bot:Nomi=Guli" });
        Assert.AreEqual("a", Chaqir("Ol", "bot__token"), "So'rashda ham `__` va `:` bitta narsa.");
        Chaqir("Qatlam", "ikki", new[] { "BOT__TOKEN=b" });
        Assert.AreEqual("b", Chaqir("Ol", "Bot:Token"));
        Assert.AreEqual("ikki", Chaqir("Manba", "Bot:Token"));
        Assert.AreEqual("bir", Chaqir("Manba", "Bot:Nomi"));
        Assert.IsNull(Chaqir("Ol", "Bot"));
        Assert.IsNull(Chaqir("Manba", "Bot"));
    }
}

[TestClass]
public sealed class Vazifa172Tests
{
    [TestMethod]
    [DataRow("sinov|3|503 503 200", "kalit=sinov -> 503|kalit=sinov -> 503|kalit=sinov -> 200|Javob: 200", DisplayName = "README misoli")]
    [DataRow("a|2|500", "kalit=a -> 500|kalit=a -> 500|Javob: 500", DisplayName = "Urinishlar tugadi")]
    [DataRow("a|5|404 200", "kalit=a -> 404|Javob: 404", DisplayName = "404 da qayta urinmaydi")]
    [DataRow("a|1|503 200", "kalit=a -> 503|Javob: 503", DisplayName = "Bitta urinish")]
    public void Zanjir(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa172", kirish.Split('|')));

    [TestMethod]
    [DataRow(null, "yangi")]
    [DataRow("eski", "eski")]
    public async Task Kalit(string? oldin, string kutilgan)
    {
        TaskRunner.Run("Vazifa172", "a", "1", "200");
        List<string> kelgan = [];
        using var http = Ulash("KalitQoyuvchi", "yangi", sorov =>
        {
            kelgan.AddRange(sorov.Headers.TryGetValues("X-Kalit", out var qiymatlar) ? qiymatlar : []);
            return 200;
        });
        using var xabar = new HttpRequestMessage(HttpMethod.Get, "http://soxta/");
        if(oldin is not null) xabar.Headers.Add("X-Kalit", oldin);
        await http.SendAsync(xabar);
        Assert.AreEqual(kutilgan, string.Join(", ", kelgan), "`X-Kalit` sarlavhasi.");
    }

    [TestMethod]
    [DataRow(3, 500, 3)]
    [DataRow(3, 401, 1)]
    [DataRow(1, 503, 1)]
    public async Task Urinishlar(int urinish, int kod, int kutilgan)
    {
        TaskRunner.Run("Vazifa172", "a", "1", "200");
        var soni = 0;
        using var http = Ulash("QaytaUrinuvchi", urinish, _ =>
        {
            soni++;
            return kod;
        });
        var javob = await http.GetAsync("http://soxta/");
        Assert.AreEqual(kod, (int)javob.StatusCode);
        Assert.AreEqual(kutilgan, soni, $"Server doim {kod} qaytaradi, urinish {urinish}: so'rovlar soni.");
    }

    private static HttpClient Ulash(string nomi, object qiymat, Func<HttpRequestMessage, int> server)
    {
        var type = TaskRunner.Type("Vazifa172", nomi, "class");
        var konstruktor = type.GetConstructor([qiymat.GetType()]);
        Assert.IsNotNull(konstruktor, $"`{nomi}` konstruktori README dagidek bo'lsin.");
        var post = konstruktor.Invoke([qiymat]) as DelegatingHandler;
        Assert.IsNotNull(post, $"`{nomi}` `DelegatingHandler` dan meros olsin.");
        post.InnerHandler = new Server(server);
        return new HttpClient(post);
    }

    private sealed class Server(Func<HttpRequestMessage, int> javob) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage((System.Net.HttpStatusCode)javob(request)));
    }
}

[TestClass]
public sealed class Vazifa173Tests
{
    [TestMethod]
    [DataRow("/yordam|/salom Ali|/teskari olma|/uzunlik salom dunyo|/raqs", "/salom: ism bilan salomlashadi|/teskari: so'zni teskari yozadi|/uzunlik: belgilar sonini aytadi|Salom, Ali!|amlo|11|Bunday buyruq yo'q", DisplayName = "README misoli")]
    [DataRow("/salom Vali Aliyev|/teskari a b", "Salom, Vali Aliyev!|b a", DisplayName = "Gapda bo'sh joy")]
    [DataRow("salom|/yordamchi|/Salom Ali", "Bunday buyruq yo'q|Bunday buyruq yo'q|Bunday buyruq yo'q", DisplayName = "Notanish buyruqlar")]
    public void Buyruqlar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa173", kirish.Split('|')));

    [TestMethod]
    public void YangiBuyruqOzidanPaydoBoladi()
    {
        TaskRunner.Run("Vazifa173", "/yordam");
        var yorliq = TaskRunner.Type("Vazifa173", "BuyruqAttribute", "class");
        var menyu = TaskRunner.Type("Vazifa173", "Menyu", "class");
        var konstruktor = yorliq.GetConstructor([typeof(string), typeof(string)]);
        Assert.IsNotNull(konstruktor, "`BuyruqAttribute(string nom, string izoh)` topilmadi.");
        var joyi = (AttributeUsageAttribute?)Attribute.GetCustomAttribute(yorliq, typeof(AttributeUsageAttribute));
        Assert.AreEqual(AttributeTargets.Method, joyi?.ValidOn, "`[Buyruq]` faqat metodga qo'yilsin: `AttributeUsage`.");

        // A class the student has never seen: two commands and one ordinary method.
        var modul = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Sinov173"), AssemblyBuilderAccess.Run).DefineDynamicModule("m");
        var tur = modul.DefineType("Boshqa", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed);
        Metod(tur, "Bir", "/z-oxirgi", "z izohi");
        Metod(tur, "Ikki", "/a-birinchi", "a izohi");
        Metod(tur, "Oddiy", null, null);
        var obyekt = Activator.CreateInstance(menyu, tur.CreateType());
        var bajar = menyu.GetMethod("Bajar", [typeof(string)]);
        Assert.IsNotNull(bajar, "`public string Bajar(string qator)` topilmadi.");

        TaskRunner.Lines(["/a-birinchi: a izohi", "/z-oxirgi: z izohi"], ((string)bajar.Invoke(obyekt, ["/yordam"])!).ReplaceLineEndings("\n").Trim().Split('\n'));
        Assert.AreEqual("Bir:salom dunyo", bajar.Invoke(obyekt, ["/z-oxirgi salom dunyo"]));
        Assert.AreEqual("Ikki:", bajar.Invoke(obyekt, ["/a-birinchi"]), "Gap bo'lmasa, bo'sh matn beriladi.");
        Assert.AreEqual("Bunday buyruq yo'q", bajar.Invoke(obyekt, ["/salom Ali"]), "`Menyu` faqat berilgan classdagi buyruqlarni bilsin.");

        void Metod(TypeBuilder joy, string nomi, string? buyruq, string? izoh)
        {
            var metod = joy.DefineMethod(nomi, MethodAttributes.Public | MethodAttributes.Static, typeof(string), [typeof(string)]);
            var il = metod.GetILGenerator();
            il.Emit(OpCodes.Ldstr, nomi + ":");
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Call, typeof(string).GetMethod("Concat", [typeof(string), typeof(string)])!);
            il.Emit(OpCodes.Ret);
            if(buyruq is not null) metod.SetCustomAttribute(new CustomAttributeBuilder(konstruktor, [buyruq, izoh]));
        }
    }
}

[TestClass]
public sealed class Vazifa181Tests
{
    private const string Kalit = "sinov-kaliti-juda-uzun-bolsin-32-belgi";
    private const string Sarlavha = """{"alg":"HS256","typ":"JWT"}""";

    [TestMethod]
    public void ReadmeMisoli()
    {
        var yaroqli = Token("""{"sub":"ali","role":"oquvchi","exp":1800000000}""");
        var eski = Token("""{"sub":"vali","role":"admin","exp":1700000000}""");
        TaskRunner.Lines(["ali, oquvchi", "muddati o'tgan", "imzo noto'g'ri", "token emas"], TaskRunner.Run("Vazifa181", Kalit, "1750000000", yaroqli, eski, yaroqli[..^5] + "AAAAA", "salom"));
    }

    [TestMethod]
    public void Muddat()
    {
        var token = Token("""{"exp":1000,"role":"admin","sub":"o'ktam"}""");
        Assert.AreEqual("o'ktam, admin", Tekshir(token, 999));
        Assert.AreEqual("muddati o'tgan", Tekshir(token, 1000), "`exp` hozirgi vaqtga teng: endi yaramaydi.");
    }

    [TestMethod]
    public void SoxtaTokenlar()
    {
        const string malumot = """{"sub":"ali","role":"admin","exp":2000}""";
        var asl = Token("""{"sub":"ali","role":"oquvchi","exp":2000}""").Split('.');
        Assert.AreEqual("imzo noto'g'ri", Tekshir($"{asl[0]}.{Yoz(malumot)}.{asl[2]}", 1000), "Roli almashtirilgan token.");
        Assert.AreEqual("imzo noto'g'ri", Tekshir(Token(malumot, kalit: "boshqa-kalit-ham-juda-uzun-bolsin-32"), 1000), "Boshqa kalit bilan yasalgan token.");
        var imzosiz = Yoz("""{"alg":"none","typ":"JWT"}""") + "." + Yoz(malumot) + ".";
        Assert.AreEqual("imzo noto'g'ri", Tekshir(imzosiz, 1000), "`alg: none` li imzosiz token.");
        Assert.AreEqual("imzo noto'g'ri", Tekshir(Token("""{"sub":"ali","role":"admin","exp":1}""", kalit: "boshqa-kalit-ham-juda-uzun-bolsin-32"), 1000), "Avval imzo, keyin muddat.");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow(".")]
    [DataRow("..")]
    [DataRow("a.b")]
    [DataRow("a.b.c")]
    [DataRow("a.b.c.d")]
    [DataRow("salom dunyo")]
    [DataRow("!!!.???.***")]
    public void TokenEmas(string matn) => Assert.AreEqual("token emas", Tekshir(matn, 1000));

    [TestMethod]
    public void OrtiqchaBolak() => Assert.AreEqual("token emas", Tekshir(Token("""{"sub":"ali","role":"admin","exp":2000}""") + ".x", 1000), "To'rt bo'lakli matn token emas.");

    private static string Tekshir(string token, long hozir)
    {
        TaskRunner.Run("Vazifa181", Kalit, "1");
        var tur = TaskRunner.Type("Vazifa181", "TokenTekshiruvchi", "class");
        var metod = tur.GetMethod("Tekshir", [typeof(string), typeof(long)]);
        Assert.IsNotNull(metod, "`public string Tekshir(string token, long hozir)` topilmadi.");
        return (string)metod.Invoke(Activator.CreateInstance(tur, Kalit), [token, hozir])!;
    }

    private static string Token(string malumot, string kalit = Kalit)
    {
        var matn = Yoz(Sarlavha) + "." + Yoz(malumot);
        return matn + "." + Base64Url.EncodeToString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(kalit), Encoding.UTF8.GetBytes(matn)));
    }

    private static string Yoz(string matn) => Base64Url.EncodeToString(Encoding.UTF8.GetBytes(matn));
}

[TestClass]
public sealed class Vazifa186Tests
{
    [TestMethod]
    public void ReadmeMisoli()
        => Tekshir("2027-03-05|Du Cho Ju|4|2027-03-08 2027-03-14", "2027-03-05 Ju", "2027-03-10 Cho", "2027-03-12 Ju", "2027-03-15 Du", "Bayram tufayli: 1");

    [TestMethod]
    public void YilAlmashadi()
        => Tekshir("2027-12-30|Yak Sha|3|2028-01-01", "2028-01-02 Yak", "2028-01-08 Sha", "2028-01-09 Yak", "Bayram tufayli: 1");

    [TestMethod]
    public void KabisaYili() => Tekshir("2028-02-28|Se Du|3|", "2028-02-28 Du", "2028-02-29 Se", "2028-03-06 Du", "Bayram tufayli: 0");

    [TestMethod]
    public void KunlarTakrorVaAralash() => Tekshir("2027-01-12|Ju Du Ju|3|", "2027-01-15 Ju", "2027-01-18 Du", "2027-01-22 Ju", "Bayram tufayli: 0");

    [TestMethod]
    public void KetmaKetBayramlar()
        => Tekshir("2027-01-04|Du Se Cho Pay Ju Sha Yak|2|2027-01-06 2027-01-04 2027-01-05 2027-01-09", "2027-01-07 Pay", "2027-01-08 Ju", "Bayram tufayli: 3");

    [TestMethod]
    public void KunYoq() => Tekshir("2027-01-04||5|", "Kamida bitta kun kerak");

    private static void Tekshir(string kiritish, params string[] kutilgan)
        => TaskRunner.Lines(kutilgan, TaskRunner.Run("Vazifa186", kiritish.Split('|')));
}

[TestClass]
public sealed class Vazifa187Tests
{
    [TestMethod]
    public void ReadmeMisoli()
        => TaskRunner.Lines(
            ["Ali: 75%", "Vali: 50%", "Guli: 100%", "Sardor: belgilanmagan", "Zuhra: 50%", "Eng ko'p qoldirgan: Vali, Zuhra (2)"],
            TaskRunner.Run("Vazifa187", "Ali: + + - k", "Vali: - - + +", "Guli: + ? ? +", "Sardor: ? ?", "Zuhra: - + + -"));

    [TestMethod]
    public void Yaxlitlash()
        => TaskRunner.Lines(
            ["Ali: 13%", "Vali: 63%", "Guli: 67%", "Zuhra: 33%", "Eng ko'p qoldirgan: Ali (7)"],
            TaskRunner.Run("Vazifa187", "Ali: + - - - - - - -", "Vali: + + + k k - - -", "Guli: + + -", "Zuhra: k - -"));

    [TestMethod]
    public void HechKimQoldirmagan()
        => TaskRunner.Lines(["Ali: 100%", "Vali: belgilanmagan", "Hech kim qoldirmagan"], TaskRunner.Run("Vazifa187", "Ali: k k", "Vali:", "", "Guli: -"));

    [TestMethod]
    public void HammasiniQoldirgan() => TaskRunner.Lines(["Ali: 0%", "Eng ko'p qoldirgan: Ali (1)"], TaskRunner.Run("Vazifa187", "Ali: ? - ?"));
}

[TestClass]
public sealed class Vazifa188Tests
{
    [TestMethod]
    public void ReadmeMisoli()
        => TaskRunner.Lines(
            ["101-xona: C# 1 va Ingliz tili (Ju)", "101-xona: Ingliz tili va Robototexnika (Ju)"],
            TaskRunner.Run("Vazifa188", "C# 1 | 101 | Du Cho Ju | 14:00 | 90", "Ingliz tili | 101 | Se Ju | 15:00 | 60", "Robototexnika | 101 | Du Ju | 15:30 | 90", "Matematika | 102 | Du Cho Ju | 14:00 | 90"));

    [TestMethod]
    public void KetmaKet()
        => TaskRunner.Lines(["Hammasi joyida"], TaskRunner.Run("Vazifa188", "B | 7 | Du | 10:00 | 60", "A | 7 | Du | 09:00 | 60", "D | 7 | Du | 11:00 | 45"));

    [TestMethod]
    public void IchidaTurgan()
        => TaskRunner.Lines(["7-xona: A va B (Du Se Yak)", "7-xona: A va D (Se)", "7-xona: B va D (Se)"],
            TaskRunner.Run("Vazifa188", "A | 7 | Yak Du Se | 09:00 | 180", "B | 7 | Se Yak Du | 10:00 | 30", "D | 7 | Se | 09:00 | 180"));

    [TestMethod]
    public void YarimTun()
        => TaskRunner.Lines(["7-xona: A va B (Sha)"],
            TaskRunner.Run("Vazifa188", "A | 7 | Sha | 22:30 | 90", "B | 7 | Sha | 23:00 | 60", "D | 7 | Sha | 00:00 | 60", "E | 7 | Yak | 23:00 | 60", "", "F | 7 | Sha | 23:00 | 60"));

    [TestMethod]
    public void BittaGuruh() => TaskRunner.Lines(["Hammasi joyida"], TaskRunner.Run("Vazifa188", "A | 7 | Du | 09:00 | 60"));
}

[TestClass]
public sealed class Vazifa192Tests
{
    [TestMethod]
    public void ReadmeMisoli()
        => TaskRunner.Lines(
            ["Topilmadi", "Kitoblar: 2", "978-1 Alpomish 50000", "978-2 Shum bola 30000", "O'quvchilar: 1", "901234567 Ali"],
            TaskRunner.Run("Vazifa192", "kitob | 978-1 | Alpomish | 45000", "kitob | 978-2 | Shum bola | 30000", "oquvchi | 901234567 | Ali", "kitob | 978-1 | Alpomish | 50000", "ochir | oquvchi | 911111111"));

    [TestMethod]
    public void Ochirish()
        => TaskRunner.Lines(
            ["O'chirildi", "Topilmadi", "O'chirildi", "Kitoblar: 1", "2 B 5", "O'quvchilar: 0"],
            TaskRunner.Run("Vazifa192", "kitob | 1 | A | 5", "kitob | 2 | B | 5", "oquvchi | 1 | Ali", "ochir | kitob | 1", "ochir | kitob | 1", "ochir | oquvchi | 1", "", "kitob | 3 | D | 5"));

    [TestMethod]
    public void Bosh() => TaskRunner.Lines(["Kitoblar: 0", "O'quvchilar: 0"], TaskRunner.Run("Vazifa192"));

    [TestMethod]
    public void Metodlar()
    {
        TaskRunner.Run("Vazifa192");
        var tur = TaskRunner.Type("Vazifa192", "RoyxatKengaytmasi", "static class");
        var saqla = Metod(tur, "Saqla", typeof((string, string)), typeof(string));
        var ochir = Metod(tur, "Ochir", typeof((string, string)), typeof(string));
        Func<(string?, string), string?> kalit = x => x.Item1;
        List<(string?, string)> royxat = [("1", "a"), (null, "b"), ("3", "d")];

        saqla.Invoke(null, [royxat, ((string?)null, "yangi"), kalit]);
        CollectionAssert.AreEqual(new (string?, string)[] { ("1", "a"), (null, "yangi"), ("3", "d") }, royxat, "Kaliti bir xil narsa o'z joyida yangilansin (kalit `null` bo'lsa ham).");
        saqla.Invoke(null, [royxat, ((string?)"4", "e"), kalit]);
        Assert.HasCount(4, royxat, "Yangi kalit oxiriga qo'shilsin.");
        Assert.AreEqual(true, ochir.Invoke(null, [royxat, null, kalit]), "`null` kalitli narsa bor edi.");
        Assert.AreEqual(false, ochir.Invoke(null, [royxat, "99", kalit]), "Bunday kalit yo'q: `false`.");
        CollectionAssert.AreEqual(new (string?, string)[] { ("1", "a"), ("3", "d"), ("4", "e") }, royxat, "`Ochir` ro'yxatning o'zidan o'chirsin, nusxasidan emas.");
    }

    private static System.Reflection.MethodInfo Metod(Type tur, string nom, params Type[] turlar)
    {
        var metod = tur.GetMethod(nom);
        Assert.IsTrue(metod is { IsGenericMethodDefinition: true } && metod.GetGenericArguments().Length == 2 && metod.GetParameters().Length == 3, $"`{nom}<T, TKey>` uchta parametr bilan bo'lsin.");
        return metod!.MakeGenericMethod(turlar);
    }
}

[TestClass]
public sealed class Vazifa193Tests
{
    [TestMethod]
    [DataRow("1:dengiz.jpg, 2:tog.jpg, 4:mushuk.jpg", "2:tog-eski.jpg, 3:xira.jpg", "Yuklanadi: dengiz.jpg, mushuk.jpg|O'chiriladi: xira.jpg|Nomi o'zgaradi: tog-eski.jpg -> tog.jpg", DisplayName = "README misoli")]
    [DataRow("", "7:a.jpg, 5:b.jpg", "Yuklanadi: yo'q|O'chiriladi: a.jpg, b.jpg|Nomi o'zgaradi: yo'q", DisplayName = "Telefon bo'sh")]
    [DataRow("7:a.jpg, 5:b.jpg", "", "Yuklanadi: a.jpg, b.jpg|O'chiriladi: yo'q|Nomi o'zgaradi: yo'q", DisplayName = "Bulut bo'sh")]
    [DataRow("1:a.jpg, 2:b.jpg", "2:b.jpg, 1:a.jpg", "Yuklanadi: yo'q|O'chiriladi: yo'q|Nomi o'zgaradi: yo'q", DisplayName = "Hammasi joyida")]
    [DataRow("3:x.jpg, 3:y.jpg, 1:n.jpg, 9:z.jpg, 9:z2.jpg", "1:e.jpg, 1:n.jpg, 3:q.jpg, 8:k.jpg, 8:k2.jpg", "Yuklanadi: z.jpg|O'chiriladi: k.jpg|Nomi o'zgaradi: q.jpg -> x.jpg, e.jpg -> n.jpg", DisplayName = "Takror raqamlar")]
    [DataRow("1:a.jpg, 2:a.jpg", "3:a.jpg", "Yuklanadi: a.jpg, a.jpg|O'chiriladi: a.jpg|Nomi o'zgaradi: yo'q", DisplayName = "Nomi bir xil, raqami boshqa")]
    public void Rasmlar(string telefon, string bulut, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa193", telefon, bulut));
}

[TestClass]
public sealed class Vazifa194Tests
{
    [TestMethod]
    [DataRow("2", "6", "30", "Kutishlar: 2, 4, 8, 16, 30, 30|Jami: 90", DisplayName = "README misoli")]
    [DataRow("2", "3", "30", "Kutishlar: 2, 4, 8|Jami: 14", DisplayName = "Chegaraga yetmaydi")]
    [DataRow("5", "0", "30", "Kutishlar: yo'q|Jami: 0", DisplayName = "Urinish yo'q")]
    [DataRow("50", "2", "30", "Kutishlar: 30, 30|Jami: 60", DisplayName = "Birinchi kutish chegaradan katta")]
    [DataRow("3", "4", "12", "Kutishlar: 3, 6, 12, 12|Jami: 33", DisplayName = "Chegaraga aynan teng")]
    [DataRow("1", "100", "60", "Kutishlar: 1, 2, 4, 8, 16, 32, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60, 60|Jami: 5703", DisplayName = "Yuz marta")]
    [DataRow("1000000", "3", "1000000", "Kutishlar: 1000000, 1000000, 1000000|Jami: 3000000", DisplayName = "Katta sonlar")]
    public void Kutishlar(string birinchi, string soni, string chegara, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa194", birinchi, soni, chegara));
}

[TestClass]
public sealed class Vazifa195Tests
{
    [TestMethod]
    [DataRow("2|qosh|qosh|qosh|keyingi|holat 1|holat 2|keyingi|holat 1|holat 7", "Chipta: 1|Chipta: 2|Joy yo'q|1: tayyorlanyapti|2: navbatda|1: tayyor|7: topilmadi", DisplayName = "README misoli")]
    [DataRow("1|qosh|qosh|keyingi|qosh|holat 2|holat 3", "Chipta: 1|Joy yo'q|Chipta: 2|2: navbatda|3: topilmadi", DisplayName = "Rad etilgan ish raqam olmaydi")]
    [DataRow("3|keyingi|qosh|keyingi|keyingi|holat 1|keyingi|qosh|holat 2", "Chipta: 1|1: tayyor|Chipta: 2|2: navbatda", DisplayName = "Bo'sh navbatda keyingi")]
    [DataRow("0|qosh|holat 1|keyingi|qosh", "Joy yo'q|1: topilmadi|Joy yo'q", DisplayName = "Joyi yo'q kirxona")]
    [DataRow("3|qosh|qosh|qosh|keyingi|keyingi|holat 1|holat 2|holat 3", "Chipta: 1|Chipta: 2|Chipta: 3|1: tayyor|2: tayyorlanyapti|3: navbatda", DisplayName = "Birinchi kelgan birinchi")]
    public void Navbat(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa195", [.. kirish.Split('|'), ""]));
}

[TestClass]
public sealed class Vazifa196Tests
{
    [TestMethod]
    [DataRow("10|0 dollar|4 dollar|9 yevro|10 dollar|12 tozala yevro|13 yevro|19 dollar|20 dollar", "0 dollar: bank|4 dollar: kesh|9 yevro: bank|10 dollar: bank|13 yevro: bank|19 dollar: kesh|20 dollar: bank", DisplayName = "README misoli")]
    [DataRow("5|0 dollar|3 dollar|4 dollar|6 dollar", "0 dollar: bank|3 dollar: kesh|4 dollar: kesh|6 dollar: bank", DisplayName = "O'qish muddatni uzaytirmaydi")]
    [DataRow("5|0 dollar|1 tozala yevro|2 dollar|2 yevro|3 tozala dollar|3 dollar|4 yevro", "0 dollar: bank|2 dollar: kesh|2 yevro: bank|3 dollar: bank|4 yevro: kesh", DisplayName = "Tozalash faqat o'z valyutasiga")]
    [DataRow("0|1 dollar|1 dollar", "1 dollar: bank|1 dollar: bank", DisplayName = "Nol daqiqalik kesh")]
    [DataRow("60|100 rubl|159 rubl|160 rubl|219 rubl", "100 rubl: bank|159 rubl: kesh|160 rubl: bank|219 rubl: kesh", DisplayName = "Yangilangan kurs yana to'liq muddat yashaydi")]
    public void Kesh(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa196", [.. kirish.Split('|'), ""]));
}

[TestClass]
public sealed class Vazifa197Tests
{
    [TestMethod]
    [DataRow("{\"ok\":true,\"result\":{\"request_id\":\"a1\"}}|{\"ok\":true,\"result\":{\"request_id\":\"a1\",\"verification_status\":{\"status\":\"code_invalid\"}}}|{\"ok\":true,\"result\":{\"request_id\":\"a1\",\"verification_status\":{\"status\":\"code_valid\"}}}|{\"ok\":false,\"error\":\"ACCESS_TOKEN_INVALID\"}", "a1: yuborildi|a1: kod xato|a1: kod to'g'ri|rad etildi: ACCESS_TOKEN_INVALID", DisplayName = "README misoli")]
    [DataRow("{\"ok\":true,\"result\":{\"request_id\":\"b7\",\"verification_status\":{\"status\":\"code_max_attempts_exceeded\"}}}|{\"ok\":true,\"result\":{\"request_id\":\"b8\",\"verification_status\":{\"status\":\"expired\"}}}|{\"ok\":true,\"result\":{\"request_id\":\"b9\",\"verification_status\":null}}", "b7: urinishlar tugadi|b8: muddati o'tgan|b9: yuborildi", DisplayName = "Qolgan holatlar va null")]
    [DataRow("{\"ok\":true,\"result\":{\"request_id\":\"c1\",\"verification_status\":{\"status\":\"code_locked\"}}}|{\"ok\":true,\"result\":{\"request_id\":\"c2\",\"verification_status\":{\"status\":\"code_valid\"}}}", "c1: noma'lum holat (code_locked)|c2: kod to'g'ri", DisplayName = "Noma'lum holatda yiqilmaydi")]
    [DataRow("{\"ok\":true,\"result\":{\"request_id\":\"d4\",\"phone_number\":\"998901234567\",\"request_cost\":0.01,\"delivery_status\":{\"status\":\"read\",\"updated_at\":1740826645},\"verification_status\":{\"status\":\"code_valid\"}}}", "d4: kod to'g'ri", DisplayName = "Ortiqcha maydonlar")]
    [DataRow("{\"ok\":false,\"error\":\"PHONE_NUMBER_INVALID\"}|{\"ok\":false,\"result\":null,\"error\":\"CODE_LENGTH_REQUIRED\"}", "rad etildi: PHONE_NUMBER_INVALID|rad etildi: CODE_LENGTH_REQUIRED", DisplayName = "Faqat rad javoblari")]
    public void Konvert(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa197", [.. kirish.Split('|'), ""]));
}

[TestClass]
public sealed class Vazifa198Tests
{
    [TestMethod]
    [DataRow("+998 90 123 45 67|90-123-45-67|12345|(91) 000 11 22", "saqlandi: +998 90 123 45 67|bor edi: +998 90 123 45 67|telefon emas: 12345|saqlandi: +998 91 000 11 22|Daftar: +998901234567, +998910001122", DisplayName = "README misoli")]
    [DataRow("901111111|902222222|903333333|904444444|998 90 222 22 22|abc", "saqlandi: +998 90 111 11 11|saqlandi: +998 90 222 22 22|saqlandi: +998 90 333 33 33|joy yo'q: +998 90 444 44 44|bor edi: +998 90 222 22 22|telefon emas: abc|Daftar: +998901111111, +998902222222, +998903333333", DisplayName = "To'lgan daftar va takror")]
    [DataRow("99890123456|7 901 234 567 89|9989012345678|keyin aytadi", "telefon emas: 99890123456|telefon emas: 7 901 234 567 89|telefon emas: 9989012345678|telefon emas: keyin aytadi|Daftar: bo'sh", DisplayName = "Uzunligi to'g'ri kelmaydi")]
    [DataRow("797901234567|tel: 93.555.00.01", "telefon emas: 797901234567|saqlandi: +998 93 555 00 01|Daftar: +998935550001", DisplayName = "12 ta raqam, lekin 998 emas")]
    [DataRow("\u0669\u0660\u0661\u0662\u0663\u0664\u0665\u0666\u0667|90 123 45 67", "telefon emas: \u0669\u0660\u0661\u0662\u0663\u0664\u0665\u0666\u0667|saqlandi: +998 90 123 45 67|Daftar: +998901234567", DisplayName = "Boshqa alifbo raqamlari")]
    public void Daftar(string kirish, string javob)
        => TaskRunner.Lines(javob.Split('|'), TaskRunner.Run("Vazifa198", [.. kirish.Split('|'), ""]));
}
