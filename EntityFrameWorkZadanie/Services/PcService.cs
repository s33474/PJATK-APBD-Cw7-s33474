using EntityFrameWorkZadanie.DAL;
using EntityFrameWorkZadanie.DTO;
using EntityFrameWorkZadanie.Entities;
using EntityFrameWorkZadanie.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameWorkZadanie.Services;

public class PcService(DataBase ctx) : IPcService {

    public async Task<IEnumerable<PCDto>> getAllPcs(CancellationToken cancellationToken) {
        
        return await ctx.PCs.Select(p => new PCDto() {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            Warranty = p.Warranty,
            CreatedAt = p.CreatedAt,
            Stock = p.Stock,
        }).ToListAsync(cancellationToken);
        
    }

    public async Task<PCIdDTO> getPcId(int id, CancellationToken cancellationToken)
    {
        return await ctx.PCs
            .Where(p => p.Id == id)
            .Select(p => new PCIdDTO
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,

                Components = p.PCComponents.Select(pc => new PCComponentDto
                {
                    Amount = pc.Amount,

                    ComponentDetail = new ComponentDetailDTO
                    {
                        code = pc.Components.Code,
                        name = pc.Components.Name,
                        description = pc.Components.Description,

                        manufacturer = new ComponentDetailManufacturerDTO
                        {
                            Id = pc.Components.ComponentManuFacturers.Id, //
                            abbreviation = pc.Components.ComponentManuFacturers.Abbreviation,
                            fullName = pc.Components.ComponentManuFacturers.FullName,
                            foundationDate = pc.Components.ComponentManuFacturers.date //
                        },
                        type = new componentTypeDTO
                        {
                            abbreviation = pc.Components.ComponentTypes.Abbreviation,
                            id = pc.Components.ComponentTypes.Id,
                            name = pc.Components.ComponentTypes.Name
                        }
                    }
                })
            }).FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException($"PC with id: {id} not found");
    }

    public async Task<PCResponseDTO> AddPcToDataBase(CreatePCDTO dto, CancellationToken cancellationToken) {
        var Pc = new PCs() {
            Name = dto.name,
            Weight = dto.weight,
            Warranty = dto.warranty,
            CreatedAt = dto.createdAt,
            Stock = dto.stock
        };
        
        ctx.PCs.Add(Pc);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PCResponseDTO(Pc.Id, Pc.Name, Pc.Weight, Pc.Warranty, Pc.CreatedAt, Pc.Stock);
    }

    public async Task modifyPC(int id, CreatePCDTO dto, CancellationToken cancellationToken) {
        
        int affectedRows = await ctx.PCs.Where(p => p.Id == id).ExecuteUpdateAsync(setters => setters
            .SetProperty(p => p.Name, dto.name)
            .SetProperty(p => p.Weight, dto.weight)
            .SetProperty(p => p.Warranty, dto.warranty)
            .SetProperty(p => p.CreatedAt, dto.createdAt)
            .SetProperty(p => p.Stock, dto.stock)
        );

        if (affectedRows == 0){ 
            throw new NotFoundException($"PC with id: {id} not found");
        }
    }

    public async Task deletePc(int id, CancellationToken cancellationToken) {
        
        
        int affectedRows = await ctx.PCs.Where(p => p.Id == id).ExecuteDeleteAsync(cancellationToken);

        if (affectedRows == 0) {
            throw new NotFoundException($"PC with id: {id} not found");
        }
        
    }
}