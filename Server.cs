using System;
using System.Linq;
using System.Threading.Tasks;
using Windows.UI.Xaml;

namespace MyRes
{
    public partial class Server
    {
        private TableRequests tableRequests;
        private Cook[] cooks;
        private readonly object serverLock = new object();

        public Server()
        {
            InitializeComponent();
            tableRequests = new TableRequests();

            cooks = new Cook[2] { new Cook(), new Cook() };

            MenuComboBox.Items.Add("Tea");
            MenuComboBox.Items.Add("CocaCola");
            MenuComboBox.Items.Add("Pepsi");
            MenuComboBox.Items.Add("NoDrink");
            MenuComboBox.SelectedIndex = 0;
        }

        public void Receive(string customerName, int chickenQty, int eggQty, string drinkName)
        {
            lock (serverLock)
            {
                for (int i = 0; i < chickenQty; i++)
                    tableRequests.Add<ChickenOrder>(customerName);

                for (int i = 0; i < eggQty; i++)
                    tableRequests.Add<EggOrder>(customerName);

                if (!string.IsNullOrEmpty(drinkName))
                    if (!string.IsNullOrEmpty(drinkName) && drinkName != "NoDrink")
                        tableRequests.AddInstance(new Drink(drinkName), customerName);

                ResultsTextBox.Text += $"Заказ принят: клиент {customerName}, куриц {chickenQty}, яиц {eggQty}, напиток {drinkName}\n";
            }
        }

        public async Task SendAsync()
        {
            ResultsTextBox.Text += "Все заказы отправлены на кухню.\n";

            var tasks = cooks.Select(c => c.PrepareAsync(tableRequests));
            await Task.WhenAll(tasks);

            Serve(tableRequests);
        }

        public void Serve(TableRequests requests)
        {
            lock (serverLock)
            {
                foreach (var kvp in requests.GetRequests().OrderBy(r => r.Key))
                {
                    string customerName = kvp.Key;
                    var items = kvp.Value;

                    var grouped = items
                        .GroupBy(i => i.Name)
                        .Select(g => g.Count() > 1 ? $"{g.Count()} {g.Key}" : g.Key);

                    string ordersText = string.Join(", ", grouped);

                    ResultsTextBox.Text += $"Заказы доставлены \"{customerName}\" : {ordersText}\n";
                }

                ResultsTextBox.Text += "Приятного аппетита!\n";

                requests.Clear();
            }
        }

        private void ReceiveRequest(object sender, RoutedEventArgs e)
        {
            int chickenQty = int.Parse(ChickenCountTextBox.Text);
            int eggQty = int.Parse(EggCountTextBox.Text);
            string? drinkName = MenuComboBox.SelectedItem?.ToString();

            string customerName = CustomerNameTextBox.Text;
            if (string.IsNullOrWhiteSpace(customerName))
            {
                ResultsTextBox.Text += "Ошибка: имя клиента не указано!\n";
                return;
            }
            if (string.IsNullOrWhiteSpace(drinkName))
            {
                ResultsTextBox.Text += "Ошибка: Неверные данные для напитка!\n";
                return;
            }

            Receive(customerName, chickenQty, eggQty, drinkName);
        }

        public async void SendToCook(object sender, RoutedEventArgs e)
        {
            await SendAsync();
        }

        public void ServeFood(object sender, RoutedEventArgs e)
        {
            Serve(tableRequests);
        }
    }
}
