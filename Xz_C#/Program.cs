using System;
using System.Collections.Generic;
using System.Linq;

namespace Xz_C{
    public class Item{
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string AdditionalCharacteristics { get; set; }
        public List<string> OptionList { get; set; }
        public string Description { get; set; }
        public Item(){OptionList = new List<string>();}
        public string GenerateHeader(){return $"[{Manufacturer}] {Name} - {Model}";}
        public void RefineOptions(string specificOption){Console.WriteLine($"Уточнение вариантов для: {specificOption}");}
        public void FormatDescriptionFromDictionary(Dictionary<string, string> specs){string formattedSpecs = string.Join(", ", specs.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
            this.Description = $"Характеристики включены: {formattedSpecs}";}
        public bool CheckAvailability(){return new Random().Next(0, 2) == 1;}}
    public class DatabaseManager{private List<Item> _database;
        private bool _isDbCreated = false;
        public DatabaseManager(){_database = new List<Item>();}
        public void InitializeAndFillIfNotExists(){if (!_isDbCreated){
                Console.WriteLine("База данных не существует. Создание и заполнение параметрами.");
                _isDbCreated = true;
                FillDBWithDefaults();}
            else{
                Console.WriteLine("База данных уже существует.");}}
        private void FillDBWithDefaults(){Console.WriteLine("Заполнение базы данных.");
            _database.Add(new Item { Name = "Laptop", Manufacturer = "Dell", Model = "XPS 15" });
            _database.Add(new Item { Name = "Phone", Manufacturer = "Apple", Model = "iPhone blabla" });}
        public void DeleteItem(string modelName){Console.WriteLine($"3. Удаление товара: {modelName}");
            var itemToDelete = _database.FirstOrDefault(i => i.Model == modelName);
            if (itemToDelete != null){
                _database.Remove(itemToDelete);
                Console.WriteLine("Товар успешно удалён.");}}
        public void EditItem(string modelName, string newName){Console.WriteLine($"Редактирование товара: {modelName}");
            var itemToEdit = _database.FirstOrDefault(i => i.Model == modelName);
            if (itemToEdit != null){itemToEdit.Name = newName;
                Console.WriteLine("Товар успешно отредактирован.");}}
        public void ShowDB(){Console.WriteLine("Текущее состояние бд");
            foreach (var item in _database){
                Console.WriteLine(item.GenerateHeader());}
            Console.WriteLine("_____________________________________________________________________________________________");}}
    class Program{static void Main(string[] args){var dbManager = new DatabaseManager();
            dbManager.InitializeAndFillIfNotExists();
            dbManager.ShowDB();
            var myItem = new Item { Name = "Monitor", Manufacturer = "Samsung", Model = "Odyssey" };
            Console.WriteLine(myItem.GenerateHeader());
            dbManager.EditItem("iPhone bla", "iPhone bla Pro");
            dbManager.ShowDB();}}}