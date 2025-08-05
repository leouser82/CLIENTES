using ClientesAPI.Models;

namespace ClientesAPI.Business
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteDto>> GetAllClientesAsync();
        Task<ClienteDto?> GetClienteByIdAsync(int id);
        Task<ClienteDto?> GetClienteByDNIAsync(string dni);
        Task<ClienteDto> CreateClienteAsync(ClienteCreateDto clienteCreateDto);
        Task<ClienteDto> UpdateClienteAsync(int id, ClienteUpdateDto clienteUpdateDto);
        Task<bool> DeleteClienteAsync(int id);
        Task<bool> ClienteExistsAsync(int id);
    }
} 