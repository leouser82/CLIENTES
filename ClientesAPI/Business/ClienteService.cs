using ClientesAPI.Data;
using ClientesAPI.Models;

namespace ClientesAPI.Business
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<IEnumerable<ClienteDto>> GetAllClientesAsync()
        {
            var clientes = await _clienteRepository.GetAllAsync();
            return clientes.Select(MapToDto);
        }

        public async Task<ClienteDto?> GetClienteByIdAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            return cliente != null ? MapToDto(cliente) : null;
        }

        public async Task<ClienteDto?> GetClienteByDNIAsync(string dni)
        {
            var cliente = await _clienteRepository.GetByDNIAsync(dni);
            return cliente != null ? MapToDto(cliente) : null;
        }

        public async Task<ClienteDto> CreateClienteAsync(ClienteCreateDto clienteCreateDto)
        {
            // Validar que no exista otro cliente con el mismo DNI
            if (await _clienteRepository.ExistsByDNIAsync(clienteCreateDto.DNI))
            {
                throw new InvalidOperationException($"Ya existe un cliente con DNI {clienteCreateDto.DNI}");
            }

            // Validaciones de negocio adicionales
            ValidarDatosCliente(clienteCreateDto.Nombre, clienteCreateDto.Apellido, clienteCreateDto.DNI);

            var cliente = MapToEntity(clienteCreateDto);
            var clienteCreado = await _clienteRepository.CreateAsync(cliente);
            
            return MapToDto(clienteCreado);
        }

        public async Task<ClienteDto> UpdateClienteAsync(int id, ClienteUpdateDto clienteUpdateDto)
        {
            var clienteExistente = await _clienteRepository.GetByIdAsync(id);
            if (clienteExistente == null)
            {
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");
            }

            // Validar que no exista otro cliente con el mismo DNI (excluyendo el actual)
            if (await _clienteRepository.ExistsByDNIAsync(clienteUpdateDto.DNI, id))
            {
                throw new InvalidOperationException($"Ya existe otro cliente con DNI {clienteUpdateDto.DNI}");
            }

            // Validaciones de negocio adicionales
            ValidarDatosCliente(clienteUpdateDto.Nombre, clienteUpdateDto.Apellido, clienteUpdateDto.DNI);

            // Actualizar propiedades
            clienteExistente.Nombre = clienteUpdateDto.Nombre;
            clienteExistente.Apellido = clienteUpdateDto.Apellido;
            clienteExistente.DNI = clienteUpdateDto.DNI;
            clienteExistente.Email = clienteUpdateDto.Email;
            clienteExistente.Telefono = clienteUpdateDto.Telefono;
            clienteExistente.Direccion = clienteUpdateDto.Direccion;

            var clienteActualizado = await _clienteRepository.UpdateAsync(clienteExistente);
            return MapToDto(clienteActualizado);
        }

        public async Task<bool> DeleteClienteAsync(int id)
        {
            if (!await _clienteRepository.ExistsAsync(id))
            {
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");
            }

            return await _clienteRepository.DeleteAsync(id);
        }

        public async Task<bool> ClienteExistsAsync(int id)
        {
            return await _clienteRepository.ExistsAsync(id);
        }

        // Métodos privados de mapeo
        private static ClienteDto MapToDto(Cliente cliente)
        {
            return new ClienteDto
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                DNI = cliente.DNI,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion,
                FechaCreacion = cliente.FechaCreacion,
                FechaModificacion = cliente.FechaModificacion,
                Activo = cliente.Activo
            };
        }

        private static Cliente MapToEntity(ClienteCreateDto clienteCreateDto)
        {
            return new Cliente
            {
                Nombre = clienteCreateDto.Nombre,
                Apellido = clienteCreateDto.Apellido,
                DNI = clienteCreateDto.DNI,
                Email = clienteCreateDto.Email,
                Telefono = clienteCreateDto.Telefono,
                Direccion = clienteCreateDto.Direccion
            };
        }

        // Validaciones de negocio
        private static void ValidarDatosCliente(string nombre, string apellido, string dni)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío");

            if (string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("El apellido no puede estar vacío");

            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI no puede estar vacío");

            // Validar formato de DNI (solo números)
            if (!dni.All(char.IsDigit))
                throw new ArgumentException("El DNI debe contener solo números");

            if (dni.Length < 6 || dni.Length > 10)
                throw new ArgumentException("El DNI debe tener entre 6 y 10 dígitos");
        }
    }
} 