using NugetApiModels.Models;
using System.Net.Http.Headers;

namespace MvcCoreApiEmpleadosRoutes.Service
{
    public class ServiceEmpleados
    {
        private string ApiUrl;
        private MediaTypeWithQualityHeaderValue header;
        public ServiceEmpleados(IConfiguration configuration)
        {
            this.ApiUrl = configuration.GetValue<string>("ApiUrls:ApiEmpleados");
            this.header = new MediaTypeWithQualityHeaderValue("application/json");
        }
        //LO QUE NECESITAMOS EN EL METODOO GENERICO ES SIMPLEMENTE EL REQUEST DE LA 
        //PETICION EL METODO VA A SER INTERNO DE NUESTRO SERVICIO PARA LA CREACION DE LOS METODOS PUBLICOS
        private async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(this.ApiUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.header);
                HttpResponseMessage response =
                    await client.GetAsync(request);
                if (response.IsSuccessStatusCode == true)
                {
                    T data = await response.Content.ReadAsAsync<T>();
                    return data;
                }
                else
                {
                    return default(T);
                }
            }
        }
        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            string request = "api/empleados";
            List<Empleado> empleados = await this.CallApiAsync<List<Empleado>>(request);
            return empleados;
        }
        public async Task<List<string>> GetOficiosASync()
        {
            string request = "api/empleados/oficios";
            List<string> oficios = await this.CallApiAsync<List<string>>(request);
            return oficios;
        }
        
        public async Task<List<Empleado>> FindEmpleadosOficioAsync(string oficio)
        {
            string request = $"api/Empleados/GetEmpleadosOficio/{oficio}";
            List<Empleado> empleados = await this.CallApiAsync<List<Empleado>>(request);
            return empleados;
        }
        public async Task<Empleado> FindEmpleadoAsync(int idEmpleado)
        {
            string request = $"api/Empleados/{idEmpleado}";
            Empleado empleado = await this.CallApiAsync<Empleado>(request);
            return empleado;
        }
    }
}
