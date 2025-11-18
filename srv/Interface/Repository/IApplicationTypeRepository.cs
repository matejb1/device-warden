using device_warden_srv.model;

namespace device_warden.Interface.Repository;

public interface IApplicationTypeRepository
{
    public Task<List<ApplicationType>> GetAllApplicationTypes();
}