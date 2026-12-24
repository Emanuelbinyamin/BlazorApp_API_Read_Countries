using Microsoft.AspNetCore.Cors.Infrastructure;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BlazorApp_API_Read_Countries.Model
{
    public class Country
    {
        //adding property(מאפיין) to every attribute
        //Be careful, properties in C# start with a capital letter.
        public string Name { get; set; }
        public string Capital { get; set; }
        public string Region { get; set; }
        public int Population { get; set; }
        public Translations Translations { get; set; }
        public string Subregion { get; set; }
        public Flags Flags { get; set; }
        
        /*
        public override string ToString()
        {
            return base.ToString();
        }
        */
    }
}
