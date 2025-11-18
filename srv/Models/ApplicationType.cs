using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace device_warden_srv.model;

[Table("application_type")]
public class ApplicationType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column(name: "id")]
    public int Id { get; set; }

    [Column(name: "name")]
    public required string Name { get; set; }

}