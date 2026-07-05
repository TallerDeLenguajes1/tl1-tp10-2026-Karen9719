using organizadorTarea;
using System.Text.Json;


HttpClient client = new HttpClient();//permite interactuar con la web
await GetTarea();

async Task GetTarea()//sig: esta funcion puede tardar y no quiero bloquear todo el programa
{
    var url = "https://jsonplaceholder.typicode.com/todos/";
    HttpResponseMessage response = await client.GetAsync(url); //peticion get , el await ejecuta por separado ese codigo, no es ejecucion paralela, si asincronica. La respuesta queda guardada en response
    response.EnsureSuccessStatusCode(); //verifica que la respuesta sea correcto : 200 bien, 404 o 505 lanza una excepcion
    string responseBody = await response.Content.ReadAsStringAsync(); //extraer el contenido del json
    List<Tarea> listTarea = JsonSerializer.Deserialize<List<Tarea>>(responseBody); //respuesta DESEREALIZADA en una lista de tareas, los transforma en objetos. Luego de esto puedo manipularlo
    MostrarListaOrdenada(listTarea);
    
    string jsonString = JsonSerializer.Serialize(listTarea);//SERIALIZACION
    string rutaArchivo = "tareas.json";
    await File.WriteAllTextAsync(rutaArchivo, jsonString); //crea tareas.json y guarda el texto JSON

}

void MostrarListaOrdenada(List<Tarea> listTarea)
    {
        foreach (var t in listTarea)
        {
            if (t.completed)
            {
                Console.WriteLine($"Titulo: {t.title} Estado: completada. ");

            }
        }
        foreach (var t in listTarea)
        {
            if (!t.completed)
            {
                Console.WriteLine($"Titulo: {t.title} Estado: pendiente. ");

            }
        }
    }