using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace VUV_BENZISKA
{
    class Program
    {
        public struct benziska_crpka
        {
            public int id;
            public string ime;

            public benziska_crpka(int idd, string imee)
            {
                id = idd;
                ime = imee;
            }
        }
        public struct spremnici
        {
            public int id;
            public string naziv;
            public int kapacitet;
            public int trenutno_stanje;
            public double cijena_po_litri;

            public spremnici(int idd, string nazivv, int kapacitett, int trenutnoo, double cijenaa)
            {
                id = idd;
                naziv = nazivv;
                kapacitet = kapacitett;
                trenutno_stanje = trenutnoo;
                cijena_po_litri = cijenaa;
            }
        }

        public static void PrikaziStanjeUSpremnicima()
        {
            // Using StreamReader to read JSON file
            using (StreamReader reader = new StreamReader("spremnici.json"))
            {
                string spremniciJson = reader.ReadToEnd();
                List<spremnici> lSpremnici = JsonConvert.DeserializeObject<List<spremnici>>(spremniciJson);
                foreach (spremnici spremnik in lSpremnici)
                {
                    Console.Write("ID: " + spremnik.id);
                    Console.Write("     Vrsta goriva: " + spremnik.naziv);
                    Console.Write("     Kapacitet spremnika: " + spremnik.kapacitet);
                    Console.Write("     Trenutno stanje: " + spremnik.trenutno_stanje);
                    Console.WriteLine("     Cijena: " + spremnik.cijena_po_litri + " eura po litri");
                }
            }
        }

        public static void AzuriranjePodataka()
        {
            Console.WriteLine("Izaberite:\n 1 - Ažuriranje stanja spremnika goriva\n 2 - Ažuriranje cijene goriva\nOdabir ažuriranja:");
            int azur = Convert.ToInt32(Console.ReadLine());
            switch (azur)
            {
                case 1:
                    AzurirajSpremnike();
                    break;
                case 2:
                    AzurirajGorivo();
                    break;
                default:
                    Console.WriteLine("Krivi broj unesen");
                    break;
            }
        }

        static void AzurirajSpremnike()
        {
            // Using StreamReader to read JSON file
            using (StreamReader reader = new StreamReader("spremnici.json"))
            {
                string spremniciJson = reader.ReadToEnd();
                List<spremnici> lSpremnici = JsonConvert.DeserializeObject<List<spremnici>>(spremniciJson);
                Console.WriteLine("Odaberite gorivo:\n1 - Diesel\n2 - Benzin\nOdabir: ");
                int gorivo = Convert.ToInt32(Console.ReadLine());
                spremnici odabraniSpremnik = new spremnici();

                if (gorivo == 1)
                {
                    foreach (var spremnik in lSpremnici)
                    {
                        if (spremnik.naziv == "Dizel")
                        {
                            odabraniSpremnik = spremnik;
                            break;
                        }
                    }
                }
                else if (gorivo == 2)
                {
                    foreach (var spremnik in lSpremnici)
                    {
                        if (spremnik.naziv == "Benzin")
                        {
                            odabraniSpremnik = spremnik;
                            break;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Nevažeći odabir goriva.");
                    return;
                }
                Console.WriteLine("Odabrani spremnik: " + odabraniSpremnik.naziv);
                Console.WriteLine("Trenutno stanje goriva: " + odabraniSpremnik.trenutno_stanje + " litara");
                Console.WriteLine("Cijena po litri: " + odabraniSpremnik.cijena_po_litri + " eura");

                Console.WriteLine("Unesite novu količinu goriva koju želite dodati (min. 1000 litara): ");
                int novaKolicina = Convert.ToInt32(Console.ReadLine());

                if (novaKolicina < 1000)
                {
                    Console.WriteLine("Minimalna količina koju možete dodati je 1000 litara.");
                    return;
                }

                int preostaloGorivo = odabraniSpremnik.kapacitet - odabraniSpremnik.trenutno_stanje;
                if (novaKolicina > preostaloGorivo)
                {
                    Console.WriteLine("Unesena količina prelazi preostali kapacitet spremnika.");
                    return;
                }

                // Ažuriraj stanje spremnika
                odabraniSpremnik.trenutno_stanje += novaKolicina;

                // Using StreamWriter to write back to the JSON file
                using (StreamWriter writer = new StreamWriter("spremnici.json"))
                {
                    string spremnici2Json = JsonConvert.SerializeObject(lSpremnici, Formatting.Indented);
                    writer.Write(spremnici2Json);
                }

                Console.WriteLine("Stanje spremnika za " + odabraniSpremnik.naziv + " je uspješno ažurirano.");
            }
        }

        static void AzurirajGorivo()
        {
            // Using StreamReader to read JSON file
            using (StreamReader reader = new StreamReader("spremnici.json"))
            {
                string spremniciJson = reader.ReadToEnd();
                List<spremnici> lSpremnici = JsonConvert.DeserializeObject<List<spremnici>>(spremniciJson);

                Console.WriteLine("Odaberite gorivo za ažuriranje cijene:\n1 - Diesel\n2 - Benzin\nOdabir: ");
                int gorivo = Convert.ToInt32(Console.ReadLine());
                spremnici odabraniSpremnik = new spremnici();

                if (gorivo == 1)
                {
                    foreach (var spremnik in lSpremnici)
                    {
                        if (spremnik.naziv == "Dizel")
                        {
                            odabraniSpremnik = spremnik;
                            break;
                        }
                    }
                }
                else if (gorivo == 2)
                {
                    foreach (var spremnik in lSpremnici)
                    {
                        if (spremnik.naziv == "Benzin")
                        {
                            odabraniSpremnik = spremnik;
                            break;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Nevažeći odabir goriva.");
                    return;
                }

                Console.WriteLine("Odabrano gorivo: " + odabraniSpremnik.naziv);
                Console.WriteLine("Trenutna cijena po litri: " + odabraniSpremnik.cijena_po_litri + " eura");

                Console.WriteLine("Unesite novu cijenu po litri: ");
                double novaCijena = Convert.ToDouble(Console.ReadLine());

                odabraniSpremnik.cijena_po_litri = novaCijena;

                for (int i = 0; i < lSpremnici.Count; i++)
                {
                    if (lSpremnici[i].id == odabraniSpremnik.id)
                    {
                        lSpremnici[i] = odabraniSpremnik;
                        break;
                    }
                }

                // Using StreamWriter to write back to the JSON file
                using (StreamWriter writer = new StreamWriter("spremnici.json"))
                {
                    string spremniciJsonUpdated = JsonConvert.SerializeObject(lSpremnici, Formatting.Indented);
                    writer.Write(spremniciJsonUpdated);
                }

                Console.WriteLine("Cijena goriva za " + odabraniSpremnik.naziv + " je uspješno ažurirana.");
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Dobrodošli! Molimo, upišite svoj ID.");
            // Using StreamReader to read the benziska_crpka JSON file
            using (StreamReader reader = new StreamReader("benziska_crpka.json"))
            {
                string benziskaJson = reader.ReadToEnd();
                List<benziska_crpka> lzaposlenici = JsonConvert.DeserializeObject<List<benziska_crpka>>(benziskaJson);
                foreach (benziska_crpka zaposlenik in lzaposlenici)
                {
                    Console.Write("ID: " + zaposlenik.id);
                    Console.WriteLine("     Ime: " + zaposlenik.ime);
                }

                Console.Write("Upišite svoj ID: ");
                int prijava = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                bool nadi = false;
                foreach (benziska_crpka zaposlenik in lzaposlenici)
                {
                    if (prijava == zaposlenik.id)
                    {
                        Console.WriteLine("Dobrodošli " + zaposlenik.ime);
                        nadi = true;
                        break;
                    }
                }
                if (!nadi)
                {
                    Console.WriteLine("ID nije pronađen!");
                    Console.ReadKey();
                    return;
                }
            }
            Console.WriteLine();

            Console.WriteLine("Odaberite opciju:");
            Console.WriteLine(" 1 - Pregled računa \n 2 - Stanje u spremnicima \n 3 - Ažuriraj stanje spremnika ili cijenu goriva \n 4 - Izradi račun \n 5 - Statistika prodanog goriva \n 6 - Ispis računa za dani period \n 7 - Odjava\n");


            while (true)
            {
                Console.Write("Odabir: ");
                int odabir = Convert.ToInt32(Console.ReadLine());
                switch (odabir)
                {
                    case 1:
                        break;
                    case 2:
                        PrikaziStanjeUSpremnicima();
                        break;
                    case 3:
                        AzuriranjePodataka();
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                    case 6:
                        break;
                    case 7:
                        return;
                    default:
                        Console.WriteLine("Pogrešan unos");
                        break;
                }
            }
        }
    }
}
