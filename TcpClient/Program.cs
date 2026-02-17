using System.Net;
using System.Net.Sockets;
using System.Text;

// --- 1. CONFIGURACIÓN ---
int puerto = 8080;
IPAddress ipLocal = IPAddress.Parse("127.0.0.1");

// --- 2. EL SERVIDOR (Task para que corra de fondo) ---
var tareaServidor = Task.Run(async () =>
{
    TcpListener servidor = new TcpListener(ipLocal, puerto);
    servidor.Start();
    Console.WriteLine("[Servidor] Esperando una conexión...");

    using TcpClient clienteConectado = await servidor.AcceptTcpClientAsync();
    Console.WriteLine("[Servidor] ¡Cliente detectado!");

    using NetworkStream stream = clienteConectado.GetStream();

    // Leer lo que envió el cliente
    byte[] buffer = new byte[1024];
    int cantidad = await stream.ReadAsync(buffer, 0, buffer.Length);
    string mensaje = Encoding.UTF8.GetString(buffer, 0, cantidad);

    Console.WriteLine($"[Servidor] El cliente dijo: {mensaje}");

    // Responder
    byte[] respuesta = Encoding.UTF8.GetBytes("Hola Cliente, te escuché fuerte y claro.");
    await stream.WriteAsync(respuesta, 0, respuesta.Length);
});

// --- 3. EL CLIENTE ---
await Task.Delay(1000); // Esperamos un segundo a que el servidor inicie
Console.WriteLine("[Cliente] Intentando conectar...");

using TcpClient cliente = new TcpClient();
await cliente.ConnectAsync(ipLocal, puerto);

using NetworkStream streamCliente = cliente.GetStream();

// Enviar mensaje
byte[] dataEnviar = Encoding.UTF8.GetBytes("¡Hola desde el cliente!");
await streamCliente.WriteAsync(dataEnviar, 0, dataEnviar.Length);

// Leer respuesta
byte[] bufferRespuesta = new byte[1024];
int leidos = await streamCliente.ReadAsync(bufferRespuesta, 0, bufferRespuesta.Length);
Console.WriteLine("[Cliente] Respuesta del servidor: " + Encoding.UTF8.GetString(bufferRespuesta, 0, leidos));

// Esperar a que el servidor termine su proceso
await tareaServidor;
Console.WriteLine("\n--- Comunicación finalizada ---");