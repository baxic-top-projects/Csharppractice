namespace Program;
 
 public class Surgutyanin : Citizen
 {
     public Surgutyanin()
     {
         Random rnd = new Random();
         this.Name = SurgutskieImena[rnd.Next(0, SurgutskieImena.Count)].ToString();
     }
     
     public override void Sleep()
     {
         Console.WriteLine("Сургута не существет");
     }
     
     public static List<string> SurgutskieImena = new List<string>()
     {
         "Сургута не существует",
         "Сургута не существует",
         "Сургута не существует",
         "Сургута не существует",
         "Сургута не существует"
     };
 }