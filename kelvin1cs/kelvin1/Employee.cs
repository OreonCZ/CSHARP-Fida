
using System.Numerics;
using System;
using System.Security.Cryptography.X509Certificates;

public struct phoneNumberData
{
    public string CountryCode;
    public long Number;
}

public class Employee
{
    private string _name;
    public string Name { 
        get { return _name; } 
        set { _name = value; } 
    }

    private int? _age;
    public int? Age
    {
        get { return _age; }
        set { _age = value; }
    }

    private phoneNumberData? _phoneNumber;
    public phoneNumberData? PhoneNumber
    {
        get { return _phoneNumber; }
        set { _phoneNumber = value; }
    }

    private int _income;
    public int Income
    {
        get { return _income; }
        set { _income = value; }
    }

    private bool? _isActive;
    public bool? IsActive
    {
        get { return _isActive; }
        set { _isActive = value; }
    }


    public static Employee[] ParseEmployee(string csv)
    {
        string[] temp = csv.Replace("\r", "").Split('\n');

        List<Employee> employees = new List<Employee>();

        // .Skip(1) nebude pocitat prvni radek, zahodi to
        foreach(string emp in temp.Skip(1)){
            if(string.IsNullOrEmpty(emp)) continue;

            string[] col = emp.Split(';');
            
            Employee newEmployee = new Employee();
            newEmployee.Name = col[0];

            if(int.TryParse(col[1], out int tempAge)){
                newEmployee.Age = tempAge;
            }

            newEmployee.PhoneNumber = ParsePhoneNumber(col[2]);

            if(int.TryParse(col[3], out int tempIncome)){
                newEmployee.Income = tempIncome;
            }

            if(col[4] == "ano") newEmployee.IsActive = true;
            else newEmployee.IsActive = false;

            employees.Add(newEmployee);
        }
        
        return employees.ToArray();
    }

    // musim napsat otaznik ze muze byt null, u pole jsem nemusel
    public static phoneNumberData? ParsePhoneNumber(string phoneText)
    {
        if(string.IsNullOrEmpty(phoneText)) return null;
        
        string prefixString;
        string numberString;

        foreach(char c in phoneText){
            if(!char.IsDigit(c) && c != '+') return null;
        }


        if (phoneText.StartsWith('+')){
            // od prvniho do ctvrtyho
            prefixString = phoneText.Substring(0, 4);

            // od ctvrtyho do posledniho
            numberString = phoneText.Substring(4);
        }
        else
        {
            prefixString = "+420";
            numberString = phoneText;
        }

        if(long.TryParse(numberString, out long number))
        {
            phoneNumberData phoneNumber;

            /* taky funguje
            
            phoneNumberData newPhone = new phoneNumberData {
                CountryCode = prefixString,
                Number = number
            };
            */
            
            phoneNumber.CountryCode = prefixString;
            phoneNumber.Number = number;

            return phoneNumber;
        }

        return null;
    }

    public static double? AvgEmployeeAge(Employee[] employees, out int ignored)
    {
        ignored = 0;
        double? ageCount = 0;

        foreach(Employee emp in employees){
            if (!emp.Age.HasValue){
                ignored++;
                continue;
            }
            ageCount += emp.Age;
        }
        int validEmp = employees.Length - ignored;

        if(validEmp == 0) return null;

        return ageCount / validEmp;
    }



    public override string ToString()
    {

        string phoneFull = "";
        if (PhoneNumber.HasValue){
            phoneFull = $"{PhoneNumber.Value.CountryCode}{PhoneNumber.Value.Number}";
        }
        string str = $"{Name} | {phoneFull}";
        return str;
    }
}