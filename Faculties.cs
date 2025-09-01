using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

class Faculties
{
    public int FacultyId { get; set; }
    public string Name { get; set; }
    public List<Students> Students { get; set; } = [];


    override public string ToString()
    {
        return $"{FacultyId} - {Name}";
    }
}
