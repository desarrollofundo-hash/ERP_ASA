using CapaDatos;
using CapaEntidad;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;

//using System.Text.Json;
using System.Threading.Tasks;
using static CapaEntidad.ce_apimodels;

namespace CapaNegocio
{
    public class cn_apiservices : cd_conexionApi
    {
        /// <summary>
        /// 🔹 Obtiene los bytes crudos de una imagen alojada en el servidor.
        /// Retorna null si no está disponible o ocurre un error.
        /// </summary>
        public async Task<byte[]> ObtenerImagenBytesAsync(string fileName)
        {
            Console.WriteLine($"🚀 Descargando bytes de imagen desde servidor: {fileName}");

            try
            {
                string url = $"{baseUrl}/recibir/getimage/{fileName}";
                using (HttpResponseMessage response = await client.GetAsync(url))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                        Console.WriteLine($"✅ Bytes de imagen recibidos: {bytes.Length} bytes");
                        return bytes;
                    }
                    else
                    {
                        Console.WriteLine($"❌ Error HTTP al descargar bytes de imagen: {response.StatusCode}");
                        string body = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"Respuesta: {body}");
                    }
                }
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("⏰ La solicitud excedió el tiempo de espera (timeout).");
            }
            catch (Exception e)
            {
                Console.WriteLine($"🔥 Error descargando bytes de imagen: {e.Message}");
            }

            return null;
        }

        /// <summary>
        /// 
        public async Task<List<EmployeeAttendanceModel>> GetEmployeeAttendanceAsync()
        {
            try
            {
                string url = $"{baseUrlExtech}/WS_GI/api/Home/ListFormats";

                Console.WriteLine($"📡 Consultando API: {url}");

                using (HttpResponseMessage response = await client.GetAsync(url))
                {
                    string json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                        throw new Exception($"❌ Error HTTP: {response.StatusCode}");

                    // Deserializar listado
                    var lista = JsonConvert.DeserializeObject<List<EmployeeAttendanceModel>>(json);

                    if (lista == null)
                        throw new Exception("⚠️ No se pudo convertir la respuesta JSON.");

                    //Console.WriteLine($"✅ Registros obtenidos: {lista.Count}");

                    return lista;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔥 Error GetEmployeeAttendanceAsync: {ex.Message}");
                throw;
            }
        }

        /// 🔹 Consulta información de un RUC usando la API externa apiperu.dev
        /// </summary>
        public async Task<ApiRuc> GetApiRucAsync(string ruc)
        {
            try
            {
                string url = $"{baseUrlApi}/api/ruc/{ruc}";
                string token = "a22c04e4b06e3244195120f8f0d20b7be66de8688ced6124f89d9f63dae98ddc";

                Console.WriteLine($"📡 Realizando petición HTTP GET...");
                Console.WriteLine($"🌍 URL final: {url}");

                // 🔑 Configuración de encabezados HTTP
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Authorization", $"Bearer {token}");
                request.Headers.Add("Accept", "application/json");
                request.Headers.Add("User-Agent", "CSharp-App");
                request.Headers.Add("Connection", "keep-alive");
                request.Headers.Add("Cache-Control", "no-cache");

                // 🚀 Enviar la petición
                using (HttpResponseMessage response = await client.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();

                    Console.WriteLine($"📊 Respuesta recibida - Status: {(int)response.StatusCode}");
                    Console.WriteLine($"📏 Tamaño de respuesta: {body.Length} bytes");

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("✅ Status 200 - Procesando JSON...");

                        if (string.IsNullOrWhiteSpace(body))
                            throw new Exception("⚠️ Respuesta vacía del servidor");

                        try
                        {
                            var jsonData = JsonConvert.DeserializeObject<ApiRucResponse>(body);

                            if (jsonData != null && jsonData.success && jsonData.data != null)
                            {
                                Console.WriteLine("✅ Datos de RUC procesados correctamente.");
                                return jsonData.data;
                            }
                            else
                            {
                                throw new Exception("⚠️ La respuesta no contiene datos válidos");
                            }
                        }
                        catch (JsonException e)
                        {
                            Console.WriteLine($"❌ Error al parsear JSON: {e.Message}");
                            throw new Exception("Error al procesar respuesta del servidor");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"❌ Error HTTP ({response.StatusCode})");
                        Console.WriteLine($"📄 Respuesta del servidor: {body}");

                        throw new Exception($"Error del servidor ({response.StatusCode}): {response.ReasonPhrase}");
                    }
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine($"🔌 Error de conexión (SocketException): {e.Message}");
                throw new Exception("Sin conexión al servidor o API inalcanzable.");
            }
            catch (Exception e)
            {
                Console.WriteLine($"🔥 Error general al consultar RUC: {e.Message}");
                throw;
            }
        }

        public async Task<ApiResponse<ce_tareo_api>> SendDestajoAsync(List<ce_destajo_uva> lista)
        {
            try
            {
                using (var conexion = new cd_conexionApi())
                {
                    var client = conexion.client;
                    var json = JsonConvert.SerializeObject(lista);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync($"{baseUrl}/FC_ASA/destajo/report_post", content);
                    string body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ApiResponse<ce_tareo_api>
                        {
                            Success = false,
                            Message = $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}\n{body}"
                        };
                    }

                    return JsonConvert.DeserializeObject<ApiResponse<ce_tareo_api>>(body);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ce_tareo_api>
                {
                    Success = false,
                    Message = $"Excepción: {ex.Message}"
                };
            }
        }



    }

}
