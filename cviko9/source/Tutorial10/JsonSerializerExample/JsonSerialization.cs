using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Tutorial10.Commons;

namespace Tutorial10.JsonSerializerExample
{
    internal class JsonSerialization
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
            
            using FileStream fs = new FileStream("customer.json", FileMode.Create);
            //nevytvari se nikdy instance
            //string json = JsonSerializer.Serialize(customer);
            JsonSerializer.Serialize(fs, customer, new JsonSerializerOptions()
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true,
                //PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNamingPolicy = JsonNamingPolicy.KebabCaseLower,
            });

            fs.Seek(0, SeekOrigin.Begin);

            //toto nesedi kvuli te naming policy co je aktualni, takze:
            Customer cust = JsonSerializer.Deserialize<Customer>(fs, new JsonSerializerOptions()
            {
                //encoder jen pro serializaci a to samy WriteIntended

                //nebo muzu pouzit toto misto PropertyNamingPolicy, ale v tomto vadi _ a -
                //muzu pouzit oboje
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.KebabCaseLower,
            });
            Console.WriteLine(cust.Name);
        }

        /* 
            Musi csedet velka a mala pismena,
            pokud "" tak string,
            pokud cislo int, long, short
            pokud .cislo tak float, double
            vlastnost orders[] napr List<> nebo Pole, vytvorit nejakou tridu
            kdyz bych tam napsal jen napr weight a spustil to tak to nespadne i kdyz to je prazdny
            a napise se tam jen Weight
            Zarovrn tam musi byt jen Vlastnosti ktere pro serializaci musi mit get a pro deserealizaci set, takze oboje
        
        */
    }

}
