using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CSMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MasterDepartemens",
                columns: table => new
                {
                    DepartemenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NamaDepartemen = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDepartemens", x => x.DepartemenId);
                });

            migrationBuilder.CreateTable(
                name: "MasterDivisis",
                columns: table => new
                {
                    DivisiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NamaDivisi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDivisis", x => x.DivisiId);
                });

            migrationBuilder.CreateTable(
                name: "MasterKompetensis",
                columns: table => new
                {
                    KompetensiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NamaKompetensi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterKompetensis", x => x.KompetensiId);
                });

            migrationBuilder.CreateTable(
                name: "MasterVendors",
                columns: table => new
                {
                    VendorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KodeVendor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NamaKontraktor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Alamat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Provinsi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoTlp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlamatEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterVendors", x => x.VendorId);
                });

            migrationBuilder.CreateTable(
                name: "MasterJabatans",
                columns: table => new
                {
                    JabatanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KodeJabatan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NamaJabatan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartemenId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterJabatans", x => x.JabatanId);
                    table.ForeignKey(
                        name: "FK_MasterJabatans_MasterDepartemens_DepartemenId",
                        column: x => x.DepartemenId,
                        principalTable: "MasterDepartemens",
                        principalColumn: "DepartemenId");
                });

            migrationBuilder.CreateTable(
                name: "StandarKompetensis",
                columns: table => new
                {
                    StandarId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KompetensiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Standar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StandarKompetensis", x => x.StandarId);
                    table.ForeignKey(
                        name: "FK_StandarKompetensis_MasterKompetensis_KompetensiId",
                        column: x => x.KompetensiId,
                        principalTable: "MasterKompetensis",
                        principalColumn: "KompetensiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KontrakVendors",
                columns: table => new
                {
                    KontrakId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VendorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomorKontrak = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JenisPekerjaan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Site = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mulai = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Habis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KontrakVendors", x => x.KontrakId);
                    table.ForeignKey(
                        name: "FK_KontrakVendors_MasterVendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "MasterVendors",
                        principalColumn: "VendorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pekerjas",
                columns: table => new
                {
                    PekerjaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VendorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Nama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoTlp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JenisKelamin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TanggalLahir = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Pendidikan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Jurusan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Provinsi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pekerjas", x => x.PekerjaId);
                    table.ForeignKey(
                        name: "FK_Pekerjas_MasterVendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "MasterVendors",
                        principalColumn: "VendorId");
                });

            migrationBuilder.CreateTable(
                name: "MapKompetensiJabatans",
                columns: table => new
                {
                    MapId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JabatanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KompetensiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StandarId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StandarKompetensiStandarId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapKompetensiJabatans", x => x.MapId);
                    table.ForeignKey(
                        name: "FK_MapKompetensiJabatans_MasterJabatans_JabatanId",
                        column: x => x.JabatanId,
                        principalTable: "MasterJabatans",
                        principalColumn: "JabatanId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MapKompetensiJabatans_MasterKompetensis_KompetensiId",
                        column: x => x.KompetensiId,
                        principalTable: "MasterKompetensis",
                        principalColumn: "KompetensiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MapKompetensiJabatans_StandarKompetensis_StandarKompetensiStandarId",
                        column: x => x.StandarKompetensiStandarId,
                        principalTable: "StandarKompetensis",
                        principalColumn: "StandarId");
                });

            migrationBuilder.CreateTable(
                name: "AbsensiHarians",
                columns: table => new
                {
                    AbsensiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PekerjaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JamMasuk = table.Column<DateTime>(type: "datetime2", nullable: true),
                    JamKeluar = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FotoMasuk = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FotoKeluar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KoordinatMasuk = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KoordinatKeluar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Jenis = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbsensiHarians", x => x.AbsensiId);
                    table.ForeignKey(
                        name: "FK_AbsensiHarians_Pekerjas_PekerjaId",
                        column: x => x.PekerjaId,
                        principalTable: "Pekerjas",
                        principalColumn: "PekerjaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PenempatanPekerjas",
                columns: table => new
                {
                    PenempatanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PekerjaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JabatanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DivisiId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LokasiKerja = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusPekerja = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PenempatanPekerjas", x => x.PenempatanId);
                    table.ForeignKey(
                        name: "FK_PenempatanPekerjas_MasterDivisis_DivisiId",
                        column: x => x.DivisiId,
                        principalTable: "MasterDivisis",
                        principalColumn: "DivisiId");
                    table.ForeignKey(
                        name: "FK_PenempatanPekerjas_MasterJabatans_JabatanId",
                        column: x => x.JabatanId,
                        principalTable: "MasterJabatans",
                        principalColumn: "JabatanId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PenempatanPekerjas_Pekerjas_PekerjaId",
                        column: x => x.PekerjaId,
                        principalTable: "Pekerjas",
                        principalColumn: "PekerjaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RekapAbsensiBulanans",
                columns: table => new
                {
                    RekapId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PekerjaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Bulan = table.Column<int>(type: "int", nullable: true),
                    Tahun = table.Column<int>(type: "int", nullable: true),
                    TotalJamKerja = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalJamLembur = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RekapAbsensiBulanans", x => x.RekapId);
                    table.ForeignKey(
                        name: "FK_RekapAbsensiBulanans_Pekerjas_PekerjaId",
                        column: x => x.PekerjaId,
                        principalTable: "Pekerjas",
                        principalColumn: "PekerjaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SertifikatPekerjas",
                columns: table => new
                {
                    SertifikatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PekerjaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MandatoryCertificate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeSertifikat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Instansi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TahunPerolehan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BerlakuSampai = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SertifikatPekerjas", x => x.SertifikatId);
                    table.ForeignKey(
                        name: "FK_SertifikatPekerjas_Pekerjas_PekerjaId",
                        column: x => x.PekerjaId,
                        principalTable: "Pekerjas",
                        principalColumn: "PekerjaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainingPekerjas",
                columns: table => new
                {
                    TrainingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PekerjaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MandatoryTraining = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LinkVideo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Keterangan = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingPekerjas", x => x.TrainingId);
                    table.ForeignKey(
                        name: "FK_TrainingPekerjas_Pekerjas_PekerjaId",
                        column: x => x.PekerjaId,
                        principalTable: "Pekerjas",
                        principalColumn: "PekerjaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AbsensiHarians_PekerjaId",
                table: "AbsensiHarians",
                column: "PekerjaId");

            migrationBuilder.CreateIndex(
                name: "IX_KontrakVendors_VendorId",
                table: "KontrakVendors",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_MapKompetensiJabatans_JabatanId",
                table: "MapKompetensiJabatans",
                column: "JabatanId");

            migrationBuilder.CreateIndex(
                name: "IX_MapKompetensiJabatans_KompetensiId",
                table: "MapKompetensiJabatans",
                column: "KompetensiId");

            migrationBuilder.CreateIndex(
                name: "IX_MapKompetensiJabatans_StandarKompetensiStandarId",
                table: "MapKompetensiJabatans",
                column: "StandarKompetensiStandarId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterJabatans_DepartemenId",
                table: "MasterJabatans",
                column: "DepartemenId");

            migrationBuilder.CreateIndex(
                name: "IX_Pekerjas_VendorId",
                table: "Pekerjas",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_PenempatanPekerjas_DivisiId",
                table: "PenempatanPekerjas",
                column: "DivisiId");

            migrationBuilder.CreateIndex(
                name: "IX_PenempatanPekerjas_JabatanId",
                table: "PenempatanPekerjas",
                column: "JabatanId");

            migrationBuilder.CreateIndex(
                name: "IX_PenempatanPekerjas_PekerjaId",
                table: "PenempatanPekerjas",
                column: "PekerjaId");

            migrationBuilder.CreateIndex(
                name: "IX_RekapAbsensiBulanans_PekerjaId",
                table: "RekapAbsensiBulanans",
                column: "PekerjaId");

            migrationBuilder.CreateIndex(
                name: "IX_SertifikatPekerjas_PekerjaId",
                table: "SertifikatPekerjas",
                column: "PekerjaId");

            migrationBuilder.CreateIndex(
                name: "IX_StandarKompetensis_KompetensiId",
                table: "StandarKompetensis",
                column: "KompetensiId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPekerjas_PekerjaId",
                table: "TrainingPekerjas",
                column: "PekerjaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AbsensiHarians");

            migrationBuilder.DropTable(
                name: "KontrakVendors");

            migrationBuilder.DropTable(
                name: "MapKompetensiJabatans");

            migrationBuilder.DropTable(
                name: "PenempatanPekerjas");

            migrationBuilder.DropTable(
                name: "RekapAbsensiBulanans");

            migrationBuilder.DropTable(
                name: "SertifikatPekerjas");

            migrationBuilder.DropTable(
                name: "TrainingPekerjas");

            migrationBuilder.DropTable(
                name: "StandarKompetensis");

            migrationBuilder.DropTable(
                name: "MasterDivisis");

            migrationBuilder.DropTable(
                name: "MasterJabatans");

            migrationBuilder.DropTable(
                name: "Pekerjas");

            migrationBuilder.DropTable(
                name: "MasterKompetensis");

            migrationBuilder.DropTable(
                name: "MasterDepartemens");

            migrationBuilder.DropTable(
                name: "MasterVendors");
        }
    }
}
