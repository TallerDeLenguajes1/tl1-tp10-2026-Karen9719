using System.Text.Json;
using organizadorUsuario;

HttpClient client= new HttpClient();
await GetUsuario();


async Task GetUsuario()
{
    //JSON -> C#
    var url="https://jsonplaceholder.typicode.com/users";
    HttpResponseMessage response = await client.GetAsync(url); //envia peticion get de forma asincronica
    response.EnsureSuccessStatusCode();

    string responseBody = await response.Content.ReadAsStringAsync(); //lee el cuerpo del mensaje como un string    
    List<Usuario> listUsuario = JsonSerializer.Deserialize<List<Usuario>>(responseBody);
    mostrarLista(listUsuario);

    //C# -> JSON

    string jsonString = JsonSerializer.Serialize(listUsuario);
    string rutaArchivo= "Usuarios.json";
    await File.WriteAllTextAsync(rutaArchivo, jsonString);
}

void mostrarLista(List<Usuario> listU)
{

    int i=0;
    foreach(var u in listU)
    {
        if (i < 5)
        {
            
            Console.WriteLine($"{i+1}-Nombre: {u.name} Email: {u.email}, Ciudad: {u.address.city} , Calle: {u.address.street}");
        }
        i++;
    }
}