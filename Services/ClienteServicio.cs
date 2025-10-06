using AutoMapper;
using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class ClienteServicio : IClienteServicio
    {
        private readonly IClienteRepositorio _repo;
        private readonly IMapper _mapper;
        public ClienteServicio(IClienteRepositorio repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        public async Task<IEnumerable<ClienteDto>> ObtenerTodosAsync()
        {
            var list = await _repo.ObtenerTodosAsync();
            return _mapper.Map<IEnumerable<ClienteDto>>(list);
        }

        public async Task<ClienteDto> ObtenerPorIdAsync(int id)
        {
            var c = await _repo.ObtenerPorIdAsync(id);
            return _mapper.Map<ClienteDto>(c);
        }

        public async Task<ClienteDto> CrearAsync(CrearClienteDto dto)
        {
            var c = _mapper.Map<Cliente>(dto);
            var created = await _repo.CrearAsync(c);
            return _mapper.Map<ClienteDto>(created);
        }
    }
}
