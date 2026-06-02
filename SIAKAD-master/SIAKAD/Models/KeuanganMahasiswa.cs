using System.ComponentModel.DataAnnotations;

public class KeuanganMahasiswa
{
    [Key]
    public string MahasiswaId { get; set; } 
    public string Nama { get; set; }
    public string ProgramStudi { get; set; }
    public string StatusAkademik { get; set; }
    public decimal NilaiUkt { get; set; } = 0;
    public string StatusTagihan { get; set; } = "Belum Lunas";
    public List<string> RiwayatPembayaran { get; set; } = new List<string>();
}