namespace SpirometerHospital;

using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

public class SocketServerHospital
{
    //Gemmer de sendte data i en kø 
    readonly BlockingCollection<PatientResult> _patientResult;

    //Konstruktor 
    public SocketServerHospital(BlockingCollection<PatientResult> patientResult)
    {
        _patientResult=patientResult;
    }

    //Start metode, som kalder på serveren 
    public void Run()
    {
        RunServer();
    }

    //Metode som opretter og køre TCP-serveren 
    public void RunServer()
    {
        //lytter på alle computerens netværksinterfaces
        IPAddress ipAddress = IPAddress.Any;
        //Bruger port 2001
        IPEndPoint ipEndPoint = new IPEndPoint(ipAddress, 2001);
        //Opretter en TCP-socket 
        using Socket listener = new Socket(ipEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        //Binder socketten til IP-addressen og port
        listener.Bind(ipEndPoint);
        Console.WriteLine($"Listening on: {ipAddress}:2001");
        //lytter efter client-forbindelser (forbindelse til SpirometerApp)
        listener.Listen();

        //Acceptere client der forsøger at forbinde 
        using Socket handler = listener.Accept();
        //stream der læser data fra forbindelsen 
        using NetworkStream stream = new NetworkStream(handler);
        //læser tekstlinjer 
        using StreamReader reader = new StreamReader(stream, Encoding.UTF8);

        // Læser én besked (linje) ad gangen. ReadLine() giver null, når klienten lukker forbindelsen.
        string? line;
        //Fortsætter så længe der omdtages data fra client 
        while (!ShallStop && (line = reader.ReadLine()) != null)
        {
            Console.WriteLine($"Server received: {line}");
            try
            {
                //Omdanner JSON-strengen til et PatientResult-objekt
                PatientResult? patientResult = JsonSerializer.Deserialize<PatientResult>(line);
                //tilføjer til den delte kø 
                if (patientResult !=null) _patientResult.Add(patientResult);
            }
            catch (JsonException e)
            {
                //Giver fejl hvus JSON-formatet er ugyldigt 
                Console.WriteLine(e);
            }
        }

        // Fortæller HospitalDataUser, at der ikke kommer mere, så filen lukkes
        _patientResult.CompleteAdding();
    }

    //Stopper server modtager-loop
    public bool ShallStop { get; set; } = false;
}