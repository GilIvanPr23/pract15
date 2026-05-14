using pract15.Models;
using pract15.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace pract15.ViewModels
{
    public class ManagerViewModel : VisitorViewModel
    {
       
        private string _editingName = "";
        public string EditingName { get => _editingName; set => SetProperty(ref _editingName, value); }

        private string _editingPrice = "";
        public string EditingPrice { get => _editingPrice; set => SetProperty(ref _editingPrice, value); }

        private string _editingQuantity = "";
        public string EditingQuantity { get => _editingQuantity; set => SetProperty(ref _editingQuantity, value); }

        private Category _editingCategory;
        public Category EditingCategory { get => _editingCategory; set => SetProperty(ref _editingCategory, value); }

        private Brand _editingBrand;
        public Brand EditingBrand { get => _editingBrand; set => SetProperty(ref _editingBrand, value); }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                SetProperty(ref _selectedProduct, value);
                if (value != null) LoadProductToForm(value);
            }
        }

       
        private string _newCategoryName = "";
        public string NewCategoryName { get => _newCategoryName; set => SetProperty(ref _newCategoryName, value); }

        private string _newBrandName = "";
        public string NewBrandName { get => _newBrandName; set => SetProperty(ref _newBrandName, value); }

        private string _newTagName = "";
        public string NewTagName { get => _newTagName; set => SetProperty(ref _newTagName, value); }

        private ObservableCollection<Tag> _tags;
        public ObservableCollection<Tag> Tags { get => _tags; set => SetProperty(ref _tags, value); }

        private Tag _selectedTag;
        public Tag SelectedTag { get => _selectedTag; set => SetProperty(ref _selectedTag, value); }

       
        public ICommand AddProductCommand { get; }
        public ICommand UpdateProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand ClearFormCommand { get; }

        public ICommand AddCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }

        public ICommand AddBrandCommand { get; }
        public ICommand DeleteBrandCommand { get; }

        public ICommand AddTagCommand { get; }
        public ICommand DeleteTagCommand { get; }

        public ManagerViewModel()
        {
            Tags = new ObservableCollection<Tag>();

            AddProductCommand = new RelayCommand(_ => AddProduct());
            UpdateProductCommand = new RelayCommand(_ => UpdateProduct());
            DeleteProductCommand = new RelayCommand(_ => DeleteProduct());
            ClearFormCommand = new RelayCommand(_ => ClearForm());

            AddCategoryCommand = new RelayCommand(_ => AddCategory());
            DeleteCategoryCommand = new RelayCommand(_ => DeleteCategory());

            AddBrandCommand = new RelayCommand(_ => AddBrand());
            DeleteBrandCommand = new RelayCommand(_ => DeleteBrand());

            AddTagCommand = new RelayCommand(_ => AddTag());
            DeleteTagCommand = new RelayCommand(_ => DeleteTag());

            LoadTags();
        }

        private void LoadTags()
        {
            try
            {
                var tags = _dbService.GetAllTags();
                Tags.Clear();
                foreach (var t in tags) Tags.Add(t);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки тегов: " + ex.Message);
            }
        }

        private void LoadProductToForm(Product p)
        {
            EditingName = p.Name;
            EditingPrice = p.Price.ToString();
            EditingQuantity = p.Quantity.ToString();
            EditingCategory = Categories.FirstOrDefault(c => c.CategoryId == p.CategoryId);
            EditingBrand = Brands.FirstOrDefault(b => b.BrandId == p.BrandId);
        }

        private void ClearForm()
        {
            EditingName = "";
            EditingPrice = "";
            EditingQuantity = "";
            EditingCategory = null;
            EditingBrand = null;
            SelectedProduct = null;
        }

       
        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(EditingName))
            {
                MessageBox.Show("Введите название товара!");
                return;
            }
            if (!decimal.TryParse(EditingPrice, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!");
                return;
            }
            if (!int.TryParse(EditingQuantity, out int qty) || qty < 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            try
            {
                var product = new Product
                {
                    Name = EditingName,
                    Price = price,
                    Quantity = qty,
                    CategoryId = EditingCategory?.CategoryId ?? 1,
                    BrandId = EditingBrand?.BrandId ?? 1
                };
                _dbService.AddProduct(product);
                MessageBox.Show("Товар добавлен!");
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void UpdateProduct()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования!");
                return;
            }
            if (!decimal.TryParse(EditingPrice, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!");
                return;
            }
            if (!int.TryParse(EditingQuantity, out int qty) || qty < 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            var result = MessageBox.Show("Обновить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var product = new Product
                    {
                        ProductId = SelectedProduct.ProductId,
                        Name = EditingName,
                        Price = price,
                        Quantity = qty,
                        CategoryId = EditingCategory?.CategoryId ?? SelectedProduct.CategoryId,
                        BrandId = EditingBrand?.BrandId ?? SelectedProduct.BrandId
                    };
                    _dbService.UpdateProduct(product);
                    MessageBox.Show("Товар обновлён!");
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private void DeleteProduct()
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            var result = MessageBox.Show($"Удалить товар '{SelectedProduct.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dbService.DeleteProduct(SelectedProduct.ProductId);
                    MessageBox.Show("Товар удалён!");
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        
        private void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName))
            {
                MessageBox.Show("Введите название категории!");
                return;
            }
            try
            {
                _dbService.AddCategory(NewCategoryName);
                NewCategoryName = "";
                LoadData();
                MessageBox.Show("Категория добавлена!");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void DeleteCategory()
        {
            if (SelectedCategory == null || SelectedCategory.CategoryId == 0)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }
            var result = MessageBox.Show($"Удалить категорию '{SelectedCategory.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dbService.DeleteCategory(SelectedCategory.CategoryId);
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        
        private void AddBrand()
        {
            if (string.IsNullOrWhiteSpace(NewBrandName))
            {
                MessageBox.Show("Введите название бренда!");
                return;
            }
            try
            {
                _dbService.AddBrand(NewBrandName);
                NewBrandName = "";
                LoadData();
                MessageBox.Show("Бренд добавлен!");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void DeleteBrand()
        {
            if (SelectedBrand == null || SelectedBrand.BrandId == 0)
            {
                MessageBox.Show("Выберите бренд!");
                return;
            }
            var result = MessageBox.Show($"Удалить бренд '{SelectedBrand.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dbService.DeleteBrand(SelectedBrand.BrandId);
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

       
        private void AddTag()
        {
            if (string.IsNullOrWhiteSpace(NewTagName))
            {
                MessageBox.Show("Введите название тега!");
                return;
            }
            try
            {
                _dbService.AddTag(NewTagName);
                NewTagName = "";
                LoadTags();
                MessageBox.Show("Тег добавлен!");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void DeleteTag()
        {
            if (SelectedTag == null)
            {
                MessageBox.Show("Выберите тег!");
                return;
            }
            var result = MessageBox.Show($"Удалить тег '{SelectedTag.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dbService.DeleteTag(SelectedTag.TagId);
                    LoadTags();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }
    }
}