using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public ApiController(AppDbContext context, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost("sync")]
    public async Task<IActionResult> SyncData()
    {
        var client = _httpClientFactory.CreateClient();

        try
        {
            var response = await client.GetAsync("https://mahasiswa-api-psi.vercel.app/api/mahasiswa");

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(500, "Gagal terhubung atau mengambil data dari API Mahasiswa.");
            }

            var jsonString = await response.Content.ReadAsStringAsync();
            List<MahasiswaExternalDto> dataMahasiswaLuar = new List<MahasiswaExternalDto>();

            using (var document = JsonDocument.Parse(jsonString))
            {
                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.Array)
                {
                    dataMahasiswaLuar = JsonSerializer.Deserialize<List<MahasiswaExternalDto>>(root.GetRawText());
                }
                else if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("data", out var dataElement) && dataElement.ValueKind == JsonValueKind.Array)
                    {
                        dataMahasiswaLuar = JsonSerializer.Deserialize<List<MahasiswaExternalDto>>(dataElement.GetRawText());
                    }
                    else
                    {
                        return StatusCode(500, $"Struktur JSON tidak dikenali. Isi respons API Vercel: {jsonString}");
                    }
                }
            }

            if (dataMahasiswaLuar == null || dataMahasiswaLuar.Count == 0)
            {
                return BadRequest("Tidak ada data mahasiswa yang ditemukan di API luar.");
            }

            int dataBaru = 0;
            int dataDiupdate = 0;

            foreach (var mhs in dataMahasiswaLuar)
            {
                var existingData = await _context.KeuanganMahasiswas.FindAsync(mhs.Id);

                if (existingData == null)
                {
                    var keuanganBaru = new KeuanganMahasiswa
                    {
                        MahasiswaId = mhs.Id,
                        Nama = mhs.Nama,
                        ProgramStudi = mhs.ProgramStudi,
                        StatusAkademik = mhs.StatusAkademik,
                        NilaiUkt = 0,
                        StatusTagihan = "Belum Lunas",
                        RiwayatPembayaran = new List<string> { "Belum ada riwayat pembayaran" }
                    };

                    _context.KeuanganMahasiswas.Add(keuanganBaru);
                    dataBaru++;
                }
                else
                {
                    existingData.Nama = mhs.Nama;
                    existingData.ProgramStudi = mhs.ProgramStudi;
                    existingData.StatusAkademik = mhs.StatusAkademik;
                    dataDiupdate++;
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Sinkronisasi berhasil dilakukan!",
                total_data_api_luar = dataMahasiswaLuar.Count,
                data_baru_disimpan = dataBaru,
                data_diperbarui = dataDiupdate
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Terjadi kesalahan internal: {ex.Message}");
        }
    }

    [HttpGet("combined-users")]
    public async Task<IActionResult> GetCombinedUsers()
    {
        var dataKeuangan = await _context.KeuanganMahasiswas.ToListAsync();
        return Ok(dataKeuangan);
    }
}