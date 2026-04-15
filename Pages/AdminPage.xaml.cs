using DairyApp.DataApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DairyApp.Pages
{
    /// <summary>
    /// Страница администратора для управления пользователями системы
    /// </summary>
    /// <remarks>
    /// Предоставляет интерфейс для просмотра списка пользователей, добавления новых и редактирования существующих.
    /// Автоматически обновляет данные при каждом отображении страницы.
    /// </remarks>
    public partial class AdminPage : Page
    {
        /// <summary>
        /// Инициализирует новый экземпляр страницы администратора
        /// </summary>
        /// <remarks>
        /// Устанавливает приветственное сообщение с именем текущего пользователя из сессии
        /// </remarks>
        public AdminPage()
        {
            InitializeComponent();
        }


    }
}