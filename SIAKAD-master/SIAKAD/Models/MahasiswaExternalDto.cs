using System.Text.Json.Serialization;

public class MahasiswaExternalDto
{
    [JsonPropertyName("_id")]
    public string Id { get; set; }

    [JsonPropertyName("nama")]
    public string Nama { get; set; }

    [JsonPropertyName("programStudi")]
    public string ProgramStudi { get; set; }

    [JsonPropertyName("statusAkademik")]
    public string StatusAkademik { get; set; }

    [JsonPropertyName("mataKuliah")]
    public List<string> MataKuliah { get; set; }
}