using EntityFrameWorkZadanie.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EntityFrameWorkZadanie.Services;

public interface IPcService {
    
    public Task<IEnumerable<PCDto>> getAllPcs(CancellationToken cancellationToken);
    public Task<PCIdDTO> getPcId(int id, CancellationToken cancellationToken);
    
    public Task<PCResponseDTO> AddPcToDataBase(CreatePCDTO dto, CancellationToken cancellationToken);
    public Task modifyPC(int id, CreatePCDTO dto, CancellationToken cancellationToken);
    public Task deletePc(int id, CancellationToken cancellationToken);
    
}