using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ЦДТ
{
    public partial class Roditeli : Form
    {
        private List<Parent> parent;

        public Roditeli()
        {
            InitializeComponent();

            // Создаем список объектов
            parent = new List<Parent>
        {
            new Parent { ID = 1, ФИО = "Архипов Сергей Викторович", Телефон = "89875621437", ID_ребенка = "1" },
            new Parent { ID = 2, ФИО = "Бондарева Наталья Ивановна", Телефон = "89105647887", ID_ребенка = "2"},
            new Parent { ID = 3, ФИО = "Власова Ирина Сергеевна", Телефон = "89876231542", ID_ребенка = "3" }
        };

            // Привязываем список к DataGridView
            dataGridView.DataSource = parent;
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Создаем новую запись
            Parent newParent = new Parent
            {
                ID = +1,
                ФИО = "НоваяРодитель",
                Телефон = "НовоеИмя",
                ID_ребенка = "ID_ребенка",
            };

            // Добавляем запись в список
            parent.Add(newParent);

            // Обновляем DataGridView
            dataGridView.DataSource = null;
            dataGridView.DataSource = parent;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // Получаем выбранную строку
            DataGridViewRow selectedRow = dataGridView.SelectedRows[0];

            // Получаем индекс выбранной строки
            int index = selectedRow.Index;

            // Удаляем запись из списка
            parent.RemoveAt(index);

            // Обновляем DataGridView
            dataGridView.DataSource = null;
            dataGridView.DataSource = parent;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Получаем введенный текст
            string filterText = textBox1.Text;

            // Фильтруем данные
            var filteredPeople = parent.Where(p => p.ID_ребенка.Contains(filterText)).ToList();

            // Обновляем DataGridView
            dataGridView.DataSource = filteredPeople;
        }

        
    }

    public class Parent
    {
        public int ID { get; set; }
        public string ФИО { get; set; }
        public string Телефон { get; set; }
        public string ID_ребенка { get; set; }
    }
}
