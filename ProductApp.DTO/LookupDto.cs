namespace ProductApp.DTO;

/// <summary>
/// DTO genérico para llenar dropdowns (select) de llaves foráneas: Value = id, Text = texto visible.
/// </summary>
public class LookupDto
{
    public string Value { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;
}
