using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;// <-- who tf is this bradar
using System.ComponentModel; 

namespace Carindera
{
    class Program
    {
        protected static readonly string NavPath = @"C:\CARINDERA\";
        public static int FoodSupply = 25;
        public static int X = 0;
        public static decimal WaterBill = 0;
        public static int Y = 0;
        public static decimal Peso = 120;
        public static int Onions = 12;
        public static int Tomato = 12;
        public static int Meat = 15;
        public static short Dishstack = 0; // <-- This thing should not exceed around 32.7k because it's short
        public static int Garlic = 6;
        public static int Potatoes = 10;
        public static int Rice = 43;
        public static int Score = 3;
        public static int Eggs = 5;
        public static int SeatReserve = 8;
        public static int CustomerIn = 0;
        public static int TotalSeatAvailable = SeatReserve - CustomerIn;
        public static bool BoughtPriceEstimater = false;
        public static bool BoughtFilipinoStewExpansion = false;
        public static bool BoughtForFilipinosExpansion = false;
        public static bool BoughtFilipinoClassicsExpansion = false;
        public static bool AlreadyFilipinoStewExpansion = false;
        public static bool AlreadyFilipinoClassicsExpansion = false;
        public static bool AlreadyForFilipinosExpansion = false;
        private static double Volume = 0.5;
        public static string EnglishOrTagalog = "";
        static int Main()
        {
            Random Rando = new Random();
            List<string> ThankYou = new List<string>();
            List<string> BuyRequest = new List<string>();
            string JsonReader = File.ReadAllText(NavPath + @"Translation\TranslationAsset.Json");
            string SettingReader = File.ReadAllText(NavPath + @"KarinderiaSetting.Json");
            Tagalog TagalogTranslate = JsonSerializer.Deserialize<Tagalog>(JsonReader);
            English EnglisHTranslate = JsonSerializer.Deserialize<English>(JsonReader);
            ReadSetting UserSetting = JsonSerializer.Deserialize<ReadSetting>(SettingReader);
            Console.ForegroundColor = (ConsoleColor)UserSetting.ForegroundColor;
            Console.BackgroundColor = (ConsoleColor)UserSetting.BackgroundColor;
            Volume = UserSetting.Volume;
            File.Delete(NavPath + "Logs.txt");
            File.AppendAllText(NavPath + "Logs.txt", "Starting Carinderia Sim\n");

            Console.Write("English or Tagalog : ");
            EnglishOrTagalog = Console.ReadLine()!;
            string MeralcoPaid = (IfTagalog()) ? TagalogTranslate.TgMeralcoPaid : EnglisHTranslate.EnMeralcoPaid;
            string MeralcoUnpaid = (IfTagalog()) ? TagalogTranslate.TgMeralcoUnPaid : EnglisHTranslate.EnMeralcoUnPaid;
            string WaterPaid = (IfTagalog()) ? TagalogTranslate.TgWaterPaid : EnglisHTranslate.EnWaterPaid;
            string WaterUnpaid = (IfTagalog()) ? TagalogTranslate.TgWaterUnPaid : EnglisHTranslate.EnWaterUnPaid;
            string RentPaid = (IfTagalog()) ? TagalogTranslate.TgRentPaid : EnglisHTranslate.EnRentPaid;
            string RentUnpaid = (IfTagalog()) ? TagalogTranslate.TgRentUnpaid : EnglisHTranslate.EnRentUnPaid;
            string TaxPaid = (IfTagalog()) ? TagalogTranslate.TgTaxPaid : EnglisHTranslate.EnTaxPaid;
            string TaxUnpaid = (IfTagalog()) ? TagalogTranslate.TgTaxUnPaid : EnglisHTranslate.EnTaxUnPaid;
            ThankYou.Add(IfTagalog() ? TagalogTranslate.TgThankYou : EnglisHTranslate.EnThankYou);
            ThankYou.Add(IfTagalog() ? TagalogTranslate.TgThankYou2 : EnglisHTranslate.EnThankYou2);
            BuyRequest.Add(IfTagalog() ? TagalogTranslate.TgBuyRequest : EnglisHTranslate.EnBuyRequest);
            BuyRequest.Add(IfTagalog() ? TagalogTranslate.TgBuyRequest2 : EnglisHTranslate.EnBuyRequest2);
            string RanOut = (IfTagalog()) ? TagalogTranslate.TgRanOut : EnglisHTranslate.EnRanOut;
            string YouHaveLess = (IfTagalog()) ? TagalogTranslate.TgLess : EnglisHTranslate.EnLess;
            string YouLost = (IfTagalog()) ? TagalogTranslate.TgYouLost : EnglisHTranslate.EnYouLost;
            string GuessPrice = (IfTagalog()) ? TagalogTranslate.TgGuessPrice : EnglisHTranslate.EnGuessPrice;
            string TypeLoadToLoad = (IfTagalog()) ? TagalogTranslate.TgTypeLoadToLoad : EnglisHTranslate.EnTypeLoadToLoad;
            string UnderchargeNote = (IfTagalog()) ? TagalogTranslate.TgUndercharge : EnglisHTranslate.EnUndercharge;
            string WhatToDo = (IfTagalog()) ? TagalogTranslate.TgWhatToDo : EnglisHTranslate.EnWhatToDo;
            string Balanco = (IfTagalog()) ? TagalogTranslate.TgMoney : EnglisHTranslate.EnMoney;
            string FailRefill = (IfTagalog()) ? TagalogTranslate.TgFailRefill : EnglisHTranslate.EnFailRefill;
            string Refill = (IfTagalog()) ? TagalogTranslate.TgRefill : EnglisHTranslate.EnRefill;
            string FailToLoad = (IfTagalog()) ? TagalogTranslate.TgFailLoadFile : EnglisHTranslate.EnFailLoadFile;
            string NameSave = (IfTagalog()) ? TagalogTranslate.TgNameSave : EnglisHTranslate.EnNameSave;
            string CantSave = (IfTagalog()) ? TagalogTranslate.TgCantSave : EnglisHTranslate.EnCantSave;
            string RiceName = (IfTagalog()) ? TagalogTranslate.TgRiceName : EnglisHTranslate.EnRiceName;
            string TomatoName = (IfTagalog()) ? TagalogTranslate.TgTomatoName : EnglisHTranslate.EnTomatoName;
            string GarlicName = (IfTagalog()) ? TagalogTranslate.TgGarlicName : EnglisHTranslate.EnGarlicName;
            string PotatoName = (IfTagalog()) ? TagalogTranslate.TgPotatoName : EnglisHTranslate.EnPotatoName;
            string EggName = (IfTagalog()) ? TagalogTranslate.TgEggName : EnglisHTranslate.EnEggName;
            string OnionName = (IfTagalog()) ? TagalogTranslate.TgOnionName : EnglisHTranslate.EnOnionName;
            string Bought = (IfTagalog()) ? TagalogTranslate.TgBought : EnglisHTranslate.EnBought;
            string CannotBuy = (IfTagalog()) ? TagalogTranslate.TgCannotBuy : EnglisHTranslate.EnCannotBuy;
            string WashDish = (IfTagalog()) ? TagalogTranslate.TgWashDish : EnglisHTranslate.EnWashDish;
            string HowMuch = (IfTagalog()) ? TagalogTranslate.TgHowMuch : EnglisHTranslate.EnHowMuch;
            string WhatFile = (IfTagalog()) ? TagalogTranslate.TgWhatFile : EnglisHTranslate.EnWhatFile;
            string NoSeat = (IfTagalog()) ? TagalogTranslate.TgNoSeat : EnglisHTranslate.EnNoSeat;
            string WhatRecipe = (IfTagalog()) ? TagalogTranslate.TgWhatRecipe : EnglisHTranslate.EnWhatRecipe;
            string RecipeFail = (IfTagalog()) ? TagalogTranslate.TgRecipeFail : EnglisHTranslate.EnRecipeFail;
            string CannotSet = (IfTagalog()) ? TagalogTranslate.TgCannotSet : EnglisHTranslate.EnCannotSet;
            string PlayDialouge = (IfTagalog()) ? TagalogTranslate.TgPlay : EnglisHTranslate.EnPlay;
            string NewValue = (IfTagalog()) ? TagalogTranslate.TgNewValue : EnglisHTranslate.EnNewValue;
            string PlayQuit = (IfTagalog()) ? TagalogTranslate.TgQuit : EnglisHTranslate.EnQuit;


            Console.Clear();

            List<string> FilipinoFood = new List<string>();

            FilipinoFood.Add("Ginisang Sayote");
            FilipinoFood.Add("Menudo");
            FilipinoFood.Add("Chicken-Adobo");
            FilipinoFood.Add("Pak-Siw");
            FilipinoFood.Add("Hotsilog");
            FilipinoFood.Add("Kalderata");

            List<decimal> FoodPrice = new List<decimal>();

            FoodPrice.Add(19m);
            FoodPrice.Add(22m);
            FoodPrice.Add(27m);
            FoodPrice.Add(27m);
            FoodPrice.Add(33m);
            FoodPrice.Add(31m);

            int MenuYLevel = 0;
            int SettingYLevel = 1;
            ConsoleKeyInfo SomeShi = new ConsoleKeyInfo();
            ConsoleKeyInfo SettingInput = new ConsoleKeyInfo();

            File.AppendAllText(NavPath + @"Logs.Txt", "User input and other factors processed\nUser at Menu Main");
            while(MenuYLevel != 1 || SomeShi.Key != ConsoleKey.Enter)
            {
                TotalSeatAvailable = SeatReserve - CustomerIn;
                Console.Clear();
                MenuYLevel = Math.Clamp(MenuYLevel, 0, 4);
                Console.Write($"\t\t\t\t\t     K A R I N D E R Y A\n\n\n\n\n");
                Console.Write($"\t\t\t\t\t[            Play           ]"); Console.Write((MenuYLevel == 1) ? " <<<\n" : "\n");
                Console.Write($"\t\t\t\t\t[          Settings         ]"); Console.Write((MenuYLevel == 2) ? " <<<\n" : "\n");
                Console.Write($"\t\t\t\t\t[       Load Save File      ]"); Console.Write((MenuYLevel == 3) ? " <<<\n" : "\n");
                Console.Write($"\t\t\t\t\t[            Quit           ]"); Console.Write((MenuYLevel == 4) ? " <<<\n" : "\n");
                SomeShi = Console.ReadKey();

                switch(SomeShi.Key)
                {
                    case ConsoleKey.UpArrow:
                        MenuYLevel = MenuYLevel - 1;
                        goto default;
                    case ConsoleKey.DownArrow:
                        MenuYLevel = MenuYLevel + 1;
                        goto default;
                    case ConsoleKey when SomeShi.Key == ConsoleKey.Enter && MenuYLevel == 2: // setting  - by captain obvious
                        File.AppendAllText(NavPath + @"Logs.Txt", "At Settings\n");
                        while(SettingInput.Key != ConsoleKey.Enter || SettingYLevel != 0)
                        {
                            int? ColorInt = null;
                            int DefinedNewValue = 652;
                            bool SomethingSusHappen = false;
                            Console.Clear(); SettingYLevel = Math.Clamp(SettingYLevel, 0, 3);
                            Console.Write($"\tMain Menu > Settings\n\t[Exit]"); Console.Write((SettingYLevel == 0) ? "<<<\n" : "\n");
                            Console.Write($"\t[Background Color] : {Console.BackgroundColor}"); Console.Write((SettingYLevel == 1) ? "<<<\n" : "\n");
                            Console.Write($"\t[Foreground Color] : {Console.ForegroundColor}"); Console.Write((SettingYLevel == 2) ? "<<<\n" : "\n");
                            Console.Write($"\t[   Game Volume  ] : {Volume * 100}");            Console.Write((SettingYLevel == 3) ? "<<<\n" : "\n");
                            //do not rearrange Dictionary Keys, their indexes. we're going to cast their indexes to ConsoleColor
                            Dictionary<string, int> English_Colors = new Dictionary<string, int>();
                            English_Colors.Add("blue", (int)ConsoleColor.Blue);
                            English_Colors.Add("red", (int)ConsoleColor.Red);
                            English_Colors.Add("gray", (int)ConsoleColor.Gray);
                            English_Colors.Add("green", (int)ConsoleColor.Green);
                            English_Colors.Add("black", (int)ConsoleColor.Black); // all keys are intentionally left lowercase
                            English_Colors.Add("white", (int)ConsoleColor.White);
                            Dictionary<string, int> Tagalog_Colors = new Dictionary<string, int>();
                            English_Colors.Add("asul", (int)ConsoleColor.Blue);
                            English_Colors.Add("pula", (int)ConsoleColor.Red);
                            English_Colors.Add("abo", (int)ConsoleColor.Gray);
                            English_Colors.Add("berde", (int)ConsoleColor.Green);
                            English_Colors.Add("Itim", (int)ConsoleColor.Black);
                            English_Colors.Add("puti", (int)ConsoleColor.White);
                            SettingInput = Console.ReadKey();
                            string GetColorOption = "Nothing?"; // intentionally left with an real value
                            if (SettingInput.Key == ConsoleKey.Enter && (SettingYLevel == 1 || SettingYLevel == 2))
                            {
                                Console.WriteLine("Options : ");
                                foreach(string Options in (IfTagalog() ? Tagalog_Colors : English_Colors).Keys)
                                {
                                    Console.WriteLine(Options);
                                }
                                try
                                {
                                    Console.WriteLine(NewValue);
                                    GetColorOption = Console.ReadLine().ToLower();
                                }
                                catch (Exception ex)
                                {
                                    SomethingSusHappen = true;
                                    Console.WriteLine(CannotSet);
                                    GetColorOption = "Sus thing have happend";
                                    File.AppendAllText($"{NavPath}Logs.Txt", $"Runtime Exception : {ex.GetType()} : {ex.Message}");
                                }
                            }
                            if (SettingInput.Key == ConsoleKey.UpArrow)
                            {
                                SettingYLevel--;
                            }
                            else if (SettingInput.Key == ConsoleKey.DownArrow)
                            {
                                SettingYLevel++;
                            }
                            else if (SettingInput.Key == ConsoleKey.Enter && SettingYLevel == 3)
                            {
                                Console.Clear();
                                Console.WriteLine($"Main Menu > Settings > Volume\n{NewValue} (0 - 100)");
                                File.AppendAllText($"{NavPath}Logs.Txt", "User To Volume Setting\n");
                                try
                                {
                                    DefinedNewValue = Math.Clamp(int.Parse(Console.ReadLine()), 0, 100);
                                }
                                catch (Exception Error)
                                {
                                    File.AppendAllText(NavPath + @"Logs.Txt", $"Runtime Error : {Error.GetType()} : {Error.Message}\n");
                                    Console.WriteLine(CannotSet);
                                    DefinedNewValue = 652;
                                }

                                if (DefinedNewValue != 652)
                                {
                                    Volume = ((double)DefinedNewValue) / 100;
                                }
                            }
                            else if (SettingInput.Key == ConsoleKey.Enter && SettingYLevel == 2)
                            {
                                if (GetColorOption == "sus thing have happen" == false)
                                {
                                    try
                                    {
                                        Console.ForegroundColor = (ConsoleColor)English_Colors[GetColorOption];

                                    }
                                    catch
                                    {

                                    }
                                    try
                                    {
                                        Console.ForegroundColor = (ConsoleColor)Tagalog_Colors[GetColorOption];
                                    }
                                    catch
                                    {

                                    }
                                }
                            }
                            else if (SettingInput.Key == ConsoleKey.Enter && SettingYLevel == 1)
                            {
                                if (GetColorOption == "sus thing have happen" == false)
                                {
                                    try
                                    {
                                        Console.BackgroundColor = (ConsoleColor)English_Colors[GetColorOption];
                                    }
                                    catch
                                    {

                                    }
                                    try
                                    {
                                        Console.BackgroundColor = (ConsoleColor)Tagalog_Colors[GetColorOption];
                                    }
                                    catch
                                    {

                                    }
                                }
                            }

                            if (!SomethingSusHappen)
                            {
                                ReadSetting DescriptiveVariableName = new ReadSetting
                                {
                                    Volume = Volume,
                                    BackgroundColor = (int)Console.BackgroundColor,
                                    ForegroundColor = (int)Console.ForegroundColor
                                };
                                string WriteAllTextSetting = JsonSerializer.Serialize<ReadSetting>(DescriptiveVariableName);
                                File.WriteAllText(NavPath + "KarinderiaSetting" + ".Json", WriteAllTextSetting);
                            }
                        }
                        break;
                    case ConsoleKey when SomeShi.Key == ConsoleKey.Enter && MenuYLevel == 3:
                        Console.WriteLine(WhatFile);
                        foreach(string FileStuff in Directory.EnumerateFiles(NavPath + @"Carinderia Saves"))
                        {
                            Console.WriteLine(FileStuff);
                        }
                        string SaveLoad = Console.ReadLine() + ".Json" + ".Json";

                        if (File.Exists(NavPath + @"Carinderia Saves\" + SaveLoad))
                        {
                            try
                            {
                                string StuffInSave = File.ReadAllText(NavPath + @"Carinderia Saves\" + SaveLoad);
                                ReadSaveSlot ContentSave = JsonSerializer.Deserialize<ReadSaveSlot>(StuffInSave);

                                SeatReserve = ContentSave.SeatReserve;
                                for (int i = 0; i < ContentSave.CustomerIn; i++)
                                {
                                    Seaty();
                                }
                                // Main Initalization For Main game data
                                Dishstack = ContentSave.DishStack; File.AppendAllText(NavPath + @"Logs.txt", $"Loading Save File {SaveLoad}\n");
                                FoodSupply = ContentSave.Kain;
                                WaterBill = ContentSave.WaterBill;
                                X = ContentSave.X;
                                Y = ContentSave.Y;
                                Peso = ContentSave.Pera;
                                BoughtPriceEstimater = ContentSave.BoughtPriceEstimater;
                                BoughtFilipinoClassicsExpansion = ContentSave.BoughtClassicExpansion;
                                BoughtFilipinoStewExpansion = ContentSave.BoughtStewExpansion;
                                BoughtForFilipinosExpansion = ContentSave.BoughtForFilipinosExpansion;
                                AlreadyFilipinoClassicsExpansion = ContentSave.AlreadyClassicExpansion;
                                AlreadyFilipinoStewExpansion = ContentSave.AlreadyStewExpansion;
                                AlreadyForFilipinosExpansion = ContentSave.AlreadyForFilipinosExpansion;
                                CustomerIn = ContentSave.CustomerIn;
                                Score = ContentSave.Score;
                                // Intialize Dishes the player made
                                if (ContentSave.AlreadyClassicExpansion)
                                {
                                    FilipinoFood.Add("Lumpia");
                                    FoodPrice.Add(35M);
                                    FilipinoFood.Add("Pancit Bihon");
                                    FoodPrice.Add(40m);
                                    FilipinoFood.Add("Pochero");
                                    FoodPrice.Add(30m);
                                    FilipinoFood.Add("Tinola");
                                    FoodPrice.Add(45M);
                                }
                                if (ContentSave.AlreadyForFilipinosExpansion)
                                {
                                    FilipinoFood.Add("Bulalo");
                                    FoodPrice.Add(40m);
                                    FilipinoFood.Add("Pancit Palabook");
                                    FoodPrice.Add(34m);
                                    FilipinoFood.Add("Sisig");
                                    FoodPrice.Add(38m);
                                }
                                if (ContentSave.AlreadyStewExpansion)
                                {
                                    FilipinoFood.Add("Sinigang");
                                    FoodPrice.Add(35m);
                                    FilipinoFood.Add("Dinaguan");
                                    FoodPrice.Add(30m);
                                    FilipinoFood.Add("Kare-Kare");
                                    FoodPrice.Add(32m);
                                }
                                // Crucial Indiegerents
                                Eggs = ContentSave.Egg;
                                Onions = ContentSave.Sonion;
                                Garlic = ContentSave.Garlic;
                                Tomato = ContentSave.Kamatis;
                                Rice = ContentSave.Rice;
                                Meat = ContentSave.Meat;
                                Potatoes = ContentSave.Potato;

                            }
                            catch (KeyNotFoundException ex)
                            {
                                File.AppendAllText(NavPath + @"Logs.txt", $"Fail to load save file {SaveLoad} : {ex.Message} \n");
                                Console.WriteLine(FailToLoad + " : " + ex.Message);
                            }
                        }
                        else
                        {
                            Console.WriteLine(FailToLoad + " : FILE_NO_EXIST");
                        }
                        break;
                    case ConsoleKey when SomeShi.Key == ConsoleKey.Enter && MenuYLevel == 4:
                        Console.Clear();
                        File.AppendAllText(NavPath + @"Logs.Txt", $"User Quitted The Game. Process {Console.Title} Terminated With a return-statement");
                        Console.WriteLine(PlayQuit); Console.ReadLine();
                        return 1948;
                    default:
                        break;
                }
            }


            while (Score > 0)
            {
                Console.Clear();
                decimal MeralcoBill = Rando.Next(85, 150);
                decimal RentTime = Rando.Next(80, 147);
                decimal Taxes = Peso * 0.15m;
                TotalSeatAvailable = SeatReserve - CustomerIn;
                for (int i = X; i < 3; i++)
                {
                    for (int j = Y; j < 6; j++)
                    {
                        int FoodRandomIndex = Rando.Next(0, FilipinoFood.Count);
                        int BuyRand = Rando.Next(0, 2);
                        int ThankYouRand = Rando.Next(0, 2);
                        int CustomerDemandQuanity = Rando.Next(1, 4);
                        int WantsWater = Rando.Next(0, 6);

                        if (Dishstack > Rando.Next(8, 12))
                        {
                            Console.WriteLine(WashDish);
                            Console.ReadLine();
                            Thread.Sleep(10000);
                            Dishstack = 0;
                            WaterBill += 25;
                            Console.WriteLine("Dish Washed!");
                        }

                        if (BoughtPriceEstimater)
                        {
                            Console.WriteLine($"Estimated Price : {FoodPrice[FoodRandomIndex] * CustomerDemandQuanity}");
                        }
                        Console.WriteLine($"Customer : {BuyRequest[BuyRand]} {CustomerDemandQuanity} of {FilipinoFood[FoodRandomIndex]}");
                        if (WantsWater == 2 || WantsWater == 4)
                        {
                            Console.Write("And Water\n");
                        }
                        File.AppendAllText(NavPath + @"Logs.Txt", $"New Customer\n");
                        switch (FoodSupply)
                        {
                            case int when TotalSeatAvailable <= 0:
                                Console.WriteLine($"You : {NoSeat}");
                                break;
                            case 0:
                                Console.WriteLine($"You : {RanOut}");
                                PrintBeep(Refill);
                                char YorN = 'N';
                                try { YorN = Convert.ToChar(Console.ReadLine()!); } catch { Console.WriteLine("Error"); }
                                if (YorN.ToString().ToLower() == "y" && Rice >= 8 && Meat >= 3 && Onions >= 5 && Tomato >= 2 && Eggs >= 3)
                                {
                                    Console.WriteLine("Wait");
                                    Thread.Sleep(9500);
                                    Rice -= 8;
                                    Meat -= 3;
                                    Onions -= 5;
                                    Tomato -= 2;
                                    FoodSupply += 20;
                                    Console.WriteLine("Refilled!");
                                    File.AppendAllText(NavPath + "Logs.txt", "User Refill");
                                }
                                else
                                {
                                    Console.WriteLine(FailRefill);
                                }
                                break;
                            case int when FoodSupply < CustomerDemandQuanity:
                                Console.WriteLine($"You :{YouHaveLess}");
                                break;
                            case int when SeatReserve <= 0:
                                Console.WriteLine("Sorry! Out Of Reserve");
                                break;
                            default:
                                Console.Write(GuessPrice);
                                Console.WriteLine();
                                for (int k = 0; k < FilipinoFood.Count; k++)
                                {
                                    PrintBeep($"{FilipinoFood[k]} : {FoodPrice[k]}");
                                }
                                Console.WriteLine($"Water : 10");
                                decimal CanUGuessPrice = 0M;
                                try { CanUGuessPrice = Convert.ToDecimal(Console.ReadLine()!); } catch { PrintBeep("Error"); }

                                while (CanUGuessPrice > 10 + FoodPrice[FoodRandomIndex] * CustomerDemandQuanity)
                                {
                                    PrintBeep(GuessPrice + " Again!");
                                    try { CanUGuessPrice = Convert.ToDecimal(Console.ReadLine()!); } catch(Exception Error) 
                                    { PrintBeep("Error"); File.AppendAllText(NavPath + "Logs.Txt", $"Runtime Error : {Error.GetType()} : {Error.Message}"); }
                                }
                                decimal Ok = (WantsWater == 4 || WantsWater == 2) ? 10 : 0; // don't ask me to name it something fun, just ok
                                if (CanUGuessPrice < Ok + FoodPrice[FoodRandomIndex] * CustomerDemandQuanity)
                                {
                                    PrintBeep(UnderchargeNote);
                                    Peso += CanUGuessPrice;
                                    FoodSupply = FoodSupply - CustomerDemandQuanity;
                                    Console.WriteLine(Balanco + ":" + Peso);
                                    Dishstack++;
                                    if (WantsWater == 2 || WantsWater == 4)
                                    {
                                        Dishstack++;
                                        WaterBill += 8.60m;
                                    }
                                    Seaty();
                                }
                                else if (CanUGuessPrice == Ok + FoodPrice[FoodRandomIndex] * CustomerDemandQuanity)
                                {
                                    PrintBeep("Customer : " + ThankYou[ThankYouRand]);
                                    Peso += CanUGuessPrice;
                                    FoodSupply = FoodSupply - CustomerDemandQuanity;
                                    Console.WriteLine(Balanco + ":" + Peso);
                                    Seaty();
                                    Dishstack++;
                                    if (WantsWater == 2 || WantsWater == 4)
                                    {
                                        Dishstack++;
                                        WaterBill += 8.60m;
                                    }
                                }
                                else
                                {
                                    File.AppendAllText(NavPath + @"Logs.Txt", @"/!\ : An Code supposed to not execute was executed");
                                    Console.WriteLine("?!");
                                }

                                break;
                        }
                    }
                    // Add something there sunion
                    Console.WriteLine(WhatToDo + "\nBuy Stuff\nOverview Of Supplies\nSave Progress\nMake\nNothing At All");
                    string WutWannaDo = Console.ReadLine()!;
                    List<string> AvailableRecipe = new List<string>();

                    switch (WutWannaDo)
                    {
                        case string when WutWannaDo.Contains("Buy", StringComparison.CurrentCultureIgnoreCase):
                            Console.WriteLine("========================================");  // godness look how horizontally long this array is                                                            OMG IT'S STILL GOING                                                                      ALMOST HERE
                            string[] ContentsBuyEm = { $"Stew Expansion | Features Kare-Kare, Sinigang, And Dinuguan, Need 5 {RiceName}, 2 {TomatoName}, 3 Meat | Cost 275 Peso", $"Classic Expansion | Features Pancit Bihon, Lumpia, Pochero, And Tinola. Need 3 {PotatoName}, Need 5 {RiceName}, Need 2 Meat | Cost 268 Peso "
                                , $"For Filipinos | Features Bulalo, Pancit Palabook, And Sisig. Need 2 {OnionName}, Need 1 {GarlicName}, Need 3 Meat | Cost 300 Peso",  $"Price-Estimater | Estimate Price | Cost 5 Peso"
                            , $"{TomatoName} | Cost 15 Peso Kilo", $"{RiceName} | Cost 35 Peso Kilo", $"{EggName} | Cost 25 Peso Kilo", $"{OnionName} | Cost 30 Peso Kilo ", $"{PotatoName} | Cost 35 Peso Kilo", "Seat | Cost 30 Peso Each"
                            , $"Meat | Cost 40 Peso Kilo"};
                            foreach (string Contents in ContentsBuyEm) { Console.WriteLine(Contents); }
                            Console.WriteLine($"{Balanco} : {Peso}");
                            Console.WriteLine("========================================");
                            string WhatWannaBuy = Console.ReadLine()!;
                            int UserQuanitiy = 0;
                            bool IsPurchaseValid = true;
                            File.AppendAllText(NavPath + "Logs.Txt", "User is at shop");

                            switch (WhatWannaBuy)
                            {
                                case string when WhatWannaBuy.Contains(EnglisHTranslate.EnTomatoName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(TagalogTranslate.TgTomatoName, StringComparison.OrdinalIgnoreCase) || // i fucking got you csharp, some goofy ahh variable may be null but there's nothing to panic about
                                WhatWannaBuy.Contains(EnglisHTranslate.EnEggName, StringComparison.OrdinalIgnoreCase) || // boi heckin look at those conditions
                                WhatWannaBuy.Contains(TagalogTranslate.TgEggName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(EnglisHTranslate.EnRiceName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(TagalogTranslate.TgRiceName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(EnglisHTranslate.EnPotatoName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(TagalogTranslate.TgPotatoName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(EnglisHTranslate.EnOnionName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(TagalogTranslate.TgOnionName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(EnglisHTranslate.EnGarlicName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains(TagalogTranslate.TgGarlicName, StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains("seat", StringComparison.OrdinalIgnoreCase) ||
                                WhatWannaBuy.Contains("meat", StringComparison.OrdinalIgnoreCase):
                                    Console.WriteLine(HowMuch);
                                    try { UserQuanitiy = Convert.ToInt32(Console.ReadLine()); } catch(Exception Ex) { // K&R Statements
                                        Console.WriteLine("?!"); 
                                        UserQuanitiy = 0;
                                        File.AppendAllText(NavPath + @"Logs.Txt", $"Runtime Error : {Ex.GetType()} : {Ex.Message}\n");
                                    }

                                    if (UserQuanitiy <= 0)
                                    {
                                        Console.WriteLine("Invalid");
                                        IsPurchaseValid = false; File.AppendAllText(NavPath + @"Logs.Txt", $"User made an invalid number");
                                    }
                                    break;
                            }
                            File.AppendAllText(NavPath + @"Logs.Txt", $"User tried to purchase {WhatWannaBuy}");
                            if (WhatWannaBuy.Contains("seat", StringComparison.OrdinalIgnoreCase) && Peso >= 30 * UserQuanitiy && IsPurchaseValid && SeatReserve
                                < int.MaxValue)
                            {
                                SeatReserve = SeatReserve + UserQuanitiy;
                                Peso = Peso - 30 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} Seats");
                            }
                            else if (Peso >= 5 && WhatWannaBuy.Contains("Price", StringComparison.OrdinalIgnoreCase) 
                                && WhatWannaBuy.Contains("Est", StringComparison.OrdinalIgnoreCase) && !BoughtPriceEstimater)
                            {
                                BoughtPriceEstimater = true;
                                Console.WriteLine($"{Bought} Price Estimater");
                            }
                            else if (WhatWannaBuy.Contains("Stew", StringComparison.OrdinalIgnoreCase) && WhatWannaBuy.Contains("Expansion", StringComparison.OrdinalIgnoreCase)
                                && Peso >= 275 && BoughtFilipinoStewExpansion == false && IsPurchaseValid)
                            {
                                Peso -= 275;
                                AvailableRecipe.Add("Stew Expansion");
                                BoughtFilipinoStewExpansion = true;
                                Console.WriteLine($"{Bought} Stew Expansion");
                            } // Just kill this code bruh :sob
                            else if (WhatWannaBuy.Contains("For", StringComparison.OrdinalIgnoreCase) && WhatWannaBuy.Contains("Filipinos Expansion",
                                StringComparison.OrdinalIgnoreCase) && Peso >= 300 && BoughtForFilipinosExpansion == false && IsPurchaseValid)
                            {
                                Peso -= 300;
                                BoughtForFilipinosExpansion = true;
                                AvailableRecipe.Add("For Filipinos Expansion");
                                Console.WriteLine($"{Bought} For Filipinos Expansion");
                            }
                            else if (WhatWannaBuy.Contains("Classic", StringComparison.OrdinalIgnoreCase) && WhatWannaBuy.Contains("Expansion", StringComparison.OrdinalIgnoreCase)
                                && Peso >= 268 && BoughtFilipinoClassicsExpansion && IsPurchaseValid)
                            {
                                Peso = Peso - 268;
                                BoughtFilipinoClassicsExpansion = true;
                                AvailableRecipe.Add("Classic Expansion");
                                Console.WriteLine($"{Bought} Classic Expansion");
                            } // yes i know this is repeated logic but idgaf
                            else if ((WhatWannaBuy.Contains(EnglisHTranslate.EnTomatoName, StringComparison.OrdinalIgnoreCase) || WhatWannaBuy.Contains(TagalogTranslate.TgTomatoName, StringComparison.OrdinalIgnoreCase)) &&
                                Peso >= 15 * UserQuanitiy && IsPurchaseValid)
                            {
                                Tomato += UserQuanitiy;
                                Peso -= 15 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} {TomatoName}!");
                            }
                            else if ((WhatWannaBuy.Contains(EnglisHTranslate.EnRiceName, StringComparison.OrdinalIgnoreCase) || WhatWannaBuy.Contains(TagalogTranslate.TgRiceName,
                                StringComparison.OrdinalIgnoreCase))
                                && Peso >= 35 * UserQuanitiy && IsPurchaseValid)
                            {
                                Rice += UserQuanitiy;
                                Peso -= 35 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} Kilo Of {RiceName}");
                            }
                            else if ((WhatWannaBuy.Contains(EnglisHTranslate.EnOnionName, StringComparison.OrdinalIgnoreCase) || WhatWannaBuy.Contains(TagalogTranslate.TgOnionName,
                                StringComparison.OrdinalIgnoreCase)) || Peso >= 25 * UserQuanitiy && IsPurchaseValid)
                            {
                                Rice += UserQuanitiy;
                                Peso -= 25 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} Kilo Of {OnionName}");
                            }
                            else if ((WhatWannaBuy.Contains(EnglisHTranslate.EnPotatoName, StringComparison.OrdinalIgnoreCase) || WhatWannaBuy.Contains(TagalogTranslate.TgPotatoName,
                                StringComparison.OrdinalIgnoreCase)) && Peso >= 35 * UserQuanitiy && IsPurchaseValid)
                            {
                                Rice = Rice + UserQuanitiy;
                                Peso -= 35 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} Kilo Of {PotatoName}");
                            }
                            else if (WhatWannaBuy.Contains("meat", StringComparison.OrdinalIgnoreCase) && Peso >= 40 * UserQuanitiy && IsPurchaseValid)
                            {
                                Meat += UserQuanitiy;
                                Peso -= 40 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} Kilo of Meat");
                            }
                            else if ((WhatWannaBuy.Contains(EnglisHTranslate.EnOnionName, StringComparison.OrdinalIgnoreCase) && WhatWannaBuy.Contains(TagalogTranslate.TgOnionName,
                                StringComparison.OrdinalIgnoreCase)) ||
                                Peso >= 30 * UserQuanitiy && IsPurchaseValid)
                            {
                                Onions += UserQuanitiy;
                                Peso -= 30 * UserQuanitiy;
                                Console.WriteLine($"{Bought} {UserQuanitiy} Kilos Of {OnionName}");
                            }
                            else
                            {
                                File.AppendAllText(NavPath + @"Logs.Txt", $"Purchase is invalid");
                                Console.WriteLine(CannotBuy);
                            }
                            break;
                        case string when WutWannaDo.Contains("Save", StringComparison.CurrentCultureIgnoreCase):
                            Console.WriteLine(NameSave);
                            string WutDaFuh = Console.ReadLine() + ".Json";
                            
                            if (File.Exists(NavPath + @"Carindera Saves" + WutDaFuh))
                            {
                                Console.WriteLine(CantSave + " : Existing File");
                            }
                            else if (WutDaFuh == ".Json")
                            {
                                Console.WriteLine(CantSave + " : Invalid Naming");
                            }
                            else
                            {
                                ReadSaveSlot Idkbro = new ReadSaveSlot
                                {
                                    CustomerIn = CustomerIn,
                                    SeatReserve = SeatReserve,
                                    Egg = Eggs,
                                    Kain = FoodSupply,
                                    Pera = Peso,
                                    X = X,
                                    Y = Y,
                                    Sonion = Onions,
                                    Score = Score,
                                    Meat = Meat,
                                    Kamatis = Tomato,
                                    Rice = Rice,
                                    Garlic = Garlic,
                                    DishStack = Dishstack,
                                    AlreadyForFilipinosExpansion = AlreadyForFilipinosExpansion,
                                    BoughtForFilipinosExpansion = BoughtForFilipinosExpansion,
                                    BoughtClassicExpansion = BoughtFilipinoClassicsExpansion,
                                    AlreadyClassicExpansion = AlreadyFilipinoClassicsExpansion,
                                    BoughtStewExpansion = BoughtFilipinoStewExpansion,
                                    AlreadyStewExpansion = AlreadyFilipinoStewExpansion,
                                    Potato = Potatoes,
                                    WaterBill = WaterBill,
                                    BoughtPriceEstimater = BoughtPriceEstimater,
                                };
                                string JsonSave = JsonSerializer.Serialize(Idkbro);
                                File.WriteAllText(NavPath + @"Carinderia Saves\" + WutDaFuh + ".Json", JsonSave);
                            }
                            break;
                        case string when WutWannaDo.Contains("make", StringComparison.OrdinalIgnoreCase) || WutWannaDo.Contains("recipe",
                        StringComparison.OrdinalIgnoreCase):
                            Console.WriteLine(WhatRecipe);
                            Console.Write("Available :"); foreach (string Stuff in AvailableRecipe) { Console.Write(Stuff); }
                            Console.WriteLine();
                            string WUTRECIPEBRU = Console.ReadLine()!; // god bless those who uses repeated-if-statements. because that's me
                            File.AppendAllText(NavPath + @"Logs.Txt", $"User tried to make {WUTRECIPEBRU}\n");
                            if ((WUTRECIPEBRU.Contains("stew", StringComparison.OrdinalIgnoreCase) || WUTRECIPEBRU.Contains("expansion", StringComparison.OrdinalIgnoreCase))
                                && BoughtFilipinoStewExpansion && AlreadyFilipinoStewExpansion == false) // yes ik this is repeating asf but who cares. it works!
                            {
                                AlreadyFilipinoStewExpansion = true;
                                AvailableRecipe.Add("For Filipinos Expansion");
                                FilipinoFood.Add("Sinigang"); // <-- sour soup with some veggies, meat, and rice
                                FoodPrice.Add(35m);
                                FilipinoFood.Add("Dinaguan");
                                FoodPrice.Add(30m);
                                FilipinoFood.Add("Kare-Kare");
                                FoodPrice.Add(32m);
                                Rice -= 5;
                                Tomato -= 2;
                                Meat -= 3;
                            }
                            else if ((WUTRECIPEBRU.Contains("for", StringComparison.OrdinalIgnoreCase) || WUTRECIPEBRU.Contains("filipinos"
                                , StringComparison.OrdinalIgnoreCase)) && BoughtForFilipinosExpansion && AlreadyForFilipinosExpansion == false)
                            {
                                AlreadyForFilipinosExpansion = true;

                                AvailableRecipe.Remove("For Filipinos Expansion");
                                FilipinoFood.Add("Bulalo"); // <-- nobody diss its soup because it's the best
                                FoodPrice.Add(40m);
                                FilipinoFood.Add("Pancit Palabook");
                                FoodPrice.Add(34m);
                                FilipinoFood.Add("Sisig");
                                FoodPrice.Add(38m);
                                Onions -= 2;
                                Garlic -= 1;
                                Meat -= 3;
                            }
                            else if ((WUTRECIPEBRU.Contains("classic", StringComparison.OrdinalIgnoreCase) || WUTRECIPEBRU.Contains("expansion", StringComparison.OrdinalIgnoreCase)) && 
                                BoughtFilipinoClassicsExpansion == true && AlreadyFilipinoClassicsExpansion == false)
                            {
                                AlreadyFilipinoClassicsExpansion = true;
                                AvailableRecipe.Remove("Classic Expansion");
                                FilipinoFood.Add("Lumpia");
                                FoodPrice.Add(35M);
                                FilipinoFood.Add("Pancit Bihon"); // <-- worst filipino food. its noodles fucking taste like a sad string of jelly with no personality
                                FoodPrice.Add(40m);
                                FilipinoFood.Add("Pochero");
                                FoodPrice.Add(30m);
                                FilipinoFood.Add("Tinola"); // <-- screw it, nobody likes Sayote Tinola. the sayote sucks
                                FoodPrice.Add(45M);
                                Potatoes -= 3;
                                Rice -= 5;
                                Meat -= 2;

                            }
                            else
                            {
                                File.AppendAllText(NavPath + "Logs.Txt", "Invalid Recipe : Insufficient indigerents. did not buy, or so so\n");
                                Console.WriteLine(RecipeFail);
                            }
                            break;
                        case string when WutWannaDo.Contains("view", StringComparison.OrdinalIgnoreCase):
                            Console.WriteLine($"{Balanco} : {Peso}\n{RiceName} : {Rice}\nMeat : {Meat}");
                            Console.WriteLine($"{OnionName} : {Onions}\n{GarlicName} : {Garlic}\n{EggName} : {Eggs}\n{PotatoName} : {Potatoes}");
                            Console.WriteLine($"Dish Stack : {Dishstack}\nFood Supply : {FoodSupply}\nAvailable Seats : {SeatReserve - CustomerIn}");
                            Console.ReadKey();
                            Console.WriteLine();
                            break;
                    } // i wish my coding and life problems were small at its ending braces, wouldn't u look at that least nestingity
                }
                Console.WriteLine($"= = = = Bills = = = =");
                PrintBeep($"Meralco : {MeralcoBill}\nRent : {RentTime}\nWater : {WaterBill}\nTaxes : {Taxes}");
                Console.ReadLine();
                if (Peso >= MeralcoBill) { Console.WriteLine(MeralcoPaid); Peso -= MeralcoBill; } else { Console.WriteLine(MeralcoUnpaid); Score--; }
                if (Peso >= WaterBill) { Console.WriteLine(WaterPaid); Peso -= WaterBill; } else { Console.WriteLine(WaterUnpaid); Score--; WaterBill = 0; }
                if (Peso >= RentTime) { Console.WriteLine(RentPaid); Peso -= RentTime; } else { Console.WriteLine(RentUnpaid); Score--; }
                if (Peso >= Taxes) { Console.WriteLine(TaxPaid); Peso -= Taxes; } else { Console.WriteLine(TaxUnpaid); Score--; }
            }
            Console.WriteLine(YouLost);
            File.AppendAllText(NavPath + "Logs.Txt", "Game Over : Terminating Main Method.");
            return 0;
        }
        static bool IfTagalog()
        {
            File.AppendAllText(NavPath + @"Logs.Txt", $"Checking If User Selected Tagalog Or English? {(EnglishOrTagalog.Contains("Pinoy"
                , StringComparison.OrdinalIgnoreCase) || EnglishOrTagalog.Contains("Tagalog", StringComparison.OrdinalIgnoreCase))}\n");
            return (EnglishOrTagalog.Contains("Pinoy", StringComparison.OrdinalIgnoreCase) || EnglishOrTagalog.Contains("Tagalog", StringComparison.OrdinalIgnoreCase));
        }
        static void PrintBeep<T>(T Args)
        {
            File.AppendAllText(NavPath + @"Logs.Txt", $"Printbeep() Method Invoked With {Args.GetType()} Parameter\n");
            foreach (char ch in Args.ToString()!)
            {
                Console.Write(ch);
                Console.Beep(Convert.ToInt32(1 + 532 * Volume), 67); // 0 HZ = Instant Runtime Error
            }
            Console.WriteLine();
        }
        async static void Seaty()
        {
            File.AppendAllText(NavPath + @"Logs.Txt", "Method Seaty() Is Invoked");
            CustomerIn++;
            SeatReserve--;
            await Task.Delay(8250);
            SeatReserve++;
            CustomerIn--;
        }
    }
    class ReadSaveSlot
    {
        public decimal Pera { get; set; }
        public int Kain { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Sonion { get; set; }
        public int Kamatis { get; set; }
        public int Garlic { get; set; }
        public int Rice { get; set; }
        public int Meat { get; set; }
        public int Egg { get; set; }
        public int Score { get; set; }
        public int SeatReserve { get; set; }
        public int CustomerIn { get; set; }
        public bool BoughtForFilipinosExpansion { get; set; }
        public bool AlreadyForFilipinosExpansion { get; set; }
        public bool BoughtClassicExpansion { get; set; }
        public bool AlreadyClassicExpansion { get; set; }
        public bool BoughtStewExpansion { get; set; }
        public bool AlreadyStewExpansion { get; set; }
        public short DishStack { get; set; }
        public int Potato { get; set; }
        public decimal WaterBill { get; set; }
        public bool BoughtPriceEstimater { get; set; }

    }
    class Tagalog
    {
        // fucking look at the warnings
        public string TgWhatFile { get; set; }
        public string TgMeralcoPaid { get; set; }
        public string TgMeralcoUnPaid { get; set; }
        public string TgWaterPaid { get; set; }
        public string TgWaterUnPaid { get; set; }
        public string TgTaxPaid { get; set; }
        public string TgTaxUnPaid { get; set; }
        public string TgRentPaid { get; set; }
        public string TgRentUnpaid { get; set; }
        public string TgThankYou { get; set; }
        public string TgThankYou2 { get; set; }
        public string TgRanOut { get; set; }
        public string TgLess { get; set; }
        public string TgYouLost { get; set; }
        public string TgBuyRequest { get; set; }
        public string TgBuyRequest2 { get; set; }
        public string TgGuessPrice { get; set; }
        public string TgTypeLoadToLoad { get; set; }
        public string TgUndercharge { get; set; }
        public string TgWhatToDo { get; set; }
        public string TgMoney { get; set; }
        public string TgRefill { get; set; }
        public string TgFailRefill { get; set; }
        public string TgFailLoadFile { get; set; }
        public string TgNameSave { get; set; }
        public string TgCantSave { get; set; }
        public string TgTomatoName { get; set; }
        public string TgRiceName { get; set; }
        public string TgEggName { get; set; }
        public string TgOnionName { get; set; }
        public string TgPotatoName { get; set; }
        public string TgGarlicName { get; set; }
        public string TgBought { get; set; }
        public string TgCannotBuy { get; set; }
        public string TgWashDish { get; set; }
        public string TgHowMuch { get; set; }
        public string TgNoSeat { get; set; }
        public string TgWhatRecipe { get; set; }
        public string TgRecipeFail { get; set; }
        public string TgNewValue { get; set; }
        public string TgPlay { get; set; }
        public string TgCannotSet { get; set; }
        public string TgWhatColor { get; set; }
        public string TgQuit { get; set; }
    }
    class English
    {
        public string EnWhatFile { get; set; }
        public string EnMeralcoPaid { get; set; }
        public string EnMeralcoUnPaid { get; set; }
        public string EnWaterPaid { get; set; }
        public string EnWaterUnPaid { get; set; }
        public string EnTaxPaid { get; set; }
        public string EnTaxUnPaid { get; set; }
        public string EnRentPaid { get; set; }
        public string EnRentUnPaid { get; set; }
        public string EnThankYou { get; set; }
        public string EnThankYou2 { get; set; }
        public string EnRanOut { get; set; }
        public string EnLess { get; set; }
        public string EnYouLost { get; set; }
        public string EnBuyRequest { get; set; }
        public string EnBuyRequest2 { get; set; }
        public string EnGuessPrice { get; set; }
        public string EnTypeLoadToLoad { get; set; }
        public string EnUndercharge { get; set; }
        public string EnWhatToDo { get; set; }
        public string EnMoney { get; set; }
        public string EnRefill { get; set; }
        public string EnFailRefill { get; set; }
        public string EnFailLoadFile { get; set; }
        public string EnNameSave { get; set; }
        public string EnCantSave { get; set; }
        public string EnTomatoName { get; set; }
        public string EnRiceName { get; set; }
        public string EnEggName { get; set; }
        public string EnOnionName { get; set; }
        public string EnPotatoName { get; set; }
        public string EnGarlicName { get; set; }
        public string EnBought { get; set; }
        public string EnCannotBuy { get; set; }
        public string EnWashDish { get; set; }
        public string EnHowMuch { get; set; }
        public string EnNoSeat { get; set; }
        public string EnWhatRecipe { get; set; }
        public string EnRecipeFail { get; set; }
        public string EnPlay { get; set; }
        public string EnNewValue { get; set; }
        public string EnCannotSet { get; set; }
        public string EnWhatColor { get; set; }
        public string EnQuit { get; set; }
    }
    class ReadSetting
    {
        public int BackgroundColor { get; set; }
        public int ForegroundColor { get; set; }
        public double Volume { get; set; }
    }
}

