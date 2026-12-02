using System.Text.Json;
using System.Text.Json.Serialization;
using Altaris.Models;

namespace Altaris.Service;

public class CuentaService
{
    public string GetJson()
    {
        var json = File.ReadAllText("Data\\dataMock.json");
        return json;
    }


    public async Task<List<Cuenta>> getCuentaInfo()
    {
        var json = GetJson();
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());
        var cuenta = JsonSerializer.Deserialize<List<Cuenta>>(json, options);
        return cuenta ?? [];
    }

    public async Task<Cuenta> getCuentaById(int id)
    {
        var cuenta = await getCuentaInfo();
        return cuenta.FirstOrDefault(a => a.Id == id);
    }
}