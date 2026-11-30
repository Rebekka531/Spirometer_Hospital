using System.Collections.Concurrent;
using SpirometerHospital;


Console.WriteLine("Hello, World!");

//Opretter kø til at gemme og udveksle sendte data (PatientResults)
BlockingCollection<PatientResult> patientResults = new BlockingCollection<PatientResult>();
//Opretter instans af TCP-server, som modtager data 
SocketServerHospital socketServer=new SocketServerHospital(patientResults); 
//Opretter instans af daahåndtering som gemmer i CSV-fil
HospitalDataUser dataUser=new HospitalDataUser(patientResults);

//Køre server og fil-skrivningen, på hver sin tråd så det kan forgå parrellelt 
Thread serverThread=new Thread(socketServer.Run);
serverThread.Start();

Thread dataThread=new Thread(dataUser.DataReceiver);
dataThread.Start();

serverThread.Join();
dataThread.Join();