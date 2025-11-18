using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace device_warden_srv.model;

[Table("device_type")]
public class DeviceType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column(name: "id")]
    public long Id { get; set; }

    [Column(name: "name")]
    public required string Name { get; set; }
}