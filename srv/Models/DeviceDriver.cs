using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace device_warden_srv.model;

[Table(("device_driver"))]
[PrimaryKey(nameof(IdDevice), nameof(IdDriver))]
public class DeviceDriver
{
    [Column("id_device")]
    public int IdDevice { get; set; }

    [Column("id_driver")]
    public int IdDriver { get; set; }
}