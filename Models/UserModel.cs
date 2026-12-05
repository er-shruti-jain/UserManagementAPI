using System.ComponentModel.DataAnnotations;

public class User
{
    public string Name { get; set; } = String.Empty;
    public string Gender { get; set; } = "Male";
  
  [Required]
     public string Email { get; set; }
    public int Age { get; set; }



}
