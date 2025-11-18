using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace device_warden_srv.model;

[Table("device")]
public class Device
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column(name: "id")]
    public long Id { get; set; }

    [Column(name: "hostname")]
    public string Hostname { get; set; }

    [Column(name: "ip")]
    public string IP { get; set; }

    [Column(name: "is_serial")]
    public bool IsSerial { get; set; }

    [Column(name: "description")]
    public string? Description { get; set; }

    [Column(name: "specification")]
    public string? Specification { get; set; }

    [Column(name: "id_device_type")]
    public int IdDeviceType { get; set; }

    [Column(name: "id_os")]
    public int IdOs { get; set; }

}