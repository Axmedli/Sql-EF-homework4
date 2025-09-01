using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

class Departments
{
    public int DepartmentId { get; set; }
    public decimal Financing {  get; set; }
    public string Name {get; set; }
    public List<Teachers> Teachers { get; set; } = [];


    override public string ToString()   
    {
        return $"{DepartmentId} - {Name} - {Financing}";
    }
}
