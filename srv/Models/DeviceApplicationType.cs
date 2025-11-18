using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.model;

[Table(("device_application_type"))]
public class DeviceApplicationType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int? Id { get; set; }

    [Column("id_device")]
    public int IdDevice { get; set; }

    [Column("id_application_type")]
    public required int IdApplicationType { get; set; }

    [Column("name")]
    public required string Name { get; set; }

    [Column("url")]
    public string? Url { get; set; }

    [Column("username")]
    public string? Username { get; set; }

    [Column("password")]
    public string? Password { get; set; }
}