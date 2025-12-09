using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ЦДТ
{
    public partial class Material : Form
    {
        private List<OboMat> materials;
        public Material()
        {
            InitializeComponent();
            materials = new List<OboMat>
        {
        new OboMat { ID = 1, Название = "Краски акварельные", Производитель = "Фабрика красок", Количество = 20, В_запасе = 10, В_ремонте = 0 },
        new OboMat { ID = 2, Название = "Кисти художественные", Производитель = "Арт-Мастер", Количество = 30, В_запасе = 5, В_ремонте = 2 },
        new OboMat { ID = 3, Название = "Бумага для рисования", Производитель = "Белый лист", Количество = 50, В_запасе = 20, В_ремонте = 0 },
        new OboMat { ID = 4, Название = "Пластилин", Производитель = "Пластилин-М", Количество = 40, В_запасе = 15, В_ремонте = 0 },
        new OboMat { ID = 5, Название = "Мольберт", Производитель = "Арт-Мастер", Количество = 15, В_запасе = 5, В_ремонте = 3 },
        new OboMat { ID = 6, Название = "Принтер", Производитель = "Canon", Количество = 5, В_запасе = 2, В_ремонте = 1 },
        new OboMat { ID = 7, Название = "Проектор", Производитель = "BenQ", Количество = 6, В_запасе = 1, В_ремонте = 0 },
        new OboMat { ID = 8, Название = "Экран для проектора", Производитель = "BenQ", Количество = 6, В_запасе = 1, В_ремонте = 0 }
    };

            // Привязываем список к DataGridView
            dataGridView1.DataSource = materials;

        }
        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            // Создаем новую запись
            OboMat newmaterials = new OboMat
            {
                ID = materials.Count + 1,
                Название = "Новый материал",
                Производитель = "Новый производитель",
                Количество = 10,
                В_запасе = 0,
                В_ремонте = 0
            };

            // Добавляем запись в список
            materials.Add(newmaterials);

            // Обновляем DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = materials;
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            // Получаем выбранную строку
            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            // Получаем индекс выбранной строки
            int index = selectedRow.Index;

            // Удаляем запись из списка
            materials.RemoveAt(index);

            // Обновляем DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = materials;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Получаем введенный текст
            string filterText = textBox1.Text;

            // Фильтруем данные
            var filteredMaterials = materials.Where(p => p.Название.Contains(filterText)).ToList();

            // Обновляем DataGridView
            dataGridView1.DataSource = filteredMaterials;
        }

    }
    public class OboMat
    {
        public int ID { get; set; }
        public string Название { get; set; }
        public string Производитель { get; set; }
        public int Количество { get; set; }
        public int В_запасе { get; set; }
        public int В_ремонте { get; set; }

    }
}
