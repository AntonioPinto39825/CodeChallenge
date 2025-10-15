namespace MedicationsAPI.DTOs
{
    /// <summary>
    /// DTO para criar um medicamento
    /// </summary>
    public class CreateMedicationDto
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO de resposta
    /// </summary>
    public class MedicationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}