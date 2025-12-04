//XML serialization best for: Legacy Systems, config files, interoperoility
//format: XML (tags, attributes, structured text)
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

[Serializable]
public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Score { get; set; }
}

class XmlSerializationDemo
{
    static void Main()
    {
        List<Student> students = new()
        {
            new Student { Name = "Musa", Age = 20, Score = 95.5 },
            new Student { Name = "Amina", Age = 22, Score = 87.0 }
        };

        string filePath = "students.xml";

        // Serialize
        XmlSerializer serializer = new XmlSerializer(typeof(List<Student>));
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        {
            serializer.Serialize(fs, students);
        }

        Console.WriteLine("✅ XML file saved successfully!\n");

        // Deserialize
        using (FileStream fs = new FileStream(filePath, FileMode.Open))
        {
            List<Student> loaded = (List<Student>)serializer.Deserialize(fs);
            Console.WriteLine(" Loaded Students from XML:");
            foreach (var s in loaded)
                Console.WriteLine($"👤 {s.Name} - Age {s.Age}, Score {s.Score}");
        }
    }
}