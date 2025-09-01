using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

class Groups
{
    public int GroupId { get; set; }
    public string Name { get; set; }
    public int Rating { get; set; }
    public int Year { get; set; }
    public List<Students> Students { get; set; } = [];
    public List<Teachers> Teachers { get; set; } = [];

    override public string ToString()
    {
        return $"{GroupId} - {Name} - {Rating} - {Year}";
    }
}
