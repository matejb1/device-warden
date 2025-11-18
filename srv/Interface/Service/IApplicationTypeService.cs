using device_warden_srv.model;

namespace device_warden.Interface;

public interface IApplicationTypeService
{
    public Task<List<ApplicationType>> GetApplicationTypes();
}