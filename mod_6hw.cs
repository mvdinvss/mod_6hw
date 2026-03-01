using System;

namespace mod_6hw
{
    // 1
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    /
    public class CardPayment : IPaymentStrategy
    {
        private string cardNumber;
        private string cardHolder;

        public CardPayment(string number, string holder)
        {
            cardNumber = number;
            cardHolder = holder;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine("Выполняется оплата банковской картой...");
            Console.WriteLine("Владелец карты: " + cardHolder);
            Console.WriteLine("Сумма к оплате: " + amount + " руб.");
            Console.WriteLine("Оплата успешно выполнена картой.\n");
        }
    }


    public class PayPalPayment : IPaymentStrategy
    {
        private string email;

        public PayPalPayment(string mail)
        {
            email = mail;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine("Выполняется оплата через PayPal...");
            Console.WriteLine("Аккаунт: " + email);
            Console.WriteLine("Сумма к оплате: " + amount + " руб.");
            Console.WriteLine("Оплата успешно выполнена через PayPal.\n");
        }
    }


    public class CryptoPayment : IPaymentStrategy
    {
        private string wallet;

        public CryptoPayment(string walletAddress)
        {
            wallet = walletAddress;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine("Выполняется оплата криптовалютой...");
            Console.WriteLine("Кошелёк: " + wallet);
            Console.WriteLine("Сумма к оплате: " + amount + " руб.");
            Console.WriteLine("Оплата успешно выполнена криптовалютой.\n");
        }
    }


    public class PaymentContext
    {
        private IPaymentStrategy strategy;

        public void SetStrategy(IPaymentStrategy newStrategy)
        {
            strategy = newStrategy;
        }

        public void Pay(decimal amount)
        {
            if (strategy == null)
            {
                Console.WriteLine("Способ оплаты не выбран!");
                return;
            }

            strategy.Pay(amount);
        }
    }


    class Program
    {
        static void Main()
        {
            PaymentContext context = new PaymentContext();

            Console.WriteLine("Выберите способ оплаты:");
            Console.WriteLine("1 - Банковская карта");
            Console.WriteLine("2 - PayPal");
            Console.WriteLine("3 - Криптовалюта");

            string choice = Console.ReadLine();

            Console.Write("Введите сумму оплаты: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            switch (choice)
            {
                case "1":
                    context.SetStrategy(new CardPayment("1111-2222-3333-4444", "Шамилова Мадина"));
                    break;

                case "2":
                    context.SetStrategy(new PayPalPayment("madina@mail.kz"));
                    break;

                case "3":
                    context.SetStrategy(new CryptoPayment("0xABC123456"));
                    break;

                default:
                    Console.WriteLine("Неверный выбор.");
                    return;
            }

            context.Pay(amount);
        }
    }


    // 2



    public interface IObserver
    {
        void Update(string currency, decimal rate);
    }


    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify(string currency, decimal rate);
    }


    public class CurrencyExchange : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        private Dictionary<string, decimal> rates = new Dictionary<string, decimal>();

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
            Console.WriteLine("Подписчик добавлен.");
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
            Console.WriteLine("Подписчик удалён.");
        }

        public void SetRate(string currency, decimal rate)
        {
            rates[currency] = rate;
            Console.WriteLine($"\nКурс {currency} изменён на {rate}");
            Notify(currency, rate);
        }

        public void Notify(string currency, decimal rate)
        {
            foreach (var observer in observers)
            {
                observer.Update(currency, rate);
            }
        }
    }


    public class Bank : IObserver
    {
        private string name;

        public Bank(string name)
        {
            this.name = name;
        }

        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"Банк {name} получил обновление: {currency} = {rate}");
        }
    }


    public class ExchangeOffice : IObserver
    {
        private string name;

        public ExchangeOffice(string name)
        {
            this.name = name;
        }

        public void Update(string currency, decimal rate)
        {
            if (rate > 100)
                Console.WriteLine($"Обменник {name}: высокий курс {currency}! Новый курс: {rate}");
            else
                Console.WriteLine($"Обменник {name}: курс {currency} обновлён до {rate}");
        }
    }


    public class MobileApp : IObserver
    {
        public void Update(string currency, decimal rate)
        {
            Console.WriteLine($"Мобильное приложение отправило уведомление: {currency} = {rate}");
        }
    }


    class Program
    {
        static void Main()
        {
            CurrencyExchange exchange = new CurrencyExchange();


            Bank bank1 = new Bank("Национальный");
            ExchangeOffice office1 = new ExchangeOffice("Центральный");
            MobileApp app = new MobileApp();


            exchange.Attach(bank1);
            exchange.Attach(office1);
            exchange.Attach(app);

            exchange.SetRate("USD", 95);
            exchange.SetRate("EUR", 105);


            exchange.Detach(office1);

            // снова меняем курс
            exchange.SetRate("USD", 110);
        }
    }

}