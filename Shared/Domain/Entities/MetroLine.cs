using System.ComponentModel.DataAnnotations;

namespace Shared.Domain.Entities
{
    //Representa cada línea del metro como tal
    public sealed class MetroLine
    {
        public int IdMetroLine { get; private set;}
        public string NameMetroLine { get; private set;} = string.Empty;
        public string LineColor { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }
        private MetroLine() { }
    }
}
