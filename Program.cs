using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace BankingSystem
{
    internal class Program
    {
        private static List<User> _users = new List<User>();
        private static List<Transactions> _transactions = new List<Transactions>();
        private static List<Card> _cards=new List<Card>();
            
        static void Main(string[] args)
        {
            
            while (true)
            {
                MenyuniChiqarish(); 
                if (int.TryParse(Console.ReadLine(), out int tanlov))
                {
                    switch (tanlov)
                    {
                        case 1:
                            Console.WriteLine("Hisobvaraqlar bo‘limi.");
                            HisobniQidirish();
                            break;
                        case 2:
                            Console.WriteLine("Pul otkazmalar bolimi");
                            PulOtkazish();
                            break;
                        case 3: 
                            Console.WriteLine("To‘lovlar bo‘limi.");
                            Tolovlar();
                            break;
                        case 4:
                            Console.WriteLine("Tranzaksiyalar tarixi.");
                            TranzaksiyalarTarixi();
                            break;
                        case 5 :
                            Console.WriteLine("Statusni ozgartirish bolimi");
                            HisobniFaollashtirish();
                            break;
                        case 0 :
                            Console.WriteLine("Dastur yakunlandi.");
                            return;
                        default:
                            Console.WriteLine("Notogri tanlov");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Xato kitdingiz qayta urinib koring");
                }
                
               
            }
        }

        static void HisobniQidirish()
        {
            Console.Write("Hisob raqamini kiriting: ");
            string key = Console.ReadLine();
            bool topildi = false;
            for (int i = 0; i < accounts.Count; i++)
            {
                if (accounts[i].AccountNumber == key)
                {
                    topildi = true;
                    Console.WriteLine($" ID: {accounts[i].Id}, Hisob: {accounts[i].AccountNumber }, Balance: {accounts[i].Balance}, Status: {accounts[i].Status}");
                    break;
                }
            }
            if (topildi==false)
            {
                Console.WriteLine("Bunday hisob mavjud emas");
            }
        }

        static void MenyuniChiqarish()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("         BANK SYSTEM");
            Console.WriteLine("=============================");
            Console.WriteLine("1. Hisobvaraqalar");
            Console.WriteLine("2. Pul otkazmalar");
            Console.WriteLine("3. Tolovlar");
            Console.WriteLine("4. Tranzaksiyalar tarihi");
            Console.WriteLine("5. Hisobni faollashtirish");
            Console.WriteLine("0. Chiqish");
            Console.Write("Tanlang: ");
        }
        
        static User XodimniQidirish()
        {
            Console.Write("Hodimni raqamini kiriting: ");
            if (!int.TryParse(Console.ReadLine(), out int key))
            {
                Console.WriteLine("ID notogri kiritildi");
                return null;
            }
            
            for (int i = 0; i < _users.Count; i++)
            {
                if (_users[i].Id == key)
                {
                    Console.WriteLine($"ID: {_users[i].Id}, Ismi: {_users[i].Name}, Vazifasi: {_users[i].Role}");
                    return _users[i];
                }
            }

            return null;
        }

        static void HisobniFaollashtirish()
        {

            Account account = null;
            User xodim = XodimniQidirish();
            if (xodim == null)
            {
                Console.WriteLine("Xodim topilmadi");
                return;
            }

            if (xodim.Role != 200)
            {
                Console.WriteLine("Sizga ozgartirish mumkin emas");
                return;
            }
            Console.WriteLine("Hisob raqamini kiriting: ");
            string accountNumber = Console.ReadLine();

            for (int i = 0; i < accounts.Count; i++)
            {
                if (accounts[i].AccountNumber==accountNumber)
                {
                    account = accounts[i];
                    break;
                }
            }

            if (account == null)
            {
                Console.WriteLine("Bunday hisob mavjud emas");
                return;
            }

            if (account.Status != "Frozen")
            {
                Console.WriteLine("Statusni ozartirish mumkin emas");return;
            }

            account.StatusniOzgartirish("Active");
            Console.WriteLine("Hisob muvaffaqiyatli faollashtirildi");
        }
        static void PulOtkazish()
        {
            Console.Write("Yuboruvchi xisob: ");
            string getsender =Console.ReadLine();
            Console.Write("Qabul qiluvchi xisob: ");
            string getreceiver = Console.ReadLine();
            Console.Write("Mablag: ");
            string getamount = Console.ReadLine();
            decimal.TryParse(getamount, out decimal summ);
            Account sender = null;
            for (int i = 0; i < accounts.Count; i++)
            {
                if (accounts[i].AccountNumber==getsender)
                {
                    sender =accounts[i];
                    break;
                }
            }

            if (sender==null)
            {
                Console.WriteLine("Yuboruvchi mavjud emas");
                return;
            }

            Account receiver = null;

            for (int i = 0; i < accounts.Count; i++)
            {
                if (accounts[i].AccountNumber == getreceiver)
                {
                    receiver = accounts[i];
                    break;
                }
            }

            if (receiver == null)
            {
                Console.WriteLine("Qabul qiluvchi mavjud emas");
                return;
            }

            if (sender.AccountNumber==receiver.AccountNumber)
            {
                Console.WriteLine("Hisoblar bir hil");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber,summ,"Failed") );

                return;
            }

            if (sender.Status!="Active")
            {
                Console.WriteLine(" Hisob faol emas");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber,summ,"Failed") );
                return;
            }

            if (receiver.Status=="Blocked")
            {
                Console.WriteLine("Hisob faol emas");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber,summ,"Failed") );
                return;
            }

            if (summ <= 0)
            {
                Console.WriteLine("Yuborish mumkin emas");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber,summ,"Failed") );

                return;
            }

            if (sender.Balance < summ)
            {
                Console.WriteLine("Balance pul yetarli emas");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber,summ,"Failed") );
                return;
            }

            bool pulYechildi = sender.PulYechish(summ);
            
            if (pulYechildi == false)
            {
                Console.WriteLine("Pul yechilmadi");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber, summ, "Failed"));
                return;
            }
            
            bool pulQoshildi = receiver.PulQoshish(summ);
            
            if (pulQoshildi == false)
            {
                Console.WriteLine("Pul qoshilmadi");
                _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber, summ, "Failed"));
                bool pulQaytarildi = sender.PulQoshish(summ);
                if (pulQaytarildi==false)
                {
                    Console.WriteLine("Pulni qaytarish muvaffaqiyatsiz bo‘ldi");
                    _transactions.Add(new Transactions(sender.AccountNumber,receiver.AccountNumber,summ,"RefundFailed" ));
                    return;
                }

                if (pulQaytarildi==true)
                {
                    Console.WriteLine("Pul muvaffaqiyatli qaytarildi");
                    _transactions.Add(new Transactions(sender.AccountNumber, receiver.AccountNumber, summ, "Returned"));
                    return;
                }
            }

            

            _transactions.Add(new Transactions(sender.AccountNumber,receiver.AccountNumber,summ,"Success" ));
            

        }

        static void TranzaksiyalarTarixi()
        {
            if (_transactions.Count == 0)
            {
                Console.WriteLine("Tranzaksiya mavjud emas");
                return;
            }

            for (int i = 0; i < _transactions.Count; i++)
            {
                Console.WriteLine($"ID: {_transactions[i].Id} \nYuboruvchi xisob: {_transactions[i].SenderAccount} \nQabul qiluvchi xisob: {_transactions[i].ReceiverAccount} \nSumma: {_transactions[i].Amount} \nStatus: {_transactions[i].Status} \nTranzaksiya turi {_transactions[i].PaymentType} \nVaqti: {_transactions[i].DateIn} ");
            }
        }

        static void Tolovlar()
        {
            Console.Write("Xizmat turlari: (1 — Mobil aloqa 2 — Internet 3 — Kommunal xizmatlar 0 — Orqaga qaytish) ");
            bool togriKiritildi=int.TryParse(Console.ReadLine(), out int typePayment);
            string tolov = "";

            if (togriKiritildi == false)
            {
                Console.WriteLine("Notogrri kiritildi");
                return;
            }
            
            switch (typePayment)
            {
                case 1:
                    tolov = "Mobil aloqa";
                    break;
                case 2:
                    tolov = "Internet";
                    break;
                case 3:
                    tolov = "Kommunal xizmatlar";
                    break;
                case 0:
                    tolov = "Orqaga qaytish";
                    break;
                default:
                    Console.WriteLine("Xato tanlov");
                    return;
            }
            Console.WriteLine($"Tolov xizmati: {tolov}");
            if (typePayment == 1)
            {
                Console.Write("Telefon raqamni kiriting: ");
                string telNum = Console.ReadLine();
                bool tekshirilganRaqam = string.IsNullOrEmpty(telNum);
                if (tekshirilganRaqam)
                {
                    Console.WriteLine("Telefon raqam kritilmadi");
                    return;
                }
                Console.Write("Qancha pul yubormoqchisiz: ");
                bool pul= decimal.TryParse(Console.ReadLine(), out decimal summ);
                if (pul==false || summ<=0)
                {
                    Console.WriteLine("Summa xato");
                    return;
                }

                Account account = null;
                Console.Write("Xisob varaq raqamini kirinting: ");
                string xisob = Console.ReadLine();
                for (int i = 0; i < accounts.Count; i++)
                {
                    if (accounts[i].AccountNumber == xisob)
                    {
                        account = accounts[i];
                        break;
                    }
                }

                if (account == null)
                {
                    Console.WriteLine("Xato tanlov");
                    return;
                }

                if (account.Status!="Active")
                {
                   Console.WriteLine("Xisobingiz faol emas");
                   return;
                }

                if (account.Balance < summ)
                {
                    Console.WriteLine("Xisobda pul yetarli emas");
                    return;
                }

                bool pulYechildi = account.PulYechish(summ);
                if (pulYechildi == false)
                {
                    Console.WriteLine("Amaliyot bajarilmadi");
                    return;
                }
                _transactions.Add(new Transactions(xisob, telNum, summ, "Success","Mobil aloqa"));
                Console.WriteLine("Tolov muvafaqiyatli amalga oshirildi");
            }

            if (typePayment == 2)
            {
                Console.Write("Abonet xisob raqamini kiriting");
                string abonentHisobRaqami = Console.ReadLine();
                bool tekshirilganRaqam = string.IsNullOrEmpty(abonentHisobRaqami);
                if (tekshirilganRaqam)
                {
                    Console.WriteLine("Xisob raqam topilmadi");
                    return;
                }
                Console.Write("Qancha pul yubormoqchisiz");
                bool tekshirilganPul=decimal.TryParse(Console.ReadLine(), out decimal summ);

                if (summ<=0 || tekshirilganPul==false)
                {
                    Console.WriteLine("Mablag notogri kiritildi!");
                    return;
                }

                Account account = null;
                Console.Write("Xisob raqamingizni kiriting: ");
                string xisob = Console.ReadLine();
                for (int i = 0; i < accounts.Count; i++)
                {
                    if ( accounts[i].AccountNumber==xisob)
                    {
                        account = accounts[i];
                        break;
                    }
                }

                if (account==null)
                {
                    Console.WriteLine("Xisob topilmadi!");
                    return;
                }

                if (account.Status != "Active")
                {
                    Console.WriteLine("Ushbu xisobda foydalanish mumkin emas");
                    return;
                }

                if (account.Balance<summ)
                {
                    Console.WriteLine("Xisobda maglag yetarli emas");
                    return;
                }

                bool amaliyot = account.PulYechish(summ);
                if (amaliyot==false)
                {
                    Console.WriteLine("Amaliyot bajarilmadi");
                    return;
                }
                _transactions.Add(new Transactions(xisob, abonentHisobRaqami, summ,"Sucess","Internet"));
                Console.WriteLine("Amaliyot muvafaqyitli yakunlandi");

            }

            if (typePayment==3)
            {
                Console.Write("Kamunal xizmatni tanlang: (1 Suv,2 Gaz,3 Elektr)");
                bool corType= int.TryParse(Console.ReadLine(), out int Type);
                string tanlov = "";
                if (corType == false)
                {
                    Console.WriteLine("Bunday kamunal xizmat mavjud emas");
                    return;
                }

                switch (Type)
                {
                    case 1:
                        tanlov = "Suv";
                        break;
                    case 2 :
                        tanlov = "Gaz";
                        break;
                    case 3:
                        tanlov = "Elektr";
                        break;
                    default:
                        Console.WriteLine("Bunday kamunal xizmat mavjud emas");
                        return;
                }
                Console.Write("Abonet xisobingizni kiriting: ");
                string abonentHisobRaqami = Console.ReadLine();
                bool tekshirilgaRaqam = string.IsNullOrEmpty(abonentHisobRaqami);
                if (tekshirilgaRaqam==true)
                {
                    Console.WriteLine("Abonent hisob raqami kiritilmadi");
                    return;
                }
                Console.Write("Qancha summa yubormoqchisiz: ");
                bool tekshirilganPul=decimal.TryParse(Console.ReadLine(), out decimal summ);
                if (summ<=0 ||tekshirilganPul==false)
                {
                    Console.WriteLine("Pul notogri kiritildi");
                    return;
                }

                Console.WriteLine("Xisobingizni kriting: ");
                string xisob = Console.ReadLine();
                bool tekshirilganXisob = string.IsNullOrEmpty(xisob);
                if (tekshirilganXisob==true)
                {
                    Console.WriteLine("Xisob mavjud emasmi");
                    return;
                }
                Account account = null;
                for (int i = 0; i < accounts.Count; i++)
                {
                    if (accounts[i].AccountNumber==xisob)
                    {
                        account = accounts[i];
                        break;
                    }
                }

                if (account==null)
                {
                    Console.WriteLine("Xisob mavjud emas");
                    return;
                }

                if (account.Status != "Active")
                {
                    Console.WriteLine("Ushbu xisobda foydalana olmaysiz");
                    return;
                }

                if (account.Balance<summ)
                {
                    Console.WriteLine("Balansda mablag yetarli emas");
                    return;
                }

                bool amaliyot = account.PulYechish(summ);
                if (amaliyot==false)
                {
                    Console.WriteLine("Amaliyot bajarilmadi");
                    return;
                }

                _transactions.Add(new Transactions(xisob, abonentHisobRaqami, summ, "Success", tanlov));
            }
        }

        static void KartaOchish()
        {
            Account account = null;
            Console.Write("Karta xisobingizni kiriting: ");
            string xisob = Console.ReadLine();
            bool tekshirilgaRaqam = string.IsNullOrEmpty(xisob);
            if (tekshirilgaRaqam == true)
            {
                Console.WriteLine("Xisob mavjud emas");
                return;
            }

            for (int i = 0; i <accounts.Count; i++)
            {
                if (accounts[i].AccountNumber == xisob)
                {
                    account = accounts[i];
                }
            }

            if (account == null)
            {
                Console.WriteLine("Xisob mavjud emas");
                return;
            }

            if (account.Status != "Active")
            {
                Console.WriteLine("Ushbu xisobdan foydalana olmaysiz");
                return;
            }
            
        }
        
    }
    
}