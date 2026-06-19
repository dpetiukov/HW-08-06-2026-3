public class Employee
{
    private string _surnameNamePatronymic;
    private string _birthday;
    private int _phoneNumber;
    private string _email;
    private string _occupation;
    private string _jobDescription;

    public string SurnameNamePatronymic
    {
        get { return _surnameNamePatronymic; }
        set { _surnameNamePatronymic = value; }
    }

    public string Birthday
    {
        get { return _birthday; }
        set { _birthday = value; }
    }

    public int PhoneNumber
    {
        get { return _phoneNumber; }
        set { _phoneNumber = value; }
    }

    public string Email
    {
        get { return _email; }
        set { _email = value; }
    }

    public string Occupation
    {
        get { return _occupation; }
        set { _occupation = value; }
    }

    public string JobDescription
    {
        get { return _jobDescription; }
        set { _jobDescription = value; }
    }

    public Employee(string surnameAndPatronymic, string birthday, int phoneNumber,
        string email, string occupation, string jobDescription)
    {
        SurnameNamePatronymic = surnameAndPatronymic;
        Birthday = birthday;
        PhoneNumber = phoneNumber;
        Email = email;
        Occupation = occupation;
        JobDescription = jobDescription;
    }
    class Program
    {
        static void Main()
        {

        }
    }


}
