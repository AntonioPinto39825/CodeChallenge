namespace MedicationCodeChallenge.Models
{
    public class Medication
    {   
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime CreatedAt {  get; set; }
    }
}
