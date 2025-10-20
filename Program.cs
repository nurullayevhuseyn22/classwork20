using System.ComponentModel.Design;
using System.Linq.Expressions;

namespace temparatur
{
    internal class Program
    {
        static void Main(string[] args)
        { //1.
            try
            {
                Temperature();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta:" + ex.Message);
            }
            finally
            {
                Console.WriteLine("Temperatur yoxlanisi bitdi");
            }

            //2.
            try
            {
                Bookss();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta:" + ex.Message);
            }
            finally
            {
                Console.WriteLine("Kitab sistemi baglandi");
            }


            //3.
            try
            {
                Password();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta:" + ex.Message);
            }
            finally
            {
                Console.WriteLine("Parol yoxlamasi tamamlandi");
            }

            //4.
            try
            {
                BiletAl();
            }
            catch (Exception ex) 
            { 
                Console.WriteLine("Xeta:" +ex.Message);
            }
            finally
            {
                Console.WriteLine("Sistem Baglandi");
            }
        }

        //1
        static void Temperature()
        {
            Console.Write("Hava temparaturunu daxil edin:");
            int temp = Convert.ToInt32(Console.ReadLine());

            if (temp < -50 && temp > 60)
            {
                throw new Exception("Bu real temp deyil");
            }
            else
            {
                Console.WriteLine("Temparatur dogrudur");
            }
            if (temp < 0)
            {
                Console.WriteLine("Soyuq hava");
            }
            if (temp < 0 && temp < 30)
            {
                Console.WriteLine("Normal temparatur");
            }
            if (temp > 30)
            {
                Console.WriteLine("cox isti hava");
            }
        }


        //2
        static void Bookss()
        {
            string[] books = { "Harry Potter", "1984", "Shizofrenik", "Reqemsal qala", "Clarissa" };
            Console.Write("Sifaris etmek istediyiniz kitabin adin daxil edin:");
            string kitab = Console.ReadLine();
            if (!books.Contains(kitab))
            {
                throw new Exception("Bele kitab stokda yoxdur");
            }
            if (string.IsNullOrEmpty(kitab))
            {
                throw new Exception("kitab adi bosh ola bilmez");
            }
            else
            {
                Console.WriteLine("Sifaris qebul edildi");
            }
        }

        //3

        static void Password()
        {
            Console.Write("Zehmet olmasa parolunuzu daxil edin:");
            string parol = Console.ReadLine();

            if (parol.Length < 8)
            {
                throw new Exception("parol chox qisadir");
            }
            if (!parol.Any(char.IsDigit))
            {
                throw new Exception("Parolda en az bir reqem olmalidir");
            }
            if (parol.Any(char.IsUpper))
            {
                throw new Exception("Parolda en az bir boyuk herf olmalidir");
            }
            else
            {
                Console.WriteLine("Guclu parol");
            }
        }



        //4
        static void BiletAl()
        {
            Console.Write("Uchus tarixini daxil edin:");
            string input = Console.ReadLine();
            string[] parts = input.Split('.');
            int gun = int.Parse(parts[0]);
            int ay = int.Parse(parts[1]);
            int il = int.Parse(parts[2]);
            DateTime tarix = new DateTime(il, ay, gun);

            DateTime bugun = DateTime.Now.Date;
            DateTime birIlSonra = bugun.AddYears(1);

            if (tarix < bugun)
            {
                throw new Exception("Keçmiş tarix alına bilmez");
            }
            else if (tarix > birIlSonra)
            {
                throw new Exception("Bu tarix üçün satış yoxdur");
            }
            else
            {
                Console.WriteLine("Bilet uğurla bron edildi");
            }
        }
    }
}


