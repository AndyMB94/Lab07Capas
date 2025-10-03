using Business;
using Entity;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab07Capas
{
    public partial class MainWindow : Window
    {
        private Product _selectedProduct;
        private Customer _selectedCustomer;
        private Invoice _selectedInvoice;

        public MainWindow()
        {
            InitializeComponent();
            LoadProducts();
            LoadCustomers();
            LoadInvoices();
            LoadCustomersCombo();
        }

        #region Products Methods

        private void LoadProducts()
        {
            var business = new BProduct();
            var products = business.Read();
            ProductsDataGrid.ItemsSource = products;
        }

        private void ProductRead_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void ProductCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }
            if (!decimal.TryParse(txtProductPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido."); return;
            }
            if (!int.TryParse(txtProductStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido."); return;
            }

            var product = new Product
            {
                Name = txtProductName.Text.Trim(),
                Price = price,
                Stock = stock
            };

            try
            {
                var business = new BProduct();
                business.Create(product);
                MessageBox.Show("Product Created.");
                ClearProductForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ProductUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Selecciona un producto de la lista.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }
            if (!decimal.TryParse(txtProductPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido."); return;
            }
            if (!int.TryParse(txtProductStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido."); return;
            }

            _selectedProduct.Name = txtProductName.Text.Trim();
            _selectedProduct.Price = price;
            _selectedProduct.Stock = stock;

            try
            {
                var business = new BProduct();
                business.Update(_selectedProduct);
                MessageBox.Show("Product Updated.");
                ClearProductForm();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ProductDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Selecciona un producto de la lista.");
                return;
            }

            var result = MessageBox.Show(
                $"¿Estás seguro de eliminar '{_selectedProduct.Name}'?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var business = new BProduct();
                    business.Delete(_selectedProduct.ProductID);
                    MessageBox.Show("Product Deleted.");
                    ClearProductForm();
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product product)
            {
                _selectedProduct = product;
                txtProductName.Text = product.Name;
                txtProductPrice.Text = product.Price.ToString(CultureInfo.InvariantCulture);
                txtProductStock.Text = product.Stock.ToString();
            }
        }

        private void ClearProductForm()
        {
            txtProductName.Clear();
            txtProductPrice.Clear();
            txtProductStock.Clear();
            _selectedProduct = null;
            ProductsDataGrid.SelectedItem = null;
        }

        #endregion

        #region Customers Methods

        private void LoadCustomers()
        {
            var business = new BCustomer();
            var customers = business.Read();
            CustomersDataGrid.ItemsSource = customers;
        }

        private void CustomerRead_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }

        private void CustomerCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            var customer = new Customer
            {
                Name = txtCustomerName.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtCustomerAddress.Text) ? null : txtCustomerAddress.Text.Trim(),
                Phone = string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ? null : txtCustomerPhone.Text.Trim()
            };

            try
            {
                var business = new BCustomer();
                business.Create(customer);
                MessageBox.Show("Customer Created.");
                ClearCustomerForm();
                LoadCustomers();
                LoadCustomersCombo(); // Actualizar combo
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void CustomerUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show("Selecciona un cliente de la lista.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            _selectedCustomer.Name = txtCustomerName.Text.Trim();
            _selectedCustomer.Address = string.IsNullOrWhiteSpace(txtCustomerAddress.Text) ? null : txtCustomerAddress.Text.Trim();
            _selectedCustomer.Phone = string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ? null : txtCustomerPhone.Text.Trim();

            try
            {
                var business = new BCustomer();
                business.Update(_selectedCustomer);
                MessageBox.Show("Customer Updated.");
                ClearCustomerForm();
                LoadCustomers();
                LoadCustomersCombo(); // Actualizar combo
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void CustomerDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show("Selecciona un cliente de la lista.");
                return;
            }

            var result = MessageBox.Show(
                $"¿Estás seguro de eliminar '{_selectedCustomer.Name}'?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var business = new BCustomer();
                    business.Delete(_selectedCustomer.CustomerID);
                    MessageBox.Show("Customer Deleted.");
                    ClearCustomerForm();
                    LoadCustomers();
                    LoadCustomersCombo(); // Actualizar combo
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void CustomersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer customer)
            {
                _selectedCustomer = customer;
                txtCustomerName.Text = customer.Name;
                txtCustomerAddress.Text = customer.Address ?? string.Empty;
                txtCustomerPhone.Text = customer.Phone ?? string.Empty;
            }
        }

        private void ClearCustomerForm()
        {
            txtCustomerName.Clear();
            txtCustomerAddress.Clear();
            txtCustomerPhone.Clear();
            _selectedCustomer = null;
            CustomersDataGrid.SelectedItem = null;
        }

        #endregion

        #region Invoices Methods

        private void LoadCustomersCombo()
        {
            var business = new BCustomer();
            var customers = business.Read();
            cboCustomer.ItemsSource = customers;
        }

        private void LoadInvoices()
        {
            var business = new BInvoice();
            var invoices = business.Read();
            InvoicesDataGrid.ItemsSource = invoices;
        }

        private void InvoiceRead_Click(object sender, RoutedEventArgs e)
        {
            LoadInvoices();
        }

        private void InvoiceCreate_Click(object sender, RoutedEventArgs e)
        {
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un Customer."); return;
            }
            if (dpInvoiceDate.SelectedDate == null)
            {
                MessageBox.Show("Selecciona una fecha."); return;
            }
            if (!decimal.TryParse(txtInvoiceTotal.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var total))
            {
                MessageBox.Show("Total inválido."); return;
            }

            var invoice = new Invoice
            {
                CustomerID = (int)cboCustomer.SelectedValue,
                Date = dpInvoiceDate.SelectedDate.Value,
                Total = total
            };

            try
            {
                var business = new BInvoice();
                business.Create(invoice);
                MessageBox.Show("Invoice Created.");
                ClearInvoiceForm();
                LoadInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void InvoiceUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedInvoice == null)
            {
                MessageBox.Show("Selecciona una factura de la lista.");
                return;
            }

            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un Customer."); return;
            }
            if (dpInvoiceDate.SelectedDate == null)
            {
                MessageBox.Show("Selecciona una fecha."); return;
            }
            if (!decimal.TryParse(txtInvoiceTotal.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var total))
            {
                MessageBox.Show("Total inválido."); return;
            }

            _selectedInvoice.CustomerID = (int)cboCustomer.SelectedValue;
            _selectedInvoice.Date = dpInvoiceDate.SelectedDate.Value;
            _selectedInvoice.Total = total;

            try
            {
                var business = new BInvoice();
                business.Update(_selectedInvoice);
                MessageBox.Show("Invoice Updated.");
                ClearInvoiceForm();
                LoadInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void InvoiceDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedInvoice == null)
            {
                MessageBox.Show("Selecciona una factura de la lista.");
                return;
            }

            var result = MessageBox.Show(
                $"¿Estás seguro de eliminar la factura #{_selectedInvoice.InvoiceID}?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var business = new BInvoice();
                    business.Delete(_selectedInvoice.InvoiceID);
                    MessageBox.Show("Invoice Deleted.");
                    ClearInvoiceForm();
                    LoadInvoices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void InvoicesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InvoicesDataGrid.SelectedItem is Invoice invoice)
            {
                _selectedInvoice = invoice;
                cboCustomer.SelectedValue = invoice.CustomerID;
                dpInvoiceDate.SelectedDate = invoice.Date;
                txtInvoiceTotal.Text = invoice.Total.ToString(CultureInfo.InvariantCulture);
            }
        }

        private void ClearInvoiceForm()
        {
            cboCustomer.SelectedIndex = -1;
            dpInvoiceDate.SelectedDate = null;
            txtInvoiceTotal.Clear();
            _selectedInvoice = null;
            InvoicesDataGrid.SelectedItem = null;
        }

        #endregion
    }
}