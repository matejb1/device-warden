using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.model;

[Table(("device_remote_protocol"))]
public class DeviceRemoteProtocol
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int? Id { get; set; }

    [Column("id_device")]
    public int IdDevice { get; set; }

    [Column("id_remote_protocol")]
    public int IdRemoteProtocol { get; set; }

    [Column("username")]
    public string? Username { get; set; }

    [Column("password")]
    public string? Password { get; set; }
}