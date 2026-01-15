using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CSMS.Models;

public class MasterVendor
{
    [Key]
    public Guid VendorId { get; set; }

    public string? KodeVendor { get; set; }
    public string? NamaKontraktor { get; set; }

    public string? Alamat { get; set; }
    public string? Kota { get; set; }
    public string? Provinsi { get; set; }

    public string? NoTlp { get; set; }
    public string? AlamatEmail { get; set; }

    public DateTime? Created { get; set; }
    public string? UserId { get; set; }

    // Navigation
    public ICollection<KontrakVendor>? KontrakVendors { get; set; }
    public ICollection<Pekerja>? Pekerjas { get; set; }
}

public class MasterDepartemen
{
    [Key]
    public Guid DepartemenId { get; set; }
    public string? NamaDepartemen { get; set; }

    public ICollection<MasterJabatan>? Jabatans { get; set; }
}

public class MasterDivisi
{
    [Key]
    public Guid DivisiId { get; set; }
    public string? NamaDivisi { get; set; }

    public ICollection<PenempatanPekerja>? PenempatanPekerjas { get; set; }
}

public class MasterJabatan
{
    [Key]
    public Guid JabatanId { get; set; }

    public string? KodeJabatan { get; set; }
    public string? NamaJabatan { get; set; }

    public Guid? DepartemenId { get; set; }
    public MasterDepartemen? Departemen { get; set; }

    public ICollection<PenempatanPekerja>? PenempatanPekerjas { get; set; }
    public ICollection<MapKompetensiJabatan>? MapKompetensiJabatans { get; set; }
}

public class KontrakVendor
{
    [Key]
    public Guid KontrakId { get; set; }

    public Guid VendorId { get; set; }
    public MasterVendor? Vendor { get; set; }

    public string? NomorKontrak { get; set; }
    public string? JenisPekerjaan { get; set; }
    public string? Site { get; set; }
    public string? ProductGroup { get; set; }

    public DateTime? Mulai { get; set; }
    public DateTime? Habis { get; set; }

    public string? Status { get; set; }
    public string? File { get; set; }

    public DateTime? Created { get; set; }
}

public class Pekerja
{
    [Key]
    public Guid PekerjaId { get; set; }

    public Guid? VendorId { get; set; }
    public MasterVendor? Vendor { get; set; }

    public string? Nama { get; set; }
    public string? Nik { get; set; }
    public string? Email { get; set; }
    public string? NoTlp { get; set; }

    public string? JenisKelamin { get; set; }
    public DateTime? TanggalLahir { get; set; }

    public string? Pendidikan { get; set; }
    public string? Jurusan { get; set; }
    public string? Provinsi { get; set; }

    public DateTime? Created { get; set; }
    public DateTime? Updated { get; set; }

    // Navigation
    public ICollection<PenempatanPekerja>? PenempatanPekerjas { get; set; }
    public ICollection<AbsensiHarian>? AbsensiHarians { get; set; }
    public ICollection<RekapAbsensiBulanan>? RekapAbsensis { get; set; }
    public ICollection<SertifikatPekerja>? SertifikatPekerjas { get; set; }
    public ICollection<TrainingPekerja>? TrainingPekerjas { get; set; }
}

public class PenempatanPekerja
{
    [Key]
    public Guid PenempatanId { get; set; }

    public Guid PekerjaId { get; set; }
    public Pekerja? Pekerja { get; set; }

    public Guid JabatanId { get; set; }
    public MasterJabatan? Jabatan { get; set; }

    public Guid? DivisiId { get; set; }
    public MasterDivisi? Divisi { get; set; }

    public string? LokasiKerja { get; set; }
    public DateTime? EntryDate { get; set; }
    public string? StatusPekerja { get; set; }
}

public class AbsensiHarian
{
    [Key]
    public Guid AbsensiId { get; set; }

    public Guid PekerjaId { get; set; }
    public Pekerja? Pekerja { get; set; }

    public DateTime? JamMasuk { get; set; }
    public DateTime? JamKeluar { get; set; }

    public string? FotoMasuk { get; set; }
    public string? FotoKeluar { get; set; }

    public string? KoordinatMasuk { get; set; }
    public string? KoordinatKeluar { get; set; }

    public string? Jenis { get; set; }
}

public class RekapAbsensiBulanan
{
    [Key]
    public Guid RekapId { get; set; }

    public Guid PekerjaId { get; set; }
    public Pekerja? Pekerja { get; set; }

    public int? Bulan { get; set; }
    public int? Tahun { get; set; }

    public decimal? TotalJamKerja { get; set; }
    public decimal? TotalJamLembur { get; set; }
}

public class MasterKompetensi
{
    [Key]
    public Guid KompetensiId { get; set; }
    public string? NamaKompetensi { get; set; }

    public ICollection<StandarKompetensi>? StandarKompetensis { get; set; }
}

public class StandarKompetensi
{
    [Key]
    public Guid StandarId { get; set; }

    public Guid KompetensiId { get; set; }
    public MasterKompetensi? Kompetensi { get; set; }

    public string? Standar { get; set; }
}

public class MapKompetensiJabatan
{
    [Key]
    public Guid MapId { get; set; }

    public Guid JabatanId { get; set; }
    public MasterJabatan? Jabatan { get; set; }

    public Guid KompetensiId { get; set; }
    public MasterKompetensi? Kompetensi { get; set; }

    public Guid StandarId { get; set; }
    public StandarKompetensi? StandarKompetensi { get; set; }
}

public class SertifikatPekerja
{
    [Key]
    public Guid SertifikatId { get; set; }

    public Guid PekerjaId { get; set; }
    public Pekerja? Pekerja { get; set; }

    public string? MandatoryCertificate { get; set; }
    public string? TypeSertifikat { get; set; }
    public string? Instansi { get; set; }
    public string? TahunPerolehan { get; set; }
    public DateTime? BerlakuSampai { get; set; }
}

public class TrainingPekerja
{
    [Key]
    public Guid TrainingId { get; set; }

    public Guid PekerjaId { get; set; }
    public Pekerja? Pekerja { get; set; }

    public string? MandatoryTraining { get; set; }
    public DateTime? DueDate { get; set; }

    public string? LinkVideo { get; set; }
    public string? Keterangan { get; set; }
}
