using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using WarehouseShop.Shared.Models;

namespace WarehouseShop.Client
{
    public partial class MainWindow : Window
    {
        private string _serverAddress = "127.0.0.1";
        private int _serverPort = 8888;
        private string _username;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(string username)
        {
            InitializeComponent();
            _username = username;
            lblStatus.Text = $"Добро пожаловать, {username}!";
            LoadProducts();

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnSearch.Click += BtnSearch_Click;
            dgProducts.SelectionChanged += DgProducts_SelectionChanged;
        }

        private string SendCommand(string command, string data = "")
        {
            try
            {
                using var client = new TcpClient();
                client.Connect(_serverAddress, _serverPort);
                using var stream = client.GetStream();

                string message = string.IsNullOrEmpty(data) ? command : command + "|" + data;
                byte[] bytes = Encoding.UTF8.GetBytes(message);
                stream.Write(bytes, 0, bytes.Length);

                byte[] buffer = new byte[8192];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(buffer, 0, bytesRead);
            }
            catch (Exception ex)
            {
                return $"ERROR|{ex.Message}";
            }
        }

        private void LoadProducts()
        {
            string response = SendCommand("GET_ALL");
            if (response.StartsWith("DATA|"))
            {
                string json = response.Substring(5);
                var products = JsonSerializer.Deserialize<List<Product>>(json);
                dgProducts.ItemsSource = products;
                lblStatus.Text = $"Загружено товаров: {products?.Count ?? 0}";
            }
            else
            {
                MessageBox.Show("Ошибка загрузки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
            txtSearch.Text = "";
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            var product = new Product
            {
                Name = txtName.Text,
                Type = txtType.Text,
                Quantity = int.Parse(txtQuantity.Text),
                Location = txtLocation.Text
            };

            string jsonData = JsonSerializer.Serialize(product);
            string response = SendCommand("ADD_ORM", jsonData);

            if (response.StartsWith("SUCCESS"))
            {
                MessageBox.Show("Товар добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadProducts();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Ошибка добавления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is not Product selected)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateForm()) return;

            selected.Name = txtName.Text;
            selected.Type = txtType.Text;
            selected.Quantity = int.Parse(txtQuantity.Text);
            selected.Location = txtLocation.Text;

            string jsonData = JsonSerializer.Serialize(selected);
            string response = SendCommand("UPDATE_ORM", jsonData);

            if (response.StartsWith("SUCCESS"))
            {
                MessageBox.Show("Товар обновлён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadProducts();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Ошибка обновления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is not Product selected)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить товар \"{selected.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            string response = SendCommand("DELETE_ORM", selected.Id.ToString());

            if (response.StartsWith("SUCCESS"))
            {
                MessageBox.Show("Товар удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadProducts();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Ошибка удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadProducts();
                return;
            }

            string response = SendCommand("SEARCH_ORM", txtSearch.Text);
            if (response.StartsWith("DATA|"))
            {
                string json = response.Substring(5);
                var results = JsonSerializer.Deserialize<List<Product>>(json);
                dgProducts.ItemsSource = results;
                lblStatus.Text = $"Найдено: {results?.Count ?? 0}";
            }
            else
            {
                MessageBox.Show("Ошибка поиска", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgProducts_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product selected)
            {
                txtName.Text = selected.Name;
                txtType.Text = selected.Type;
                txtQuantity.Text = selected.Quantity.ToString();
                txtLocation.Text = selected.Location;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (!int.TryParse(txtQuantity.Text, out _))
            {
                MessageBox.Show("Введите количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtType.Text = "";
            txtQuantity.Text = "";
            txtLocation.Text = "";
        }
    }
}