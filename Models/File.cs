using Microsoft.AspNetCore.Components.Forms;

namespace ClaykhoeEnt.Models
{
    public class File
    {
        public DateTime TimeUploaded {get;set;}= DateTime.Now;
        public string Title {get;set;} = null;
        public string Description {get;set;} = null;
    }
}