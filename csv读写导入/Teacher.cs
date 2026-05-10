using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csv读写导入
{
    public class Teacher
    {
        [Name("班号")]
        public string ClassName {  get; set; }
        [Name("姓名")]
        public string Name {  get; set; }
        [Name("年龄")]
        public int Age {  get; set; }
        [Name("课程")]
        public string Subject {  get; set; }
    }
}
