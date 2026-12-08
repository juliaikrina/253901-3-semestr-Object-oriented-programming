using SportWinFormsApp1.modles.Atributies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace SportWinFormsApp1.Extrension
{
    public static class DataGridViewExtrension
    {
        public static void ConfigureGrid<T>(this DataGridView grid)
        {
            grid.AutoGenerateColumns = false; // Запрещаем автосоздание столбцов из DataSource
            grid.Columns.Clear();             // Удаляем столбцы, созданные в конструкторе формы
            // Получаем информацию о типе T
            Type type = typeof(T);

            // Получаем все свойства типа
            PropertyInfo[] properties = type.GetProperties();

            // Перебираем свойства
            foreach (PropertyInfo property in properties)
            {
                // Получаем атрибуты свойства
                ColumnTitleAttribute? title =
                    property.GetCustomAttribute<ColumnTitleAttribute>();

                ColumnWidthAttribute? width =
                    property.GetCustomAttribute<ColumnWidthAttribute>();

                ColumnVisibleAttribute? visible =
                    property.GetCustomAttribute<ColumnVisibleAttribute>();

                // Создаём столбец
                DataGridViewTextBoxColumn column =
                    new DataGridViewTextBoxColumn();

                // Связываем столбец со свойством модели
                column.DataPropertyName = property.Name;

                // Если задан заголовок, используем его
                // Если атрибута нет, используем имя свойства
                column.HeaderText = title?.Value ?? property.Name;

                // Если задана ширина, устанавливаем её
                if (width != null)
                {
                    column.Width = width.Value;
                }

                // Если задана видимость, устанавливаем её
                // По умолчанию столбец отображается
                column.Visible = visible?.Value ?? false;

                // Добавляем столбец в таблицу
                grid.Columns.Add(column);
            }
        }

    }
}
