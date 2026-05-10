using CsvHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace csv读写导入
{
    public partial class Form1 : Form
    {
       List<Teacher> Class;
        public Form1()
        {
            InitializeComponent();
            Class = new List<Teacher>();
            Class.Add(new Teacher()
            {
                ClassName = "1班",
                Age = 22,
                Name = "李四",
                Subject="英语"
            });
            Class.Add(new Teacher()
            {
                ClassName = "2班",
                Age = 23,
                Name = "李三",
                Subject = "语文"
            });
            Class.Add(new Teacher()
            {
                ClassName = "3班",
                Age = 24,
                Name = "李二",
                Subject = "数学"
            });
            Class.Add(new Teacher()
            {
                ClassName = "4班",
                Age = 26,
                Name = "李1",
                Subject = "化学"
            });




        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog()
            {
                Filter = "CSV.文件|*.csv",
                FileName="csv1.csv"

            };
           
            if(saveFileDialog.ShowDialog()==DialogResult.OK )
            {
                // 指定 UTF-8 编码，并写入 BOM（字节顺序标记）
                var encoding = new UTF8Encoding(true); // true 表示提供 BOM
                using (var writer = new StreamWriter(saveFileDialog.FileName, false, encoding))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(Class);//同步写入
                }
                MessageBox.Show("Csv文件导出");
            }
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
             using (var reader = new StreamReader("csv1.csv"))//找的是此项目文件夹的csv文件
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                
                var records = csv.GetRecords<Teacher>().ToList();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource= records;
            }

        }
    }
}
