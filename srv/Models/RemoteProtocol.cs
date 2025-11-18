using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace device_warden_srv.model;

[Table("remote_protocol")]
public class RemoteProtocol
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column(name: "id")]
    public long Id { get; set; }

    [Column(name: "name")]
    public required string Name { get; set; }

    [Column(name: "port")]
    public int Port { get; set; }
}