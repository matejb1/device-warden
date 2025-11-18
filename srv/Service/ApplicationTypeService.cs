using device_warden_srv.model;
using device_warden.Interface;
using device_warden.Interface.Repository;

namespace device_warden_srv.Service;

public class ApplicationTypeService : IApplicationTypeService
{

    private readonly IApplicationTypeRepository _applicationTypeRepository;

    public ApplicationTypeService(IApplicationTypeRepository applicationTypeRepository)
    {
        _applicationTypeRepository = applicationTypeRepository;
    }

    public async Task<List<ApplicationType>> GetApplicationTypes()
    {
        return await _applicationTypeRepository.GetAllApplicationTypes();
    }
}