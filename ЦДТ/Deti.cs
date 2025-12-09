using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ЦДТ
{
    public partial class Deti : Form
    {
        private List<Rebenok> people;

        public Deti()
        {
            InitializeComponent();

            // Создаем список объектов
            people = new List<Rebenok>
        {
            new Rebenok { ID = 1, Фамилия = "Архипова", Имя = "Татьяна", Отчество = "Сергеевна", Возраст = 13, Группа = 5 },
            new Rebenok { ID = 2, Фамилия = "Бондарев", Имя = "Артем", Отчество = "Владимирович", Возраст = 10, Группа = 9 },
            new Rebenok { ID = 3, Фамилия = "Власов", Имя = "Семен", Отчество = "Семенович", Возраст = 7, Группа = 11 }
        };

            // Привязываем список к DataGridView
            dataGridView1.DataSource = people;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Получаем введенный текст
            string filterText = textBox1.Text;

            // Фильтруем данные
            var filteredPeople = people.Where(p => p.Фамилия.Contains(filterText)).ToList();

            // Обновляем DataGridView
            dataGridView1.DataSource = filteredPeople;
        }

        private void buttonSortByLastName_Click(object sender, EventArgs e)
        {
            // Сортируем данные по фамилии
            var sortedPeople = people.OrderBy(p => p.Фамилия).ToList();

            // Обновляем DataGridView
            dataGridView1.DataSource = sortedPeople;
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Создаем новую запись
            Rebenok newPerson = new Rebenok
            {
                ID = people.Count + 1,
                Фамилия = "НоваяФамилия",
                Имя = "НовоеИмя",
                Отчество = "НовоеОтчество",
                Возраст = 20,
                Группа = 12
            };

            // Добавляем запись в список
            people.Add(newPerson);

            // Обновляем DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = people;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // Получаем выбранную строку
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // Получаем индекс выбранной строки
            int index = selectedRow.Index;

            // Удаляем запись из списка
            people.RemoveAt(index);

            // Обновляем DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = people;
        }
    }

    public class Rebenok
    {
        public int ID { get; set; }
        public string Фамилия { get; set; }
        public string Имя { get; set; }
        public string Отчество { get; set; }
        public int Возраст { get; set; }
        public int Группа { get; set; }
    }
}
