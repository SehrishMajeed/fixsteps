using System;
using FixSteps.Helpers;

internal static class Program
{
    private static int _passed;
    public static void Check(bool condition,string name)
    {
        if(!condition) throw new Exception("FAIL: "+name);
        _passed++; Console.WriteLine("PASS: "+name);
    }
    private static int Main(string[] args)
    {
        try
        {
            foreach(var value in new[]{"490154203237518","356938035643809","352099001761481","354809105281378","353490069873319"})
                Check(Validator.IsValidImei(value),"Valid IMEI "+value);
            foreach(var value in new[]{"49015420323751","490154203237519","49015420323751A","", "000000000000000"})
                Check(!Validator.IsValidImei(value),"Reject invalid IMEI "+value);
            Check(Validator.Phone("0300-1234567")=="+923001234567","Normalize domestic phone");
            Check(Validator.Phone("+92 300 1234567")=="+923001234567","Normalize international phone");
            bool rejected=false;
            try { Validator.Phone("12345"); } catch(ValidationException) { rejected=true; }
            Check(rejected,"Reject invalid phone");
            var hash=Passwords.Hash("test-password");
            Check(Passwords.Verify("test-password",hash),"PBKDF2 correct password");
            Check(!Passwords.Verify("wrong",hash),"PBKDF2 wrong password");
            Check(hash!=Passwords.Hash("test-password"),"Independent random password salts");
            Check(FixSteps.BLL.RepairWorkflow.CanMove("Diagnosing","In Repair"),"Optional waiting-for-parts path");
            Check(!FixSteps.BLL.RepairWorkflow.CanMove("Received","Delivered"),"Reject skipped workflow stages");
            if(Array.IndexOf(args,"--integration")>=0) IntegrationTests.Run();
            Console.WriteLine("TOTAL PASSED: "+_passed); return 0;
        }
        catch(Exception error) { Console.Error.WriteLine(error.Message); return 1; }
    }
}
