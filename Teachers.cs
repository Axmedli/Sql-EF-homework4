using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

class Teachers
{
    public int TeacherId { get;set; }
    public DateTime EmploymentDate { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public decimal Premium { get; set; }
    public decimal Salary { get; set; }

    public List<Groups> Groups { get; set; } = [];


    override public string ToString()
    {
        return $"{TeacherId} {FirstName} {LastName} {EmploymentDate.ToShortDateString()} {Salary} {Premium}";
    }
}
