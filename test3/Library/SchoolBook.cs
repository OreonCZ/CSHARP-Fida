
using System.Text;
using Library;

public class SchoolBook : Item 
{
    public string Subject { get; set; }
    public int Grade { get; set; }
    public DateTime PublishDate { get; set; }


    public SchoolBook(string name, string boxCode, string subject, int grade, 
    DateTime publishDate) 
    : base(name, boxCode)
    {
        Subject = subject;
        Grade = grade;
        PublishDate = publishDate;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Name:" + Name);
        sb.Append("\nSubject:" + Subject);
        sb.Append("\nGrade:" + Grade);
        sb.Append("\nPublishDate:" + PublishDate);
        sb.Append("\nBoxCode:" + BoxCode);
        return sb.ToString();
    }
}