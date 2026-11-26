using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using Tutorial10.Commons;

namespace Tutorial10.XmlSerializerExample
{
    internal class XmlSerialization
    {

        public static void Run()
        {
            Customer customer = new Customer()
            {
                Name = "Jan",
                Age = 30,
                Email = "jan@vsb.cz",
                Weight = 75.4,
                IsAlive = true,
                Orders = new Order[] {
                    new Order() {
                        Price = 400,
                        Name = "Dort"
                    },
                    new Order() {
                        Price = 20.5,
                        Name = "Koláč"
                    }
                }
            };
            using FileStream fs = new FileStream("customer.xml", FileMode.Create);
            //using MemoryStream fs = new MemoryStream(); 
            //pracujeme s RAM (MemoryStream) kdyz chceme aby se to nepsalo na disk
            XmlSerializer serializer = new XmlSerializer(typeof(Customer));
            serializer.Serialize(fs, customer);

            // posunout na zacatek abych s tim mohl pracovat
            fs.Seek(0, SeekOrigin.Begin);
            //using StreamReader sr = new StreamReader(fs);
            //string xml = sr.ReadToEnd();

            Customer customer2 = (Customer)serializer.Deserialize(fs);
            
            Console.WriteLine(customer2.Name);
            Console.WriteLine(customer2.IsAlive);
            
            // NAUCIT SE TO
        }

    }
}
