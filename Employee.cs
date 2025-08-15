using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Practice
{
    class DataInfo: Attribute
    { }
    public class Employee
    {

        [DataInfo] public string fullname = "";
        [DataInfo] public GenderType gender = GenderType.NA;
        [DataInfo] public DateTime birthday = DateTime.Today;
        [DataInfo] public DateTime dateEmployment = DateTime.Today;
        [DataInfo] public string education = "";
        [DataInfo] public string serviceStreet = "";
        [DataInfo] public string serviceHouses = "";

        public enum GenderType
        {
            Male,
            Female,
            NA
        };

        static public Dictionary<Employee.GenderType, string> GenderProxyNames = new Dictionary<Employee.GenderType, string>
        {
            {GenderType.Male, "Мужской"},
            {GenderType.Female, "Женский" },
            {GenderType.NA, "Не установлен" }
        };

        static Encoding DetectEncoding(string filePath)
        {
            using (var reader = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                byte[] bom = new byte[4];
                reader.Read(bom, 0, 4);

                // UTF-8 with BOM: EF BB BF
                if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
                    return Encoding.UTF8;

                // UTF-16 LE BOM: FF FE
                if (bom[0] == 0xFF && bom[1] == 0xFE)
                    return Encoding.Unicode;

                // UTF-16 BE BOM: FE FF
                if (bom[0] == 0xFE && bom[1] == 0xFF)
                    return Encoding.BigEndianUnicode;

                // UTF-32 BOM: 00 00 FE FF or FF FE 00 00
                if (bom[0] == 0x00 && bom[1] == 0x00 && bom[2] == 0xFE && bom[3] == 0xFF)
                    return Encoding.UTF32;

                if (bom[0] == 0xFF && bom[1] == 0xFE && bom[2] == 0x00 && bom[3] == 0x00)
                    return Encoding.GetEncoding("utf-32");


                return Encoding.GetEncoding(1251);
            }
        }
        static public List<Employee> LoadFromFile(string path = "data.csv")
        {
            var list = new List<Employee>();

            if (!File.Exists(path)) return list;

            StreamReader sr = new StreamReader(path, DetectEncoding(path));

            var type = typeof(Employee);
            List<System.Reflection.FieldInfo> fields = new List<System.Reflection.FieldInfo>();

            
            { // Associate colums from file with fields in programm.
                var SRCF = type.GetFields().Where(field => field.GetCustomAttributes(false).Contains(new DataInfo())).ToList();
                var orderColumns = sr.ReadLine().Split(";"); // title

                if (orderColumns.Count() < SRCF.Count())
                {
                    sr.Close();
                    return list;
                }

                foreach( string field in orderColumns )
                {
                    var r = SRCF.Find(f => f.Name == field);
                    if (r == null)
                    {
                        MessageBox.Show("Столбцы в файле не совпадают с фактическими внутренними.");
                        sr.Close();
                        return list;
                    }
                    fields.Add(r);
                }
           }

            string str = "";
            while ((str = sr.ReadLine()) != null && str.Length > fields.Count())
            {
                var spr = new Regex(@"(?<=^|;)(?:""|)(?:\\.|[^;""\\])*(?:""|)").Matches(str);
                Employee emp = new Employee();

                for (int i = 0; i < fields.Count(); ++i)
                {
                    var field = fields[i];
                    var value = Regex.Replace(Regex.Replace(spr[i].ToString(), @"^(?:""|)(.*?)(?:""|)$", "$1").ToString(), @"\\(""|;)", "$1");
                    if (field.GetValue(emp) is GenderType) // gender
                        fields[i].SetValue(emp, Enum.Parse<GenderType>(value));
                    else if(field.GetValue(emp) is DateTime) // date
                        fields[i].SetValue(emp, DateTime.Parse(value));
                    else // default
                        fields[i].SetValue(emp, value);
                }
                list.Add(emp);
            }

            sr.Close();
            return list;
        }

        static public void SaveFile(List<Employee> list, string path = "data.csv")
        {
            var type = typeof(Employee);
            var file = new StreamWriter(path, false, new UTF8Encoding(true));

            var fields = type.GetFields().Where(field => field.GetCustomAttributes(false).Contains(new DataInfo())).ToList();
            for (int i = 0; i < fields.Count(); ++i)
            {
                file.Write(fields[i].Name + (i == fields.Count() - 1 ? '\n' : ';'));
            }

            for (var j = 0; j <  list.Count(); ++j )
            {
                for (int i = 0; i < fields.Count(); ++i)
                {
                    var fieldValue = fields[i].GetValue(list[j]);
                    if (fieldValue is DateTime dateValue)
                    {
                        file.Write($"\"{dateValue.ToString("yyyy-MM-dd")}\"");
                    }
                    else 
                    {
                        file.Write($"\"{
                            new Regex("(?<!\\\\);").Replace(
                                new Regex("(?<!\\\\)\"").Replace(
                                    fieldValue.ToString(), "\\\""),
                                "\\;")
                            }\"");
                    }
                    if (i == fields.Count() - 1)
                    {
                        if (j != list.Count - 1) file.Write('\n');
                    } else file.Write(';');
                }
            }

            file.Close();
        }
    }
}
