using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace lb11_luz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // принимает строку 'name' и выводит результат в список
        void SayHelloTo(string name)
        {
            // строка приветствия
            string result = "Hello, " + name + "!";

            // добавление этой строки в ListBox
            lstGreetings.Items.Add(result);
        }

        private void btnSayHello_Click(object sender, EventArgs e)
        {
            // 1. берем текст, введенный в TextBox
            string inputName = txtName.Text;

            // 2. проверка, не пустое ли поле 
            if (!string.IsNullOrWhiteSpace(inputName))
            {
                // 3. вызов метода и передача ему введенного имени
                SayHelloTo(inputName);

                // 4. очистка поля ввода для следующего имени
                txtName.Clear();

                // ставим курсор обратно в текстовое поле
                txtName.Focus();
            }
            else
            {
                MessageBox.Show("Пожалуйста, сначала введите имя!");
            }
        }
    }
}
