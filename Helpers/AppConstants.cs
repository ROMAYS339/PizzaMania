namespace PizzaMania.Helpers
{
    public static class AppConstants
    {
        // Название приложения
        public const string AppName = "ПиццаМания";
        public const string AppVersion = "1.0.0";

        // База данных
        public const string ConnectionString = "Server=.;Database=PizzaMania;Trusted_Connection=True;TrustServerCertificate=True;";

        // Пути к папкам
        public const string ImagesFolder = "/Resources/Images/";
        public const string IconsFolder = "/Resources/Icons/";

        // Статусы заказов
        public const string OrderStatusNew = "New";
        public const string OrderStatusCompleted = "Completed";
        public const string OrderStatusCancelled = "Cancelled";

        // Роли пользователей
        public const string RoleAdmin = "Admin";
        public const string RoleClient = "Client";

        // Параметры по умолчанию
        public const int DefaultQuantity = 1;
        public const int MaxQuantity = 99;
        public const int MinPasswordLength = 6;
        public const int MaxUsernameLength = 30;
        public const int MinUsernameLength = 2;

        // Время доставки
        public const int MinDeliveryMinutes = 30;
        public const int MaxDeliveryDays = 7;

        // Цены
        public const decimal BaseDoughPrice = 100;
        public const decimal SaucePrice = 30;
        public const decimal CheesePrice = 50;
        public const decimal PepperoniPrice = 80;
        public const decimal MushroomsPrice = 60;

        // Сообщения об ошибках
        public const string ErrorEmptyFields = "Заполните все поля";
        public const string ErrorInvalidPhone = "Введите корректный номер телефона";
        public const string ErrorInvalidEmail = "Введите корректный email";
        public const string ErrorShortPassword = "Пароль должен быть не менее 6 символов";
        public const string ErrorPasswordsNotMatch = "Пароли не совпадают";
        public const string ErrorInvalidAddress = "Введите корректный адрес";
        public const string ErrorInvalidTime = "Время доставки должно быть не ранее чем через 30 минут";
        public const string ErrorAccessDenied = "Доступ запрещён";
        public const string ErrorUserExists = "Пользователь с таким именем или телефоном уже существует";
        public const string ErrorInvalidCredentials = "Неверные учётные данные";
        public const string ErrorCartEmpty = "Корзина пуста";
        public const string ErrorNoIngredients = "Недостаточно ингредиентов на складе";

        // Сообщения об успехе
        public const string SuccessOrderCreated = "Заказ успешно оформлен!";
        public const string SuccessRegistration = "Регистрация успешна! Теперь вы можете войти.";
        public const string SuccessAddedToCart = "Добавлено в корзину";
        public const string SuccessPizzaSaved = "Конструкция сохранена!";
    }
}