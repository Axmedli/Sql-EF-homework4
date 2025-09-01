using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

class Students
{
    public int StudentId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    override public string ToString()
    {
        return $"{StudentId} - {FirstName} {LastName}";
    }
}
