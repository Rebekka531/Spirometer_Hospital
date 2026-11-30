
namespace SpirometerHospital;
using System.Collections.Concurrent;
using System.Globalization;

public class HospitalDataUser
{
    //Kø der modtager (og gemmer) patientResult sendt fra App
    private readonly BlockingCollection<PatientResult> _patientResult;
    //Sti til fil hvor resultaterne gemmes 
    private readonly string _filePath;

    //Konstruktor 
    public HospitalDataUser(BlockingCollection<PatientResult> patientResult)
    {
        //Gemmer køen 
        _patientResult=patientResult;
        
        //Opretter/ finder mappe til at gemme filen i 
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SpirometerHospital");
        
        // opretter mappen, hvis den ikke findes
        Directory.CreateDirectory(folder);   
        
        //Gemmer filstien 
        _filePath = Path.Combine(folder, "flowdata.csv");
    }

    //metode der PatientResultater fra køen og gemmer dem i filen 
    public void DataReceiver()
    {
        //tjekker om filen findes. Åbner hvis den findes, hvis ikke oprettes der en ny vha. Konstruktoren 
        bool fileExists = File.Exists(_filePath);

        //åbner filen 
        using StreamWriter writer = new StreamWriter(_filePath, append: true);
        // hver linje gemmes med det samme
        writer.AutoFlush = true;   

        //"overskrifter" på data 
        if (!fileExists)
        {
            writer.WriteLine("Dato, CPR, FVE1, FVC, FVE1/FVC");
        }

        //"udskriver" for hver patien der bliver tilføjet til køen 
        foreach (PatientResult reading in _patientResult.GetConsumingEnumerable())
        {
            //Opretter CVS-linje 
            string line = string.Format(
                CultureInfo.InvariantCulture,
                "{0:O},{1},{2},{3},{4}",
                DateTime.Now,
                reading.CPR,
                reading.FEV1,
                reading.FVC,
                reading.Result);
            
            Console.WriteLine("Skriver til CSV");
            //Skriver linje i filen 
            writer.WriteLine(line);
        }
    }
}