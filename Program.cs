
using System.Globalization;
using System.Reflection;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.ForegroundColor = ConsoleColor.Green;
int rastgele_sayı, deneme_sayısı = 0, bizim_sayı;
Random rastgele = new Random();
rastgele_sayı = rastgele.Next(1, 11);
double çarpan, para;
Console.Write("             Oynamak istediğiniz miktarı giriniz \n (Girdiğiniz miktar çarpı 1000 ₺ bonusla bakiyenize aktarılacaktır) \n" +
    "                       Yatırımım: ");
para = double.Parse(Console.ReadLine());
Console.Clear();
çarpan = para * 1000; 
CultureInfo turce_kultur= new CultureInfo("tr-TR");
string trkazanç =çarpan.ToString("C",turce_kultur);
Console.WriteLine("");
string Metin = ("Lütfen birsayı tahmin ediniz : ");
int metuz = Metin.Length;
for (int i = 0; i < 100; i++)
{
    Console.SetCursorPosition(i, 1);
    System.Threading.Thread.Sleep(10);
}
while (true)
{
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine($"--------------Bakiyeniz {çarpan} ₺ dir-------------------");
    Console.Write("Tahminim : ");
    bizim_sayı = int.Parse(Console.ReadLine());
    if (bizim_sayı != rastgele_sayı)
    {
        Console.WriteLine("Tüh bi daha dene");
        deneme_sayısı++;
        çarpan = çarpan * 1 / 10;
        Console.WriteLine($"{deneme_sayısı} defa denedin");
    }
    else
    {
        Console.WriteLine("Tebrikler doğru sayıyı tahmin ettiniz");
        deneme_sayısı++; 
        Console.WriteLine($"{çarpan} ₺ kazandınız");Console.ReadKey();break;
    }
}
