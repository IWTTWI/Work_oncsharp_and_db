using System; //базовое пространство имён
using System.Collections.Generic;//обобщённые коллекции
using System.Linq;//доступ к методам для работы с коллекциями
namespace Xz_C{ //пространство имён
    public class Item{ //публичный класс 
    //строки создают  приватные поля и два метода
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string AdditionalCharacteristics { get; set; }
        public List<string> OptionList { get; set; }
        public string Description { get; set; }
        //Конструктор по умолчанию
        public Item(){OptionList = new List<string>();}
        //
        public string GenerateHeader(){return $"[{Manufacturer}] {Name} - {Model}";}
        //Выводит сообщение в консоль с этим параметром
        public void RefineOptions(string specificOption){Console.WriteLine($"Уточнение вариантов для: {specificOption}");}
        //Принимает словарь specs, где ключ и значение — строки.specs.Select(...) LINQ-метод. Проходит по каждой паре и преобразует её в строку вида "Ключ: Значение".
        public void FormatDescriptionFromDictionary(Dictionary<string, string> specs){string formattedSpecs = string.Join(", ", specs.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
            this.Description = $"Характеристики включены: {formattedSpecs}";}
            //генерирует случайное число,  проверяет, равно ли число единице
        public bool CheckAvailability(){return new Random().Next(0, 2) == 1;}}
        //список, который выступает в роли "базы данных" в памяти
    public class DatabaseManager{private List<Item> _database;
        private bool _isDbCreated = false;
        //Конструктор класса
        public DatabaseManager(){_database = new List<Item>();}
        //Метод 1 (из диаграммы)
        public void InitializeAndFillIfNotExists(){if (!_isDbCreated){
                Console.WriteLine("База данных не существует. Создание и заполнение параметрами.");
                _isDbCreated = true;
                FillDBWithDefaults();}
            else{
                Console.WriteLine("База данных уже существует.");}}
                //Метод 2. Выводит сообщение о старте.
        private void FillDBWithDefaults(){Console.WriteLine("Заполнение базы данных.");
            _database.Add(new Item { Name = "Laptop", Manufacturer = "Dell", Model = "XPS 15" });
            _database.Add(new Item { Name = "Phone", Manufacturer = "Apple", Model = "iPhone blabla" });}
            //Метод 3
        public void DeleteItem(string modelName){Console.WriteLine($"3. Удаление товара: {modelName}");
            var itemToDelete = _database.FirstOrDefault(i => i.Model == modelName);
            if (itemToDelete != null){
                _database.Remove(itemToDelete);
                Console.WriteLine("Товар успешно удалён.");}}
                //Метод 4
        public void EditItem(string modelName, string newName){Console.WriteLine($"Редактирование товара: {modelName}");
            var itemToEdit = _database.FirstOrDefault(i => i.Model == modelName);
            if (itemToEdit != null){itemToEdit.Name = newName;
                Console.WriteLine("Товар успешно отредактирован.");}}
                //Метод для отладки/вывода.
        public void ShowDB(){Console.WriteLine("Текущее состояние бд");
            foreach (var item in _database){
                Console.WriteLine(item.GenerateHeader());}
      Console.WriteLine("_____________________________________________________________________________________________");}}
      //класс-контейнер для точки входа
    class Program{static void Main(string[] args){var dbManager = new DatabaseManager();
            dbManager.InitializeAndFillIfNotExists();
            dbManager.ShowDB();
            //Создаёт экземпляр менеджера БД,Запускает инициализацию ,Выводит начальное состояние БД в консоль
            //Создаёт отдельный объект вне базы данных.вне базы данных, выводит его сформированный заголовок
            var myItem = new Item { Name = "Monitor", Manufacturer = "Samsung", Model = "Odyssey" };
            Console.WriteLine(myItem.GenerateHeader());
            //редакция товара в БД.
            dbManager.EditItem("iPhone bla", "iPhone bla Pro");
            dbManager.ShowDB();}}}
