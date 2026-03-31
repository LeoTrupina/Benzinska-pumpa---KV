using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using ConsoleTables;

namespace VUV_BENZISKA
{
    public struct config
    {
        public int id;
        public string ime;
        public string prezime;
        public string lozinka;

        public config(int idd, string imee, string prezimee, string lozinkaa)
        {
            id = idd;
            ime = imee;
            prezime = prezimee;
            lozinka = lozinkaa;
        }
    }

    public struct vrste_placanja
    {
        public int id_placanja;
        public string nacin;

        public vrste_placanja(int id_placanjaa, string nacinn)
        {
            id_placanja = id_placanjaa;
            nacin = nacinn;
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

    public struct racuni
    {
        public int id;
        public string vrijeme;
        public string datum;
        public string zaposlenik;
        public string vrsta_goriva;
        public int kolicina;
        public double cijena_po_litri;
        public float ukupna_cijena;
        public decimal PDV;
        public string vrste_placanja;

        public racuni(int idd, string vrijemee, string datumm, string zaposlenikk, string vrsta_gorivaa, int kolicinaa, float cijena_po_litrii, float ukupna_cijenaa, decimal PDVV, string vrste_placanjaa)
        {
            id = idd;
            vrijeme = vrijemee;
            datum = datumm;
            zaposlenik = zaposlenikk;
            vrsta_goriva = vrsta_gorivaa;
            kolicina = kolicinaa;
            cijena_po_litri = cijena_po_litrii;
            ukupna_cijena = ukupna_cijenaa;
            PDV = PDVV;
            vrste_placanja = vrste_placanjaa;
        }
    }
    public struct benzinska_crpka
    {
        public int id;
        public string naziv;
        public string adresa;
        public string postaja;
        public string telefon;
        public string stopa_PDV;

        public benzinska_crpka (int idd, string nazivv, string adresaa, string postajaa, string telefonn, string stopaa)
        {
            id = idd;
            naziv = nazivv;
            adresa = adresaa;
            postaja = postajaa;
            telefon = telefonn;
            stopa_PDV = stopaa;
        }
    }
    class Program
    {

        public static void PrikaziStanjeUSpremnicima()
        {
            try
            {
                string stanjeJson = "C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json";
                string spremniciJson;

                using (StreamReader spremnici_sr = new StreamReader(stanjeJson))
                {
                    spremniciJson = spremnici_sr.ReadToEnd();
                }

                List<spremnici> lSpremnici = JsonConvert.DeserializeObject<List<spremnici>>(spremniciJson);

                var table = new ConsoleTable("ID", "Vrsta Goriva", "Kapacitet", "Trenutno Stanje", "Cijena po L");

                foreach (spremnici spremnik in lSpremnici)
                {
                    table.AddRow(spremnik.id, spremnik.naziv, spremnik.kapacitet, spremnik.trenutno_stanje, spremnik.cijena_po_litri + " eura");
                }

                table.Write(Format.Alternative);
                Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nGreška: " + ex.Message + "\n\n(Pritisni bilo koju tipku za povratak)");
                Console.ReadKey();
            }
        }

        public static void AzurirajStanje()
        {
            try
            {
                Console.WriteLine("3 - Ažuriraj stanje spremnika ili cijenu goriva");
                Console.WriteLine("\nOdaberite što želite ažurirati\n\n1 - Stanje u spremnicima\n2 - Cijenu goriva");
                Console.Write("\nOdabir: ");
                int odabirazuriranja = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();
                switch (odabirazuriranja)
                {
                    case 1:
                        AzurirajSpremnike();
                        break;
                    case 2:
                        AzurirajCijenu();
                        break;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Molimo unesite broj.\n\n");
                AzurirajStanje();
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nGreška: " + ex.Message + "\n\n(Pritisni bilo koju tipku za povratak)");
                Console.ReadKey();
            }
        }

        public static void AzurirajSpremnike()
        {
            try
            {
                string jsonSpremnik = "";
                StreamReader srSpremnik = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json");
                using (srSpremnik)
                {
                    jsonSpremnik = srSpremnik.ReadToEnd();
                }
                List<spremnici> lSpremnik = new List<spremnici>();
                lSpremnik = JsonConvert.DeserializeObject<List<spremnici>>(jsonSpremnik);
                Console.WriteLine("Ažuriraj spremnik:\n1 - Benzin\n2 - Dizel\n3 - Vrati se na glavni izbornik\n");
                Console.Write("Odabir: ");
                int odabirspremnika = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (odabirspremnika)
                {
                    case 1:
                        for (int i = 0; i < lSpremnik.Count; i++)
                        {
                            if (lSpremnik[i].id == 1)
                            {
                                if (lSpremnik[i].trenutno_stanje > 19000)
                                {
                                    Console.WriteLine("Razina goriva u spremniku se ne može ažurirati (spremnik je pun (>19000 litara)");
                                    break;
                                }
                                int noviKapacitet;
                                int razlika = (lSpremnik[i].kapacitet - lSpremnik[i].trenutno_stanje);
                                do
                                {
                                    Console.WriteLine("Unesite novo stanje spremnika za benzin (min. 1000 litara, max. " + razlika + " litara):");
                                    noviKapacitet = Convert.ToInt32(Console.ReadLine());

                                    if (noviKapacitet < 1000)
                                    {
                                        Console.WriteLine("Količina nadodanog goriva mora biti veća ili jednaka 1000 litara. Pokušajte ponovno.");
                                    }
                                    if (noviKapacitet > razlika)
                                    {
                                        Console.WriteLine("Količinaa mora biti manja ili jednaka " + razlika + " litara. Pokušajte ponovno.");
                                    }
                                } while (noviKapacitet < 1000 || noviKapacitet > razlika);

                                noviKapacitet += lSpremnik[i].trenutno_stanje;

                                lSpremnik[i] = new spremnici
                                {
                                    id = lSpremnik[i].id,
                                    naziv = lSpremnik[i].naziv,
                                    kapacitet = lSpremnik[i].kapacitet,
                                    trenutno_stanje = noviKapacitet,
                                    cijena_po_litri = lSpremnik[i].cijena_po_litri
                                };
                                Console.WriteLine("Cijena uspješno ažurirana");
                            }
                        }
                        break;
                    case 2:
                        for (int i = 0; i < lSpremnik.Count; i++)
                        {
                            if (lSpremnik[i].id == 2)
                            {
                                if (lSpremnik[i].trenutno_stanje > 19000)
                                {
                                    Console.WriteLine("Razina goriva u spremniku se ne može ažurirati (spremnik je pun (>19000 litara))");
                                    break;
                                }
                                int noviKapacitet2;
                                int razlika = (lSpremnik[i].kapacitet - lSpremnik[i].trenutno_stanje);
                                do
                                {
                                    Console.WriteLine("Unesite novo stanje spremnika za benzin (min. 1000 litara, max. " + razlika + " litara):");
                                    noviKapacitet2 = Convert.ToInt32(Console.ReadLine());

                                    if (noviKapacitet2 < 1000)
                                    {
                                        Console.WriteLine("Količina nadodanog goriva mora biti veća ili jednaka 1000 litara. Pokušajte ponovno.");
                                    }
                                    if (noviKapacitet2 > razlika)
                                    {
                                        Console.WriteLine("Cijena mora biti manja ili jednaka " + razlika + " litara. Pokušajte ponovno.");
                                    }
                                } while (noviKapacitet2 < 1000 || noviKapacitet2 > razlika);

                                noviKapacitet2 += lSpremnik[i].trenutno_stanje;

                                lSpremnik[i] = new spremnici
                                {
                                    id = lSpremnik[i].id,
                                    naziv = lSpremnik[i].naziv,
                                    kapacitet = lSpremnik[i].kapacitet,
                                    trenutno_stanje = noviKapacitet2,
                                    cijena_po_litri = lSpremnik[i].cijena_po_litri
                                };
                                Console.WriteLine("Stanje u spremnicima uspješno ažurirano");
                            }
                        }
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                        Console.ReadKey();
                        return;
                }
                string noviJson = JsonConvert.SerializeObject(lSpremnik, Formatting.Indented);

                using (StreamWriter sw = new StreamWriter("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json"))
                {
                    sw.Write(noviJson);
                }
                PrikaziStanjeUSpremnicima();
            }
            catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Molimo unesite broj.\n\n");
                AzurirajSpremnike();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
            }
        }

        public static void AzurirajCijenu()
        {
            try
            {
                string jsonCijena = "";
                StreamReader srCijena = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json");
                using (srCijena)
                {
                    jsonCijena = srCijena.ReadToEnd();
                }

                List<spremnici> lCijena = new List<spremnici>();
                lCijena = JsonConvert.DeserializeObject<List<spremnici>>(jsonCijena);

                for (int i = 0; i < lCijena.Count; i++)
                {
                    if (lCijena[i].id == 1)
                    {
                        Console.WriteLine("Vrsta goriva: " + lCijena[i].naziv + "\nTrenutna cijena: " + lCijena[i].cijena_po_litri);
                    }
                }
                Console.WriteLine();
                for (int i = 0; i < lCijena.Count; i++)
                {
                    if (lCijena[i].id == 2)
                    {
                        Console.WriteLine("Vrsta goriva: " + lCijena[i].naziv + "\nTrenutna cijena: " + lCijena[i].cijena_po_litri);
                    }
                }
                Console.WriteLine();

                Console.WriteLine("Promjena cijene:\n1 - Benzin\n2 - Dizel\n3 - Vrati se na glavni izbornik\n");
                Console.Write("Odabir: ");
                int odabircijene = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (odabircijene)
                {
                    case 1:
                        for (int i = 0; i < lCijena.Count; i++)
                        {
                            if (lCijena[i].id == 1)
                            {
                                double novaCijena;
                                do
                                {
                                    Console.WriteLine("Unesite novu cijenu po litri za benzin (mora biti veća od 0):");
                                    novaCijena = Convert.ToDouble(Console.ReadLine());

                                    if (novaCijena <= 0)
                                    {
                                        Console.WriteLine("Cijena mora biti veća od 0. Pokušajte ponovno.");
                                    }

                                } while (novaCijena <= 0);

                                lCijena[i] = new spremnici
                                {
                                    id = lCijena[i].id,
                                    naziv = lCijena[i].naziv,
                                    kapacitet = lCijena[i].kapacitet,
                                    trenutno_stanje = lCijena[i].trenutno_stanje,
                                    cijena_po_litri = novaCijena
                                };
                            }
                        }
                        Console.WriteLine("Cijena uspješno ažurirana");
                        break;
                    case 2:
                        for (int i = 0; i < lCijena.Count; i++)
                        {
                            if (lCijena[i].id == 2)
                            {
                                double novaCijena2;
                                do
                                {
                                    Console.WriteLine("Unesite novu cijenu po litri za dizel (mora biti veća od 0):");
                                    novaCijena2 = Convert.ToDouble(Console.ReadLine());

                                    if (novaCijena2 <= 0)
                                    {
                                        Console.WriteLine("Cijena mora biti veća od 0. Pokušajte ponovno.");
                                    }

                                } while (novaCijena2 <= 0);

                                lCijena[i] = new spremnici
                                {
                                    id = lCijena[i].id,
                                    naziv = lCijena[i].naziv,
                                    kapacitet = lCijena[i].kapacitet,
                                    trenutno_stanje = lCijena[i].trenutno_stanje,
                                    cijena_po_litri = novaCijena2
                                };
                            }
                        }
                        Console.WriteLine("Cijena uspješno ažurirana");
                        break;
                    case 3:
                        return;
                    default:
                        Console.WriteLine("Krivi unos");
                        break;
                }
                PrikaziStanjeUSpremnicima();
                string noviJson = JsonConvert.SerializeObject(lCijena, Formatting.Indented);

                using (StreamWriter sw = new StreamWriter("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json"))
                {
                    sw.Write(noviJson);
                }
            }
            catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Molimo unesite broj.\n\n");
                AzurirajCijenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
            }

        }

        public static void IzradaRacuna(string imeZaposlenik)
        {
            try
            {
                string jsonSpremnikiCijena = "";
                StreamReader srSpremnik = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json");
                using (srSpremnik)
                {
                    jsonSpremnikiCijena = srSpremnik.ReadToEnd();
                }
                List<spremnici> lSpremnik = new List<spremnici>();
                lSpremnik = JsonConvert.DeserializeObject<List<spremnici>>(jsonSpremnikiCijena);

                string jsonCrpka = "";
                StreamReader srCrpka = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\benzinska_crpka.json");
                using (srCrpka)
                {
                    jsonCrpka = srCrpka.ReadToEnd();
                }
                List<benzinska_crpka> lCrpka = new List<benzinska_crpka>();
                lCrpka = JsonConvert.DeserializeObject<List<benzinska_crpka>>(jsonCrpka);
                benzinska_crpka gasStation = lCrpka[0];


                List<racuni> noviRacun = new List<racuni>();

                string najnovijiJson = File.ReadAllText("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\racuni.json");
                List<racuni> dLista = JsonConvert.DeserializeObject<List<racuni>>(najnovijiJson);
                if (dLista != null)
                {
                    noviRacun = dLista;
                }
                else
                {
                    noviRacun = new List<racuni>();
                }

                while (true)
                {
                    Console.WriteLine("Unesite tip goriva\n\n1 - Benzin\n2 - Dizel\n\n3 - Povratak na glavni meni");
                    Console.Write("\nOdabir: ");
                    int izborgoriva = Convert.ToInt32(Console.ReadLine());
                    switch (izborgoriva)
                    {
                        case 1:
                            for (int i = 0; i < lSpremnik.Count; i++)
                            {
                                if (lSpremnik[i].id == 1)
                                {
                                    if (lSpremnik[i].trenutno_stanje < 5)
                                    {
                                        Console.WriteLine();
                                        Console.WriteLine("Spremnik benzina je prazan!");
                                        Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                                        Console.ReadKey();
                                        return;
                                    }
                                    Console.WriteLine("\nVrsta goriva: " + lSpremnik[i].naziv + "\n\nStanje u spremnicima: " + lSpremnik[i].trenutno_stanje + "\nTrenutna cijena: " + lSpremnik[i].cijena_po_litri);
                                    int kolicinagoriva;
                                    string vrstaGoriva = "Benzin";
                                    do
                                    {
                                        Console.Write("\nUnesite količinu goriva: ");
                                        kolicinagoriva = Convert.ToInt32(Console.ReadLine());
                                        if (kolicinagoriva < 5 || kolicinagoriva > lSpremnik[i].trenutno_stanje)
                                        {
                                            Console.WriteLine("\nKoličina goriva mora biti >= 5 litara i <= " + lSpremnik[i].trenutno_stanje + " litara");
                                        }
                                    } while (kolicinagoriva < 5 || kolicinagoriva > lSpremnik[i].trenutno_stanje);

                                    double ukupnaCijena = kolicinagoriva * lSpremnik[i].cijena_po_litri;
                                    double PDVV = ukupnaCijena - (ukupnaCijena * 0.25);
                                    PDVV = ukupnaCijena - PDVV;
                                    decimal d = (decimal)PDVV;
                                    decimal dc = Math.Round(d, 2);
                                    string vrijeme = DateTime.Now.ToString("HH:mm:ss");
                                    string datum = DateTime.Now.ToString("dd/MM/yyyy");
                                    string vrstaPlacanja = "";
                                    using (StreamReader sr = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\vrste_placanja.json"))
                                    {
                                        string jsonVrste = sr.ReadToEnd();
                                        List<vrste_placanja> lVrstePlacanja = JsonConvert.DeserializeObject<List<vrste_placanja>>(jsonVrste);
                                        int odabranaVrsta;
                                        do
                                        {
                                            Console.WriteLine("\nVrsta plaćanja:\n\n1 - Gotovina\n2 - Kartica\n3 - R1 račun\n4 - Povratak na glavni meni");
                                            Console.Write("\nOdabir: ");
                                            odabranaVrsta = Convert.ToInt32(Console.ReadLine());

                                            if (odabranaVrsta >= 1 && odabranaVrsta <= 3)
                                            {
                                                for (int j = 0; j < lVrstePlacanja.Count; j++)
                                                {
                                                    switch (odabranaVrsta)
                                                    {
                                                        case 1:
                                                            if (lVrstePlacanja[j].id_placanja == 1)
                                                            {
                                                                vrstaPlacanja = lVrstePlacanja[j].nacin;
                                                            }
                                                            break;
                                                        case 2:
                                                            if (lVrstePlacanja[j].id_placanja == 2)
                                                            {
                                                                vrstaPlacanja = lVrstePlacanja[j].nacin;
                                                            }
                                                            break;
                                                        case 3:
                                                            if (lVrstePlacanja[j].id_placanja == 3)
                                                            {
                                                                vrstaPlacanja = lVrstePlacanja[j].nacin;
                                                            }
                                                            break;
                                                    }
                                                }
                                            }
                                            else if (odabranaVrsta == 4)
                                            {
                                                Console.Clear();
                                                return;
                                            }
                                            else
                                            {
                                                Console.WriteLine("\nKrivi unos! Upišite ponovno.\n");
                                            }

                                        } while (odabranaVrsta < 1 || odabranaVrsta > 4);
                                    }

                                    Console.WriteLine();
                                    Console.WriteLine("*********************************");
                                    Console.WriteLine(lCrpka[0].naziv + "\n" + lCrpka[0].adresa + "\n" + lCrpka[0].postaja + "\n" + lCrpka[0].telefon);
                                    Console.WriteLine("Račun broj: " + (noviRacun.Count + 1));
                                    Console.WriteLine("Vrijeme izdavanja: " + vrijeme);
                                    Console.WriteLine("Datum izdavanja: " + datum);
                                    Console.WriteLine(vrstaGoriva);
                                    Console.WriteLine(lSpremnik[i].cijena_po_litri + " * " + kolicinagoriva + " L = " + ukupnaCijena);
                                    Console.WriteLine("ZA PLATITI EUR              " + ukupnaCijena);
                                    Console.WriteLine("Način plaćanja: " + vrstaPlacanja);
                                    Console.WriteLine(lCrpka[0].stopa_PDV + "  (" + PDVV + " EUR)");
                                    Console.WriteLine("Prodavač: " + imeZaposlenik);
                                    Console.WriteLine("Hvala! Želimo vam sretan put!");
                                    Console.WriteLine("*********************************");
                                    Console.WriteLine();

                                    racuni novi = new racuni
                                    {
                                        id = noviRacun.Count + 1,
                                        vrijeme = vrijeme,
                                        datum = datum,
                                        zaposlenik = imeZaposlenik,
                                        vrsta_goriva = vrstaGoriva,
                                        kolicina = kolicinagoriva,
                                        cijena_po_litri = lSpremnik[i].cijena_po_litri,
                                        ukupna_cijena = (float)ukupnaCijena,
                                        PDV = dc,
                                        vrste_placanja = vrstaPlacanja
                                    };

                                    int privremena = lSpremnik[i].trenutno_stanje - kolicinagoriva;


                                    lSpremnik[i] = new spremnici
                                    {
                                        id = lSpremnik[i].id,
                                        naziv = lSpremnik[i].naziv,
                                        kapacitet = lSpremnik[i].kapacitet,
                                        trenutno_stanje = privremena,
                                        cijena_po_litri = lSpremnik[i].cijena_po_litri
                                    };


                                    noviRacun.Add(novi);
                                    string noviJson = JsonConvert.SerializeObject(noviRacun, Formatting.Indented);
                                    using (StreamWriter sw = new StreamWriter("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\racuni.json"))
                                    {
                                        sw.Write(noviJson);
                                    }

                                    string noviSpremniciJson = JsonConvert.SerializeObject(lSpremnik, Formatting.Indented);
                                    using (StreamWriter swSpremnici = new StreamWriter("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json"))
                                    {
                                        swSpremnici.Write(noviSpremniciJson);
                                    }

                                }
                            }
                            Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                            Console.ReadKey();
                            return;
                        case 2:
                            for (int i = 0; i < lSpremnik.Count; i++)
                            {
                                if (lSpremnik[i].id == 2)
                                {
                                    if (lSpremnik[i].trenutno_stanje < 5)
                                    {
                                        Console.WriteLine();
                                        Console.WriteLine("Spremnik dizela je prazan!");
                                        Console.WriteLine();
                                        Console.WriteLine("\n (Pritisni bilo koju tipku za povratak na glavni meni)");
                                        Console.ReadKey();
                                        return;
                                    }
                                    Console.WriteLine("\nVrsta goriva: " + lSpremnik[i].naziv + "\n\nStanje u spremnicima: " + lSpremnik[i].trenutno_stanje + "\nTrenutna cijena: " + lSpremnik[i].cijena_po_litri);
                                    int kolicinagoriva;
                                    string vrstaGoriva = "Dizel";
                                    do
                                    {
                                        Console.Write("\nUnesite količinu goriva: ");
                                        kolicinagoriva = Convert.ToInt32(Console.ReadLine());
                                        if (kolicinagoriva < 5 || kolicinagoriva > lSpremnik[i].trenutno_stanje)
                                        {
                                            Console.WriteLine("\nKoličina goriva mora biti >= 5 litara i <= " + lSpremnik[i].trenutno_stanje + " litara");
                                        }
                                    } while (kolicinagoriva < 5 || kolicinagoriva > lSpremnik[i].trenutno_stanje);

                                    double ukupnaCijena = kolicinagoriva * lSpremnik[i].cijena_po_litri;
                                    double PDVV = ukupnaCijena - (ukupnaCijena * 0.25);
                                    PDVV = ukupnaCijena - PDVV;
                                    decimal d = (decimal)PDVV;
                                    decimal dc = Math.Round(d, 2);
                                    string vrijeme = DateTime.Now.ToString("HH:mm:ss");
                                    string datum = DateTime.Now.ToString("dd/MM/yyyy");
                                    string vrstaPlacanja = "";
                                    using (StreamReader sr = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\vrste_placanja.json"))
                                    {
                                        string jsonVrste = sr.ReadToEnd();
                                        List<vrste_placanja> lVrstePlacanja = JsonConvert.DeserializeObject<List<vrste_placanja>>(jsonVrste);
                                        int odabranaVrsta;
                                        do
                                        {
                                            Console.WriteLine("\nVrsta plaćanja:\n\n1 - Gotovina\n2 - Kartica\n3 - R1 račun\n4 - Povratak na glavni meni");
                                            Console.Write("\nOdabir: ");
                                            odabranaVrsta = Convert.ToInt32(Console.ReadLine());

                                            if (odabranaVrsta >= 1 && odabranaVrsta <= 3)
                                            {
                                                for (int j = 0; j < lVrstePlacanja.Count; j++)
                                                {
                                                    switch (odabranaVrsta)
                                                    {
                                                        case 1:
                                                            if (lVrstePlacanja[j].id_placanja == 1)
                                                            {
                                                                vrstaPlacanja = lVrstePlacanja[j].nacin;
                                                            }
                                                            break;
                                                        case 2:
                                                            if (lVrstePlacanja[j].id_placanja == 2)
                                                            {
                                                                vrstaPlacanja = lVrstePlacanja[j].nacin;
                                                            }
                                                            break;
                                                        case 3:
                                                            if (lVrstePlacanja[j].id_placanja == 3)
                                                            {
                                                                vrstaPlacanja = lVrstePlacanja[j].nacin;
                                                            }
                                                            break;
                                                    }
                                                }
                                            }
                                            else if (odabranaVrsta == 4)
                                            {
                                                Console.Clear();
                                                return;
                                            }
                                            else
                                            {
                                                Console.WriteLine("\nKrivi unos! Upišite ponovno.\n");
                                            }

                                        } while (odabranaVrsta < 1 || odabranaVrsta > 4);
                                    }

                                    Console.WriteLine();
                                    Console.WriteLine("*********************************");
                                    Console.WriteLine(lCrpka[0].naziv + "\n" + lCrpka[0].adresa + "\n" + lCrpka[0].postaja + "\n" + lCrpka[0].telefon);
                                    Console.WriteLine("Račun broj: " + (noviRacun.Count + 1));
                                    Console.WriteLine("Vrijeme izdavanja: " + vrijeme);
                                    Console.WriteLine("Datum izdavanja: " + datum);
                                    Console.WriteLine(vrstaGoriva);
                                    Console.WriteLine(lSpremnik[i].cijena_po_litri + " * " + kolicinagoriva + " L = " + ukupnaCijena);
                                    Console.WriteLine("ZA PLATITI EUR              " + ukupnaCijena);
                                    Console.WriteLine("Način plaćanja: " + vrstaPlacanja);
                                    Console.WriteLine(lCrpka[0].stopa_PDV + "  (" + PDVV + " EUR)");
                                    Console.WriteLine("Prodavač: " + imeZaposlenik);
                                    Console.WriteLine("Hvala! Želimo vam sretan put!");
                                    Console.WriteLine("*********************************");
                                    Console.WriteLine();

                                    racuni novi = new racuni
                                    {
                                        id = noviRacun.Count + 1,
                                        vrijeme = vrijeme,
                                        datum = datum,
                                        zaposlenik = imeZaposlenik,
                                        vrsta_goriva = vrstaGoriva,
                                        kolicina = kolicinagoriva,
                                        cijena_po_litri = lSpremnik[i].cijena_po_litri,
                                        ukupna_cijena = (float)ukupnaCijena,
                                        PDV = dc,
                                        vrste_placanja = vrstaPlacanja
                                    };

                                    int privremena = lSpremnik[i].trenutno_stanje - kolicinagoriva;


                                    lSpremnik[i] = new spremnici
                                    {
                                        id = lSpremnik[i].id,
                                        naziv = lSpremnik[i].naziv,
                                        kapacitet = lSpremnik[i].kapacitet,
                                        trenutno_stanje = privremena,
                                        cijena_po_litri = lSpremnik[i].cijena_po_litri
                                    };


                                    noviRacun.Add(novi);
                                    string noviJson = JsonConvert.SerializeObject(noviRacun, Formatting.Indented);
                                    using (StreamWriter sw = new StreamWriter("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\racuni.json"))
                                    {
                                        sw.Write(noviJson);
                                    }

                                    string noviSpremniciJson = JsonConvert.SerializeObject(lSpremnik, Formatting.Indented);
                                    using (StreamWriter swSpremnici = new StreamWriter("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\spremnici.json"))
                                    {
                                        swSpremnici.Write(noviSpremniciJson);
                                    }

                                }
                            }
                            Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                            Console.ReadKey();
                            return;
                        case 3:
                            return;
                        default:
                            Console.WriteLine("Krivi unos!");
                            break;
                    }
                }
            }
            catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Molimo unesite broj.\n\n");
                IzradaRacuna(imeZaposlenik);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
                Console.ReadKey();
            }
        }

        public static void StatistikaProdaje()
        {
            try
            {
                string jsonRacun = "";
                StreamReader srRacun = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\racuni.json");
                using (srRacun)
                {
                    jsonRacun = srRacun.ReadToEnd();
                }
                List<racuni> lPrikaz = new List<racuni>();
                lPrikaz = JsonConvert.DeserializeObject<List<racuni>>(jsonRacun);

                double benzinKolicina = 0;
                decimal benzinPrihod = 0;
                double dizelKolicina = 0;
                decimal dizelPrihod = 0;

                List<string> zaposlenici = new List<string>();
                List<double> kolicineGoriva = new List<double>();

                foreach (racuni prikaz in lPrikaz)
                {
                    if (prikaz.vrsta_goriva == "Benzin")
                    {
                        benzinKolicina += prikaz.kolicina;
                        benzinPrihod += (decimal)prikaz.ukupna_cijena;
                    }
                    else if (prikaz.vrsta_goriva == "Dizel")
                    {
                        dizelKolicina += prikaz.kolicina;
                        dizelPrihod += (decimal)prikaz.ukupna_cijena;
                    }

                    int k = zaposlenici.IndexOf(prikaz.zaposlenik);
                    if (k != -1)
                    {
                        kolicineGoriva[k] += prikaz.kolicina;
                    }
                    else
                    {
                        zaposlenici.Add(prikaz.zaposlenik);
                        kolicineGoriva.Add(prikaz.kolicina);
                    }
                }
                Console.WriteLine("5 – Statistika prodanog goriva");
                Console.WriteLine("\nUkupna količina prodanog benzina: " + benzinKolicina + " litara");
                Console.WriteLine("Ukupni prihod od prodanog benzina: " + benzinPrihod + " EUR\n");
                Console.WriteLine("Ukupna količina prodanog dizela: " + dizelKolicina + " litara");
                Console.WriteLine("Ukupni prihod od prodanog dizela: " + dizelPrihod + " EUR");
                Console.WriteLine();

                for (int i = 0; i < kolicineGoriva.Count - 1; i++)
                {
                    for (int j = i + 1; j < kolicineGoriva.Count; j++)
                    {
                        if (kolicineGoriva[i] < kolicineGoriva[j])
                        {
                            double pomocG = kolicineGoriva[i];
                            kolicineGoriva[i] = kolicineGoriva[j];
                            kolicineGoriva[j] = pomocG;

                            string pomocZ = zaposlenici[i];
                            zaposlenici[i] = zaposlenici[j];
                            zaposlenici[j] = pomocZ;
                        }
                    }
                }
                Console.WriteLine();
                Console.WriteLine("Zaposlenici sortirani prema količini prodanog goriva:");
                Console.WriteLine();
                for (int i = 0; i < zaposlenici.Count; i++)
                {
                    Console.WriteLine(zaposlenici[i] + ": " + kolicineGoriva[i] + " litara");
                }
                Console.WriteLine("\n\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                Console.ReadKey();
            }

            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
            }
        }

        public static void PrikazSvihRacuna()
        {
            try
            {
                string jsonRacun = "";
                StreamReader srRacun = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\racuni.json");
                using (srRacun)
                {
                    jsonRacun = srRacun.ReadToEnd();
                }
                List<racuni> lRacun = new List<racuni>();
                lRacun = JsonConvert.DeserializeObject<List<racuni>>(jsonRacun);

                double ukupanZbroj = 0;
                double benzinZbroj = 0;
                double dizelZbroj = 0;


                foreach (racuni racun in lRacun)
                {
                    Console.WriteLine();
                    Console.WriteLine("*********************");
                    Console.WriteLine("ID računa: " + racun.id);
                    Console.WriteLine("Vrijeme izdavanja: " + racun.vrijeme);
                    Console.WriteLine("Datum izdavanja: " + racun.datum);
                    Console.WriteLine("Zaposlenik: " + racun.zaposlenik);
                    Console.WriteLine("Vrsta goriva: " + racun.vrsta_goriva);
                    Console.WriteLine("Količina goriva: " + racun.kolicina);
                    Console.WriteLine("Cijena po litri: " + racun.cijena_po_litri);
                    Console.WriteLine("Sveukupna cijena: " + racun.ukupna_cijena);
                    Console.WriteLine("PDV: " + racun.PDV);
                    Console.WriteLine("Vrsta plaćanja: " + racun.vrste_placanja);
                    Console.WriteLine("*********************");
                    Console.WriteLine();

                    ukupanZbroj += racun.kolicina;
                    if (racun.vrsta_goriva == "Benzin")
                    {
                        benzinZbroj += racun.kolicina;
                    }
                    else
                    {
                        dizelZbroj += racun.kolicina;
                    }

                }
                double postotak;
                if (benzinZbroj > dizelZbroj)
                {
                    postotak = (benzinZbroj / ukupanZbroj) * 100;
                    decimal d = (decimal)postotak;
                    decimal dc = Math.Round(d, 2);
                    Console.WriteLine("Najprodavanije gorivo je benzin (" + dc + "%)");
                    Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                    Console.ReadKey();
                    return;
                }
                else if (dizelZbroj > benzinZbroj)
                {
                    postotak = (dizelZbroj / ukupanZbroj) * 100;
                    decimal d = (decimal)postotak;
                    decimal dc = Math.Round(d, 2);
                    Console.WriteLine("Najprodavanije gorivo je dizel (" + dc + "%)");
                    Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    Console.WriteLine("Benzin i dizel su jednako prodavani (Benzin 50% Dizel 50%)");
                    Console.WriteLine();
                }
                Console.WriteLine("\n(Pritisni bilo koju tipku za povratak na glavni meni)");
                Console.ReadKey();
            }

            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
            }
        }

        public static void IspisRacunaZaPeriod()
        {
            try
            {
                string jsonRacun = "";
                using (StreamReader srRacun = new StreamReader("C:\\Users\\Leo\\source\\repos\\VUV-BENZISKA\\VUV-BENZISKA\\racuni.json"))
                {
                    jsonRacun = srRacun.ReadToEnd();
                }

                List<racuni> lRacuni = JsonConvert.DeserializeObject<List<racuni>>(jsonRacun);

                DateTime datumPocetak;
                DateTime datumZavrsetak;

                while (true)
                {
                    Console.WriteLine("Unesite datum početka (dd.MM.yyyy): ");
                    datumPocetak = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

                    Console.WriteLine("\nUnesite datum završetka (dd.MM.yyyy): ");
                    datumZavrsetak = DateTime.ParseExact(Console.ReadLine(), "dd.MM.yyyy", null);

                    if (datumPocetak > datumZavrsetak)
                    {
                        Console.Clear();
                        Console.WriteLine("\nNevažeći datumi (početak je veći od završetka!)\n\n");
                    }
                    else
                    {
                        break;
                    }
                }
                List<racuni> filtriraniRacuni = new List<racuni>();

                for (int i = 0; i < lRacuni.Count; i++)
                {
                    DateTime racunDatum = DateTime.ParseExact(lRacuni[i].datum, "dd.MM.yyyy", null);
                    if (racunDatum >= datumPocetak && racunDatum <= datumZavrsetak)
                    {
                        filtriraniRacuni.Add(lRacuni[i]);
                    }
                }
                if (filtriraniRacuni.Count >= 1)
                {
                    Console.WriteLine("Računi u zadanom periodu:");
                    foreach (racuni racun in filtriraniRacuni)
                    {
                        Console.WriteLine("\n*********************");
                        Console.WriteLine("ID: " + racun.id);
                        Console.WriteLine("Vrijeme: " + racun.vrijeme);
                        Console.WriteLine("Datum: " + racun.datum);
                        Console.WriteLine("Zaposlenik: " + racun.zaposlenik);
                        Console.WriteLine("Vrsta goriva: " + racun.vrsta_goriva);
                        Console.WriteLine("Količina: " + racun.kolicina);
                        Console.WriteLine("Cijena po litri: " + racun.cijena_po_litri);
                        Console.WriteLine("Ukupna cijena: " + racun.ukupna_cijena);
                        Console.WriteLine("PDV: " + racun.PDV);
                        Console.WriteLine("Vrsta plaćanja: " + racun.vrste_placanja);
                        Console.WriteLine("*********************\n");
                    }
                }
                else
                {
                    Console.WriteLine("\nNema računa u zadanom periodu!\n");
                }
                Console.WriteLine("(Pritisnite bilo koju tipku za povratak na glavni meni)");
                Console.ReadKey();
            }
            catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Molimo unesite valjani datum (dd.MM.yyyy).\n\n");
                IspisRacunaZaPeriod();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška: " + ex.Message);
            }
        }

        public static bool Odabir(string imeZaposlenika)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Odaberite opciju:");
                    Console.WriteLine("\n 1 - Pregled računa \n 2 - Stanje u spremnicima \n 3 - Ažuriraj stanje spremnika ili cijenu goriva \n 4 - Izrada računa \n 5 - Statistika prodanog goriva \n 6 - Ispis računa za dani period \n 7 - Odjava\n");
                    Console.Write("Odabir: ");
                    string odabir1 = Console.ReadLine();
                    if (int.TryParse(odabir1, out int odabir))
                    {
                        Console.WriteLine();
                        switch (odabir)
                        {
                            case 1:
                                Console.Clear();
                                Console.WriteLine("=========================================");
                                Console.WriteLine("           1. - Pregled računa           ");
                                Console.WriteLine("=========================================");
                                Console.WriteLine();
                                PrikazSvihRacuna();
                                Console.Clear();
                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("===============================================");
                                Console.WriteLine("           2. - Stanje u spremnicima           ");
                                Console.WriteLine("===============================================");
                                Console.WriteLine();
                                PrikaziStanjeUSpremnicima();
                                Console.Clear();
                                break;
                            case 3:
                                Console.Clear();
                                Console.WriteLine("======================================================================");
                                Console.WriteLine("           3. - Ažuriraj stanje spremnika ili cijenu goriva           ");
                                Console.WriteLine("======================================================================");
                                Console.WriteLine();
                                AzurirajStanje();
                                Console.Clear();
                                break;
                            case 4:
                                Console.Clear();
                                Console.WriteLine("========================================");
                                Console.WriteLine("           4. - Izrada računa           ");
                                Console.WriteLine("========================================");
                                Console.WriteLine();
                                IzradaRacuna(imeZaposlenika);
                                Console.Clear();
                                break;
                            case 5:
                                Console.Clear();
                                Console.WriteLine("=====================================================");
                                Console.WriteLine("           5. - Statistika prodanog goriva           ");
                                Console.WriteLine("=====================================================");
                                Console.WriteLine();
                                StatistikaProdaje();
                                Console.Clear();
                                break;
                            case 6:
                                Console.Clear();
                                Console.WriteLine("======================================================");
                                Console.WriteLine("           6. - Ispis računa za dani period           ");
                                Console.WriteLine("======================================================");
                                Console.WriteLine();
                                IspisRacunaZaPeriod();
                                Console.Clear();
                                break;
                            case 7:
                                return true;
                            default:
                                Console.Clear();
                                Console.WriteLine("Krivi unos (Odaberite broj od 1-7)");
                                Console.WriteLine();
                                break;
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("Molimo unesite broj.\n\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Greška: " + ex.Message);
                }
            }
        }

        static void Main(string[] args)
        {
            try
            {
                Console.Write("Dobrodošli u VUV-benzinsku!\n\nMolimo, upišite svoje korisničko ime: ");
                string imeZaposlenika = "";
                using (StreamReader prijavljivanje = new StreamReader("config.json"))
                {
                    string benzinskaJson = prijavljivanje.ReadToEnd();
                    List<config> lzaposlenici = JsonConvert.DeserializeObject<List<config>>(benzinskaJson);

                    bool prijavaB = false;

                    while (!prijavaB)
                    {
                        string prijava = Console.ReadLine();

                        foreach (config zaposlenik in lzaposlenici)
                        {
                            if (prijava == zaposlenik.ime + " " + zaposlenik.prezime)
                            {
                                Console.WriteLine("\nDobrodošli " + zaposlenik.ime + " " + zaposlenik.prezime);

                                while (true)
                                {
                                    Console.Write("\nUpišite svoju lozinku: ");
                                    string prijava2 = Console.ReadLine();
                                    if (prijava2 == zaposlenik.lozinka)
                                    {
                                        prijavaB = true;
                                        imeZaposlenika = zaposlenik.ime + " " + zaposlenik.prezime;
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("\nNetočna lozinka! Pokušajte ponovno.\n");
                                    }
                                }
                                break;
                            }
                        }

                        if (!prijavaB)
                        {
                            Console.WriteLine("\nNetočno korisničko ime! Pokušajte ponovno.\n");
                        }
                    }
                }

                Console.Clear();
                Console.WriteLine("Uspješna prijava!\n\n");

                while (true)
                {
                    if (Odabir(imeZaposlenika))
                    {
                        Console.WriteLine("Odjava uspješna. Hvala na korištenju programa!\n\n(Pritisnite bilo koju tipku za zatvaranje programa)");
                        Console.ReadKey();
                        return;
                    }
                }
            }
            catch (Exception ex)
            { 
                Console.WriteLine("\nGreška: " + ex.Message + "\n\n(Pritisni bilo koju tipku za povratak)");
                Console.ReadKey();
            }
        }
    }
}
