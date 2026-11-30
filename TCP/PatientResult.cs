
namespace SpirometerHospital;

//Data-klasse der matcher PatientResult i SpirometerApp
public class PatientResult
{
    public string CPR { get; set; }
    public double FEV1 { get;set; }
    public double FVC { get; set; }
    public double Result { get; set; }

    public PatientResult(string cpr, double Fve1, double Fvc, double result)
    {
        CPR = cpr;
        FEV1 = Fve1;
        FVC = Fvc;
        Result = result;
    }
    
}