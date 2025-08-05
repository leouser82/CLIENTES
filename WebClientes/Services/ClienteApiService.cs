using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json;
using WebClientes.Models;

namespace WebClientes.Services
{
    public class ClienteApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ClienteApiService()
        {
            _httpClient = new HttpClient();
            _baseUrl = "http://localhost:5249/api/clientes"; // Puerto correcto del API
        }

        public async Task<List<Cliente>> GetAllClientesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var clientes = JsonConvert.DeserializeObject<List<Cliente>>(json);
                return clientes ?? new List<Cliente>();
            }
            catch (Exception)
            {
                return new List<Cliente>();
            }
        }

        public async Task<Cliente> GetClienteByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/{id}");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var cliente = JsonConvert.DeserializeObject<Cliente>(json);
                return cliente;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<Cliente> CreateClienteAsync(ClienteCreateModel clienteModel)
        {
            try
            {
                var json = JsonConvert.SerializeObject(clienteModel);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync(_baseUrl, content);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync();
                var cliente = JsonConvert.DeserializeObject<Cliente>(responseJson);
                return cliente;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<Cliente> UpdateClienteAsync(int id, ClienteCreateModel clienteModel)
        {
            try
            {
                var json = JsonConvert.SerializeObject(clienteModel);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"{_baseUrl}/{id}", content);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync();
                var cliente = JsonConvert.DeserializeObject<Cliente>(responseJson);
                return cliente;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteClienteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
} 